using System.Collections;
using UnityEngine;
using VRTraining.Core.Interfaces;

public class T1_AssessSpill : AbstractTask
{
    public override string TaskID => "spill_assess";
    public override string TaskName => "Assess Spill";
    public override string Description => "Approach and look at the spill.";
    public override bool IsOptional => false;

    [SerializeField] private SimpleFeedbackManager feedbackManager;
    [SerializeField] public GameObject spillArea;

    public override void StartTask()
    {
        StartCoroutine(CheckLineOfSight());
        if (feedbackManager != null)
            feedbackManager.ShowHint(Description);
    }

    IEnumerator CheckLineOfSight()
    {
        while (!IsCompleted)
        {
            if (PlayerLookingAt(spillArea.transform.position))
            {
                CompleteTask();
                yield break;
            }
            yield return null;
        }
    }

    bool PlayerLookingAt(Vector3 target)
    {
        var dir = Camera.main.transform.forward;
        var toTarget = (target - Camera.main.transform.position).normalized;
        return Vector3.Dot(dir, toTarget) > 0.9f;
    }

    public override void CompleteTask()
    {
        if (IsCompleted) return;
        if (feedbackManager != null)
            feedbackManager.ShowSuccessFeedback("Spill assessed successfully!");
        base.CompleteTask();
    }

    public override void ResetTask()
    {
        base.ResetTask();
    }

    public override string GetHint() => "Look directly at the spill.";

    public override void FailTask()
    {
        if (feedbackManager != null)
            feedbackManager.ShowErrorFeedback("You failed to assess the spill.");
        base.FailTask();
    }
}
