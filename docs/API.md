# IntervalTree.Net API Reference

This document describes the public types and methods exposed by **IntervalTree.Net**.  The API is intentionally small to provide predictable semantics and to avoid scope creep.  It supports storing values associated with half‑open intervals and querying by point or overlap.

## Generic Parameters and Constraints

The library uses generic type parameters to support arbitrary point types and value types:

* `TPoint` – The type used for the interval start and end.  `TPoint` must implement `System.IComparable<TPoint>`.  Common choices include `int`, `double`, `DateTime` or any value type that has a total order.
* `TValue` – The type of the value associated with each interval.  Any reference or value type is accepted.

## Interval<TPoint>

```
public readonly record struct Interval<TPoint> where TPoint : IComparable<TPoint>
```

Represents a half‑open interval `[Start, End)`.  `Interval<TPoint>` is a lightweight value type with value‑semantics.  It should be passed by value.

### Properties

| Property | Type | Description |
|---------|------|-------------|
| `Start` | `TPoint` | Inclusive start of the interval. |
| `End`   | `TPoint` | Exclusive end of the interval.  A value equal to `Start` produces an empty interval; a value less than `Start` causes an exception. |

### Construction

The `Interval<TPoint>` type uses a constructor that accepts the start and end points.  Intervals are interpreted as **half‑open**—the start is included and the end is excluded.  Empty intervals (where `Start` equals `End`) are valid and represent no coverage.  An interval where `End` is less than `Start` is invalid.  Attempting to construct such an interval will throw an `ArgumentException`.

```csharp
var a = new Interval<int>(5, 10);  // covers 5,6,7,8,9
var empty = new Interval<double>(2.0, 2.0);  // valid but contains no points
// var invalid = new Interval<DateTime>(DateTime.Today, DateTime.Today.AddHours(-1));
// throws
```

## IntervalTree<TPoint, TValue>

```
public sealed class IntervalTree<TPoint, TValue>
    where TPoint : IComparable<TPoint>
```

Represents an augmented interval tree that stores `(Interval<TPoint>, TValue)` pairs.  It allows efficient insertion, removal, and querying for point containment and interval overlap.  The tree is ordered by `Interval<TPoint>.Start`, then by `End`, and uses an augmented node field (MaxEnd) to prune subtrees during queries.  The tree is **not thread‑safe**; concurrent reads or writes must be synchronised externally.

### Constructors

The default constructor creates an empty tree:

```csharp
var tree = new IntervalTree<int, string>();
```

No capacity parameter is provided; the tree grows as needed.

### Count

```csharp
public int Count { get; }
```

Gets the number of `(interval, value)` pairs contained in the tree.  Duplicate pairs count separately.

### Add

```csharp
public void Add(Interval<TPoint> interval, TValue value);
```

Inserts a new `(interval, value)` pair into the tree.  Duplicate pairs are allowed.  The insertion performs a balanced tree insertion in `O(log n)` time and updates the augmented `MaxEnd` fields.  If `interval` is invalid (i.e. `interval.End` is less than `interval.Start`), an `ArgumentException` is thrown.  Null values are allowed when `TValue` is a reference type.

Example:

```csharp
var tree = new IntervalTree<int, string>();
tree.Add(new Interval<int>(0, 10), "A");
tree.Add(new Interval<int>(5, 15), "B");
tree.Add(new Interval<int>(0, 10), "A"); // duplicate pair allowed
Console.WriteLine(tree.Count); // 3
```

### Remove

```csharp
public bool Remove(Interval<TPoint> interval, TValue value);
```

Removes a single matching `(interval, value)` pair from the tree.  Returns `true` if a match is found and removed; returns `false` otherwise.  Only one instance is removed; if duplicates exist, subsequent calls to `Remove` will remove further instances.  Removal is `O(log n)` in the average and worst case.  The equality check on `TValue` uses `EqualityComparer<TValue>.Default.Equals`.  If `interval` is invalid, an `ArgumentException` is thrown.

