using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using VRTraining.Core.Interfaces;

public class T4_DisposeWater : AbstractTask
{
    [Header("Dispose Water")]
    [SerializeField] private GameObject bucket;
    [SerializeField] private Collider mop;
    [SerializeField] private Collider bucketCollider;

    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    [SerializeField]
    private SimpleFeedbackManager feedbackManager;

    public override string TaskID => "T4_DisposeWater";
    public override string TaskName => "DisposeWater";
    public override string Description => "Hold the mop in the bucket for 2 seconds to dispose the water.";
    public override bool IsOptional => false;

    public bool isHoveringCorrectPlace { get; protected set; }

    protected override void Awake()
    {
        base.Awake();
        successMessage = "Water was successfully disposed!";
        failMessage = "You failed to dispose the water. Try Again.";
        bucketCollider.enabled = false;
    }

    public override void StartTask()
    {
        Debug.Log($"[Task] {TaskName} started");
        SetHighlightTarget(bucket); // bucket dwell part must be split and only that Highlight 
        if (IsTrainingMode) SetHighlight(true, false);
        feedbackManager?.ShowHint("Hold the mop in the bucket for 2 seconds to dispose the water.");
        bucketCollider.enabled = true;
    }

    public void OnWaterDisposed()
    {

        if (isHoveringCorrectPlace)
        {
            Debug.Log("Water disposed");
            SetHighlight(false, false);
            HideVisualCue();
            CompleteTask();
        }
        else
        {
            HideVisualCue();
            if (IsTrainingMode)
            {
                feedbackManager?.ShowHint("Try again: Hold the mop in the bucket for 2 seconds to dispose the water.");
            }
            else
            {
                // consider how to handle failling the task of dispose water, maybe if user drops the mop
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
