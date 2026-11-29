using System.Collections;
using UnityEngine;
using VRTraining.Core.Interfaces;

public class T1_AssessSpill : AbstractTask
{
    public override string TaskID => "spill_assess";
    public override string TaskName => "Assess Spill";
    public override string Description => "Approach the spill and look directly at it to assess the area.";
    public override string GetHint() => "The spill is on the floor near the marked area — move closer, align your view and look straight at it to confirm.";

    public override bool IsOptional => false;

    [SerializeField] private SimpleFeedbackManager feedbackManager;
    [SerializeField] public GameObject spillArea;
    [SerializeField] private float lookDistance = 5f;      // How far to check
    [SerializeField] private float lookRadius = 0.3f;      // How wide the "vision cone" is

    private bool wasHighlighted = false;
    
    private Coroutine hintCoroutine;

    protected override void Awake()
    {
        base.Awake();
        successMessage = "Spill assessed successfully!";
        failMessage = "You failed to assess the spill.";
    }

    public override void StartTask()
    {
        base.StartTask();
        SetHighlightTarget(spillArea);
        StartCoroutine(CheckLineOfSight());
        // Show the task description at the start regardless of mode.
        if (feedbackManager != null)
            feedbackManager.ShowHint(Description);
    }

    IEnumerator CheckLineOfSight()
    {
        // Debug.Log("TRAINING MODE:" + IsTrainingMode);
        // Start highlight immediately if in training mode
        if (IsTrainingMode)
        {
            // Debug.Log("start highlight");
            SetHighlight(true, false);
            wasHighlighted = true;
        }

        while (State == TaskState.Running)
        {
            bool isLooking = PlayerLookingAt(spillArea.transform.position);

            if (IsTrainingMode)
            {
                // Start/cancel a hint timer depending on whether the player is looking
                if (!isLooking && hintCoroutine == null)
                {
                    // show hint after delay, but only if still not looking when timer fires
                    hintCoroutine = StartHintTimer(hintDelay, () => {
                        if (State == TaskState.Running && !PlayerLookingAt(spillArea.transform.position))
                            feedbackManager?.ShowHint(GetHint());
                    });
                }

                if (isLooking && hintCoroutine != null)
                {
                    CancelHintTimer(ref hintCoroutine);
                }

                // Turn off highlight when player looks at the spill
                if (isLooking && wasHighlighted)
                {
                    SetHighlight(false, false);
                    wasHighlighted = false;
                }
                // Turn highlight back on if player looks away before completing
                else if (!isLooking && !wasHighlighted)
                {
                    SetHighlight(true, false);
                    wasHighlighted = true;
                }
            }
            else if (wasHighlighted)
            {
                SetHighlight(false, false);
                wasHighlighted = false;
            }

            if (isLooking)
            {
                // cancel any pending hint when they look and complete
                CancelHintTimer(ref hintCoroutine);
                CompleteTask();
                yield break;
            }
            yield return null;
        }
    }
    

    bool PlayerLookingAt(Vector3 target)
    {        
        var cam = Camera.main;
        if (cam == null) return false;

        Vector3 origin = cam.transform.position;
        Vector3 direction = cam.transform.forward;
        float maxDistance = lookDistance;

        // Visualize the spherecast in the Scene view
        // Debug.DrawRay(origin, direction * maxDistance, Color.yellow);

        // Draw circles at the start and end of the cast to represent the sphere radius
        // Vector3 end = origin + direction * maxDistance;
        // DrawCircle(origin, direction, lookRadius, Color.limeGreen);
        // DrawCircle(end, direction, lookRadius, Color.limeGreen);

        RaycastHit hit;
        if (Physics.SphereCast(origin, lookRadius, direction, out hit, maxDistance))
        {
            if (hit.collider != null && hit.collider.gameObject == spillArea)
            {
                return true;
            }
        }
        return false;
    }

    // Helper method to draw a circle in the Scene view
    void DrawCircle(Vector3 center, Vector3 normal, float radius, Color color, int segments = 20)
    {
        Vector3 up = Vector3.Slerp(normal, -normal, 0.5f).normalized;
        Vector3 forward = Vector3.Cross(normal, up).normalized * radius;
        Vector3 right = Vector3.Cross(normal, forward).normalized * radius;

        float angleStep = 360f / segments;
        Vector3 prevPoint = center + forward;
        for (int i = 1; i <= segments; i++)
        {
            float angle = angleStep * i;
            Quaternion rot = Quaternion.AngleAxis(angle, normal);
            Vector3 nextPoint = center + rot * forward;
            Debug.DrawLine(prevPoint, nextPoint, color);
            prevPoint = nextPoint;
        }
    }

    public override void CompleteTask()
    {
        SetHighlight(false, false);
        if (IsCompleted) return;
        // cancel any pending hint
        CancelHintTimer(ref hintCoroutine);
        if (feedbackManager != null)
            StartCoroutine(CompleteAfterFeedback(feedbackManager, successMessage, 3f, true));
        else
            base.CompleteTask();
    }


    public override void ResetTask()
    {
        // cancel any pending hint
        CancelHintTimer(ref hintCoroutine);
        base.ResetTask();
    }
    public override void FailTask()
    {
        SetHighlight(false, false);
        // cancel any pending hint
        CancelHintTimer(ref hintCoroutine);
        if (feedbackManager != null)
            StartCoroutine(CompleteAfterFeedback(feedbackManager, failMessage, 3f, false));
        else
            base.FailTask();
    }

}
