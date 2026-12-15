# Physics Practice 2

A small C# console app that stores 10 physics practice questions in a hash map I wrote myself (no Dictionary). This is my second project and it builds on the first one. Each question now has a difficulty and an expected time, the program compares how long someone actually took to the expected time, and it uses insertion sort to rank which questions they should practice again.

The idea is that this could later turn into a physics practice website where the problems get harder as you go.

## How to run it

You need the .NET 8 SDK. Then in the project folder:

```
dotnet run
```

There's no menu or input, it just runs the tests and prints everything. The actual times are hardcoded test data.

## How the hash map works

This part is the same as the first project.

- It has a fixed array of 5 buckets.
- The hash function is `id % 5`, so ID 101 goes in bucket 1, 105 goes in bucket 0, and so on.
- Collisions use separate chaining. Each bucket is a linked list of nodes, and a new item gets added to the end of the list.
- `Insert` adds a question. If that ID is already in the map it prints a message and doesn't add it, so the original stays.
- `Get` takes an ID and returns the question, or `null` if it isn't there.

Since the IDs are 101 to 110, every bucket ends up with 2 questions:

| Bucket | IDs |
|---|---|
| 0 | 105, 110 |
| 1 | 101, 106 |
| 2 | 102, 107 |
| 3 | 103, 108 |
| 4 | 104, 109 |

## The questions

All 10 are 1D and 2D kinematics and they go from easy to hard. They assume g = 9.8 m/s^2, acceleration is constant in each stage, and no air resistance. The questions and answers are hardcoded, the program doesn't solve anything.

Each one has a difficulty and an expected time in seconds. The actual time is the made up test data for how long someone took.

| ID | Topic | Difficulty | Expected | Actual |
|---|---|---|---|---|
| 101 | Constant velocity and position | Easy | 60 s | 45 s |
| 102 | Constant velocity versus acceleration | Easy | 120 s | 150 s |
| 103 | Calculating acceleration | Easy | 90 s | 90 s |
| 104 | Displacement under constant acceleration | Medium | 120 s | 90 s |
| 105 | Maximum height of a ball thrown upward | Medium | 150 s | 200 s |
| 106 | Ball dropped from a window and caught below | Medium | 180 s | 170 s |
| 107 | Horizontal projectile motion | Medium | 180 s | 260 s |
| 108 | Projectile launched at an angle | Hard | 240 s | 180 s |
| 109 | Ball thrown over a house (uses trig) | Hard | 300 s | 420 s |
| 110 | Elevator speeding up, cruising, and slowing down | Hard | 300 s | 310 s |

## Fast, normal or slow

For each question the program divides the actual time by the expected time.

- Under 0.8 is **fast**
- Over 1.2 is **slow**
- Anything in between is **normal** (exactly 0.8 and 1.2 count as normal)

So 45 s on a 60 s question is 0.75, which is fast. With the test data there are 3 fast, 3 normal and 4 slow.

## Insertion sort ranking

To recommend what to practice again, the program copies the 10 questions out of the hash map into an array and sorts them by actual time divided by expected time, highest first. The ones at the top took the longest compared to what was expected.

- The sort is insertion sort written by hand with loops, no built in sort or LINQ.
- It takes one question at a time and slides the ones with a smaller ratio over until it finds the right spot.
- Questions with the same ratio stay in the order they started in (101, 104 and 108 are all 0.75 and stay in ID order).
- The hash map itself isn't changed, only the array is sorted.

## Time complexity

Hash map:

- `Insert` and `Get` are O(1) in the best case, when the bucket is empty or the ID is first in its list.
- Both are O(n) in the worst case because they have to walk down the linked list.
- There are only 5 fixed buckets, so the lists keep getting longer as more questions are added.
- Space complexity is O(n), one node per question.

Insertion sort:

- O(n) in the best case, when the array is already in order.
- O(n^2) in the worst case, when it's in backwards order and everything has to slide over.
- It sorts inside the array so it only needs O(1) extra space, plus the O(n) array the questions get copied into.

## What the program does

1. Inserts the 10 questions.
2. Tries to insert ID 101 again to test duplicates.
3. Gets every ID from 101 to 110 and prints the difficulty, expected time, question and answer.
4. Tries to get ID 999, which doesn't exist.
5. Puts an actual time on each question and prints how far over or under it was, and fast, normal or slow.
6. Sorts the questions with insertion sort and prints the ranking.

The output looks like this (some lines cut out here):

```
Physics Practice
For all problems: g = 9.8 m/s^2, acceleration is constant in each stage, ignore air resistance
ID 101 already exists, not adding it
101 [Easy, 60 s]: A car starts at x = 0 and drives at a constant 5 m/s. Where is it after 4 s? -> x = 20 m
...
110 [Hard, 300 s]: An elevator starts from rest, accelerates at 2 m/s^2 for 2 s, ... -> 28 m (4 m + 20 m + 4 m)
No problem with ID 999

Actual time vs expected time
101: expected 60 s, actual 45 s, 15 s under -> fast
102: expected 120 s, actual 150 s, 30 s over -> slow
103: expected 90 s, actual 90 s, right on time -> normal
...
110: expected 300 s, actual 310 s, 10 s over -> normal

Practice again ranking (highest actual / expected first)
1. 107  ratio 1.44
2. 109  ratio 1.40
3. 105  ratio 1.33
4. 102  ratio 1.25
5. 110  ratio 1.03
6. 103  ratio 1.00
7. 106  ratio 0.94
8. 101  ratio 0.75
9. 104  ratio 0.75
10. 108  ratio 0.75
```

## Files

- `Program.cs` - the questions, the tests, the time comparison and the insertion sort
- `HashMap.cs` - the hash map and the Node class for the linked lists (same as the first project)
- `PhysicsProblem.cs` - holds an id, question, answer, difficulty, expected time and actual time
- `PhysicsPractice.csproj` - project file
- `DEVLOG.md` - notes on what I did in each step, for both projects
