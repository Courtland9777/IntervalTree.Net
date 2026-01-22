using System;
using System.Collections.Generic;

namespace IntervalTree;

/// <summary>
/// Represents a half-open interval [Start, End).
/// </summary>
/// <typeparam name="TPoint">The point type for the interval bounds.</typeparam>
public readonly record struct Interval<TPoint> where TPoint : IComparable<TPoint>
{
    /// <summary>
    /// Gets the inclusive start of the interval.
    /// </summary>
    public TPoint Start { get; }

    /// <summary>
    /// Gets the exclusive end of the interval.
    /// </summary>
    public TPoint End { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Interval{TPoint}"/> struct.
    /// </summary>
    /// <param name="start">Inclusive start of the interval.</param>
    /// <param name="end">Exclusive end of the interval.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="end"/> is less than <paramref name="start"/>.</exception>
    public Interval(TPoint start, TPoint end)
    {
        if (Comparer<TPoint>.Default.Compare(end, start) < 0)
        {
            throw new ArgumentException("Interval end must be greater than or equal to start.", nameof(end));
        }

        Start = start;
        End = end;
    }

    internal bool IsEmpty => Comparer<TPoint>.Default.Compare(Start, End) == 0;
}
