using System;
using System.Diagnostics;

public class ExecutionTimer
{
    public static void TimeExecution(Action method, string methodName)
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        method();
        stopwatch.Stop();
        UnityEngine.Debug.Log($"{methodName} execution time: {stopwatch.ElapsedTicks * (1000000000L / Stopwatch.Frequency)} nanoseconds");
    }
}
