using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Physics Practice");
        Console.WriteLine("For all problems: g = 9.8 m/s^2, acceleration is constant in each stage, ignore air resistance");

        HashMap map = new HashMap();

        // the 10 questions. 2 per bucket since 101-110 with % 5
        map.Insert(new PhysicsProblem(101, "A car starts at x = 0 and drives at a constant 5 m/s. Where is it after 4 s?", "x = 20 m", "Easy", 60));
        map.Insert(new PhysicsProblem(102, "Car A drives at a constant 10 m/s. Car B starts from rest at the same spot and accelerates at 2 m/s^2. How long until B catches A?", "10 s (both are at 100 m)", "Easy", 120));
        map.Insert(new PhysicsProblem(103, "A car speeds up from 4 m/s to 20 m/s in 8 s. What is its acceleration?", "2 m/s^2", "Easy", 90));
        map.Insert(new PhysicsProblem(104, "A bike moving at 3 m/s accelerates at 2 m/s^2 for 5 s. How far does it go in that time?", "40 m", "Medium", 120));
        map.Insert(new PhysicsProblem(105, "A ball is thrown straight up at 19.6 m/s. What is its maximum height?", "19.6 m", "Medium", 150));
        map.Insert(new PhysicsProblem(106, "A ball is dropped from a window and caught 19.6 m below. How long does it fall and how fast is it going when caught?", "2 s, 19.6 m/s", "Medium", 180));
        map.Insert(new PhysicsProblem(107, "A ball rolls off a 4.9 m high ledge at 3 m/s horizontally. How far from the base does it land?", "3 m (it falls for 1 s)", "Medium", 180));
        map.Insert(new PhysicsProblem(108, "A ball is launched from the ground at 19.6 m/s at 30 degrees above horizontal. How long is it in the air and how far away does it land?", "2 s, about 33.9 m", "Hard", 240));
        map.Insert(new PhysicsProblem(109, "You throw a ball from the ground at 20 m/s at 53 degrees (sin 53 = 0.8, cos 53 = 0.6) toward a house with a flat roof that is 6 m high. The front edge of the roof is 12 m away and the back edge is 18 m away. How high off the ground is the ball when it passes over each edge, and does it clear the roof?", "11.1 m over the front edge (clears it by 5.1 m), about 13.0 m over the back edge, so yes it clears the roof", "Hard", 300));
        map.Insert(new PhysicsProblem(110, "An elevator starts from rest, accelerates at 2 m/s^2 for 2 s, moves at constant velocity for 5 s, then slows to rest in 2 s. How far does it travel in total?", "28 m (4 m + 20 m + 4 m)", "Hard", 300));

        // 101 again on purpose, should get yelled at
        map.Insert(new PhysicsProblem(101, "duplicate test", "test", "Easy", 60));

        // print them all back out with get to make sure nothing got lost
        for (int i = 101; i <= 110; i++)
        {
            PhysicsProblem p = map.Get(i);
            Console.WriteLine(p.id + " [" + p.difficulty + ", " + p.expectedTime + " s]: " + p.question + " -> " + p.answer);
        }

        // 999 isn't a thing, should come back null
        PhysicsProblem p2 = map.Get(999);
        if (p2 == null)
        {
            Console.WriteLine("No problem with ID 999");
        }

        // pretend someone did all 10, this is how long each took in seconds
        // (in order, so the first one is for 101)
        int[] actualTimes = { 45, 150, 90, 90, 200, 170, 260, 180, 420, 310 };

        Console.WriteLine();
        Console.WriteLine("Actual time vs expected time");
        for (int i = 101; i <= 110; i++)
        {
            PhysicsProblem p = map.Get(i);
            p.actualTime = actualTimes[i - 101];

            int diff = p.actualTime - p.expectedTime;
            string result;
            if (diff > 0)
            {
                result = diff + " s over";
            }
            else if (diff < 0)
            {
                result = (-diff) + " s under";
            }
            else
            {
                result = "right on time";
            }

            // need the (double) or int division just chops it to 0 or 1
            double ratio = (double)p.actualTime / p.expectedTime;
            string category;
            if (ratio < 0.8)
            {
                category = "fast";
            }
            else if (ratio > 1.2)
            {
                category = "slow";
            }
            else
            {
                category = "normal";
            }

            Console.WriteLine(p.id + ": expected " + p.expectedTime + " s, actual " + p.actualTime + " s, " + result + " -> " + category);
        }

        // put the 10 questions in a normal array so there's something to sort
        PhysicsProblem[] ranked = new PhysicsProblem[10];
        for (int i = 0; i < 10; i++)
        {
            ranked[i] = map.Get(101 + i);
        }

        // priority = how far over the expected time * weight
        // easy counts the most since that's the basics
        for (int i = 0; i < ranked.Length; i++)
        {
            PhysicsProblem p = ranked[i];

            int weight = 1; // hard
            if (p.difficulty == "Easy")
            {
                weight = 3;
            }
            else if (p.difficulty == "Medium")
            {
                weight = 2;
            }

            double ratio = (double)p.actualTime / p.expectedTime;
            p.priority = Math.Max(0, ratio - 1) * weight;
        }

        // insertion sort, biggest priority goes first
        for (int i = 1; i < ranked.Length; i++)
        {
            PhysicsProblem current = ranked[i];

            // slide the smaller ones over to make room
            // (only < so ties stay in the order they were in)
            int j = i - 1;
            while (j >= 0 && ranked[j].priority < current.priority)
            {
                ranked[j + 1] = ranked[j];
                j--;
            }
            ranked[j + 1] = current;
        }

        Console.WriteLine();
        Console.WriteLine("Practice again ranking (highest priority first)");
        for (int i = 0; i < ranked.Length; i++)
        {
            PhysicsProblem p = ranked[i];
            double ratio = (double)p.actualTime / p.expectedTime;
            Console.WriteLine((i + 1) + ". " + p.id + " [" + p.difficulty + "]  ratio " + ratio.ToString("0.00") + ", priority " + p.priority.ToString("0.00"));
        }

        // knapsack: which questions are worth the most in one 5 min session
        // cost = expected time, value = priority
        int budget = 300;
        int n = ranked.Length;

        // best[i, t] = most priority using only the first i questions in t seconds
        // row 0 is all 0 already since there's no questions yet
        double[,] best = new double[n + 1, budget + 1];
        for (int i = 1; i <= n; i++)
        {
            PhysicsProblem p = ranked[i - 1];
            for (int t = 0; t <= budget; t++)
            {
                // skip it
                best[i, t] = best[i - 1, t];

                // or take it if it fits and it's actually better
                // (priority 0 is never better so those never get picked)
                if (p.expectedTime <= t && best[i - 1, t - p.expectedTime] + p.priority > best[i, t])
                {
                    best[i, t] = best[i - 1, t - p.expectedTime] + p.priority;
                }
            }
        }

        
        int timeLeft = budget;
        
        // go backwards, if the score changed from the row above then we took that one
        bool[] picked = new bool[n];
        for (int i = n; i >= 1; i--)
        {
            if (best[i, timeLeft] != best[i - 1, timeLeft])
            {
                picked[i - 1] = true;
                timeLeft -= ranked[i - 1].expectedTime;
            }
        }

        Console.WriteLine();
        Console.WriteLine("Recommended practice session (" + budget + " s max)");
        int totalTime = 0;
        double totalPriority = 0;
        for (int i = 0; i < n; i++)
        {
            if (picked[i])
            {
                PhysicsProblem p = ranked[i];
                Console.WriteLine(p.id + " [" + p.difficulty + "]  " + p.expectedTime + " s, priority " + p.priority.ToString("0.00"));
                totalTime += p.expectedTime;
                totalPriority += p.priority;
            }
        }
        Console.WriteLine("Total time: " + totalTime + " s, total priority: " + totalPriority.ToString("0.00"));
    }
}
