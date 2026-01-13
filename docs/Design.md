# Design of IntervalTree.Net

This document explains the rationale and internal design of the **IntervalTree.Net** library.  It provides background on interval semantics, describes the chosen data structure, outlines the node layout and overlap detection logic, analyses complexity and notes known limitations.

## Interval Semantics

Intervals in this library are **half‑open**.  For an interval `([Start, End))` the start point is inclusive while the end point is exclusive.  Half‑open intervals have several desirable properties:

* Empty intervals are naturally represented by setting `Start == End`.  There is no need for sentinel values to denote emptiness.  This approach is favoured in computer science because empty sequences can be expressed as `a ≤ i < a` and the length of a sub‑sequence equals `End - Start`【645703857175218†L168-L179】.
* Adjacent intervals do not overlap.  Two half‑open intervals `[a,b)` and `[b,c)` share a boundary at `b` but contain no common points.  This simplifies composing ranges and avoids off‑by‑one errors.
* The overlap predicate becomes symmetric and easy to reason about: two intervals overlap if and only if `a.Start < b.End` and `b.Start < a.End`【400942478708238†L428-L437】.

The library allows empty intervals but considers intervals invalid if `End < Start`; constructing such an interval or adding it to the tree will throw an `ArgumentException`.  Duplicate interval–value pairs are permitted and are treated independently.

## Data Structure Choice

Several forms of interval trees exist.  **IntervalTree.Net** uses an **augmented self‑balancing binary search tree**, also known as the “augmented interval tree,” described in standard algorithm texts.  This structure orders nodes by the start of the interval (and secondarily by its end) and augments each node with the maximum end value of all intervals in its subtree.  The augmentation allows large portions of the tree to be pruned during queries【400942478708238†L418-L437】.

Other interval tree variants include centered interval trees (which partition around median points) and segment trees.  Centered trees require auxiliary lists sorted by both start and end; segment trees are more suitable for fixed integer ranges.  The augmented tree offers good performance, supports dynamic insertion and removal, and is straightforward to implement with familiar balanced tree techniques.  It also avoids storing duplicate structures and provides tight control over memory usage.

## Node Layout

Each node in the tree contains the following fields:

| Field            | Description |
|------------------|------------|
| `Interval`       | The interval `[Start, End)` associated with this node.  Generic `TPoint` must implement `IComparable<TPoint>`.  Empty intervals (`Start == End`) are allowed. |
| `Value`          | The payload associated with the interval.  Duplicates are permitted, so multiple nodes may hold the same interval and value. |
| `MaxEnd`         | The maximum `End` among this node’s interval and all intervals in its left and right subtrees.  This value is updated whenever a node is inserted or removed【400942478708238†L418-L425】. |
| `Left`, `Right`  | References to the left and right child nodes.  The tree is ordered by `Interval.Start` and then by `Interval.End`. |
| `Balance data`   | Depending on the balancing algorithm, additional data such as height (for AVL), color (for red–black trees) or priority (for treaps) may be stored. |

### Maintaining `MaxEnd`

After inserting or deleting a node, the `MaxEnd` value must be updated along the path back to the root.  Because each update touches only the ancestors of the modified node, the cost is proportional to the height of the tree【400942478708238†L418-L425】.  When rotations occur during rebalancing, the affected nodes’ `MaxEnd` values must be recomputed.

## Overlap Detection Logic

Two intervals `a` and `b` overlap exactly when `a.Start < b.End` and `b.Start < a.End`【400942478708238†L428-L437】.  For point queries, an interval `a` contains a point `p` when `a.Start <= p` and `p < a.End`.

### Point Query

To query all intervals containing a point `p`:

1. Start at the root node.  If the node is `null` or `p` is greater than the `MaxEnd` of the node, return; there can be no matches in this subtree【400942478708238†L418-L437】.
2. Recursively search the left child.
3. If `p` is within `node.Interval` (`node.Interval.Start <= p` and `p < node.Interval.End`), yield `node.Value`.
4. If `p` is greater than or equal to `node.Interval.Start`, recursively search the right child (because intervals in the right subtree may also contain `p`).

### Overlap Query

To query all intervals that overlap an interval `[qStart, qEnd)`:

1. Starting at the root, skip any nodes whose interval start is greater than or equal to `qEnd`【400942478708238†L434-L435】.
2. Skip any nodes whose `MaxEnd` is less than or equal to `qStart`【400942478708238†L434-L437】.
3. Recursively search the left child.
4. If the current node’s interval overlaps the query interval, yield its value.
5. If the query interval’s start is greater than the current node’s interval start, recursively search the right child; otherwise stop.

This pruning ensures that only relevant subtrees are explored, giving query time proportional to log n plus the number of reported intervals.

## Balancing Strategies

The tree must remain balanced to provide logarithmic performance.  Several strategies are acceptable:

* **AVL tree** – Maintains a height difference of at most one between left and right subtrees.  Rotations are performed during insertion and deletion to restore balance.  Each node stores a height field.
* **Red–black tree** – Enforces color and structural properties to guarantee that the longest path is at most twice the length of the shortest.  Nodes store a color flag.
* **Treap** – Uses random priorities in addition to the key order to maintain probabilistic balance.  Rotations occur based on priority.  If a treap is chosen, the implementation must justify the choice and document the implications in the release notes.

Choose a strategy that offers a good trade‑off between simplicity and performance.  AVL trees provide tighter balancing (fewer nodes visited on queries) at the cost of slightly more rotations on updates.  Red–black trees are simpler to implement and have good practical performance.  Treaps avoid storing height or color but rely on randomness; future agents should not use treaps unless there is a clear benefit.

## Complexity Analysis

* **Insertion/Deletion** – Both operations run in O(log n) time in balanced trees【400942478708238†L418-L425】.  Updating `MaxEnd` along the path back to the root costs proportional to the tree height.
* **Point Query** – Searches the tree and explores at most one branch fully; the cost is O(log n + k) where `k` is the number of matching intervals【400942478708238†L146-L161】.
* **Overlap Query** – Similar to point queries; prunes subtrees using interval start and `MaxEnd`【400942478708238†L428-L437】.  Also runs in O(log n + k).
* **Memory** – Each interval–value pair is stored in one node; total memory usage is O(n)【400942478708238†L146-L161】.

## Known Limitations

* **Not Thread‑Safe** – The tree’s internal structure is mutable and not protected against concurrent access.  Clients must synchronize access externally.
* **One‑Dimensional** – The data structure indexes one numeric or temporal dimension.  It does not support two‑dimensional or higher‑dimensional queries.  Extending to higher dimensions would require nested interval trees or kd‑trees, which is out of scope【400942478708238†L541-L556】.
* **No Persistence/Serialization** – The library does not include persistence mechanisms, serialization formats or database integration.  Users may serialize intervals and values themselves.
* **Duplicate Entries** – The tree allows duplicate interval–value pairs.  Removal removes one matching pair at a time.  Clients must handle duplicates appropriately.

## Why Half‑Open Intervals Were Chosen

Edsger W. Dijkstra advocated starting index ranges at zero and using half‑open intervals when reasoning about sequences.  He argued that empty ranges are represented naturally (for example, `a ≤ i < a`) and that the length of a sequence equals the difference between its bounds【645703857175218†L168-L179】.  These properties reduce off‑by‑one and fencepost errors.  Many programming languages adopt half‑open ranges for loops and slices, making them intuitive for developers.

In the context of interval trees, half‑open intervals avoid ambiguity at shared boundaries.  Two adjacent intervals share a boundary but are distinct, so point queries do not return both intervals for the same boundary value.  This simplifies scheduling and range rules in back‑end systems.
