using UnityEngine;
using VRTraining.Core.Interfaces;

public class T3_MopSpill : AbstractTask
{
    public override string TaskID => "T3_MopSpill";
    public override string TaskName => "MopSpill";
    public override string Description => "Mop the spill";
    public override bool IsOptional => false;

    public override void StartTask()
    {
        Debug.Log($"[Task] {TaskName} started");
        // TODO: Implement mop logic here
        // Simulate auto-completion for now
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

    public override string GetHint() => "Mop the spill";

    public override void FailTask()
    {
        Debug.LogWarning($"[Task] {TaskName} failed.");
        base.FailTask();
    }
}
