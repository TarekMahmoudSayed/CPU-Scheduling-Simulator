using System;
using System.Collections.Generic;
using CPU_Scheduling_Simulator.Algorithms;
using CPU_Scheduling_Simulator.Models;
using CPU_Scheduling_Simulator.Visualization;

namespace CPU_Scheduling_Simulator.Services
{
    public static class ConvoyEffectDemo
    {
        public static void RunDemo()
        {
            FCFS fcfs = new FCFS();

            Console.WriteLine("\n================ CONVOY EFFECT DEMO (FCFS) ================");

            // Case 1: P1=24, P2=3, P3=3 -> Avg WT = 17.00
            var case1 = new List<Process>
            {
                new Process("P1", 0, 24, 1),
                new Process("P2", 0, 3, 1),
                new Process("P3", 0, 3, 1)
            };
            var res1 = fcfs.Schedule(case1);
            var m1 = MetricsCalculator.Calculate(res1);
            GanttChart.Display(GanttChart.BuildFromNonPreemptive(res1), "Case 1: P1(24) -> P2(3) -> P3(3)");
            m1.DisplaySummary();

            // Case 2: P2=3, P3=3, P1=24 -> Avg WT = 3.00
            var case2 = new List<Process>
            {
                new Process("P2", 0, 3, 1),
                new Process("P3", 0, 3, 1),
                new Process("P1", 0, 24, 1)
            };
            var res2 = fcfs.Schedule(case2);
            var m2 = MetricsCalculator.Calculate(res2);
            GanttChart.Display(GanttChart.BuildFromNonPreemptive(res2), "Case 2: P2(3) -> P3(3) -> P1(24)");
            m2.DisplaySummary();

            Console.WriteLine($"Difference in Avg Waiting Time: {m1.AverageWaitingTime:F2} vs {m2.AverageWaitingTime:F2}");
            Console.WriteLine("===========================================================\n");
        }
    }
}