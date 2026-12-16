# Physics Practice 2

A small C# console app that stores 10 physics practice questions in a hash map I wrote myself (no Dictionary). This is my second project and it builds on the first one.

Each question now has a difficulty and an expected time. The program:

- compares how long someone actually took to the expected time
- gives each question a priority score based on the time and difficulty
- uses insertion sort to rank which ones they should practice again
- uses dynamic programming (0/1 knapsack) to pick the best ones for a 5 minute practice session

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

## Practice priority

Just being slow isn't the whole story. Struggling with an easy question is worse than struggling with a hard one, since the easy ones are the basics. So each question gets a priority score:

```
Ratio = actualTime / expectedTime
Priority = max(0, Ratio - 1) * Weight
```

| Difficulty | Weight |
|---|---|
| Easy | 3 |
| Medium | 2 |
| Hard | 1 |

If someone finished on time or early the priority is 0. For example 102 is Easy and took 150 s instead of 120 s, so the ratio is 1.25 and the priority is 0.25 * 3 = 0.75. 109 is Hard with a higher ratio of 1.40, but it only gets 0.40 * 1 = 0.40, so 102 ranks above it.

## Insertion sort ranking

To recommend what to practice again, the program copies the 10 questions out of the hash map into an array and sorts them by priority, highest first.

- The sort is insertion sort written by hand with loops, no built in sort or LINQ.
- It takes one question at a time and slides the ones with a smaller priority over until it finds the right spot.
- Questions with the same priority stay in the order they started in (101, 103, 104, 106 and 108 are all 0 and stay in ID order).
- The order inside the hash map doesn't change, only the array is sorted.

## Knapsack practice session

The ranking says what's most important, but it doesn't say what fits in one sitting. So the program picks the best set of questions for a 5 minute (300 s) session using 0/1 knapsack with dynamic programming.

- The cost of a question is its expected time and the value is its priority.
- Each question is either taken once or skipped.
- `best[i, t]` is the most priority you can get using only the first `i` questions in `t` seconds. Each spot is the better one of skipping question `i` or taking it.
- To find which questions were picked it goes backwards through the table. If the score changed from the row above, that question was taken.
- If two sets tie on total priority it just keeps one of them, not always the shorter one. There are no ties like that for 300 s with the test data.
- Questions with a priority of 0 never get picked since they don't add anything.

With the test data it picks 107 and 102, which is 300 s and a total priority of 1.64.

Just taking the top of the ranking doesn't always work. If the session was 270 s, taking 107 first leaves 90 s and nothing else useful fits, so that's 0.89. The knapsack picks 102 and 105 instead, which is 1.42.

## Time complexity

Hash map:

- `Insert` and `Get` are O(1) in the best case, when the bucket is empty or the ID is first in its list.
- Both are O(n) in the worst case because they have to walk down the linked list.
- There are only 5 fixed buckets, so the lists keep getting longer as more questions are added.
- Space complexity is O(n), one node per question.

Priority scores:

- O(n) time, it goes through the questions once and does a little math on each.
- O(n) space, one extra number per question.

Insertion sort:

- O(n) in the best case, when the array is already in order.
- O(n^2) in the worst case, when it's in backwards order and everything has to slide over.
- It sorts inside the array so it only needs O(1) extra space, plus the O(n) array the questions get copied into.

Knapsack (n is the number of questions, B is the budget in seconds):

- O(n * B) time to fill in the table. Here that's 10 * 300, so about 3000 steps.
- O(n * B) space for the 2D array.
- Going backwards to find the picked questions is only O(n).
- Trying every combination would be O(2^n), which gets bad fast with more questions.

## What the program does

1. Inserts the 10 questions.
2. Tries to insert ID 101 again to test duplicates.
3. Gets every ID from 101 to 110 and prints the difficulty, expected time, question and answer.
4. Tries to get ID 999, which doesn't exist.
5. Puts an actual time on each question and prints how far over or under it was, and fast, normal or slow.
6. Gives each question a priority score from its ratio and difficulty.
7. Sorts the questions by priority with insertion sort and prints the ranking.
8. Picks the best set of questions for a 300 s session with knapsack and prints it.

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

Practice again ranking (highest priority first)
1. 107 [Medium]  ratio 1.44, priority 0.89
2. 102 [Easy]  ratio 1.25, priority 0.75
3. 105 [Medium]  ratio 1.33, priority 0.67
4. 109 [Hard]  ratio 1.40, priority 0.40
5. 110 [Hard]  ratio 1.03, priority 0.03
6. 101 [Easy]  ratio 0.75, priority 0.00
7. 103 [Easy]  ratio 1.00, priority 0.00
8. 104 [Medium]  ratio 0.75, priority 0.00
9. 106 [Medium]  ratio 0.94, priority 0.00
10. 108 [Hard]  ratio 0.75, priority 0.00

Recommended practice session (300 s max)
107 [Medium]  180 s, priority 0.89
102 [Easy]  120 s, priority 0.75
Total time: 300 s, total priority: 1.64
```

## Files

- `Program.cs` - the questions, the tests, the time comparison, the priority scores, the insertion sort and the knapsack
- `HashMap.cs` - the hash map and the Node class for the linked lists (same as the first project)
- `PhysicsProblem.cs` - holds an id, question, answer, difficulty, expected time, actual time and priority
- `PhysicsPractice.csproj` - project file
- `DEVLOG.md` - notes on what I did in each step, for both projects
