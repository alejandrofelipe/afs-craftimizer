using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;

namespace Artificer.Utils;

public static partial class ImGuiUtils
{
    private sealed class SearchableComboData<T> where T : IEquatable<T>
    {
        public readonly ImmutableArray<T> items;
        public List<T> filteredItems;
        public T selectedItem;
        public string input;
        public bool wasTextActive;
        public bool wasPopupActive;
        public CancellationTokenSource? cts;
        public Task? task;

        private readonly Func<T, string> getString;

        public SearchableComboData(IEnumerable<T> items, T selectedItem, Func<T, string> getString)
        {
            this.items = [.. items];
            filteredItems = [selectedItem];
            this.selectedItem = selectedItem;
            this.getString = getString;
            input = GetString(selectedItem);
        }

        public void SetItem(T selectedItem)
        {
            if (!this.selectedItem.Equals(selectedItem))
            {
                input = GetString(selectedItem);
                this.selectedItem = selectedItem;
            }
        }

        public string GetString(T item) => getString(item);

        public void Filter()
        {
            cts?.Cancel();
            var inp = input;
            cts = new();
            var token = cts.Token;
            task = Task.Run(() => FilterTask(inp, token), token)
                .ContinueWith(t =>
            {
                if (cts.IsCancellationRequested)
                    return;

                try
                {
                    t.Exception!.Flatten().Handle(ex => ex is TaskCanceledException or OperationCanceledException);
                }
                catch (Exception e)
                {
                    System.Diagnostics.Debug.WriteLine($"Filtering recipes failed: {e}");
                }
            }, TaskContinuationOptions.OnlyOnFaulted);
        }

