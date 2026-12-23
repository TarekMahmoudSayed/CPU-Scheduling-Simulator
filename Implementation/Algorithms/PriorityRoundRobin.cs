using System;
using System.Collections.Generic;
using System.Linq;
using CPU_Scheduling_Simulator.Models;

namespace CPU_Scheduling_Simulator.Algorithms
{
    public class PriorityRoundRobin
    {
        public static List<Process> Schedule(
            List<Process> processes,
            int timeQuantum)
        {
            if (processes == null)
                throw new ArgumentNullException(nameof(processes));

            if (timeQuantum <= 0)
                throw new ArgumentException(
                    "Time Quantum must be greater than zero.");

            if (processes.Any(p => p == null))
                throw new ArgumentException(
                    "Process cannot be null.");

            if (processes.Any(p =>
                p.ArrivalTime < 0 || p.BurstTime <= 0))
            {
                throw new ArgumentException(
                    "Invalid process data.");
            }

            // Reset process properties
            foreach (Process process in processes)
            {
                process.RemainingTime = process.BurstTime;
                process.StartTime = -1;
                process.CompletionTime = 0;
                process.TurnaroundTime = 0;
                process.WaitingTime = 0;
                process.ResponseTime = -1;
            }

            // Sort processes by Arrival Time
            var pendingProcesses = processes
                .OrderBy(p => p.ArrivalTime)
                .ToList();

            // Priority -> Queue of Processes
            var readyQueues =
                new SortedDictionary<int, Queue<Process>>();

            var completedProcesses = new List<Process>();

            int currentTime = 0;
            int nextProcessIndex = 0;

            // Main Scheduling Loop
            while (completedProcesses.Count < processes.Count)
            {
                // Add newly arrived processes
                AddArrivedProcesses(
                    pendingProcesses,
                    readyQueues,
                    ref nextProcessIndex,
                    currentTime
                );

                // Handle CPU Idle
                if (readyQueues.Count == 0)
                {
                    currentTime =
                        pendingProcesses[nextProcessIndex].ArrivalTime;

                    continue;
                }

                // Select highest priority
                int highestPriority = readyQueues.Keys.First();

                Queue<Process> selectedQueue =
                    readyQueues[highestPriority];

                Process currentProcess = selectedQueue.Dequeue();

                if (selectedQueue.Count == 0)
                {
                    readyQueues.Remove(highestPriority);
                }

                int quantumUsed = 0;

                // Execute current process
                while (quantumUsed < timeQuantum &&
                       currentProcess.RemainingTime > 0)
                {
                    // Record first CPU execution
                    if (currentProcess.StartTime == -1)
                    {
                        currentProcess.StartTime = currentTime;

                        currentProcess.ResponseTime =
                            currentTime - currentProcess.ArrivalTime;
                    }

                    // Execute one time unit
                    currentProcess.RemainingTime--;

                    currentTime++;

                    quantumUsed++;

                    // Add processes that arrived during execution
                    AddArrivedProcesses(
                        pendingProcesses,
                        readyQueues,
                        ref nextProcessIndex,
                        currentTime
                    );

                    // Check process completion
                    if (currentProcess.RemainingTime == 0)
                    {
                        currentProcess.CompletionTime = currentTime;

                        currentProcess.TurnaroundTime =
                            currentProcess.CompletionTime -
                            currentProcess.ArrivalTime;

                        currentProcess.WaitingTime =
                            currentProcess.TurnaroundTime -
                            currentProcess.BurstTime;

                        completedProcesses.Add(currentProcess);

                        break;
                    }

                    // Check higher priority preemption
                    if (readyQueues.Count > 0 &&
                        readyQueues.Keys.First() <
                        currentProcess.Priority)
                    {
                        break;
                    }
                }

                // Requeue unfinished process
                if (currentProcess.RemainingTime > 0)
                {
                    if (!readyQueues.ContainsKey(
                        currentProcess.Priority))
                    {
                        readyQueues[currentProcess.Priority] =
                            new Queue<Process>();
                    }

                    readyQueues[currentProcess.Priority]
                        .Enqueue(currentProcess);
                }
            }

            return completedProcesses;
        }

        private static void AddArrivedProcesses(
            List<Process> pendingProcesses,
            SortedDictionary<int, Queue<Process>> readyQueues,
            ref int nextProcessIndex,
            int currentTime)
        {
            while (nextProcessIndex < pendingProcesses.Count &&
                   pendingProcesses[nextProcessIndex].ArrivalTime
                   <= currentTime)
            {
                Process process =
                    pendingProcesses[nextProcessIndex];

                if (!readyQueues.ContainsKey(process.Priority))
                {
                    readyQueues[process.Priority] =
                        new Queue<Process>();
                }

                readyQueues[process.Priority].Enqueue(process);

                nextProcessIndex++;
            }
        }
    }
}