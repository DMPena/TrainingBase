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

    private Vector3 locationCorrectPlacement;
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

        // Subscribe to grab event
        var grab = cautionSign.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (grab != null)
        {
            grab.selectEntered.AddListener(OnSignGrabbed);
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
        // Highlight placement area if in training mode
        // Optionally, unsubscribe here if you only want to handle the first grab
        var grab = cautionSign.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (grab != null)
            grab.selectEntered.RemoveListener(OnSignGrabbed);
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
            StartCoroutine(CompleteAfterFeedback(feedbackManager, successMessage, 3f, true));
        }
        else
        {base.CompleteTask();}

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
}
