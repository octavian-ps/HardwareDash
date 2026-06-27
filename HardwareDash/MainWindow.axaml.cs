using Avalonia.Controls;
using Avalonia.Threading;
using System.Diagnostics;
using Avalonia.Media;
using System;
using Avalonia.Interactivity;

namespace HardwareDash;

public partial class MainWindow : Window
{
    PerformanceCounter cpuCounter = new PerformanceCounter("Processor",  "% Processor Time", "_Total");
    PerformanceCounter ramCounter = new PerformanceCounter("Memory", "% Committed Bytes In Use");
    PerformanceCounter storageCounter = new PerformanceCounter("LogicalDisk", "% Free Space", "C:");
    public MainWindow()
    {
        InitializeComponent();
        DispatcherTimer timer = new DispatcherTimer();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += Timer_Tick;
        timer.Start();
    }
    public void Timer_Tick(object sender, EventArgs e)
    {
        int Cpuusage = (int)cpuCounter.NextValue();
        int Ramusage = (int)ramCounter.NextValue();
        int StorageUsage = (int)storageCounter.NextValue();
        
        CpuText.Text = $"CPU: {Cpuusage}%";
        RamText.Text = $"RAM: {Ramusage}%";
        StorageText.Text = $"Storage: {StorageUsage}%";
        
        CpuBar.Value = Cpuusage;
        RamBar.Value = Ramusage;
        StorageBar.Value = StorageUsage;

        if (Cpuusage >= 80)
        {
            CpuWarnText.IsVisible =  true;
            CpuBar.Foreground = Brushes.Crimson;
        }
        else
        {
            CpuWarnText.IsVisible =  false;
            CpuBar.Foreground = Brushes.Green;
        }

        if (Ramusage >= 80)
        {
            RamWarnText.IsVisible =  true;
            RamBar.Foreground = Brushes.Crimson;
        }
        else
        {
            RamWarnText.IsVisible =  false;
            RamBar.Foreground = Brushes.Green;

        }
        if (StorageUsage <= 10)
        {
            StorageWarnText.IsVisible =  true;
            StorageBar.Foreground = Brushes.Crimson;
        }
        else
        {
            StorageWarnText.IsVisible =  false;
            StorageBar.Foreground = Brushes.Green;

        }
    }

    public void TaskManagerButton_Click(object sender, RoutedEventArgs e)
    {
        Process.Start(new ProcessStartInfo("taskmgr.exe")  { UseShellExecute = true });
    }
}