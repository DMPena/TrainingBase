using UnityEngine;
using VRTraining.Core.Interfaces;

public abstract class AbstractTask : MonoBehaviour, ITask
{
   public abstract string TaskID { get; }
    public abstract string TaskName { get; }
    public abstract string Description { get; }
    public abstract bool IsOptional { get; }

    public bool IsCompleted { get; protected set; }

    public event System.Action OnTaskCompleted;

    public virtual void StartTask() { }
    public virtual void CompleteTask()
    {
        IsCompleted = true;
        Debug.Log($"[Task] {TaskName} completed!");
        OnTaskCompleted?.Invoke();
    }
    public virtual void ResetTask()
    {
        IsCompleted = false;
        Debug.Log($"[Task] {TaskName} reset.");
    }
    public abstract string GetHint();
    public virtual void FailTask()
    {
        Debug.LogWarning($"[Task] {TaskName} failed.");
    }
}
