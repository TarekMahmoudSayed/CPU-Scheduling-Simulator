using CPU_Scheduling_Simulator.Models;

namespace CPU_Scheduling_Simulator.Algorithms; 

public class SJF
{
    public List<Process> Schedule(List<Process> processes)
    {
        // Processes that haven't been executed yet.
        List<Process> pendingProcesses =
            processes.OrderBy(p => p.ArrivalTime).ToList();

        // Processes that are ready to execute.
        List<Process> readyProcesses = new List<Process>();

        // Final execution order.
        List<Process> scheduledProcesses = new List<Process>();

        int currentTime = 0;

        while (pendingProcesses.Count > 0 || readyProcesses.Count > 0)
        {
            // Move arrived processes to the ready list.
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
                currentTime = pendingProcesses
                    .Min(p => p.ArrivalTime);

                continue;
            }

            // Select the process with the shortest Burst Time.
            // If Burst Times are equal, use FCFS.
            Process currentProcess = readyProcesses
                .OrderBy(p => p.BurstTime)
                .ThenBy(p => p.ArrivalTime)
                .First();

            readyProcesses.Remove(currentProcess);

            // Record the first execution time.
            currentProcess.StartTime = currentTime;

            currentProcess.ResponseTime =
                currentProcess.StartTime -
                currentProcess.ArrivalTime;

            // Execute the process completely.
            currentTime += currentProcess.BurstTime;

            // Calculate execution results.
            currentProcess.CompletionTime = currentTime;

            currentProcess.TurnaroundTime =
                currentProcess.CompletionTime -
                currentProcess.ArrivalTime;

            currentProcess.WaitingTime =
                currentProcess.TurnaroundTime -
                currentProcess.BurstTime;

            // Add the completed process to the result.
            scheduledProcesses.Add(currentProcess);
        }

        return scheduledProcesses;
    }
}