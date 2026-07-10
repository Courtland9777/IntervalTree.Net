using System;
using System.Collections.Generic;
using System.Linq;
using IntervalTree;
using Xunit;

namespace IntervalTree.Net.Tests;

public class IntervalTreeTests
{
    private readonly record struct ModelEntry(Interval<int> Interval, string Value);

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
    public void QueryPoint_ReturnsDuplicateIntervalValuePairs()
    {
        var tree = new IntervalTree<int, string>();
        var interval = new Interval<int>(0, 10);

        tree.Add(interval, "A");
        tree.Add(interval, "A");
        tree.Add(interval, "B");

        Assert.Equal(new[] { "A", "A", "B" }, SortValues(tree.QueryPoint(5)));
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
    public void QueryPoint_ReturnsNestedIntervalsContainingPoint()
    {
        var tree = new IntervalTree<int, string>();
        tree.Add(new Interval<int>(0, 100), "Outer");
        tree.Add(new Interval<int>(20, 80), "Middle");
        tree.Add(new Interval<int>(40, 60), "Inner");
        tree.Add(new Interval<int>(60, 70), "AdjacentAfterInner");

        Assert.Equal(new[] { "Inner", "Middle", "Outer" }, SortValues(tree.QueryPoint(50)));
        Assert.Equal(new[] { "AdjacentAfterInner", "Middle", "Outer" }, SortValues(tree.QueryPoint(60)));
    }

    [Fact]
    public void QueryPoint_IgnoresEmptyIntervals()
    {
        var tree = new IntervalTree<int, string>();
        tree.Add(new Interval<int>(3, 3), "Empty");

        Assert.Empty(tree.QueryPoint(3));
    }

    [Fact]
    public void QueryPoint_ReturnsEmpty_WhenTreeIsEmptyOrNoIntervalContainsPoint()
    {
        var tree = new IntervalTree<int, string>();

        Assert.Empty(tree.QueryPoint(5));

        tree.Add(new Interval<int>(0, 2), "Before");
        tree.Add(new Interval<int>(8, 10), "After");

        Assert.Empty(tree.QueryPoint(5));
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
    public void QueryOverlap_ReturnsEmpty_WhenTreeIsEmptyOrNoIntervalOverlaps()
    {
        var tree = new IntervalTree<int, string>();

        Assert.Empty(tree.QueryOverlap(new Interval<int>(4, 6)));

        tree.Add(new Interval<int>(0, 4), "Before");
        tree.Add(new Interval<int>(6, 10), "After");

        Assert.Empty(tree.QueryOverlap(new Interval<int>(4, 6)));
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
    public void QueryOverlap_NestedIntervalsAndAdjacentHalfOpenIntervals()
    {
        var tree = new IntervalTree<int, string>();
        tree.Add(new Interval<int>(0, 100), "Outer");
        tree.Add(new Interval<int>(10, 20), "LeftNested");
        tree.Add(new Interval<int>(20, 30), "AdjacentRight");
        tree.Add(new Interval<int>(40, 60), "FarNested");

        var leftResults = tree.QueryOverlap(new Interval<int>(15, 20)).OrderBy(v => v).ToArray();
        var boundaryResults = tree.QueryOverlap(new Interval<int>(20, 40)).OrderBy(v => v).ToArray();

        Assert.Equal(new[] { "LeftNested", "Outer" }, leftResults);
        Assert.Equal(new[] { "AdjacentRight", "Outer" }, boundaryResults);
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
    public void Remove_UpdatesQueriesAndCount_AfterRemovingFromDeeperTree()
    {
        var tree = new IntervalTree<int, string>();
        var entries = Enumerable.Range(0, 16)
            .Select(index => (Interval: new Interval<int>(index * 10, index * 10 + 8), Value: $"Value{index}"))
            .ToArray();

        foreach (var entry in entries)
        {
            tree.Add(entry.Interval, entry.Value);
        }

        Assert.True(tree.Remove(entries[7].Interval, entries[7].Value));
        Assert.True(tree.Remove(entries[3].Interval, entries[3].Value));
        Assert.True(tree.Remove(entries[12].Interval, entries[12].Value));

        Assert.Equal(entries.Length - 3, tree.Count);
        Assert.Empty(tree.QueryPoint(75));
        Assert.Empty(tree.QueryOverlap(entries[3].Interval));
        Assert.Equal(new[] { entries[6].Value }, tree.QueryPoint(65).ToArray());
        Assert.Equal(new[] { entries[8].Value }, tree.QueryOverlap(entries[8].Interval).ToArray());
    }

    [Fact]
    public void Remove_DuplicateIntervalValuePair_RemovesOneVisibleResultAtATime()
    {
        var tree = new IntervalTree<int, string>();
        var interval = new Interval<int>(2, 8);

        tree.Add(interval, "A");
        tree.Add(interval, "A");

        Assert.True(tree.Remove(interval, "A"));
        Assert.Equal(1, tree.Count);
        Assert.Equal(new[] { "A" }, tree.QueryOverlap(interval).ToArray());

        Assert.True(tree.Remove(interval, "A"));
        Assert.Equal(0, tree.Count);
        Assert.Empty(tree.QueryOverlap(interval));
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

    [Fact]
    public void DateTimeIntervals_UseHalfOpenPointAndOverlapSemantics()
    {
        var tree = new IntervalTree<DateTime, string>();
        var start = new DateTime(2026, 7, 10, 8, 0, 0, DateTimeKind.Utc);

        tree.Add(new Interval<DateTime>(start, start.AddHours(1)), "FirstHour");
        tree.Add(new Interval<DateTime>(start.AddHours(1), start.AddHours(2)), "SecondHour");

        Assert.Equal(new[] { "FirstHour" }, tree.QueryPoint(start.AddMinutes(30)).ToArray());
        Assert.Equal(new[] { "SecondHour" }, tree.QueryPoint(start.AddHours(1)).ToArray());
        Assert.Equal(new[] { "SecondHour" }, tree.QueryOverlap(new Interval<DateTime>(start.AddHours(1), start.AddMinutes(90))).ToArray());
    }

    [Theory]
    [InlineData(111)]
    [InlineData(222)]
    [InlineData(333)]
    public void RandomizedOperations_MatchBruteForceOracle(int seed)
    {
        var random = new Random(seed);
        var tree = new IntervalTree<int, string>();
        var model = new List<ModelEntry>();

        for (var step = 0; step < 250; step++)
        {
            var operation = random.Next(100);
            if (operation < 45)
            {
                var entry = CreateRandomEntry(random);
                tree.Add(entry.Interval, entry.Value);
                model.Add(entry);
            }
            else if (operation < 70)
            {
                var entry = random.Next(100) < 80 && model.Count > 0
                    ? model[random.Next(model.Count)]
                    : CreateRandomEntry(random);

                var actualRemoved = tree.Remove(entry.Interval, entry.Value);
                var expectedRemoved = RemoveFirst(model, entry);

                Assert.True(
                    expectedRemoved == actualRemoved,
                    $"Seed {seed}, step {step}: remove [{entry.Interval.Start}, {entry.Interval.End})/{entry.Value} expected {expectedRemoved} but got {actualRemoved}.");
            }
            else if (operation < 85)
            {
                var point = random.Next(-10, 40);
                var expected = model
                    .Where(entry => ContainsPoint(entry.Interval, point))
                    .Select(entry => entry.Value);

                AssertOracle(seed, step, $"point {point}", expected, tree.QueryPoint(point));
            }
            else if (operation < 97)
            {
                var interval = CreateRandomInterval(random);
                var expected = model
                    .Where(entry => Overlaps(entry.Interval, interval))
                    .Select(entry => entry.Value);

                AssertOracle(seed, step, $"overlap [{interval.Start}, {interval.End})", expected, tree.QueryOverlap(interval));
            }
            else
            {
                tree.Clear();
                model.Clear();
            }

            Assert.Equal(model.Count, tree.Count);
        }
    }

    private static ModelEntry CreateRandomEntry(Random random)
    {
        return new ModelEntry(CreateRandomInterval(random), $"Value{random.Next(0, 8)}");
    }

    private static Interval<int> CreateRandomInterval(Random random)
    {
        var start = random.Next(-5, 35);
        var length = random.Next(0, 10);
        return new Interval<int>(start, start + length);
    }

    private static bool RemoveFirst(List<ModelEntry> model, ModelEntry target)
    {
        var index = model.FindIndex(entry => entry.Interval.Equals(target.Interval) && entry.Value == target.Value);
        if (index < 0)
        {
            return false;
        }

        model.RemoveAt(index);
        return true;
    }

    private static bool ContainsPoint(Interval<int> interval, int point)
    {
        return interval.Start <= point && point < interval.End;
    }

    private static bool Overlaps(Interval<int> first, Interval<int> second)
    {
        if (first.Start == first.End || second.Start == second.End)
        {
            return first.Start == second.Start && first.End == second.End;
        }

        return first.Start < second.End && second.Start < first.End;
    }

    private static void AssertOracle(
        int seed,
        int step,
        string query,
        IEnumerable<string> expected,
        IEnumerable<string> actual)
    {
        var expectedSorted = SortValues(expected);
        var actualSorted = SortValues(actual);

        Assert.True(
            expectedSorted.SequenceEqual(actualSorted),
            $"Seed {seed}, step {step}, query {query}: expected [{string.Join(", ", expectedSorted)}] but got [{string.Join(", ", actualSorted)}].");
    }

    private static string[] SortValues(IEnumerable<string> values)
    {
        return values.OrderBy(value => value, StringComparer.Ordinal).ToArray();
    }
}
