using CPU_Scheduling_Simulator.Models;

namespace CPU_Scheduling_Simulator.Algorithms
{
    public class SRTF
    {
        public List<Process> Schedule(List<Process> processes)
        {
            List<Process> pendingProcesses =
                processes.OrderBy(p => p.ArrivalTime).ToList();

            List<Process> scheduledProcesses = new List<Process>();

            int currentTime = 0;
            int completed = 0;

            while (completed < processes.Count)
            {
                // Get all processes that have arrived
                // and are not completed yet.
                List<Process> readyProcesses = pendingProcesses
                    .Where(p => p.ArrivalTime <= currentTime)
                    .ToList();

                // Handle CPU Idle Time.
                if (readyProcesses.Count == 0)
                {
                    currentTime++;
                    continue;
                }

                // Select the process with the shortest remaining time.
                Process currentProcess = readyProcesses
                    .OrderBy(p => p.RemainingTime)
                    .ThenBy(p => p.ArrivalTime)
                    .First();

                // Record the first execution time.
                if (currentProcess.StartTime == -1)
                {
                    currentProcess.StartTime = currentTime;

                    currentProcess.ResponseTime =
                        currentTime - currentProcess.ArrivalTime;
                }

                // Execute for one time unit.
                currentProcess.RemainingTime--;

                currentTime++;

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

                    completed++;

                    scheduledProcesses.Add(currentProcess);

                    // Remove completed process.
                    pendingProcesses.Remove(currentProcess);
                }
            }

            return scheduledProcesses;
        }
    }
}