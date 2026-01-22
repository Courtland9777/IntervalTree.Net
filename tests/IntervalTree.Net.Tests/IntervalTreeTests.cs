using System;
using System.Linq;
using IntervalTree;
using Xunit;

namespace IntervalTree.Net.Tests;

public class IntervalTreeTests
{
    [Fact]
    public void Interval_Constructor_AllowsEmptyIntervals()
    {
        var interval = new Interval<int>(5, 5);

        Assert.Equal(5, interval.Start);
        Assert.Equal(5, interval.End);
    }

    [Fact]
    public void Interval_Constructor_RejectsInvalidIntervals()
    {
        Assert.Throws<ArgumentException>(() => new Interval<int>(10, 5));
    }

    [Fact]
    public void Add_IncreasesCount_ForDuplicates()
    {
        var tree = new IntervalTree<int, string>();
        var interval = new Interval<int>(0, 10);

        tree.Add(interval, "A");
        tree.Add(interval, "A");
        tree.Add(interval, "B");

        Assert.Equal(3, tree.Count);
    }

    [Fact]
    public void QueryPoint_RespectsHalfOpenBoundaries()
    {
        var tree = new IntervalTree<int, string>();
        tree.Add(new Interval<int>(0, 5), "A");
        tree.Add(new Interval<int>(5, 10), "B");

        Assert.Equal(new[] { "A" }, tree.QueryPoint(0).OrderBy(v => v));
        Assert.Equal(new[] { "A" }, tree.QueryPoint(4).OrderBy(v => v));
        Assert.Equal(new[] { "B" }, tree.QueryPoint(5).OrderBy(v => v));
        Assert.Empty(tree.QueryPoint(10));
    }

    [Fact]
    public void QueryPoint_IgnoresEmptyIntervals()
    {
        var tree = new IntervalTree<int, string>();
        tree.Add(new Interval<int>(3, 3), "Empty");

        Assert.Empty(tree.QueryPoint(3));
    }

    [Fact]
    public void QueryOverlap_FindsOverlappingIntervals()
    {
        var tree = new IntervalTree<int, string>();
        tree.Add(new Interval<int>(0, 10), "A");
        tree.Add(new Interval<int>(5, 15), "B");
        tree.Add(new Interval<int>(10, 20), "C");
        tree.Add(new Interval<int>(20, 25), "D");

        var results = tree.QueryOverlap(new Interval<int>(8, 12)).OrderBy(v => v).ToArray();

        Assert.Equal(new[] { "A", "B", "C" }, results);
    }

    [Fact]
    public void QueryOverlap_DoesNotIncludeAdjacentIntervals()
    {
        var tree = new IntervalTree<int, string>();
        tree.Add(new Interval<int>(0, 5), "A");
        tree.Add(new Interval<int>(5, 10), "B");

        var results = tree.QueryOverlap(new Interval<int>(5, 7)).OrderBy(v => v).ToArray();

        Assert.Equal(new[] { "B" }, results);
    }

    [Fact]
    public void QueryOverlap_EmptyIntervalOnlyMatchesEmptyIntervalAtSamePoint()
    {
        var tree = new IntervalTree<int, string>();
        tree.Add(new Interval<int>(3, 3), "Empty");
        tree.Add(new Interval<int>(3, 8), "Range");
        tree.Add(new Interval<int>(4, 4), "OtherEmpty");

        var results = tree.QueryOverlap(new Interval<int>(3, 3)).OrderBy(v => v).ToArray();

        Assert.Equal(new[] { "Empty" }, results);
    }

    [Fact]
    public void QueryOverlap_IgnoresEmptyIntervalsForNonEmptyQueries()
    {
        var tree = new IntervalTree<int, string>();
        tree.Add(new Interval<int>(3, 3), "Empty");
        tree.Add(new Interval<int>(2, 6), "Range");

        var results = tree.QueryOverlap(new Interval<int>(3, 5)).OrderBy(v => v).ToArray();

        Assert.Equal(new[] { "Range" }, results);
    }

    [Fact]
    public void Remove_RemovesSingleMatchingInstance()
    {
        var tree = new IntervalTree<int, string>();
        var interval = new Interval<int>(0, 10);
        tree.Add(interval, "A");
        tree.Add(interval, "A");
        tree.Add(interval, "B");

        Assert.True(tree.Remove(interval, "A"));
        Assert.Equal(2, tree.Count);
        Assert.True(tree.Remove(interval, "A"));
        Assert.Equal(1, tree.Count);
        Assert.False(tree.Remove(interval, "A"));
    }

    [Fact]
    public void Remove_ReturnsFalse_WhenPairNotFound()
    {
        var tree = new IntervalTree<int, string>();
        tree.Add(new Interval<int>(0, 10), "A");

        Assert.False(tree.Remove(new Interval<int>(0, 10), "B"));
    }

    [Fact]
    public void Clear_ResetsTree()
    {
        var tree = new IntervalTree<int, string>();
        tree.Add(new Interval<int>(0, 10), "A");
        tree.Add(new Interval<int>(5, 15), "B");

        tree.Clear();

        Assert.Equal(0, tree.Count);
        Assert.Empty(tree.QueryOverlap(new Interval<int>(0, 20)));
    }
}
