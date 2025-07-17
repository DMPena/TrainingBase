using UnityEngine;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit;
using VRTraining.Core.Interfaces;


public class T2_PlaceCautionSign : AbstractTask
{
    public override string TaskID => "T2_PlaceCautionSign";
    public override string TaskName => "PlaceCautionSign";
    public override string Description => "Find and grab the Caution Sign.";
    public override bool IsOptional => false;

    [SerializeField]
    private SimpleFeedbackManager feedbackManager;

    [SerializeField]
    public GameObject cautionSign;
    

    [SerializeField]
    private Vector3 locationCorrectPlacement;

    [SerializeField] private GameObject placementTarget; // Assign visual cue or spill area
    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    protected override void Awake()
    {
        base.Awake();
        successMessage = "Sign placed successfully!";
        failMessage = "You failed to placed the Sign. Try Again.";
    }
    public override void StartTask()
    {
        Debug.Log($"[Task] {TaskName} started");
        SetHighlightTarget(cautionSign);
        if (IsTrainingMode) SetHighlight(true, false);
        feedbackManager?.ShowHint("Grab the caution sign.");

        // Find XRGrabInteractable and enable it if needed
        grabInteractable = cautionSign.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (grabInteractable != null)
        {
            if (!grabInteractable.enabled)
                grabInteractable.enabled = true;
            grabInteractable.selectEntered.AddListener(OnSignGrabbed);
        }
        else
        {
            Debug.Log("grab is null");
        }
    }

    private void OnSignGrabbed(SelectEnterEventArgs args)
    {
        SetHighlight(false, false);
        feedbackManager?.ShowHint("Place the sign in the marked area.");
        ShowVisualCue(visualCueTargetTransform, null, 1f);
        if (grabInteractable != null)
            grabInteractable.selectEntered.RemoveListener(OnSignGrabbed);
    }

    public void OnSignPlaced()
    {
        SetHighlight(false, false);
        CompleteTask();
    }

    private IEnumerator CompleteAfterFeedback()
    {
        // Show feedback and wait for it to finish
        Coroutine feedbackRoutine = feedbackManager.ShowSuccessFeedback("Sign placed successfully!", 3f);
        if (feedbackRoutine != null)
            yield return feedbackRoutine;
        base.CompleteTask();
    }


    public override void CompleteTask()
    {
        if (IsCompleted) return;
        if (feedbackManager != null)
        {
            if (grabInteractable != null)
            grabInteractable.enabled = false;
            StartCoroutine(CompleteAfterFeedback(feedbackManager, successMessage, 3f, true)); 
        }
        else
        { base.CompleteTask(); }

    }

    public override void ResetTask()
    {
        base.ResetTask();
    }

    public override string GetHint() => "Try looking at the object directly.";

    public override void FailTask()
    {
        SetHighlight(false, false);
        if (feedbackManager != null)
            StartCoroutine(CompleteAfterFeedback(feedbackManager, failMessage, 3f, false));
        else
            base.FailTask();
    }

    public void OnSignReleased()
    {
        Debug.Log("OnSignReleased:");
        float maxDistance = visualCue != null ? visualCueStartSize : 1f; // fallback
        Vector3 targetPos = placementTarget != null ? placementTarget.transform.position : visualCueTargetTransform.position;
        float distance = Vector3.Distance(grabInteractable.transform.position, targetPos);

        if (distance <= maxDistance)
        {
            Debug.Log("allowed distance placed:");
            HideVisualCue();
            CompleteTask();
        }
        else
        {
            Debug.LogWarning("NOT allowed distance placed:");
            HideVisualCue();
            if (IsTrainingMode)
            {
                feedbackManager?.ShowHint("Try again: Place the sign closer to the marked area.");
                // Optionally, reset sign position here
            }
            else
            {
                FailTask();
            }
        }
    }
}
