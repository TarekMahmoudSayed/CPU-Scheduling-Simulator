using CPU_Scheduling_Simulator.Models;

namespace CPU_Scheduling_Simulator.Algorithms; 

public class FCFS
{
    public List<Process> Schedule(List<Process> processes)
    {
        // Create a separate list to avoid modifying
        // the original input list.
        List<Process> scheduledProcesses =
            processes.OrderBy(p => p.ArrivalTime).ToList();

        int currentTime = 0;

        foreach (Process process in scheduledProcesses)
        {
            // Handle CPU Idle Time
            if (currentTime < process.ArrivalTime)
            {
                currentTime = process.ArrivalTime;
            }

            // Calculate Start Time
            process.StartTime = currentTime;

            // Calculate Response Time
            process.ResponseTime =
                process.StartTime - process.ArrivalTime;

            // Execute Process
            currentTime += process.BurstTime;

            // Calculate Completion Time
            process.CompletionTime = currentTime;

            // Calculate Turnaround Time
            process.TurnaroundTime =
                process.CompletionTime - process.ArrivalTime;

            // Calculate Waiting Time
            process.WaitingTime =
                process.TurnaroundTime - process.BurstTime;
        }

        return scheduledProcesses;
    }
}