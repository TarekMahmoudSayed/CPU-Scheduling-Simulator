using System;
using System.Collections.Generic;
using System.Linq;
using CPU_Scheduling_Simulator.Models;
using CPU_Scheduling_Simulator.Visualization;

namespace CPU_Scheduling_Simulator.Services
{
    public static class StarvationAgingDemo
    {
        public static void RunDemo()
        {
            Console.WriteLine("\n================ STARVATION & AGING DEMO ================");
            Console.WriteLine("Low-priority process: P_Low (AT=0, BT=4, Priority=5)");
            Console.WriteLine("High-priority stream arrives continuously (Priority=1)\n");

            RunScenario(enableAging: false, agingInterval: 3);
            RunScenario(enableAging: true, agingInterval: 3);
        }

        private static void RunScenario(bool enableAging, int agingInterval)
        {
            var processes = new List<Process>
            {
                new Process("P_Low", 0, 4, 5),
                new Process("P_H1",  0, 3, 1),
                new Process("P_H2",  3, 3, 1),
                new Process("P_H3",  6, 3, 1),
                new Process("P_H4",  9, 3, 1),
                new Process("P_H5", 12, 3, 1)
            };

            var waitCounter = processes.ToDictionary(p => p.ProcessID, _ => 0);
            var segments = new List<ExecutionSegment>();
            int time = 0, completed = 0;

            while (completed < processes.Count)
            {
                var ready = processes.Where(p => p.ArrivalTime <= time && p.RemainingTime > 0).ToList();

                if (ready.Count == 0)
                {
                    segments.Add(new ExecutionSegment("Idle", time, time + 1));
                    time++;
                    continue;
                }

                var current = ready
                    .OrderBy(p => p.Priority)
                    .ThenBy(p => p.ArrivalTime)
                    .First();

                if (current.StartTime == -1) current.StartTime = time;
                segments.Add(new ExecutionSegment(current.ProcessID, time, time + 1));
                current.RemainingTime--;
                time++;

                // Apply Aging to waiting processes
                if (enableAging)
                {
                    foreach (var p in ready.Where(x => x != current))
                    {
                        waitCounter[p.ProcessID]++;
                        if (waitCounter[p.ProcessID] >= agingInterval && p.Priority > 1)
                        {
                            p.Priority--;
                            waitCounter[p.ProcessID] = 0;
                            Console.WriteLine($"[t={time}] Aging applied: {p.ProcessID} priority improved to {p.Priority}");
                        }
                    }
                }

                if (current.RemainingTime == 0)
                {
                    current.CompletionTime = time;
                    completed++;
                }
            }

            var metrics = MetricsCalculator.Calculate(processes);
            var low = processes.First(p => p.ProcessID == "P_Low");
            string title = enableAging ? "WITH Aging (Every 3 units)" : "WITHOUT Aging (Starvation)";
            GanttChart.Display(segments, title);
            Console.WriteLine($"P_Low -> StartTime: {low.StartTime}, CT: {low.CompletionTime}, WT: {low.WaitingTime}, RT: {low.ResponseTime}");
            Console.WriteLine($"Overall Avg WT: {metrics.AverageWaitingTime:F2}\n");
        }
    }
}