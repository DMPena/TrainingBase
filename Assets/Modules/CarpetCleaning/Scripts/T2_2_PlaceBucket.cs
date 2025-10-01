using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using VRTraining.Core.Interfaces;

public class T2_2_PlaceBucket : AbstractTask
{
    public override string TaskID => "T2_2_PlaceBucket";
    public override string TaskName => "PlaceBucket";
    public override string Description => "Grab the bucker and place it near the spill to dispose the water.";
    public override bool IsOptional => false;
    public bool isHoveringCorrectPlace { get; protected set; }

    [Header("Place Bucket")]
    [SerializeField] private GameObject bucket;

    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    [SerializeField]
    private SimpleFeedbackManager feedbackManager;

    public override string GetHint() => "Grab the bucket";
    protected override void Awake()
    {
        base.Awake();
        successMessage = "Bucket was successfully placed!";
        failMessage = "You failed to place the bucket. Try Again.";
    }

    public override void StartTask()
    {
        Debug.Log($"[Task] {TaskName} started");
        SetHighlightTarget(bucket);
        if (IsTrainingMode) SetHighlight(true, false);
        feedbackManager?.ShowHint("Grab the bucker and place it near the spill.");
        BindGrabbingBucket();
    }

    private void BindGrabbingBucket()
    {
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
        ShowVisualCue(visualCueTargetTransform, null, visualCueStartSize);
        if (grabInteractable != null)
            grabInteractable.selectEntered.RemoveListener(OnBucketGrabbed);

    }

    public void OnObjectReleased()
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
            if (IsTrainingMode)
            {
                feedbackManager?.ShowHint("Try again: Place the bucket closer to the marked area.");
                SetHighlight(true, false);
                if (grabInteractable != null)
                grabInteractable.selectEntered.AddListener(OnBucketGrabbed);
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
        if (feedbackManager != null)
        {
            StartCoroutine(CompleteAfterFeedback(feedbackManager, successMessage, 3f, true));
        }
        else
        { base.CompleteTask(); }
    }

    public override void ResetTask()
    {
        base.ResetTask();
    }

    public override void FailTask()
    {
        SetHighlight(false, false);
        if (feedbackManager != null)
            StartCoroutine(CompleteAfterFeedback(feedbackManager, failMessage, 3f, false));
        else
            base.FailTask();
    }
}
