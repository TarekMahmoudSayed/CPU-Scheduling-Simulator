using System;
using System.Collections.Generic;
using CPU_Scheduling_Simulator.Models;

namespace CPU_Scheduling_Simulator.Services
{
    public static class MetricsCalculator
    {
        public static SchedulingMetrics Calculate(List<Process> processes)
        {
            if (processes == null || processes.Count == 0)
            {
                throw new ArgumentException("Process list cannot be null or empty.", nameof(processes));
            }

            int count = processes.Count;
            int totalBusyTime = 0;
            int maxCompletionTime = 0;
            double sumTAT = 0;
            double sumWT = 0;
            double sumRT = 0;

            foreach (Process p in processes)
            {
                if (p == null)
                {
                    throw new ArgumentException("Process list contains a null element.", nameof(processes));
                }

                if (p.ArrivalTime < 0)
                {
                    throw new ArgumentException($"Process {p.ProcessID} has a negative Arrival Time ({p.ArrivalTime}).");
                }

                if (p.BurstTime <= 0)
                {
                    throw new ArgumentException($"Process {p.ProcessID} must have a Burst Time greater than 0.");
                }

                if (p.StartTime < 0 || p.CompletionTime <= 0)
                {
                    throw new InvalidOperationException($"Process {p.ProcessID} has not completed execution yet.");
                }

                if (p.StartTime < p.ArrivalTime)
                {
                    throw new InvalidOperationException($"Process {p.ProcessID} has StartTime ({p.StartTime}) earlier than ArrivalTime ({p.ArrivalTime}).");
                }

                if (p.CompletionTime < p.StartTime + p.BurstTime)
                {
                    throw new InvalidOperationException($"Process {p.ProcessID} has invalid CompletionTime ({p.CompletionTime}).");
                }

                // Recalculate per-process metrics from core timestamps
                p.TurnaroundTime = p.CompletionTime - p.ArrivalTime;
                p.WaitingTime = p.TurnaroundTime - p.BurstTime;
                p.ResponseTime = p.StartTime - p.ArrivalTime;

                sumTAT += p.TurnaroundTime;
                sumWT += p.WaitingTime;
                sumRT += p.ResponseTime;
                totalBusyTime += p.BurstTime;

                if (p.CompletionTime > maxCompletionTime)
                {
                    maxCompletionTime = p.CompletionTime;
                }
            }

            if (maxCompletionTime <= 0)
            {
                throw new InvalidOperationException("Total execution time must be greater than zero.");
            }

            int totalIdleTime = maxCompletionTime - totalBusyTime;
            if (totalIdleTime < 0)
            {
                throw new InvalidOperationException("Total busy time cannot exceed total execution time.");
            }

            double cpuUtilization = ((double)totalBusyTime / maxCompletionTime) * 100.0;
            double throughput = (double)count / maxCompletionTime;

            return new SchedulingMetrics
            {
                ProcessCount = count,
                TotalExecutionTime = maxCompletionTime,
                TotalBusyTime = totalBusyTime,
                TotalIdleTime = totalIdleTime,
                CPUUtilization = cpuUtilization,
                Throughput = throughput,
                AverageTurnaroundTime = sumTAT / count,
                AverageWaitingTime = sumWT / count,
                AverageResponseTime = sumRT / count
            };
        }
    }
}