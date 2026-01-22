using System;
using System.Collections.Generic;

namespace IntervalTree;

/// <summary>
/// Represents an augmented interval tree that stores interval-value pairs.
/// </summary>
/// <typeparam name="TPoint">The point type for interval boundaries.</typeparam>
/// <typeparam name="TValue">The value associated with each interval.</typeparam>
public sealed class IntervalTree<TPoint, TValue> where TPoint : IComparable<TPoint>
{
    private static readonly Comparer<TPoint> PointComparer = Comparer<TPoint>.Default;
    private static readonly EqualityComparer<TValue> ValueComparer = EqualityComparer<TValue>.Default;

    private Node? _root;
    private int _count;

    /// <summary>
    /// Gets the number of interval-value pairs contained in the tree.
    /// </summary>
    public int Count => _count;

    /// <summary>
    /// Adds an interval-value pair to the tree.
    /// </summary>
    /// <param name="interval">The interval to add.</param>
    /// <param name="value">The value associated with the interval.</param>
    /// <exception cref="ArgumentException">Thrown when the interval is invalid.</exception>
    public void Add(Interval<TPoint> interval, TValue value)
    {
        EnsureValidInterval(interval);
        _root = Insert(_root, interval, value);
        _count++;
    }

    /// <summary>
    /// Removes a single matching interval-value pair from the tree.
    /// </summary>
    /// <param name="interval">The interval to remove.</param>
    /// <param name="value">The value associated with the interval.</param>
    /// <returns><c>true</c> if a matching pair was removed; otherwise, <c>false</c>.</returns>
    /// <exception cref="ArgumentException">Thrown when the interval is invalid.</exception>
    public bool Remove(Interval<TPoint> interval, TValue value)
    {
        EnsureValidInterval(interval);
        var removed = false;
        _root = Remove(_root, interval, value, ref removed);
        if (removed)
        {
            _count--;
        }

        return removed;
    }

    /// <summary>
    /// Removes all intervals from the tree.
    /// </summary>
    public void Clear()
    {
        _root = null;
        _count = 0;
    }

    /// <summary>
    /// Returns all values whose intervals contain the specified point.
    /// </summary>
    /// <param name="point">The point to query.</param>
    /// <returns>An enumerable of matching values.</returns>
    public IEnumerable<TValue> QueryPoint(TPoint point)
    {
        return QueryPointIterator(point);
    }

    /// <summary>
    /// Returns all values whose intervals overlap the specified interval.
    /// </summary>
    /// <param name="interval">The interval to query.</param>
    /// <returns>An enumerable of matching values.</returns>
    /// <exception cref="ArgumentException">Thrown when the interval is invalid.</exception>
    public IEnumerable<TValue> QueryOverlap(Interval<TPoint> interval)
    {
        EnsureValidInterval(interval);
        return interval.IsEmpty
            ? QueryEmptyOverlapIterator(interval)
            : QueryOverlapIterator(interval);
    }

    private static void EnsureValidInterval(Interval<TPoint> interval)
    {
        if (PointComparer.Compare(interval.End, interval.Start) < 0)
        {
            throw new ArgumentException("Interval end must be greater than or equal to start.", nameof(interval));
        }
    }

    private IEnumerable<TValue> QueryPointIterator(TPoint point)
    {
        return QueryPointIterator(_root, point);
    }

    private static IEnumerable<TValue> QueryPointIterator(Node? node, TPoint point)
    {
        if (node is null)
        {
            yield break;
        }

        if (PointComparer.Compare(node.MaxEnd, point) <= 0)
        {
            yield break;
        }

        if (node.Left is not null && PointComparer.Compare(node.Left.MaxEnd, point) > 0)
        {
            foreach (var value in QueryPointIterator(node.Left, point))
            {
                yield return value;
            }
        }

        if (PointComparer.Compare(node.Interval.Start, point) <= 0 &&
            PointComparer.Compare(point, node.Interval.End) < 0)
        {
            yield return node.Value;
        }

        if (PointComparer.Compare(point, node.Interval.Start) >= 0)
        {
            foreach (var value in QueryPointIterator(node.Right, point))
            {
                yield return value;
            }
        }
    }

    private IEnumerable<TValue> QueryOverlapIterator(Interval<TPoint> interval)
    {
        return QueryOverlapIterator(_root, interval);
    }

    private static IEnumerable<TValue> QueryOverlapIterator(Node? node, Interval<TPoint> interval)
    {
        if (node is null)
        {
            yield break;
        }

        if (PointComparer.Compare(node.MaxEnd, interval.Start) <= 0)
        {
            yield break;
        }

        if (node.Left is not null && PointComparer.Compare(node.Left.MaxEnd, interval.Start) > 0)
        {
            foreach (var value in QueryOverlapIterator(node.Left, interval))
            {
                yield return value;
            }
        }

        if (IntervalsOverlap(node.Interval, interval))
        {
            yield return node.Value;
        }

        if (PointComparer.Compare(node.Interval.Start, interval.End) < 0)
        {
            foreach (var value in QueryOverlapIterator(node.Right, interval))
            {
                yield return value;
            }
        }
    }

    private IEnumerable<TValue> QueryEmptyOverlapIterator(Interval<TPoint> interval)
    {
        return QueryExactIntervalIterator(_root, interval);
    }