        private void FilterTask(string input, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                filteredItems = [.. items];
                return;
            }
            var matcher = new FuzzyMatcher(input.ToLowerInvariant(), MatchMode.FuzzyParts);
            var query = items.AsParallel().Select(i => (Item: i, Score: matcher.Matches(getString(i).ToLowerInvariant())))
                .Where(t => t.Score > 0)
                .OrderByDescending(t => t.Score)
                .Select(t => t.Item);
            token.ThrowIfCancellationRequested();
            filteredItems = [.. query];
        }
    }

    private static readonly Dictionary<uint, object> ComboData = [];

    private static SearchableComboData<T> GetComboData<T>(uint comboKey, IEnumerable<T> items, T selectedItem, Func<T, string> getString) where T : IEquatable<T> =>
        (SearchableComboData<T>)(
            ComboData.TryGetValue(comboKey, out var data)
            ? data
            : ComboData[comboKey] = new SearchableComboData<T>(items, selectedItem, getString));

    // https://github.com/ocornut/imgui/issues/718#issuecomment-1563162222
    public static bool SearchableCombo<T>(string id, ref T selectedItem, IEnumerable<T> items, ImFontPtr selectableFont, float width, Func<T, string> getString, Func<T, string> getId, Action<T> draw) where T : IEquatable<T>
    {
        var comboKey = ImGui.GetID(id);
        var data = GetComboData(comboKey, items, selectedItem, getString);
        data.SetItem(selectedItem);

        using var pushId = ImRaii.PushId(id);

        width = width == 0 ? ImGui.GetContentRegionAvail().X : width;
        var availableSpace = Math.Min(ImGui.GetContentRegionAvail().X, width);
        ImGui.SetNextItemWidth(availableSpace);
        var isInputTextEnterPressed = ImGui.InputText("##input", ref data.input, 256, ImGuiInputTextFlags.EnterReturnsTrue);
        var min = ImGui.GetItemRectMin();
        var size = ImGui.GetItemRectSize();
        size.X = Math.Min(size.X, availableSpace);

        var isInputTextActivated = ImGui.IsItemActivated();

        if (isInputTextActivated)
        {
            ImGui.SetNextWindowPos(min - ImGui.GetStyle().WindowPadding);
            ImGui.OpenPopup("##popup");
            data.wasTextActive = false;
        }

        using (var popup = ImRaii.Popup("##popup", ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoSavedSettings))
        {
            if (popup)
            {
                data.wasPopupActive = true;

                if (isInputTextActivated)
                {
                    ImGui.SetKeyboardFocusHere(0);
                    data.Filter();
                }
                ImGui.SetNextItemWidth(size.X);
                if (ImGui.InputText("##input_popup", ref data.input, 256))
                    data.Filter();
                var isActive = ImGui.IsItemActive();
                if (!isActive && data.wasTextActive && UiServices.Current.IsKeyPressed(ImGuiKeyId.Enter))
                    isInputTextEnterPressed = true;
                data.wasTextActive = isActive;

                using (var scrollingRegion = ImRaii.Child("scrollingRegion", new Vector2(size.X, size.Y * 10), false, ImGuiWindowFlags.HorizontalScrollbar))
                {
                    // Lista trocada atomicamente pelo filtro em background: lê uma vez por frame.
                    var filtered = data.filteredItems;
                    if (filtered.Count == 0)
                    {
                        // Empty-state: "sem resultado" precisa ser visualmente distinto de "lista quebrada".
                        using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                            ImGui.TextUnformatted("No results");
                    }

                    T? _selectedItem = default;
                    var height = ImGui.GetTextLineHeightWithSpacing();
                    var r = ListClip(filtered, height, t =>
                    {
                        var name = getString(t);
                        using (var selectFont = ImRaii.PushFont(selectableFont))
                        {
                            if (ImGui.Selectable($"##{getId(t)}"))
                            {
                                _selectedItem = t;
                                return true;
                            }
                        }
                        ImGui.SameLine(0, ImGui.GetStyle().ItemSpacing.X / 2f);
                        draw(t);
                        return false;
                    });
                    if (r)
                    {
                        selectedItem = _selectedItem!;
                        data.SetItem(selectedItem);
                        ImGui.CloseCurrentPopup();
                        return true;
                    }
                }

                if (isInputTextEnterPressed || UiServices.Current.IsKeyPressed(ImGuiKeyId.Escape))
                {
                    if (isInputTextEnterPressed && data.filteredItems.Count > 0)
                    {
                        selectedItem = data.filteredItems[0];
                        data.SetItem(selectedItem);
                    }
                    ImGui.CloseCurrentPopup();
                    return true;
                }
            }
            else
            {
                if (data.wasPopupActive)
                {
                    data.wasPopupActive = false;
                    data.input = getString(selectedItem);
                }
            }
        }

        return false;
    }

    // ImGui.NET 1.90.9.1 e o cimgui nativo do Dalamud SDK 15 têm layouts divergentes do struct
    // ImGuiListClipper → ler DisplayStart/DisplayEnd cai em offsets errados (range lixo → 0 linhas
    // renderizadas → dropdown em branco). Virtualizamos à mão via GetScrollY + Dummy, usando só
    // APIs de função (que funcionam), sem depender do layout do struct.
    private static bool ListClip<T>(List<T> data, float rowPitch, Predicate<T> func)
    {
        if (data.Count == 0)
            return false;
        if (rowPitch <= 0f)
            rowPitch = 1f;

        var scrollY = ImGui.GetScrollY();
        var availY = ImGui.GetContentRegionAvail().Y;
        var first = Math.Max(0, (int)(scrollY / rowPitch));
        var last = Math.Min(data.Count, first + (int)(availY / rowPitch) + 2);

        if (first > 0)
            ImGui.Dummy(new Vector2(0, first * rowPitch));

        var selected = false;
        for (var i = first; i < last; i++)
        {
            if (func(data[i]))
            {
                selected = true;
                break;
            }
        }

        if (!selected && last < data.Count)
            ImGui.Dummy(new Vector2(0, (data.Count - last) * rowPitch));

        return selected;
    }
}
