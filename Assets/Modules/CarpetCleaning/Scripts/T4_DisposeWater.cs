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

    private Coroutine hintCoroutine;

    public override string TaskID => "T4_DisposeWater";
    public override string TaskName => "DisposeWater";
    public override string Description => "Dispose the collected water by holding the mop inside the bucket for 2 seconds.";

    public override string GetHint() => "Try again: Hold the mop fully inside the bucket for a couple of seconds until the water is disposed.";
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
        base.StartTask();
        Debug.Log($"[Task] {TaskName} started");
        SetHighlightTarget(bucket); // bucket dwell part must be split and only that Highlight 
        if (IsTrainingMode) SetHighlight(true, false);
        // show the task description at start regardless of mode
        if (feedbackManager != null)
            feedbackManager.ShowHint(Description);

        // in training mode, start a delayed hint to guide the user if they don't act
        if (IsTrainingMode && feedbackManager != null)
        {
            // do not start multiple timers
            if (hintCoroutine == null)
                hintCoroutine = StartHintTimer(hintDelay, () => {
                    if (State == TaskState.Running && !isHoveringCorrectPlace)
                        feedbackManager?.ShowHint(GetHint());
                });
        }
        bucketCollider.enabled = true;
    }

    public void OnWaterDisposed()
    {

        if (isHoveringCorrectPlace)
        {
            Debug.Log("Water disposed");
            // cancel any pending hint and clear highlight
            CancelHintTimer(ref hintCoroutine);
            SetHighlight(false, false);
            HideVisualCue();
            CompleteTask();
        }
        else
        {
            HideVisualCue();
            if (IsTrainingMode)
            {
                feedbackManager?.ShowHint(GetHint());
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
        // cancel pending hint when user is correctly hovering
        CancelHintTimer(ref hintCoroutine);
    }

    public void SetHoveringCorrectPlaceFalse()
    {
        isHoveringCorrectPlace = false;
    }

    public override void CompleteTask()
    {
        if (IsCompleted) return;
        // cancel any pending hint
        CancelHintTimer(ref hintCoroutine);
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
        Debug.LogWarning($"[Task] {TaskName} failed.");
        base.FailTask();
    }
}
