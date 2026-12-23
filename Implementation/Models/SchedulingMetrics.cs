using System;

namespace CPU_Scheduling_Simulator.Models
{
    public class SchedulingMetrics
    {
        public int ProcessCount { get; set; }
        public int TotalExecutionTime { get; set; }
        public int TotalBusyTime { get; set; }
        public int TotalIdleTime { get; set; }
        public double CPUUtilization { get; set; }
        public double Throughput { get; set; }
        public double AverageTurnaroundTime { get; set; }
        public double AverageWaitingTime { get; set; }
        public double AverageResponseTime { get; set; }

        public void DisplaySummary()
        {
            Console.WriteLine("\n=== Scheduling Criteria & Overall Metrics ===");
            Console.WriteLine($"Total Processes       : {ProcessCount}");
            Console.WriteLine($"Total Execution Time  : {TotalExecutionTime}");
            Console.WriteLine($"Total Busy Time       : {TotalBusyTime}");
            Console.WriteLine($"Total Idle Time       : {TotalIdleTime}");
            Console.WriteLine($"CPU Utilization       : {CPUUtilization:F2}%");
            Console.WriteLine($"Throughput            : {Throughput:F4} processes/unit time");
            Console.WriteLine($"Average Turnaround    : {AverageTurnaroundTime:F2}");
            Console.WriteLine($"Average Waiting Time  : {AverageWaitingTime:F2}");
            Console.WriteLine($"Average Response Time : {AverageResponseTime:F2}");
            Console.WriteLine("=============================================\n");
        }
    }
}