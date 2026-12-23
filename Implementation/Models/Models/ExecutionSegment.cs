using System;

namespace CPU_Scheduling_Simulator.Models
{
    public class ExecutionSegment
    {
        public string ProcessID { get; set; }
        public int StartTime { get; set; }
        public int EndTime { get; set; }

        public int Duration => EndTime - StartTime;
        public bool IsIdle => string.Equals(ProcessID, "Idle", StringComparison.OrdinalIgnoreCase);

        public ExecutionSegment(string processID, int startTime, int endTime)
        {
            if (string.IsNullOrWhiteSpace(processID))
            {
                throw new ArgumentException("ProcessID cannot be null or empty.", nameof(processID));
            }

            if (startTime < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(startTime), "StartTime cannot be negative.");
            }

            if (endTime <= startTime)
            {
                throw new ArgumentException($"EndTime ({endTime}) must be greater than StartTime ({startTime}).");
            }

            ProcessID = processID.Trim();
            StartTime = startTime;
            EndTime = endTime;
        }

        public override string ToString()
        {
            return $"{ProcessID}: {StartTime} -> {EndTime} (Duration: {Duration})";
        }
    }
}