using System;
using System.Collections.Generic;
using System.Linq;
using CPU_Scheduling_Simulator.Models;
using CPU_Scheduling_Simulator.Visualization;

namespace CPU_Scheduling_Simulator.Services;

public class ComparisonResult
{
    public string AlgorithmName { get; set; } = string.Empty;
    public SchedulingMetrics Metrics { get; set; } = new SchedulingMetrics();
    public int ContextSwitches { get; set; }
    public List<ExecutionSegment> Timeline { get; set; } = new List<ExecutionSegment>();
    public List<Process> Processes { get; set; } = new List<Process>();
}

public static class AlgorithmComparer
{
    public static List<Process> CloneProcesses(List<Process> source)
    {
        return source
            .Select(p => new Process(p.ProcessID, p.ArrivalTime, p.BurstTime, p.Priority))
            .ToList();
    }

    public static List<ComparisonResult> RunAll(List<Process> inputProcesses, int timeQuantum)
    {
        if (inputProcesses == null || inputProcesses.Count == 0)
            throw new ArgumentException("Process list cannot be empty.");
        if (timeQuantum <= 0)
            throw new ArgumentException("Time Quantum must be greater than 0.");

        var results = new List<ComparisonResult>
        {
            Evaluate("FCFS", CloneProcesses(inputProcesses), SimulateFCFS),
            Evaluate("SJF (Non-Preemptive)", CloneProcesses(inputProcesses), SimulateSJF),
            Evaluate("SRTF (Preemptive)", CloneProcesses(inputProcesses), SimulateSRTF),
            Evaluate($"Round Robin (q={timeQuantum})", CloneProcesses(inputProcesses), p => SimulateRR(p, timeQuantum)),
            Evaluate("Priority (Non-Preemptive)", CloneProcesses(inputProcesses), SimulatePriorityNP),
            Evaluate("Priority (Preemptive)", CloneProcesses(inputProcesses), SimulatePriorityP),
            Evaluate($"Priority + RR (q={timeQuantum})", CloneProcesses(inputProcesses), p => SimulatePriorityRR(p, timeQuantum))
        };

        return results;
    }

    public static ComparisonResult RunSingle(string algorithmKey, List<Process> inputProcesses, int timeQuantum = 2)
    {
        if (inputProcesses == null || inputProcesses.Count == 0)
            throw new ArgumentException("Process list cannot be empty.");
        if ((algorithmKey == "4" || algorithmKey == "7") && timeQuantum <= 0)
            throw new ArgumentException("Time Quantum must be greater than 0.");

        List<Process> cloned = CloneProcesses(inputProcesses);

        return algorithmKey switch
        {
            "1" => Evaluate("FCFS", cloned, SimulateFCFS),
            "2" => Evaluate("SJF (Non-Preemptive)", cloned, SimulateSJF),
            "3" => Evaluate("SRTF (Preemptive)", cloned, SimulateSRTF),
            "4" => Evaluate($"Round Robin (q={timeQuantum})", cloned, p => SimulateRR(p, timeQuantum)),
            "5" => Evaluate("Priority (Non-Preemptive)", cloned, SimulatePriorityNP),
            "6" => Evaluate("Priority (Preemptive)", cloned, SimulatePriorityP),
            "7" => Evaluate($"Priority + RR (q={timeQuantum})", cloned, p => SimulatePriorityRR(p, timeQuantum)),
            _ => throw new ArgumentException("Invalid algorithm selection.")
        };
    }

    private static ComparisonResult Evaluate(
        string name,
        List<Process> processes,
        Func<List<Process>, List<ExecutionSegment>> runner)
    {
        List<ExecutionSegment> timeline = runner(processes);
        List<ExecutionSegment> normalized = GanttChart.NormalizeSegments(timeline);
        SchedulingMetrics metrics = MetricsCalculator.Calculate(processes);
        int switches = GanttChart.CountContextSwitches(normalized);

        return new ComparisonResult
        {
            AlgorithmName = name,
            Metrics = metrics,
            ContextSwitches = switches,
            Timeline = normalized,
            Processes = processes
        };
    }

