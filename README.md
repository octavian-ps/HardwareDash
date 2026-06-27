# HardwareDash 🖥️

A lightweight hardware monitoring dashboard written in C# and Avalonia UI. It reads system data in real-time and provides visual warnings for system overload.

## Features
* **Real-time Tracking:** Monitors CPU usage, RAM usage, and free storage space (C: drive).
* **Dynamic Warnings:** Progress bars turn red when critical thresholds are reached (over 80% usage or under 10% free space).
* **Dark Mode:** Default dark theme for a comfortable viewing experience.
* **Quick Access:** Integrated button to directly launch the Windows Task Manager.

## Technologies Used
* C# (.NET 10)
* Avalonia UI (XAML)
* System.Diagnostics (PerformanceCounter)
