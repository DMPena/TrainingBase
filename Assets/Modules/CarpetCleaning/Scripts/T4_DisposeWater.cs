using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using VRTraining.Core.Interfaces;

public class T4_DisposeWater : AbstractTask
{
    [Header("Dispose Water")]
    [SerializeField] private GameObject bucket;

    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    [SerializeField]
    private SimpleFeedbackManager feedbackManager;

    public override string TaskID => "T4_DisposeWater";
    public override string TaskName => "DisposeWater";
    public override string Description => "Grab the bucker and place it near the spill to dispose the water.";
    public override bool IsOptional => false;

    public bool isHoveringCorrectPlace { get; protected set; }

    protected override void Awake()
    {
        base.Awake();
        successMessage = "Water was successfully disposed!";
        failMessage = "You failed to dispose the water. Try Again.";
    }

    public override void StartTask()
    {
        Debug.Log($"[Task] {TaskName} started");
        SetHighlightTarget(bucket);
        if (IsTrainingMode) SetHighlight(true, false);
        feedbackManager?.ShowHint("Grab the bucker and place it near the spill.");
        BindGrabbingBucket();
        // TODO: Implement dispose water logic here
        // Simulate auto-completion for now
        // CompleteTask();
    }

    private void BindGrabbingBucket()
    {
        // Find XRGrabInteractable and enable it if needed
        grabInteractable = bucket.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (grabInteractable != null)
        {
            if (!grabInteractable.enabled)
                grabInteractable.enabled = true;
            grabInteractable.selectEntered.AddListener(OnBucketGrabbed);
        }
        else
        {
            Debug.Log("grab is null");
        }
    }

    private void OnBucketGrabbed(SelectEnterEventArgs arg0)
    {
        SetHighlight(false, false);
        feedbackManager?.ShowHint("Place the bucket near the spill");
        ShowVisualCue(visualCueTargetTransform, null, 1f);
        if (grabInteractable != null)
            grabInteractable.selectEntered.RemoveListener(OnBucketGrabbed);

    }

    public void OnSignReleased()
    {
        Debug.Log("OnBucketReleased:");

        if (isHoveringCorrectPlace)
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
                feedbackManager?.ShowHint("Try again: Place the bucket closer to the marked area.");
            }
            else
            {
                FailTask();
            }
        }
    }

    public void SetHoveringCorrectPlaceTrue()
    {
        isHoveringCorrectPlace = true;
    }

    public void SetHoveringCorrectPlaceFalse()
    {
        isHoveringCorrectPlace = false;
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
