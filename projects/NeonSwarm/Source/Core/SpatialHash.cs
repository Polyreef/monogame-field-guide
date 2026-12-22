// Copied from the Collision chapter of the MonoGame Field Guide.
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace NeonSwarm;

/// <summary>
/// Sorts objects into a grid of cells, so you only test objects that share a cell
/// instead of every pair. Clear and re-insert every frame for moving objects.
/// </summary>
public class SpatialHash<T>
{
    private readonly int _cellSize;
    private readonly Dictionary<Point, List<T>> _cells = new();
    // reused: no garbage per frame
    private readonly Stack<List<T>> _spareLists = new();
    private readonly HashSet<T> _seen = new();

    public SpatialHash(int cellSize) => _cellSize = cellSize;

    public void Clear()
    {
        foreach (List<T> list in _cells.Values)
        {
            list.Clear();
            _spareLists.Push(list);
        }
        _cells.Clear();
    }

    public void Insert(T item, Rectangle bounds)
    {
        var (left, top, right, bottom) = CellRange(bounds);
        for (int y = top; y <= bottom; y++)
        {
            for (int x = left; x <= right; x++)
            {
                var cell = new Point(x, y);
                if (!_cells.TryGetValue(cell, out List<T> list))
                {
                    list = _spareLists.Count > 0 ? _spareLists.Pop() : new List<T>();
                    _cells[cell] = list;
                }
                list.Add(item);
            }
        }
    }

    /// <summary>
    /// Adds the items in every cell 'area' touches to 'results', once each.
    /// </summary>
    public void Query(Rectangle area, List<T> results)
    {
        _seen.Clear();
        var (left, top, right, bottom) = CellRange(area);
        for (int y = top; y <= bottom; y++)
            for (int x = left; x <= right; x++)
                if (_cells.TryGetValue(new Point(x, y), out List<T> list))
                    foreach (T item in list)
                        if (_seen.Add(item))
                            results.Add(item);
    }

    private (int left, int top, int right, int bottom) CellRange(Rectangle r) =>
        (FloorDiv(r.Left), FloorDiv(r.Top),
         FloorDiv(r.Right - 1), FloorDiv(r.Bottom - 1));

    // Division that rounds down for negative numbers too: cell -1, not 0, for x = -1.
    private int FloorDiv(int value) => (int)MathF.Floor(value / (float)_cellSize);
}
