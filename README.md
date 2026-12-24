# CPU Scheduling Simulator (OS Final Project)

An interactive **C# Console Application** built using **Object-Oriented Programming (OOP)** to simulate, visualize, and compare classic **CPU Scheduling Algorithms** from Operating Systems theory.

The simulator allows users to define custom processes, step through scheduling execution via aligned **Gantt Charts**, inspect detailed performance metrics, compare all algorithms side by side, and observe key OS phenomena such as the **Convoy Effect** and **Starvation & Aging**.

---

## 🎯 Project Objectives

- Build an intuitive educational tool for understanding how an Operating System allocates CPU time among competing processes.
- Compare **Non-Preemptive** vs. **Preemptive** scheduling behavior on identical workloads.
- Calculate and verify core scheduling metrics accurately (avoiding manual calculation errors).
- Demonstrate real-world OS trade-offs such as **Waiting Time vs. Response Time** and **Context Switch Overhead**.

---

## 🧠 Core OS Concepts Covered

### 1. Preemptive vs. Non-Preemptive Scheduling
- **Non-Preemptive:** Once a process acquires the CPU, it holds it until it finishes execution (or blocks). Simpler to manage, but can hurt responsiveness.
- **Preemptive:** The OS can interrupt a running process and reassign the CPU to another process (e.g., when a shorter job or higher-priority process arrives, or when a Time Quantum expires).

### 2. Context Switching
- A **Context Switch** occurs when the CPU stops executing one process and switches to another.
- In real systems, context switching saves and restores process state (via the PCB) and introduces overhead.
- This simulator tracks context switches directly from the normalized execution timeline (ignoring `Idle` intervals as processes).

### 3. CPU Idle Time
- Periods when the Ready Queue is empty because no arrived process is ready to run.
- Idle periods are explicitly represented in the Gantt Chart and factored into **CPU Utilization**.

### 4. Convoy Effect
- A classic drawback of **FCFS** where short processes get stuck waiting behind a single long CPU-bound process.
- **Demonstrated Lecture Case** (`P1 = 24`, `P2 = 3`, `P3 = 3`, all arriving at `t = 0`):
  - Order `P1 → P2 → P3`: **Average Waiting Time = 17.00**
  - Order `P2 → P3 → P1`: **Average Waiting Time = 3.00**

### 5. Starvation & Aging
- **Starvation:** Low-priority processes may wait indefinitely if higher-priority processes keep arriving.
- **Aging:** A solution that gradually increases a waiting process's priority over time (decrementing its priority number) until it eventually executes.

---

## ⚙️ Supported Scheduling Algorithms

| Algorithm | Type | Selection Rule | Tie-Breaker / Notes |
| :--- | :--- | :--- | :--- |
| **FCFS** (First Come First Served) | Non-Preemptive | Earliest Arrival Time | Simple FIFO queue; prone to the **Convoy Effect**. |
| **SJF** (Shortest Job First) | Non-Preemptive | Smallest Burst Time | Breaks ties using FCFS. |
| **SRTF** (Shortest Remaining Time First) | Preemptive SJF | Smallest Remaining Time | Preempts the running process if a shorter one arrives. |
| **Round Robin (RR)** | Preemptive | FIFO Queue with Time Quantum (`q`) | Warns if `q` is too small (high context-switch overhead) or too large (behaves like FCFS). |
| **Priority Scheduling** | Non-Preemptive | Smallest Priority Number | Smaller number = higher priority. |
| **Priority Scheduling** | Preemptive | Smallest Priority Number | A higher-priority arrival preempts the running process immediately. |
| **Priority with Round Robin** | Preemptive | Highest Priority first, then RR | Processes sharing the same priority level share the CPU via Round Robin using `q`. |

---

## 📊 Performance Metrics & Formulas

The simulator calculates both **per-process** and **system-wide** metrics:

### Per-Process Metrics
- **Completion Time (CT):** The time at which the process finishes execution.
- **Turnaround Time (TAT):** Total time spent in the system:
  $$\text{TAT} = \text{CT} - \text{AT}$$
- **Waiting Time (WT):** Total time spent waiting in the Ready Queue:
  $$\text{WT} = \text{TAT} - \text{BT}$$
- **Response Time (RT):** Time from arrival until the process gets the CPU **for the first time**:
  $$\text{RT} = \text{First Start Time} - \text{AT}$$

### System-Wide Scheduling Criteria
- **Average TAT / WT / RT:** Arithmetic mean across all completed processes.
- **Total Idle Time:** $\text{Total Execution Time} - \text{Total Busy Time}$
- **CPU Utilization:**
  $$\text{CPU Utilization} = \left(\frac{\text{Total Busy Time}}{\text{Total Execution Time}}\right) \times 100\%$$
- **Throughput:**
  $$\text{Throughput} = \frac{\text{Number of Completed Processes}}{\text{Total Execution Time}}$$

---

## ✨ Key Features

