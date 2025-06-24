using UnityEngine;
using VRTraining.Core.Interfaces;

public class T2_PlaceCautionSign : MonoBehaviour, ITask
{
    public string TaskID => "T2_PlaceCautionSign";
    public string TaskName => "PlaceCautionSign";
    public bool IsCompleted { get; private set; }

    public string Description => "Place Caution Sign";

    public bool IsOptional => false;

    public void StartTask()
    {
        Debug.Log($"[SimpleTask] {TaskName} started");
        //Show message to grab the Caution Sign
        //Bind grabbing the Caution Sign
        // on grabbing Sign show where to place it.
        // On sign placed in correct place, complete the task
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