    public static void DisplayComparison(List<ComparisonResult> results)
    {
        Console.WriteLine("\n================ ALGORITHM COMPARISON TABLE ================");
        Console.WriteLine($"{"Algorithm",-26} | {"Avg WT",7} | {"Avg TAT",7} | {"Avg RT",7} | {"Switches",8} | {"CPU %",6}");
        Console.WriteLine(new string('-', 76));

        foreach (var r in results)
        {
            Console.WriteLine(
                $"{r.AlgorithmName,-26} | {r.Metrics.AverageWaitingTime,7:F2} | {r.Metrics.AverageTurnaroundTime,7:F2} | {r.Metrics.AverageResponseTime,7:F2} | {r.ContextSwitches,8} | {r.Metrics.CPUUtilization,5:F1}%");
        }

        double maxWT = results.Max(r => r.Metrics.AverageWaitingTime);
        double maxTAT = results.Max(r => r.Metrics.AverageTurnaroundTime);

        Console.WriteLine("\n--- Bar Chart: Average Waiting Time ---");
        foreach (var r in results)
        {
            int bars = maxWT > 0 ? (int)Math.Round((r.Metrics.AverageWaitingTime / maxWT) * 30) : 0;
            Console.WriteLine($"{r.AlgorithmName,-26} | {new string('#', bars)} ({r.Metrics.AverageWaitingTime:F2})");
        }

        Console.WriteLine("\n--- Bar Chart: Average Turnaround Time ---");
        foreach (var r in results)
        {
            int bars = maxTAT > 0 ? (int)Math.Round((r.Metrics.AverageTurnaroundTime / maxTAT) * 30) : 0;
            Console.WriteLine($"{r.AlgorithmName,-26} | {new string('=', bars)} ({r.Metrics.AverageTurnaroundTime:F2})");
        }
        Console.WriteLine("============================================================\n");
    }

    // --- Unified timeline-producing simulators (keep original algorithm files untouched) ---

    private static List<ExecutionSegment> SimulateFCFS(List<Process> processes)
    {
        var segments = new List<ExecutionSegment>();
        int time = 0;

        foreach (var p in processes.OrderBy(x => x.ArrivalTime))
        {
            if (time < p.ArrivalTime)
            {
                segments.Add(new ExecutionSegment("Idle", time, p.ArrivalTime));
                time = p.ArrivalTime;
            }
            p.StartTime = time;
            time += p.BurstTime;
            p.CompletionTime = time;
            p.RemainingTime = 0;
            segments.Add(new ExecutionSegment(p.ProcessID, p.StartTime, p.CompletionTime));
        }
        return segments;
    }

    private static List<ExecutionSegment> SimulateSJF(List<Process> processes)
    {
        var segments = new List<ExecutionSegment>();
        int time = 0, completed = 0;

        while (completed < processes.Count)
        {
            var ready = processes.Where(p => p.ArrivalTime <= time && p.CompletionTime == 0)
                                 .OrderBy(p => p.BurstTime)
                                 .ThenBy(p => p.ArrivalTime)
                                 .ToList();
            if (ready.Count == 0)
            {
                int nextAt = processes.Where(p => p.CompletionTime == 0).Min(p => p.ArrivalTime);
                segments.Add(new ExecutionSegment("Idle", time, nextAt));
                time = nextAt;
                continue;
            }

            var current = ready[0];
            current.StartTime = time;
            time += current.BurstTime;
            current.CompletionTime = time;
            current.RemainingTime = 0;
            completed++;
            segments.Add(new ExecutionSegment(current.ProcessID, current.StartTime, current.CompletionTime));
        }
        return segments;
    }

    private static List<ExecutionSegment> SimulateSRTF(List<Process> processes)
    {
        var segments = new List<ExecutionSegment>();
        int time = 0, completed = 0;

        while (completed < processes.Count)
        {
            var current = processes.Where(p => p.ArrivalTime <= time && p.RemainingTime > 0)
                                   .OrderBy(p => p.RemainingTime)
                                   .ThenBy(p => p.ArrivalTime)
                                   .FirstOrDefault();
            if (current == null)
            {
                segments.Add(new ExecutionSegment("Idle", time, time + 1));
                time++;
                continue;
            }

            if (current.StartTime == -1) current.StartTime = time;
            segments.Add(new ExecutionSegment(current.ProcessID, time, time + 1));
            current.RemainingTime--;
            time++;

            if (current.RemainingTime == 0)
            {
                current.CompletionTime = time;
                completed++;
            }
        }
        return segments;
    }

