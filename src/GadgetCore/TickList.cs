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
    public string? Label2 { get; }                 // optional muted second line (r6c)
    public string? Extra { get; }
    public bool Checked { get; set; }
    /// <summary>Gray the text (item selected but not present right now — r10c).</summary>
    public bool Dimmed { get; set; }
    internal CheckBox Box { get; set; } = null!;

    public TickEntry(string key, string label, bool isChecked, string? extra = null, string? label2 = null)
    { Key = key; Label = label; Checked = isChecked; Extra = extra; Label2 = label2; }
}

/// <summary>
/// Shared options list (Drives + Network): one check-tick row per item; rows are reordered by
/// dragging the ≡ handle onto another row. Light theme. OnChanged fires on every check/uncheck
/// and reorder so the caller saves immediately (#8).
/// </summary>
public class TickList : StackPanel
{
    private readonly List<TickEntry> _entries = new();

    // manual reorder state (r6c): OLE DoDragDrop does not work on layered windows,
    // so dragging the row text uses mouse capture + midpoint hit-testing instead
    private TickEntry? _dragEntry;
    private Grid? _dragRow;
    private bool _dragMoved;

    /// <summary>Called when the user checks/unchecks or reorders a row.</summary>
    public Action? OnChanged;

    /// <summary>True while the user is mid-drag on a row — lets an external periodic
    /// refresh avoid rebuilding (and aborting the drag) until the mouse is released (r11).</summary>
    public bool IsBusy => _dragEntry != null;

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
        var row = new Grid { Background = Brushes.Transparent, Margin = new Thickness(0, 1, 0, 1) };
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

        // the item text (plus optional second line, e.g. the adapter description — r6c);
        // dragging THE TEXT reorders the row; hovering shows the alt label
        var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        var lbl = new TextBlock
        {
            Text = e.Label,
            Foreground = e.Dimmed ? new SolidColorBrush(Color.FromRgb(0x9a, 0x9f, 0xa8)) : MenuStyle.Fg,
            FontSize = 12.5,
            ToolTip = e.Dimmed ? e.Label + "\nSelected, but the adapter is not present right now.\nDrag to reorder"
                                : e.Label + "\nDrag to reorder",
        };
        texts.Children.Add(lbl);
        if (!string.IsNullOrEmpty(e.Label2))
            texts.Children.Add(new TextBlock
            {
                Text = "(" + e.Label2 + ")",
                Foreground = new SolidColorBrush(Color.FromRgb(0x60, 0x66, 0x70)),
                FontSize = 11,
            });
        Grid.SetColumn(texts, 1); row.Children.Add(texts);

        texts.PreviewMouseLeftButtonDown += (_, ev) =>
        {
            _dragEntry = e; _dragRow = row; _dragMoved = false;
            row.CaptureMouse();
            ev.Handled = true;
        };
        row.MouseMove += (_, ev) =>
        {
            if (_dragEntry != e || _dragRow == null || ev.LeftButton != MouseButtonState.Pressed) return;
            _dragMoved = true;
            var p = ev.GetPosition(this);

            int from = Children.IndexOf(_dragRow);
            if (from < 0) return;

            // Swap only with the IMMEDIATE neighbour in the direction the pointer has crossed,
            // measured against that neighbour's centre. This is stable: after a swap the pointer
            // must cross the new neighbour's centre (further away) to move again, so it cannot
            // flip back and forth at one spot the way the previous full-scan target did (r8 drives-d).
            if (from + 1 < Children.Count)
            {
                var below = (Grid)Children[from + 1];
                double cBelow = below.TranslatePoint(new Point(0, below.ActualHeight / 2), this).Y;
                if (p.Y > cBelow)
                {
                    Children.RemoveAt(from); Children.Insert(from + 1, _dragRow);
                    _entries.RemoveAt(from); _entries.Insert(from + 1, e);
                    return;
                }
            }
            if (from - 1 >= 0)
            {
                var above = (Grid)Children[from - 1];
                double cAbove = above.TranslatePoint(new Point(0, above.ActualHeight / 2), this).Y;
                if (p.Y < cAbove)
                {
                    Children.RemoveAt(from); Children.Insert(from - 1, _dragRow);
                    _entries.RemoveAt(from); _entries.Insert(from - 1, e);
                }
            }
        };
        row.MouseLeftButtonUp += (_, ev) =>
        {
            if (_dragEntry != e) return;
            row.ReleaseMouseCapture();
            bool moved = _dragMoved;
            _dragEntry = null; _dragRow = null; _dragMoved = false;
            if (moved) OnChanged?.Invoke();
            ev.Handled = true;
        };
        row.LostMouseCapture += (_, _) =>
        {
            if (_dragEntry != e) return;
            bool moved = _dragMoved;
            _dragEntry = null; _dragRow = null; _dragMoved = false;
            if (moved) OnChanged?.Invoke();
        };

        Children.Add(row);
    }
}