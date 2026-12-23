using System;
using System.Collections.Generic;
using CPU_Scheduling_Simulator.Algorithms;
using CPU_Scheduling_Simulator.Models;
using CPU_Scheduling_Simulator.Services;
using CPU_Scheduling_Simulator.Visualization;

List<Process> currentProcesses = GetDefaultLectureProcesses();
int timeQuantum = 2;

while (true)
{
    Console.Clear();
    Console.WriteLine("==================================================");
    Console.WriteLine("        CPU SCHEDULING SIMULATOR (OS 2027)        ");
    Console.WriteLine("==================================================");
    Console.WriteLine("1. Enter Custom Processes");
    Console.WriteLine("2. Run Scheduling Algorithm (Gantt + Table)");
    Console.WriteLine("3. Compare ALL Algorithms (Table + Bar Chart)");
    Console.WriteLine("4. Starvation & Aging Demo");
    Console.WriteLine("5. Convoy Effect Demo (17 vs 3)");
    Console.WriteLine("6. Run Lecture Test Cases");
    Console.WriteLine("0. Exit");
    Console.Write("Select an option: ");

    string? choice = Console.ReadLine()?.Trim();
    if (choice == "0") return;

    Console.Clear();

    try
    {
        switch (choice)
        {
            case "1":
                currentProcesses = ReadProcessesFromUser();
                Console.WriteLine("\nProcesses saved successfully!");
                break;

            case "2":
                Console.WriteLine("==================================================");
                Console.WriteLine("               ALGORITHM SELECTION                ");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. FCFS (First Come First Served)");
                Console.WriteLine("2. SJF (Non-Preemptive)");
                Console.WriteLine("3. SRTF (Preemptive SJF)");
                Console.WriteLine("4. Round Robin");
                Console.WriteLine("5. Priority Scheduling (Non-Preemptive)");
                Console.WriteLine("6. Priority Scheduling (Preemptive)");
                Console.WriteLine("7. Priority with Round Robin");
                Console.Write("Select algorithm (1-7): ");
                string? algoChoice = Console.ReadLine()?.Trim() ?? "";

                if (algoChoice == "4" || algoChoice == "7")
                {
                    timeQuantum = ReadPositiveInt("Enter Time Quantum (q): ");
                }

                var singleResult = AlgorithmComparer.RunSingle(algoChoice, currentProcesses, timeQuantum);
                Console.Clear();
                GanttChart.Display(singleResult.Timeline, $"{singleResult.AlgorithmName} - Gantt Chart");
                PrintProcessTable(singleResult.Processes);
                singleResult.Metrics.DisplaySummary();
                break;

            case "3":
                timeQuantum = ReadPositiveInt("Enter Time Quantum for RR / Priority+RR: ");
                Console.Clear();
                var comparison = AlgorithmComparer.RunAll(currentProcesses, timeQuantum);
                AlgorithmComparer.DisplayComparison(comparison);
                break;

            case "4":
                StarvationAgingDemo.RunDemo();
                break;

            case "5":
                ConvoyEffectDemo.RunDemo();
                break;

            case "6":
                RunLectureTests();
                break;

            default:
                Console.WriteLine("Invalid option. Please choose 0-6.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }

    Console.WriteLine("\nPress any key to return to the menu...");
    Console.ReadKey(true);
}

static void PrintProcessTable(List<Process> processes)
{
    Console.WriteLine("\n================ PROCESS RESULTS TABLE ================");
    Console.WriteLine($"{"ID",-5} | {"AT",3} | {"BT",3} | {"PR",3} | {"ST",3} | {"CT",3} | {"TAT",4} | {"WT",3} | {"RT",3}");
    Console.WriteLine(new string('-', 55));

    foreach (var p in processes.OrderBy(x => x.ProcessID))
    {
        Console.WriteLine($"{p.ProcessID,-5} | {p.ArrivalTime,3} | {p.BurstTime,3} | {p.Priority,3} | {p.StartTime,3} | {p.CompletionTime,3} | {p.TurnaroundTime,4} | {p.WaitingTime,3} | {p.ResponseTime,3}");
    }
    Console.WriteLine("=======================================================");
}
static List<Process> GetDefaultLectureProcesses() => new List<Process>
{
    new Process("P1", 0, 5, 2),
    new Process("P2", 1, 3, 1),
    new Process("P3", 2, 4, 2),
    new Process("P4", 3, 2, 1)
};

static int ReadPositiveInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int val) && val > 0)
            return val;
        Console.WriteLine("Please enter a valid positive integer.");
    }
}

static int ReadNonNegativeInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int val) && val >= 0)
            return val;
        Console.WriteLine("Please enter a valid non-negative integer.");
    }
}

static List<Process> ReadProcessesFromUser()
{
    int n = ReadPositiveInt("How many processes? ");
    var list = new List<Process>();
    for (int i = 0; i < n; i++)
    {
        Console.Write($"Process {i + 1} ID: ");
        string id = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrEmpty(id)) id = $"P{i + 1}";

        int at = ReadNonNegativeInt($"  {id} Arrival Time: ");
        int bt = ReadPositiveInt($"  {id} Burst Time: ");
        int pr = ReadPositiveInt($"  {id} Priority (smaller = higher): ");
        list.Add(new Process(id, at, bt, pr));
    }
    return list;
}

static void RunLectureTests()
{
    Console.WriteLine("\n--- Running Lecture Test Cases ---");

    // Convoy Effect
    ConvoyEffectDemo.RunDemo();

    // Compare Mode on Phase 8 Main Test
    var testSet = new List<Process>
    {
        new Process("P1", 0, 5, 2),
        new Process("P2", 1, 3, 1),
        new Process("P3", 2, 4, 2),
        new Process("P4", 3, 2, 1)
    };
    var results = AlgorithmComparer.RunAll(testSet, 2);
    AlgorithmComparer.DisplayComparison(results);
}