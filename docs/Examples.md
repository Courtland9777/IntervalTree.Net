# Usage Examples

The examples below demonstrate how to use **IntervalTree.Net** to solve common backend problems.  They are intended to illustrate the semantics of half‑open intervals, how duplicate pairs behave, and how to query the tree effectively.  Adjust the types (`TPoint`, `TValue`) to suit your own domain.

## Scheduling Conflict Detection

Suppose you are building a scheduling system and you need to detect when meetings overlap.  Each meeting has a start and end `DateTime` and a subject.  To find conflicts, insert each meeting into an `IntervalTree<DateTime, string>` and then query for overlaps.

```csharp
var meetings = new IntervalTree<DateTime, string>();

// Add meetings (using half‑open intervals)
meetings.Add(new Interval<DateTime>(new DateTime(2026, 1, 13, 9, 0, 0), new DateTime(2026, 1, 13, 10, 0, 0)), "Team Stand‑up");
meetings.Add(new Interval<DateTime>(new DateTime(2026, 1, 13, 9, 30, 0), new DateTime(2026, 1, 13, 10, 30, 0)), "Project Sync");
meetings.Add(new Interval<DateTime>(new DateTime(2026, 1, 13, 11, 0, 0), new DateTime(2026, 1, 13, 12, 0, 0)), "1:1");

// Check conflicts for a proposed meeting [9:45, 10:15)
var proposed = new Interval<DateTime>(new DateTime(2026, 1, 13, 9, 45, 0), new DateTime(2026, 1, 13, 10, 15, 0));
foreach (var conflict in meetings.QueryOverlap(proposed))
{
    Console.WriteLine($"Conflicts with: {conflict}");
}
// Output: Team Stand‑up, Project Sync (order unspecified)

// Check whether a time slot is free
bool freeAtNoon = !meetings.QueryPoint(new DateTime(2026, 1, 13, 12, 0, 0)).Any();
// freeAtNoon is true because intervals are half‑open; the meeting ending at 12:00 does not contain 12:00
```

Explanation:  The half‑open interval `[Start, End)` includes the start time and excludes the end time.  In the example, the first meeting covers times from 09:00:00 up to but not including 10:00:00.  Querying overlaps with `[09:45, 10:15)` returns both the team stand‑up and the project sync because both intervals satisfy the overlap condition (their starts are before the other's end and vice versa).  Checking `QueryPoint` at exactly 12:00 returns no meetings because the 11:00–12:00 meeting is half‑open and does not cover 12:00.

## Active Promotions

Imagine you have a set of promotional rules that apply within certain date ranges.  When a user visits your site, you want to know which promotions are currently active.  Use an `IntervalTree<DateTime, string>` where the value is the promotion code.

```csharp
var promos = new IntervalTree<DateTime, string>();

promos.Add(new Interval<DateTime>(new DateTime(2026, 1, 1), new DateTime(2026, 2, 1)), "NEWYEAR");
promos.Add(new Interval<DateTime>(new DateTime(2026, 1, 15), new DateTime(2026, 1, 31)), "WINTERSALE");
promos.Add(new Interval<DateTime>(new DateTime(2026, 2, 1), new DateTime(2026, 2, 15)), "VALENTINE");

DateTime now = new DateTime(2026, 1, 20);
var active = promos.QueryPoint(now).ToList();
// active contains NEWYEAR and WINTERSALE
foreach (var promo in active)
{
    Console.WriteLine(promo);
}
// Output: NEWYEAR, WINTERSALE (order unspecified)

// After 1 February
DateTime feb1 = new DateTime(2026, 2, 1);
var activeFeb1 = promos.QueryPoint(feb1).ToList();
// activeFeb1 contains VALENTINE only.  NEWYEAR ends at 2026‑02‑01 but does not include that date.
```

Explanation:  By representing promotions as half‑open intervals, you avoid accidentally applying a promotion on its end date.  Querying with `QueryPoint` returns all promotions whose date range contains the current time.  Because duplicates are allowed, if you insert the same promotion interval twice, both entries will be returned.

## Numeric Range Classification

Interval trees are not limited to dates; you can use any comparable type as the point type.  For example, classify numeric scores into buckets.

```csharp
var scores = new IntervalTree<int, string>();
scores.Add(new Interval<int>(0, 50), "Low");
scores.Add(new Interval<int>(50, 80), "Medium");
scores.Add(new Interval<int>(80, 101), "High"); // note end is 101 to include 100

int value = 75;
foreach (var bucket in scores.QueryPoint(value))
{
    Console.WriteLine(bucket);
}
// Output: Medium

// Overlapping classification queries
foreach (var bucket in scores.QueryOverlap(new Interval<int>(40, 85)))
{
    Console.WriteLine(bucket);
}
// Output: Low, Medium, High (order unspecified) because the range [40,85) overlaps all three buckets
```

Explanation:  This example partitions the integer range into three half‑open buckets: 0–49, 50–79, and 80–100 (represented as `[80, 101)`).  A value of 75 falls into the `Medium` bucket.  Querying overlap for `[40, 85)` returns all buckets that intersect that range.  Again, because intervals are half‑open, the boundary values behave predictably without off‑by‑one errors.

---

These examples show typical usage patterns for **IntervalTree.Net**.  Adapt the data types and values to fit your scheduling, rule evaluation, or numeric classification scenarios.