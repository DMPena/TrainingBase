using UnityEngine;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit;
using VRTraining.Core.Interfaces;
using Unity.XR.CoreUtils;

public class T3_MopSpill : AbstractTask
{
    [Header("Spill Cleaning")]
    [SerializeField] private SpillCleaner spillCleaner;
    [SerializeField] private MopCleaner mopCleaner;
    private Coroutine hintCoroutine;
    private bool cleaningCompleted = false;
    private bool mopGrabbed = false;

    public override string TaskID => "T3_MopSpill";
    public override string TaskName => "MopSpill";
    public override string Description => "Pick up the mop to clean the spill: get close and swipe until the floor looks dry.";
    public override string GetHint() => "If you're stuck, grab the mop and make sweeping motions over the spill until the floor looks dry.";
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
        base.StartTask();
        Debug.Log($"[Task] {TaskName} started");
        SetHighlightTarget(mop);
        if (IsTrainingMode) SetHighlight(true, false);
        // show description at start regardless of mode
        feedbackManager?.ShowHint(Description);
        BindGrabbingMop();

        // Start periodic hint coroutine
        if (hintCoroutine != null) StopCoroutine(hintCoroutine);
        hintCoroutine = StartCoroutine(PeriodicHintCoroutine());

        // Also start a one-shot delayed hint in training mode to guide the user if they do nothing
        if (IsTrainingMode && hintCoroutine == null)
        {
            hintCoroutine = StartHintTimer(hintDelay, () => {
                if (State == TaskState.Running && !mopGrabbed)
                    feedbackManager?.ShowHint(GetHint());
            });
        }
    }

    private void BindGrabbingMop()
    {
        // Find XRGrabInteractable, enable it if needed and bind the entered event
        grabInteractable = mop.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (grabInteractable != null)
        {
            if (!grabInteractable.enabled)
                grabInteractable.enabled = true;
            grabInteractable.selectEntered.AddListener(OnMopGrabbed);
            grabInteractable.selectExited.AddListener(OnMopReleased);
        }
        else
        {
            Debug.Log("grab is null");
        }
    }
    private void UnbindGrabbingMop()
    {
        // Find XRGrabInteractable, enable it if needed and bind the entered event
        grabInteractable = mop.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (grabInteractable != null)
        {
            if (!grabInteractable.enabled)
                grabInteractable.enabled = true;
            grabInteractable.selectEntered.RemoveListener(OnMopGrabbed);
            grabInteractable.selectExited.RemoveListener(OnMopReleased);
        }
        else
        {
            Debug.Log("grab is null");
        }
    }

    private void OnMopGrabbed(SelectEnterEventArgs args)
    {
        SetHighlight(false, false);
        // cancel any pending one-shot hint
        CancelHintTimer(ref hintCoroutine);
        mopGrabbed = true;
        feedbackManager?.ShowHint("Get close to the spill to swipe until it is clean.");
        ShowVisualCue(visualCueTargetTransform, null, visualCueStartSize);
        if (grabInteractable != null)
            grabInteractable.selectEntered.RemoveListener(OnMopGrabbed);

        // Subscribe to cleaning event
        if (mopCleaner != null)
            mopCleaner.OnSpillCleaned += OnSpillCleaned;
    }

    private void OnMopReleased(SelectExitEventArgs args)
    {
        if (IsTrainingMode)
        {
            feedbackManager?.ShowHint("Grab the mop and get close to the spill to swipe until it is clean.");
            ShowVisualCue(visualCueTargetTransform, null, visualCueStartSize);
            SetHighlight(true, false);
            if (grabInteractable != null)
                grabInteractable.selectEntered.AddListener(OnMopGrabbed);

            if (mopCleaner != null)
                mopCleaner.OnSpillCleaned -= OnSpillCleaned;
        }

    }

    private void OnSpillCleaned()
    {
        HideVisualCue();
        CompleteTask();
        if (mopCleaner != null)
            mopCleaner.OnSpillCleaned -= OnSpillCleaned;
    }

    // Coroutine for periodic hints
    private IEnumerator PeriodicHintCoroutine()
    {
        while (State == TaskState.Running && !cleaningCompleted)
        {
            yield return new WaitForSeconds(15f);
            if (cleaningCompleted) yield break;
            float cleanPercent = spillCleaner != null ? spillCleaner.GetCleanPercent() : 0f;
            if (cleanPercent <= 0.001f)
            {
                feedbackManager?.ShowHint("Get close to the spill and use the mop to swipe the spill until it is clean.");
            }
            else
            {
                int percent = Mathf.RoundToInt(cleanPercent * 100f);
                feedbackManager?.ShowHint($"Keep it up, continue cleaning, you already have cleaned {percent}%.");
            }
        }
    }

    public override void CompleteTask()
    {
        if (IsCompleted) return;
        cleaningCompleted = true;
        UnbindGrabbingMop();
        // cancel any pending hint timers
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
        base.ResetTask();
        cleaningCompleted = false;
        CancelHintTimer(ref hintCoroutine);
    }

    public override void FailTask()
    {
        Debug.LogWarning($"[Task] {TaskName} failed.");
        base.FailTask();

        // Called when the spill is fully cleaned
    }
}
