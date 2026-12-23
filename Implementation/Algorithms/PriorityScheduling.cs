using CPU_Scheduling_Simulator.Models;

namespace CPU_Scheduling_Simulator.Algorithms; 

public class PriorityScheduling
{
    public List<Process> NonPreemptive(
        List<Process> processes)
    {
        List<Process> pendingProcesses =
            processes.OrderBy(p => p.ArrivalTime).ToList();

        List<Process> readyProcesses = new List<Process>();

        List<Process> scheduledProcesses = new List<Process>();

        int currentTime = 0;

        while (pendingProcesses.Count > 0 ||
               readyProcesses.Count > 0)
        {
            // Add arrived processes to Ready Queue.
            List<Process> arrivedProcesses = pendingProcesses
                .Where(p => p.ArrivalTime <= currentTime)
                .ToList();

            foreach (Process process in arrivedProcesses)
            {
                readyProcesses.Add(process);
                pendingProcesses.Remove(process);
            }

            // Handle CPU Idle Time.
            if (readyProcesses.Count == 0)
            {
                currentTime = pendingProcesses.Min(
                    p => p.ArrivalTime);

                continue;
            }

            // Select the highest priority process.
            // Smaller number means higher priority.
            Process currentProcess = readyProcesses
                .OrderBy(p => p.Priority)
                .ThenBy(p => p.ArrivalTime)
                .First();

            readyProcesses.Remove(currentProcess);

            // Record first execution time.
            currentProcess.StartTime = currentTime;

            currentProcess.ResponseTime =
                currentTime - currentProcess.ArrivalTime;

            // Execute the process completely.
            currentTime += currentProcess.BurstTime;

            // Calculate metrics.
            currentProcess.CompletionTime = currentTime;

            currentProcess.TurnaroundTime =
                currentProcess.CompletionTime -
                currentProcess.ArrivalTime;

            currentProcess.WaitingTime =
                currentProcess.TurnaroundTime -
                currentProcess.BurstTime;

            scheduledProcesses.Add(currentProcess);
        }

        return scheduledProcesses;
    }

    public List<Process> Preemptive(
    List<Process> processes)
    {
        List<Process> pendingProcesses =
            processes.OrderBy(p => p.ArrivalTime).ToList();

        List<Process> scheduledProcesses = new List<Process>();

        int currentTime = 0;
        int completed = 0;

        while (completed < processes.Count)
        {
            // Get arrived processes that are not completed.
            List<Process> readyProcesses = pendingProcesses
                .Where(p => p.ArrivalTime <= currentTime)
                .ToList();

            // Handle CPU Idle Time.
            if (readyProcesses.Count == 0)
            {
                currentTime++;
                continue;
            }

            // Select the highest priority process.
            Process currentProcess = readyProcesses
                .OrderBy(p => p.Priority)
                .ThenBy(p => p.ArrivalTime)
                .First();

            // Record first execution time.
            if (currentProcess.StartTime == -1)
            {
                currentProcess.StartTime = currentTime;

                currentProcess.ResponseTime =
                    currentTime - currentProcess.ArrivalTime;
            }

            // Execute for one time unit.
            currentProcess.RemainingTime--;

            currentTime++;

            // Check process completion.
            if (currentProcess.RemainingTime == 0)
            {
                currentProcess.CompletionTime = currentTime;

                currentProcess.TurnaroundTime =
                    currentProcess.CompletionTime -
                    currentProcess.ArrivalTime;

                currentProcess.WaitingTime =
                    currentProcess.TurnaroundTime -
                    currentProcess.BurstTime;

                completed++;

                scheduledProcesses.Add(currentProcess);

                pendingProcesses.Remove(currentProcess);
            }
        }

        return scheduledProcesses;
    }
}