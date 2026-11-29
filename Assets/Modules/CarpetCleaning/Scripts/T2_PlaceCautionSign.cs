using UnityEngine;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit;
using VRTraining.Core.Interfaces;


public class T2_PlaceCautionSign : AbstractTask
{
    public override string TaskID => "T2_PlaceCautionSign";
    public override string TaskName => "PlaceCautionSign";
    public override string Description => "Locate and pick up the yellow caution sign so you can position it near the spill.";
    public override string GetHint() => "The caution sign should be nearby on the floor or shelf. Move closer, look directly at it and use the grab action on your controller to pick it up.";
    public override bool IsOptional => false;

    [SerializeField]
    private SimpleFeedbackManager feedbackManager;

    [SerializeField]
    public GameObject cautionSign;

    private Coroutine hintCoroutine;
    private bool isGrabbed = false;

    [SerializeField]
    private Vector3 locationCorrectPlacement;

    public bool isHoveringCorrectPlace { get; protected set; }

    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;


    protected override void Awake()
    {
        base.Awake();
        successMessage = "Sign placed successfully!";
        failMessage = "You failed to placed the Sign. Try Again.";
    }
    public override void StartTask()
    {
        base.StartTask();
        Debug.Log($"[Task] {TaskName} started");
        SetHighlightTarget(cautionSign);
        feedbackManager?.ShowHint(Description);
        if (IsTrainingMode)
        {
            SetHighlight(true, false);
            // In training mode, show the hint after a delay to guide the user if they don't act.
            if (feedbackManager != null && hintCoroutine == null)
            {
                hintCoroutine = StartHintTimer(hintDelay, () => {
                    if (State == TaskState.Running && !isGrabbed)
                        feedbackManager?.ShowHint(GetHint());
                });
            }
        }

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
    // cancel any pending hint when the user grabs the sign
    CancelHintTimer(ref hintCoroutine);
        isGrabbed = true;
        ShowVisualCue(visualCueTargetTransform, null, visualCueStartSize);
        if (grabInteractable != null)
            grabInteractable.selectEntered.RemoveListener(OnSignGrabbed);
    }

    public void OnSignReleased()
    {
        Debug.Log("OnSignReleased:");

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

                feedbackManager?.ShowHint("Try again: Place the sign closer to the marked area.");
                SetHighlight(true, false);
                // restart the grab listener and hint timer to guide the user again
                if (grabInteractable != null)
                    grabInteractable.selectEntered.AddListener(OnSignGrabbed);
                // restart hint timer if available
                CancelHintTimer(ref hintCoroutine);
                if (feedbackManager != null)
                    hintCoroutine = StartHintTimer(hintDelay, () => {
                        if (State == TaskState.Running && !isGrabbed)
                            feedbackManager?.ShowHint(GetHint());
                    });
                // Optionally, reset sign position here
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
    // cancel any pending hint as we complete
    CancelHintTimer(ref hintCoroutine);
        if (feedbackManager != null)
        {
            StartCoroutine(CompleteAfterFeedback(feedbackManager, successMessage, 3f, true));
        }
        else
        { base.CompleteTask(); }

    }

    public override void ResetTask()
    {
    // cancel any pending hint when resetting
        CancelHintTimer(ref hintCoroutine);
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