Example:

```csharp
var tree = new IntervalTree<int, string>();
tree.Add(new Interval<int>(0, 10), "A");
tree.Add(new Interval<int>(0, 10), "A");
bool removed = tree.Remove(new Interval<int>(0, 10), "A"); // true
Console.WriteLine(tree.Count); // 1
bool removedAgain = tree.Remove(new Interval<int>(0, 10), "A"); // true
bool removedThird = tree.Remove(new Interval<int>(0, 10), "A"); // false
```

### Clear

```csharp
public void Clear();
```

Removes all `(interval, value)` pairs from the tree.  After calling `Clear`, `Count` is zero and the tree is reset to an empty state.  This operation is `O(1)` as it simply discards the existing tree structure.

### QueryPoint

```csharp
public IEnumerable<TValue> QueryPoint(TPoint point);
```

Returns an enumeration of all values whose interval contains the specified point.  An interval `[Start, End)` contains `point` if and only if `Start` ≤ `point` < `End`.  Empty intervals never contain any point.  The enumeration may yield duplicate values if duplicate pairs were inserted.  Querying is `O(log n + k)` where `n` is the number of intervals and `k` is the number of results【400942478708238†L146-L161】.  The returned `IEnumerable<TValue>` can be enumerated multiple times; each enumeration performs a fresh search.

Example:

```csharp
var tree = new IntervalTree<int, string>();
tree.Add(new Interval<int>(0, 10), "A");
tree.Add(new Interval<int>(5, 15), "B");
tree.Add(new Interval<int>(10, 20), "C");
// Query at 7 returns A and B
foreach (var v in tree.QueryPoint(7))
{
    Console.WriteLine(v);
}
// outputs: A, B (order unspecified)
```

### QueryOverlap

```csharp
public IEnumerable<TValue> QueryOverlap(Interval<TPoint> interval);
```

Returns an enumeration of all values whose intervals **overlap** with the specified `interval`.  Two intervals `a` and `b` overlap if `a.Start` < `b.End` and `b.Start` < `a.End`.  Empty intervals overlap only with intervals that contain the same single point at their start (but since empty intervals represent no coverage, overlap queries against an empty interval will only match other empty intervals with identical `Start` and `End`).  The enumeration may include duplicates.  This query runs in `O(log n + k)` time【400942478708238†L146-L161】, using the augmented `MaxEnd` values to skip subtrees that cannot overlap【400942478708238†L418-L437】.  If the supplied `interval` is invalid, an `ArgumentException` is thrown.

Example:

```csharp
var tree = new IntervalTree<int, string>();
tree.Add(new Interval<int>(0, 10), "A");
tree.Add(new Interval<int>(5, 15), "B");
tree.Add(new Interval<int>(10, 20), "C");
tree.Add(new Interval<int>(20, 25), "D");
// Overlaps with [8, 12): A, B, C
foreach (var v in tree.QueryOverlap(new Interval<int>(8, 12)))
{
    Console.WriteLine(v);
}
// outputs: A, B, C (order unspecified)
```

### Exceptions

The following exceptions are thrown by the API:

| Member | Condition | Exception |
|-------|-----------|-----------|
| `Interval<TPoint>` constructor | `End` is less than `Start` | `ArgumentException` |
| `Add`, `Remove`, `QueryOverlap` | `interval.End` is less than `interval.Start` | `ArgumentException` |
| `QueryPoint` | none | (never throws due to invalid interval) |

### Thread Safety

`IntervalTree<TPoint, TValue>` is **not thread‑safe**.  Concurrent modifications or queries without external synchronization can lead to data races or inconsistent results.  If you need concurrent access, wrap the tree in your own synchronization primitives or construct separate instances for different threads.

---

This API reference describes version 0.1.0 of IntervalTree.Net.  Future versions may introduce additional overloads or performance improvements while maintaining the core semantics.
