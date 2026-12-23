namespace CPU_Scheduling_Simulator.Models; 

public class Process
{
    // Basic Information
    public string ProcessID { get; set; }
    public int ArrivalTime { get; set; }
    public int BurstTime { get; set; }
    public int Priority { get; set; }

    // Scheduling Information
    public int RemainingTime { get; set; }

    // Execution Results
    public int CompletionTime { get; set; }
    public int TurnaroundTime { get; set; }
    public int WaitingTime { get; set; }
    public int ResponseTime { get; set; }

    public int StartTime { get; set; }

    // Constructor
    public Process(string id, int arrival, int burst, int priority)
    {
        ProcessID = id;
        ArrivalTime = arrival;
        BurstTime = burst;
        Priority = priority;

        RemainingTime = burst;

        CompletionTime = 0;
        TurnaroundTime = 0;
        WaitingTime = 0;
        ResponseTime = -1;

        StartTime = -1;
    }
}