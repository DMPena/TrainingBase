using UnityEngine;
using VRTraining.Core.Interfaces;

public class T2_PlaceCautionSign : AbstractTask
{
    public override string TaskID => "T2_PlaceCautionSign";
    public override string TaskName => "PlaceCautionSign";
    public override string Description => "Find and grab the Caution Sign.";
    public override bool IsOptional => false;

    public override void StartTask()
    {
        Debug.Log($"[Task] {TaskName} started");
        // Show message to grab the Caution Sign
        // Bind grabbing the Caution Sign
        // On grabbing Sign show where to place it.
        // On sign placed in correct place, complete the task
        // Simulate auto-completion
        CompleteTask();
    }

    public override void CompleteTask()
    {
        if (IsCompleted) return;
        base.CompleteTask();
    }

    public override void ResetTask()
    {
        base.ResetTask();
    }

    public override string GetHint() => "Try looking at the object directly.";

    public override void FailTask()
    {
        Debug.LogWarning($"[Task] {TaskName} failed.");
    }
}
