using CPU_Scheduling_Simulator.Models;

namespace CPU_Scheduling_Simulator.Algorithms; 

public class RoundRobin
{
    public List<Process> Schedule(
        List<Process> processes,
        int timeQuantum)
    {
        if (timeQuantum <= 0)
        {
            throw new ArgumentException(
                "Time Quantum must be greater than zero.");
        }

        List<Process> pendingProcesses =
            processes.OrderBy(p => p.ArrivalTime).ToList();

        Queue<Process> readyQueue = new Queue<Process>();

        List<Process> scheduledProcesses = new List<Process>();

        int currentTime = 0;
        int nextProcessIndex = 0;

        while (scheduledProcesses.Count < processes.Count)
        {
            // Add all processes that have arrived.
            while (nextProcessIndex < pendingProcesses.Count &&
                   pendingProcesses[nextProcessIndex].ArrivalTime <= currentTime)
            {
                readyQueue.Enqueue(
                    pendingProcesses[nextProcessIndex]);

                nextProcessIndex++;
            }

            // Handle CPU Idle Time.
            if (readyQueue.Count == 0)
            {
                currentTime =
                    pendingProcesses[nextProcessIndex].ArrivalTime;

                continue;
            }

            // Get the first process from the queue.
            Process currentProcess = readyQueue.Dequeue();

            // Record first execution time.
            if (currentProcess.StartTime == -1)
            {
                currentProcess.StartTime = currentTime;

                currentProcess.ResponseTime =
                    currentTime - currentProcess.ArrivalTime;
            }

            // Determine execution time.
            int executionTime = Math.Min(
                timeQuantum,
                currentProcess.RemainingTime);

            // Execute the process.
            currentProcess.RemainingTime -= executionTime;

            currentTime += executionTime;

            // Add newly arrived processes to the queue.
            while (nextProcessIndex < pendingProcesses.Count &&
                   pendingProcesses[nextProcessIndex].ArrivalTime <= currentTime)
            {
                readyQueue.Enqueue(
                    pendingProcesses[nextProcessIndex]);

                nextProcessIndex++;
            }

            // Check whether the process has completed.
            if (currentProcess.RemainingTime == 0)
            {
                currentProcess.CompletionTime = currentTime;

                currentProcess.TurnaroundTime =
                    currentProcess.CompletionTime -
                    currentProcess.ArrivalTime;

                currentProcess.WaitingTime =
                    currentProcess.TurnaroundTime -
                    currentProcess.BurstTime;

                scheduledProcesses.Add(currentProcess);
            }
            else
            {
                // Return unfinished process to the back.
                readyQueue.Enqueue(currentProcess);
            }
        }

        return scheduledProcesses;
    }
}