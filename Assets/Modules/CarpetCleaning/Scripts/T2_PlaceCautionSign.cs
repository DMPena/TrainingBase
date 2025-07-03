using UnityEngine;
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

    public override void CompleteTask()
    {
        if (IsCompleted) return;
        base.CompleteTask();
    }

    public override void ResetTask()
    {
        base.ResetTask();
    }

    public override string GetHint() => "Try looking at the object directly.";

    public override void FailTask()
    {
        Debug.LogWarning($"[Task] {TaskName} failed.");
    }
}
