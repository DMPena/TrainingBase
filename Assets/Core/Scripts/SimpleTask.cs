using UnityEngine;
using VRTraining.Core.Interfaces;

public class SimpleTask : MonoBehaviour, ITask
{
    public string TaskID => "simple_001";
    public string TaskName => "Look at Object";
    public bool IsCompleted { get; private set; }

    public string Description => "none";

    public bool IsOptional => false;

    public void StartTask()
    {
        Debug.Log($"[SimpleTask] {TaskName} started");
        // Simulate auto-completion
        CompleteTask();
    }

    public void CompleteTask()
    {
        IsCompleted = true;
        Debug.Log($"[SimpleTask] {TaskName} completed!");
    }

    public void ResetTask()
    {
        IsCompleted = false;
        Debug.Log($"[SimpleTask] {TaskName} reset.");
    }

    public string GetHint() => "Try looking at the object directly.";

    public void FailTask()
    {
        throw new System.NotImplementedException();
    }
}
