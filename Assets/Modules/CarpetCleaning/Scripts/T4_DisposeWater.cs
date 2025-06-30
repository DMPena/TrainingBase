using UnityEngine;
using VRTraining.Core.Interfaces;

public class T4_DisposeWater : AbstractTask
{
    public override string TaskID => "T4_DisposeWater";
    public override string TaskName => "DisposeWater";
    public override string Description => "Dispose the water.";
    public override bool IsOptional => false;

    public override void StartTask()
    {
        Debug.Log($"[Task] {TaskName} started");
        // TODO: Implement dispose water logic here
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

    public override string GetHint() => "Dispose the water";

    public override void FailTask()
    {
        Debug.LogWarning($"[Task] {TaskName} failed.");
        base.FailTask();
    }
}
