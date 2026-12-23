using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CPU_Scheduling_Simulator.Models;

namespace CPU_Scheduling_Simulator.Visualization
{
    public static class GanttChart
    {
        /// <summary>
        /// Validates segments and merges consecutive segments with the same ProcessID.
        /// </summary>
        public static List<ExecutionSegment> NormalizeSegments(List<ExecutionSegment> segments)
        {
            if (segments == null || segments.Count == 0)
            {
                throw new ArgumentException("Segments list cannot be null or empty.", nameof(segments));
            }

            List<ExecutionSegment> sorted = segments
                .Select(s => s ?? throw new ArgumentException("Segments list contains a null element.", nameof(segments)))
                .OrderBy(s => s.StartTime)
                .ThenBy(s => s.EndTime)
                .ToList();

            List<ExecutionSegment> merged = new List<ExecutionSegment>();

            foreach (ExecutionSegment seg in sorted)
            {
                if (seg.StartTime < 0 || seg.EndTime <= seg.StartTime)
                {
                    throw new ArgumentException($"Invalid segment time range: {seg}");
                }

                if (merged.Count == 0)
                {
                    merged.Add(new ExecutionSegment(seg.ProcessID, seg.StartTime, seg.EndTime));
                    continue;
                }

                ExecutionSegment last = merged[merged.Count - 1];

                if (seg.StartTime < last.EndTime)
                {
                    throw new InvalidOperationException(
                        $"Overlapping execution segments detected: [{last}] and [{seg}].");
                }

                if (string.Equals(last.ProcessID, seg.ProcessID, StringComparison.OrdinalIgnoreCase)
                    && last.EndTime == seg.StartTime)
                {
                    last.EndTime = seg.EndTime;
                }
                else
                {
                    merged.Add(new ExecutionSegment(seg.ProcessID, seg.StartTime, seg.EndTime));
                }
            }

            return merged;
        }

        /// <summary>
        /// Counts context switches between distinct non-idle processes.
        /// </summary>
        public static int CountContextSwitches(List<ExecutionSegment> segments)
        {
            List<ExecutionSegment> normalized = NormalizeSegments(segments);
            int contextSwitches = 0;
            string? lastProcessId = null;

            foreach (ExecutionSegment seg in normalized)
            {
                if (seg.IsIdle)
                {
                    continue;
                }

                if (lastProcessId != null &&
                    !string.Equals(lastProcessId, seg.ProcessID, StringComparison.OrdinalIgnoreCase))
                {
                    contextSwitches++;
                }

                lastProcessId = seg.ProcessID;
            }

            return contextSwitches;
        }

        /// <summary>
        /// Builds timeline segments (including Idle gaps) from non-preemptive scheduled processes.
        /// </summary>
        public static List<ExecutionSegment> BuildFromNonPreemptive(List<Process> scheduledProcesses)
        {
            if (scheduledProcesses == null || scheduledProcesses.Count == 0)
            {
                throw new ArgumentException("Process list cannot be null or empty.", nameof(scheduledProcesses));
            }

            List<Process> ordered = scheduledProcesses
                .OrderBy(p => p.StartTime)
                .ToList();

            List<ExecutionSegment> segments = new List<ExecutionSegment>();
            int currentTime = 0;

            foreach (Process p in ordered)
            {
                if (p.StartTime < 0 || p.CompletionTime <= p.StartTime)
                {
                    throw new InvalidOperationException($"Process {p.ProcessID} does not have valid execution times.");
                }

                if (p.StartTime > currentTime)
                {
                    segments.Add(new ExecutionSegment("Idle", currentTime, p.StartTime));
                }

                segments.Add(new ExecutionSegment(p.ProcessID, p.StartTime, p.CompletionTime));
                currentTime = p.CompletionTime;
            }

            return segments;
        }

        /// <summary>
        /// Displays the full aligned Gantt Chart and context switch count in the Console.
        /// </summary>
        public static void Display(List<ExecutionSegment> segments, string title = "Gantt Chart")
        {
            List<ExecutionSegment> normalized = NormalizeSegments(segments);
            int switches = CountContextSwitches(normalized);

            Console.WriteLine($"\n=== {title} ===");

            var border = new StringBuilder();
            var content = new StringBuilder();
            var timeline = new StringBuilder();

            int[] widths = new int[normalized.Count];

            for (int i = 0; i < normalized.Count; i++)
            {
                ExecutionSegment seg = normalized[i];
                int minLabelWidth = Math.Max(seg.ProcessID.Length + 2, 5);
                int minTimeWidth = Math.Max(seg.StartTime.ToString().Length, seg.EndTime.ToString().Length) + 1;
                widths[i] = Math.Max(minLabelWidth, minTimeWidth);

                border.Append('+').Append('-', widths[i]);

                int padLeft = (widths[i] - seg.ProcessID.Length) / 2;
                int padRight = widths[i] - seg.ProcessID.Length - padLeft;
                content.Append('|')
                       .Append(' ', padLeft)
                       .Append(seg.ProcessID)
                       .Append(' ', padRight);
            }

            border.Append('+');
            content.Append('|');

            // Build aligned timestamps row
            for (int i = 0; i < normalized.Count; i++)
            {
                string startLabel = normalized[i].StartTime.ToString();
                int cellTotalWidth = widths[i] + 1; // width + '|'
                timeline.Append(startLabel);
                int spaces = Math.Max(1, cellTotalWidth - startLabel.Length);
                timeline.Append(' ', spaces);
            }
            timeline.Append(normalized[normalized.Count - 1].EndTime);

            Console.WriteLine(border);
            Console.WriteLine(content);
            Console.WriteLine(border);
            Console.WriteLine(timeline);
            Console.WriteLine($"Context Switches: {switches}");
        }

        /// <summary>
        /// Displays the Gantt Chart execution step by step with optional delay (ms).
        /// </summary>
        public static void DisplayStepByStep(
            List<ExecutionSegment> segments,
            string title = "Step-by-Step Gantt Chart",
            int delayMs = 400)
        {
            List<ExecutionSegment> normalized = NormalizeSegments(segments);

            Console.WriteLine($"\n=== {title} ===");
            for (int i = 0; i < normalized.Count; i++)
            {
                ExecutionSegment seg = normalized[i];
                string note = seg.IsIdle ? "(CPU Idle)" : "(Running)";
                Console.WriteLine($"Step {i + 1}: {seg} {note}");

                if (delayMs > 0)
                {
                    System.Threading.Thread.Sleep(delayMs);
                }
            }

            Display(normalized, $"{title} - Final");
        }
    }
}