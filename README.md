# Physics Practice

A small C# console app that stores 10 physics practice questions in a hash map I wrote myself (no Dictionary). The idea is that this could later turn into a physics practice website where the problems get harder as you go.

## How to run it

You need the .NET 8 SDK. Then in the project folder:

```
dotnet run
```

There's no menu or input, it just runs the tests and prints everything.

## How the hash map works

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

## Time complexity

- `Insert` and `Get` are O(1) in the best case, when the bucket is empty or the ID is first in its list.
- Both are O(n) in the worst case because they have to walk down the linked list.
- There are only 5 fixed buckets, so the lists keep getting longer as more questions are added.
- Space complexity is O(n), one node per question.

## The questions

All 10 are 1D and 2D kinematics and they go from easy to hard. They assume g = 9.8 m/s^2, acceleration is constant in each stage, and no air resistance. The questions and answers are hardcoded, the program doesn't solve anything.

| ID | Topic |
|---|---|
| 101 | Constant velocity and position |
| 102 | Constant velocity versus acceleration |
| 103 | Calculating acceleration |
| 104 | Displacement under constant acceleration |
| 105 | Maximum height of a ball thrown upward |
| 106 | Ball dropped from a window and caught below |
| 107 | Horizontal projectile motion |
| 108 | Projectile launched at an angle |
| 109 | Ball thrown over a house (uses trig) |
| 110 | Elevator speeding up, cruising, and slowing down |

## What the program does

1. Inserts the 10 questions.
2. Tries to insert ID 101 again to test duplicates.
3. Gets every ID from 101 to 110 and prints the question and answer.
4. Tries to get ID 999, which doesn't exist.

The output looks like this (questions cut short here):

```
Physics Practice
For all problems: g = 9.8 m/s^2, acceleration is constant in each stage, ignore air resistance
ID 101 already exists, not adding it
101: A car starts at x = 0 and drives at a constant 5 m/s. Where is it after 4 s? -> x = 20 m
...
110: An elevator starts from rest, accelerates at 2 m/s^2 for 2 s, ... -> 28 m (4 m + 20 m + 4 m)
No problem with ID 999
```

## Files

- `Program.cs` - the questions and the tests
- `HashMap.cs` - the hash map and the Node class for the linked lists
- `PhysicsProblem.cs` - holds an id, a question and an answer
- `PhysicsPractice.csproj` - project file
- `DEVLOG.md` - notes on what I did in each step
