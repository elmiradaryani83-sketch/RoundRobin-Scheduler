using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("Number of processes: ");
        int n = int.Parse(Console.ReadLine());

        Console.Write("Quantum: ");
        int q = int.Parse(Console.ReadLine());

        int[] arrival = new int[n];
        int[] burst = new int[n];
        int[] remaining = new int[n];
        int[] completion = new int[n];
        int[] id = new int[n];

        for (int i = 0; i < n; i++)
        {
            id[i] = i + 1;

            Console.Write("Arrival time P" + id[i] + ": ");
            arrival[i] = int.Parse(Console.ReadLine());

            Console.Write("Burst time P" + id[i] + ": ");
            burst[i] = int.Parse(Console.ReadLine());

            remaining[i] = burst[i];
        }
        // Sort processes by arrival time
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                if (arrival[i] > arrival[j])
                {
                    int temp = arrival[i];
                    arrival[i] = arrival[j];
                    arrival[j] = temp;

                    temp = burst[i];
                    burst[i] = burst[j];
                    burst[j] = temp;

                    temp = remaining[i];
                    remaining[i] = remaining[j];
                    remaining[j] = temp;

                    temp = id[i];
                    id[i] = id[j];
                    id[j] = temp;
                }
            }
        }

        Queue<int> queue = new Queue<int>();
        List<string> gantt = new List<string>();
        List<int> start = new List<int>();
        List<int> end = new List<int>();

        int time = 0;
        int next = 0;
        int finished = 0;

        while (finished < n)
        {
            while (next < n && arrival[next] <= time)
            {
                queue.Enqueue(next);
                next++;
            }

            if (queue.Count == 0)
            {
                start.Add(time);
                end.Add(arrival[next]);
                gantt.Add("Idle");
                time = arrival[next];
                continue;
            }

            int p = queue.Dequeue();
            int run;

            if (remaining[p] > q)
                run = q;
            else
                run = remaining[p];

            start.Add(time);
            time += run;
            end.Add(time);
            gantt.Add("P" + id[p]);

            remaining[p] -= run;

            while (next < n && arrival[next] < time)
            {
                queue.Enqueue(next);
                next++;
            }

            if (remaining[p] > 0)
                queue.Enqueue(p);
            else
            {
                completion[p] = time;
                finished++;
            }

            while (next < n && arrival[next] == time)
            {
                queue.Enqueue(next);
                next++;
            }
        }

        Console.WriteLine("\nGantt Chart:");
        for (int i = 0; i < gantt.Count; i++)
            Console.Write("| " + gantt[i] + " ");
        Console.WriteLine("|");

        Console.Write(start[0]);
        for (int i = 0; i < end.Count; i++)
            Console.Write("    " + end[i]);
        Console.WriteLine();

        double totalWaiting = 0;

        Console.WriteLine("\nProcess\tWaiting Time");

        for (int i = 0; i < n; i++)
        {
            int waiting = completion[i] - arrival[i] - burst[i];
            totalWaiting += waiting;
            Console.WriteLine("P" + id[i] + "\t" + waiting);
        }

        Console.WriteLine("\nAverage Waiting Time = " + (totalWaiting / n));
    }
}