    private static List<ExecutionSegment> SimulateRR(List<Process> processes, int quantum)
    {
        var segments = new List<ExecutionSegment>();
        var ordered = processes.OrderBy(p => p.ArrivalTime).ToList();
        var queue = new Queue<Process>();
        int time = 0, idx = 0, completed = 0;

        while (completed < ordered.Count)
        {
            while (idx < ordered.Count && ordered[idx].ArrivalTime <= time)
                queue.Enqueue(ordered[idx++]);

            if (queue.Count == 0)
            {
                int nextAt = ordered[idx].ArrivalTime;
                segments.Add(new ExecutionSegment("Idle", time, nextAt));
                time = nextAt;
                continue;
            }

            var current = queue.Dequeue();
            if (current.StartTime == -1) current.StartTime = time;

            int exec = Math.Min(quantum, current.RemainingTime);
            segments.Add(new ExecutionSegment(current.ProcessID, time, time + exec));
            time += exec;
            current.RemainingTime -= exec;

            while (idx < ordered.Count && ordered[idx].ArrivalTime <= time)
                queue.Enqueue(ordered[idx++]);

            if (current.RemainingTime > 0) queue.Enqueue(current);
            else { current.CompletionTime = time; completed++; }
        }
        return segments;
    }

    private static List<ExecutionSegment> SimulatePriorityNP(List<Process> processes)
    {
        var segments = new List<ExecutionSegment>();
        int time = 0, completed = 0;

        while (completed < processes.Count)
        {
            var current = processes.Where(p => p.ArrivalTime <= time && p.CompletionTime == 0)
                                   .OrderBy(p => p.Priority)
                                   .ThenBy(p => p.ArrivalTime)
                                   .FirstOrDefault();
            if (current == null)
            {
                int nextAt = processes.Where(p => p.CompletionTime == 0).Min(p => p.ArrivalTime);
                segments.Add(new ExecutionSegment("Idle", time, nextAt));
                time = nextAt;
                continue;
            }

            current.StartTime = time;
            time += current.BurstTime;
            current.CompletionTime = time;
            current.RemainingTime = 0;
            completed++;
            segments.Add(new ExecutionSegment(current.ProcessID, current.StartTime, current.CompletionTime));
        }
        return segments;
    }

    private static List<ExecutionSegment> SimulatePriorityP(List<Process> processes)
    {
        var segments = new List<ExecutionSegment>();
        int time = 0, completed = 0;

        while (completed < processes.Count)
        {
            var current = processes.Where(p => p.ArrivalTime <= time && p.RemainingTime > 0)
                                   .OrderBy(p => p.Priority)
                                   .ThenBy(p => p.ArrivalTime)
                                   .FirstOrDefault();
            if (current == null)
            {
                segments.Add(new ExecutionSegment("Idle", time, time + 1));
                time++;
                continue;
            }

            if (current.StartTime == -1) current.StartTime = time;
            segments.Add(new ExecutionSegment(current.ProcessID, time, time + 1));
            current.RemainingTime--;
            time++;

            if (current.RemainingTime == 0)
            {
                current.CompletionTime = time;
                completed++;
            }
        }
        return segments;
    }

    private static List<ExecutionSegment> SimulatePriorityRR(List<Process> processes, int quantum)
    {
        var segments = new List<ExecutionSegment>();
        var ordered = processes.OrderBy(p => p.ArrivalTime).ToList();
        var queues = new SortedDictionary<int, Queue<Process>>();
        int time = 0, idx = 0, completed = 0;

        void EnqueueArrived()
        {
            while (idx < ordered.Count && ordered[idx].ArrivalTime <= time)
            {
                var p = ordered[idx++];
                if (!queues.ContainsKey(p.Priority)) queues[p.Priority] = new Queue<Process>();
                queues[p.Priority].Enqueue(p);
            }
        }

        while (completed < ordered.Count)
        {
            EnqueueArrived();

            if (queues.Count == 0)
            {
                int nextAt = ordered[idx].ArrivalTime;
                segments.Add(new ExecutionSegment("Idle", time, nextAt));
                time = nextAt;
                continue;
            }

            int highestPriority = queues.Keys.First();
            var q = queues[highestPriority];
            var current = q.Dequeue();
            if (q.Count == 0) queues.Remove(highestPriority);

            if (current.StartTime == -1) current.StartTime = time;

            int sliceUsed = 0;
            while (sliceUsed < quantum && current.RemainingTime > 0)
            {
                segments.Add(new ExecutionSegment(current.ProcessID, time, time + 1));
                time++;
                current.RemainingTime--;
                sliceUsed++;
                EnqueueArrived();

                if (queues.Count > 0 && queues.Keys.First() < highestPriority && current.RemainingTime > 0)
                    break;
            }

            if (current.RemainingTime == 0)
            {
                current.CompletionTime = time;
                completed++;
            }
            else
            {
                if (!queues.ContainsKey(current.Priority)) queues[current.Priority] = new Queue<Process>();
                queues[current.Priority].Enqueue(current);
            }
        }
        return segments;
    }
}