- **Interactive Console Menu:** Cleans the screen between steps for a focused, readable experience.
- **Custom Process Input:** Enter Process ID, Arrival Time, Burst Time, and Priority with built-in input validation.
- **Single Algorithm Run:** Displays an aligned **Gantt Chart**, a detailed **Process Results Table**, **Context Switch Count**, and **Overall Metrics**.
- **Compare Mode:** Runs all **7 algorithms** on the exact same cloned workload and displays:
  - A unified comparison table (`Avg WT`, `Avg TAT`, `Avg RT`, `Context Switches`, `CPU %`).
  - Console bar charts comparing **Average Waiting Time** and **Average Turnaround Time**.
- **Dedicated Demos:** Built-in demonstrations for **Convoy Effect** (`17.00` vs `3.00`), **Starvation & Aging**, and **Lecture Test Cases**.
- **Edge Case Handling:** Supports CPU idle gaps, ties, consecutive segment merging, and invalid input protection.

---

## 🧪 Verified Test Cases

### 1. Standard Comparison Workload (`AT`, `BT`, `Priority`)
| Process | Arrival Time | Burst Time | Priority |
| :---: | :---: | :---: | :---: |
| `P1` | 0 | 5 | 2 |
| `P2` | 1 | 3 | 1 |
| `P3` | 2 | 4 | 2 |
| `P4` | 3 | 2 | 1 |

**Sample Results (`q = 2`):**
| Algorithm | Avg WT | Avg TAT | Avg RT | Switches | CPU % |
| :--- | :---: | :---: | :---: | :---: | :---: |
| FCFS | 4.75 | 8.25 | 4.75 | 3 | 100.0% |
| SJF (Non-Preemptive) | 4.00 | 7.50 | 4.00 | 3 | 100.0% |
| SRTF (Preemptive) | 3.50 | 7.00 | 2.25 | 4 | 100.0% |
| Round Robin (`q=2`) | 7.00 | 10.50 | 2.00 | 7 | 100.0% |
| Priority (Non-Preemptive) | 4.25 | 7.75 | 4.25 | 3 | 100.0% |
| Priority (Preemptive) | 3.50 | 7.00 | 2.25 | 4 | 100.0% |
| Priority + RR (`q=2`) | 4.25 | 7.75 | 1.50 | 7 | 100.0% |

### 2. FCFS vs. SRTF Verification Workload
| Process | Arrival Time | Burst Time | Priority |
| :---: | :---: | :---: | :---: |
| `P1` | 0 | 7 | 2 |
| `P2` | 2 | 4 | 1 |
| `P3` | 4 | 1 | 3 |
| `P4` | 5 | 4 | 2 |

- **FCFS:** `P1 (0–7) | P2 (7–11) | P3 (11–12) | P4 (12–16)` → **Avg WT = 4.75**
- **SRTF:** `P1 (0–2) | P2 (2–4) | P3 (4–5) | P2 (5–7) | P4 (7–11) | P1 (11–16)` → **Avg WT = 3.00**

---

## 🏗️ High-Level Project Structure

The project follows **Separation of Concerns** by dividing models, scheduling algorithms, metric/demo services, and visualization:

```text
CPU-Scheduling-Simulator
├── Models/          # Process, ExecutionSegment, SchedulingMetrics
├── Algorithms/      # FCFS, SJF, SRTF, RoundRobin, PriorityScheduling, PriorityRoundRobin
├── Services/        # MetricsCalculator, AlgorithmComparer, ConvoyEffectDemo, StarvationAgingDemo
├── Visualization/   # GanttChart (aligned rendering & context-switch counting)
└── Program.cs       # Interactive console menu and user workflows
```

---

## 🚀 Getting Started

1. Clone the repository:
   ```bash
   git clone [https://github.com/TarekMahmoudSayed/](https://github.com/TarekMahmoudSayed/)<your-repo-name>.git
   ```
2. Open the solution (`.sln`) in **Microsoft Visual Studio**.
3. Build and run the project (`F5`).
4. Use the interactive menu to enter processes, run individual algorithms, compare all algorithms, or launch the OS demos.

---

## 📸 Screenshots

> *<img width="1920" height="1080" alt="1" src="https://github.com/user-attachments/assets/c4da1a7c-054a-4936-bc91-50996253e1e7" />
*
- **Main Menu** — `docs/main-menu.png`
- **Process Input Screen** — `docs/process-input.png`
- **Gantt Chart & Process Table (FCFS / SRTF)** — `docs/gantt-results.png`
- **Compare Mode (Table & Bar Chart)** — `docs/compare-mode.png`
- **Starvation & Aging Demo** — `docs/starvation-aging.png`
- **Convoy Effect Demo** — `docs/convoy-effect.png`

---

## 👨‍💻 Author

**Tarek Mahmoud Sayed**  
Faculty of Computers and Artificial Intelligence — Beni Suef University (FCAI-BSU)  
Course: Operating Systems — Final Project
