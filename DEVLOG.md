# Devlog

## Step 1
Made the project and the files. It just prints the title for now. Hash map is empty still.

## Step 2
Set up the hash map with 5 buckets using id % 5.
Used linked lists to handle collisions. Insert checks
for duplicate IDs before adding to the list. Tested
with 101, 106, and another 101 to check collisions
and duplicates.

## Step 3
Added Get. It hashes the id, goes to that bucket and
walks the list until it finds the id. Returns null if
it's not there. Tested with 106 (second in its list)
and 999 which doesn't exist.

## Step 4
Added the 10 physics questions with IDs 101 to 110.
Each bucket ends up with 2 so every one has a collision.
Printed them all back with Get in a loop to check.
Kept the duplicate 101 test and the 999 test.

## Step 5
Final testing. Ran it with dotnet run. All 10 questions
come back from Get, each bucket has 2 IDs (like 101 and
106 in bucket 1), the duplicate 101 gets rejected and the
original stays, and 999 returns null. Rechecked all the
answers with g = 9.8. No bugs found. Changes: reworded
the house question so it checks both the front and back
edges of the roof, and added the physics assumptions
(g = 9.8, constant acceleration, no air resistance).

## Step 6
Finished the README. Added how to run it, how the hash
map works, which IDs land in which bucket, the list of
question topics, and what the output looks like. No code
changes.

# Project 2

## Step 1
Added difficulty and expectedTime (in seconds) to
PhysicsProblem and to the constructor. Gave all 10
questions a difficulty (Easy, Medium or Hard) and an
expected time. The print loop shows them now. Ran it and
all 10 still come back, duplicate and 999 tests still work.

## Step 2
Added actualTime to PhysicsProblem. Program.cs has an
array of 10 hardcoded actual times and a loop that puts
each one on its question with Get, then prints expected,
actual and how many seconds over or under. Checked the
differences by hand, got 5 over, 4 under and 1 right on
time. Old tests still work.

## Step 3
Added fast, normal and slow. It divides actual time by
expected time. Under 0.8 is fast, over 1.2 is slow and
anything in between is normal. Checked the ratios by
hand, got 3 fast, 3 normal and 4 slow. Also tried 96 and
144 on a 120 s question to make sure exactly 0.8 and 1.2
count as normal, then put the real times back.

## Step 4
Added insertion sort to rank the questions by actual
time divided by expected time, highest first. It copies
the 10 questions into an array with Get and sorts that,
so the hash map isn't changed. Result was 107, 109, 105,
102, 110, 103, 106, 101, 104, 108, which matches the
ratios by hand. 101, 104 and 108 are all 0.75 and they
stayed in ID order. Also tried all equal ratios, ratios
in backwards order, and a tie at 1.25, all sorted right.
Then put the real times back.

## Step 5
Final testing. Ran it with dotnet run and checked the
whole output. All 10 questions come back with difficulty
and expected time, duplicate 101 is rejected and the
original stays, 999 returns null. The over and under
numbers and the fast, normal, slow labels are right
(3 fast, 3 normal, 4 slow) and the ranking matches the
ratios. No bugs found. Only change was adding a blank
line before the comparison and ranking parts so the
output is easier to read.

## Step 6
Updated the README for project 2. Added the difficulty,
expected and actual times to the question table, how
fast, normal and slow are decided, how the insertion sort
ranking works, its time complexity, and the new output.
No code changes.

## Step 7
Got feedback that insertion sort alone was too simple, so
I'm expanding it. Added a priority score, which is
max(0, ratio - 1) times a weight (Easy 3, Medium 2,
Hard 1). Messing up the basics counts more. The insertion
sort uses priority now instead of just the ratio. Top 5
are 107, 102, 105, 109, 110 and the other 5 are all 0.
102 moved above 109 because it's Easy. Checked the scores
separately and tried all equal ratios, everyone under
time, and only hard ones over, all ranked right and ties
stayed in ID order. Next is knapsack.

## Step 8
Added 0/1 knapsack to pick the best questions for a 300 s
session. Cost is expected time, value is priority. It
fills a 2D array and then goes backwards to see which
ones got picked. It picked 107 and 102, 300 s and 1.64
total. Priority 0 questions never get picked. Tested
different budgets (270 s gives 102 and 105) and compared
it to trying every combination on 400 random data sets in
a temp copy, the total priority matched every time.

## Step 9
Took out the tie-break lines, the result on my data is
the same without them. Cleaned up the README.
