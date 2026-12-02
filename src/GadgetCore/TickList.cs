using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace HectorBravo.Gadgets.Core;

/// <summary>One row of a TickList: identity, display text, checked state and optional payload.</summary>
public sealed class TickEntry
{
    public string Key { get; }
    public string Label { get; }
    public string? Extra { get; }
    public bool Checked { get; set; }
    internal CheckBox Box { get; set; } = null!;

    public TickEntry(string key, string label, bool isChecked, string? extra = null)
    { Key = key; Label = label; Checked = isChecked; Extra = extra; }
}

/// <summary>
/// Shared options list (Drives + Network): one check-tick row per item; rows are reordered by
/// dragging the ≡ handle onto another row. Light theme. OnChanged fires on every check/uncheck
/// and reorder so the caller saves immediately (#8).
/// </summary>
public class TickList : StackPanel
{
    private readonly List<TickEntry> _entries = new();
    private TickEntry? _drag;

    /// <summary>Called when the user checks/unchecks or reorders a row.</summary>
    public Action? OnChanged;

    public IReadOnlyList<TickEntry> Entries => _entries;

    public TickList() => Margin = new Thickness(0, 2, 0, 0);

    public void SetItems(IEnumerable<TickEntry> items)
    {
        _entries.Clear();
        Children.Clear();
        foreach (var e in items) { _entries.Add(e); AddRow(e); }
    }

    /// <summary>Check/uncheck every row (fires OnChanged per row — the caller saves).</summary>
    public void SetAll(bool value)
    {
        foreach (var e in _entries) e.Box.IsChecked = value;
    }

    /// <summary>Sort the rows by a key (reorders + fires OnChanged).</summary>
    public void SortBy<T>(Func<TickEntry, T> keySelector, IComparer<T>? comparer = null)
    {
        var cmp = comparer ?? Comparer<T>.Default;
        _entries.Sort((a, b) => cmp.Compare(keySelector(a), keySelector(b)));
        Rebuild();
        OnChanged?.Invoke();
    }

    private void Rebuild()
    {
        Children.Clear();
        foreach (var e in _entries) AddRow(e);
    }

    private void AddRow(TickEntry e)
    {
        var row = new Grid { Background = Brushes.Transparent, AllowDrop = true, Margin = new Thickness(0, 1, 0, 1) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition());

        // the tick (box only — no text on the checkbox itself)
        var cb = new CheckBox
        {
            Foreground = MenuStyle.Fg,
            IsChecked = e.Checked,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(2, 0, 6, 0),
        };
        e.Box = cb;
        cb.Checked += (_, _) => { e.Checked = true; OnChanged?.Invoke(); };
        cb.Unchecked += (_, _) => { e.Checked = false; OnChanged?.Invoke(); };
        Grid.SetColumn(cb, 0); row.Children.Add(cb);

        // the item text: dragging IT reorders the row (r5c); hovering shows the alt label
        var lbl = new TextBlock
        {
            Text = e.Label,
            Foreground = MenuStyle.Fg,
            FontSize = 12.5,
            VerticalAlignment = VerticalAlignment.Center,
            ToolTip = e.Label + "\nDrag to reorder",
        };
        Grid.SetColumn(lbl, 1); row.Children.Add(lbl);

        Point down = default;
        bool armed = false;
        lbl.PreviewMouseLeftButtonDown += (_, ev) => { down = ev.GetPosition(null); armed = true; };
        lbl.MouseMove += (_, ev) =>
        {
            if (!armed || ev.LeftButton != MouseButtonState.Pressed) return;
            var p = ev.GetPosition(null);
            if (Math.Abs(p.X - down.X) < SystemParameters.MinimumHorizontalDragDistance &&
                Math.Abs(p.Y - down.Y) < SystemParameters.MinimumVerticalDragDistance) return;
            armed = false;
            _drag = e;
            DragDrop.DoDragDrop(row, new DataObject(typeof(TickEntry), e), DragDropEffects.Move);
        };
        lbl.MouseLeftButtonUp += (_, _) => armed = false;

        row.DragOver += (_, ev) =>
        {
            ev.Effects = _drag is not null ? DragDropEffects.Move : DragDropEffects.None;
            ev.Handled = true;
        };
        row.Drop += (_, ev) =>
        {
            var dragged = _drag;
            _drag = null;
            if (dragged is null || ReferenceEquals(dragged, e) || !_entries.Contains(dragged)) return;
            int from = _entries.IndexOf(dragged), to = _entries.IndexOf(e);
            _entries.RemoveAt(from);
            _entries.Insert(to, dragged);
            Rebuild();
            OnChanged?.Invoke();
            ev.Handled = true;
        };

        Children.Add(row);
    }
}