    private static IEnumerable<TValue> QueryExactIntervalIterator(Node? node, Interval<TPoint> interval)
    {
        if (node is null)
        {
            yield break;
        }

        var comparison = CompareIntervals(interval, node.Interval);
        if (comparison < 0)
        {
            foreach (var value in QueryExactIntervalIterator(node.Left, interval))
            {
                yield return value;
            }

            yield break;
        }

        if (comparison > 0)
        {
            foreach (var value in QueryExactIntervalIterator(node.Right, interval))
            {
                yield return value;
            }

            yield break;
        }

        yield return node.Value;

        foreach (var value in QueryExactIntervalIterator(node.Left, interval))
        {
            yield return value;
        }

        foreach (var value in QueryExactIntervalIterator(node.Right, interval))
        {
            yield return value;
        }
    }

    private static bool IntervalsOverlap(Interval<TPoint> first, Interval<TPoint> second)
    {
        if (first.IsEmpty || second.IsEmpty)
        {
            return PointComparer.Compare(first.Start, second.Start) == 0 &&
                   PointComparer.Compare(first.End, second.End) == 0;
        }

        return PointComparer.Compare(first.Start, second.End) < 0 &&
               PointComparer.Compare(second.Start, first.End) < 0;
    }

    private static Node Insert(Node? node, Interval<TPoint> interval, TValue value)
    {
        if (node is null)
        {
            return new Node(interval, value);
        }

        var comparison = CompareIntervals(interval, node.Interval);
        if (comparison < 0)
        {
            node.Left = Insert(node.Left, interval, value);
        }
        else
        {
            node.Right = Insert(node.Right, interval, value);
        }

        UpdateNode(node);
        return Balance(node);
    }

    private static Node? Remove(Node? node, Interval<TPoint> interval, TValue value, ref bool removed)
    {
        if (node is null)
        {
            return null;
        }

        var comparison = CompareIntervals(interval, node.Interval);
        if (comparison < 0)
        {
            node.Left = Remove(node.Left, interval, value, ref removed);
        }
        else if (comparison > 0)
        {
            node.Right = Remove(node.Right, interval, value, ref removed);
        }
        else
        {
            if (ValueComparer.Equals(node.Value, value))
            {
                removed = true;
                if (node.Left is null)
                {
                    return node.Right;
                }

                if (node.Right is null)
                {
                    return node.Left;
                }

                var successor = FindMin(node.Right);
                node.Interval = successor.Interval;
                node.Value = successor.Value;
                node.Right = Remove(node.Right, successor.Interval, successor.Value, ref removed);
            }
            else
            {
                node.Right = Remove(node.Right, interval, value, ref removed);
                if (!removed)
                {
                    node.Left = Remove(node.Left, interval, value, ref removed);
                }
            }
        }

        UpdateNode(node);
        return Balance(node);
    }

    private static Node FindMin(Node node)
    {
        var current = node;
        while (current.Left is not null)
        {
            current = current.Left;
        }

        return current;
    }

    private static int CompareIntervals(Interval<TPoint> left, Interval<TPoint> right)
    {
        var startComparison = PointComparer.Compare(left.Start, right.Start);
        if (startComparison != 0)
        {
            return startComparison;
        }

        return PointComparer.Compare(left.End, right.End);
    }

    private static void UpdateNode(Node node)
    {
        node.Height = 1 + Math.Max(Height(node.Left), Height(node.Right));
        node.MaxEnd = node.Interval.End;
        if (node.Left is not null)
        {
            node.MaxEnd = Max(node.MaxEnd, node.Left.MaxEnd);
        }

        if (node.Right is not null)
        {
            node.MaxEnd = Max(node.MaxEnd, node.Right.MaxEnd);
        }
    }

    private static int Height(Node? node) => node?.Height ?? 0;

    private static int BalanceFactor(Node node) => Height(node.Left) - Height(node.Right);

    private static Node Balance(Node node)
    {
        var balance = BalanceFactor(node);
        if (balance > 1)
        {
            if (node.Left is not null && BalanceFactor(node.Left) < 0)
            {
                node.Left = RotateLeft(node.Left);
            }

            return RotateRight(node);
        }

        if (balance < -1)
        {
            if (node.Right is not null && BalanceFactor(node.Right) > 0)
            {
                node.Right = RotateRight(node.Right);
            }

            return RotateLeft(node);
        }

        return node;
    }

    private static Node RotateRight(Node node)
    {
        var newRoot = node.Left!;
        node.Left = newRoot.Right;
        newRoot.Right = node;

        UpdateNode(node);
        UpdateNode(newRoot);

        return newRoot;
    }

    private static Node RotateLeft(Node node)
    {
        var newRoot = node.Right!;
        node.Right = newRoot.Left;
        newRoot.Left = node;

        UpdateNode(node);
        UpdateNode(newRoot);

        return newRoot;
    }

    private static TPoint Max(TPoint left, TPoint right)
    {
        return PointComparer.Compare(left, right) >= 0 ? left : right;
    }

    private sealed class Node
    {
        public Node(Interval<TPoint> interval, TValue value)
        {
            Interval = interval;
            Value = value;
            MaxEnd = interval.End;
            Height = 1;
        }

        public Interval<TPoint> Interval { get; set; }

        public TValue Value { get; set; }

        public TPoint MaxEnd { get; set; }

        public Node? Left { get; set; }

        public Node? Right { get; set; }

        public int Height { get; set; }
    }
}
