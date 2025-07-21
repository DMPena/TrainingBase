using UnityEngine;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit;
using VRTraining.Core.Interfaces;

public class T3_MopSpill : AbstractTask
{
    public override string TaskID => "T3_MopSpill";
    public override string TaskName => "MopSpill";
    public override string Description => "Mop the spill";
    public override bool IsOptional => false;

    [SerializeField]
    private SimpleFeedbackManager feedbackManager;

    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    [SerializeField]
    public GameObject mop;

        protected override void Awake()
    {
        base.Awake();
        successMessage = "Spill was successfully clean!";
        failMessage = "You failed clean the spill. Try Again.";
    }
    public override void StartTask()
    {
        Debug.Log($"[Task] {TaskName} started");
        SetHighlightTarget(mop);
        if (IsTrainingMode) SetHighlight(true, false);
        feedbackManager?.ShowHint("Grab the mop.");

        // Find XRGrabInteractable and enable it if needed
        grabInteractable = mop.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (grabInteractable != null)
        {
            if (!grabInteractable.enabled)
                grabInteractable.enabled = true;
            grabInteractable.selectEntered.AddListener(OnMopGrabbed);
        }
        else
        {
            Debug.Log("grab is null");
        }
    }

    private void OnMopGrabbed(SelectEnterEventArgs args)
    {
        SetHighlight(false, false);
        feedbackManager?.ShowHint("Get close to the spill and use the mop to swipe the spill until it is clean.");
        ShowVisualCue(visualCueTargetTransform, null, 1f);
        if (grabInteractable != null)
            grabInteractable.selectEntered.RemoveListener(OnMopGrabbed);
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

    public override string GetHint() => "Mop the spill";

    public override void FailTask()
    {
        Debug.LogWarning($"[Task] {TaskName} failed.");
        base.FailTask();
    }
}
