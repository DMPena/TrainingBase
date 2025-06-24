using System.Collections;
using System.Numerics;
using UnityEngine;
using VRTraining.Core.Interfaces;
using Vector3 = UnityEngine.Vector3;

public class T1_AssessSpill : MonoBehaviour, ITask
{
    public string TaskID => "spill_assess";
    public string TaskName => "Assess Spill";
    public string Description => "Approach and look at the spill.";
    public bool IsCompleted { get; private set; }

    public bool IsOptional => false;

    [SerializeField] private SimpleFeedbackManager feedbackManager;

    public void StartTask()
    {
        StartCoroutine(CheckLineOfSight());
        if (feedbackManager != null)
            feedbackManager.ShowHint(GetHint());
    }

    IEnumerator CheckLineOfSight()
    {
        while (!IsCompleted)
        {
            if (PlayerLookingAt(transform.position))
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

    public void CompleteTask()
    {
        IsCompleted = true;
        Debug.Log("Spill assessed.");
        if (feedbackManager != null)
        {
            feedbackManager.ShowSuccessFeedback("Spill assessed successfully!");
        }

    }
    public void ResetTask() => IsCompleted = false;
    public string GetHint() => "Look directly at the spill.";

    public void FailTask()
    {
         if (feedbackManager != null)
            feedbackManager.ShowErrorFeedback("You failed to assess the spill.");
    }
}
