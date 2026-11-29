using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VRTraining.Core.Interfaces;

/// <summary>
/// T0 - Ensure the player grabs the required toolset before proceeding.
/// Training mode: diegetic clipboard, highlights and progressive hints.
/// Exam mode: strict timing and error logging.
/// </summary>
public class T0_GrabCorrectTools : AbstractTask
{
    public override string TaskID => "T0_GrabCorrectTools";
    public override string TaskName => "Grab Required Tools";
    public override string Description => "Pick the required tools from the storage table.";
    public override bool IsOptional => false;

    [Header("Requirements")]
    [Tooltip("List of required item GameObjects (mop, bucket, sign, etc.)")]
    [SerializeField] private List<GameObject> requiredItems = new();

    [Tooltip("Parent transform that represents the toolbelt/inventory. Items parented here are considered collected.")]
    [SerializeField] private Transform toolbeltTransform;

    [Tooltip("Optional: storage area containing interactables to monitor for wrong picks")]
    [SerializeField] private Transform storageParent;

    [Header("Collection Detection")]
    [Tooltip("Distance from original storage position to consider an item picked up")]
    [SerializeField] private float pickupDistanceThreshold = 0.25f;

    // Store original positions to detect picks
    private Dictionary<GameObject, Vector3> originalPositions = new();

    [Header("UX & Timing")]
    [SerializeField] private SimpleFeedbackManager feedbackManager;
    [SerializeField] private float hintEscalationDelay = 5f; // seconds before stronger hint
    [SerializeField] private float checkInterval = 0.25f;

    // Internal state
    private HashSet<GameObject> collected = new();
    private Coroutine escalationRoutine;
    private int wrongPickCount = 0;
    private float startTime = 0f;

    protected override void Awake()
    {
        base.Awake();
        successMessage = "Tools collected. Good job!";
        failMessage = "Failed to gather required tools.";
    }

    public override void StartTask()
    {
        Debug.Log($"[Task] {TaskName} started");
        base.StartTask();
        startTime = Time.time;

        // Highlight required items in training mode
        foreach (var item in requiredItems)
        {
            if (item == null) continue;
            var h = item.GetComponent<Highlightable>();
            if (h != null && IsTrainingMode)
                h.Highlight(true, true);
            // record original positions
            if (!originalPositions.ContainsKey(item))
                originalPositions[item] = item.transform.position;
        }


        // Start monitoring collection state
        escalationRoutine = StartCoroutine(MonitorCollection());

        if (feedbackManager != null)
            feedbackManager.ShowHint(Description);
    }

    IEnumerator MonitorCollection()
    {
        // Initial gentle hint shown in StartTask
        float elapsed = 0f;

        while (State == TaskState.Running)
        {
            CheckCollectedItems();

            if (collected.Count >= requiredItems.Count)
            {
                // All items collected
                CompleteTask();
                yield break;
            }

            // Escalate hints for training mode
            if (IsTrainingMode)
            {
                elapsed += checkInterval;
                if (elapsed >= hintEscalationDelay)
                {
                    ShowEscalatedHints();
                }
            }

            yield return new WaitForSeconds(checkInterval);
        }
    }

    private void CheckCollectedItems()
    {
        collected.Clear();
        foreach (var item in requiredItems)
        {
            if (item == null) continue;

            if (IsItemCollected(item))
                collected.Add(item);
        }
    }

    private bool IsItemCollected(GameObject item)
    {
        // 1) Parented to the toolbelt transform
        if (toolbeltTransform != null && item.transform.IsChildOf(toolbeltTransform))
            return true;

        // 2) Parent changed (no longer child of storage parent)
        if (storageParent != null && !item.transform.IsChildOf(storageParent))
            return true;

        // 3) Moved away from original storage position beyond a threshold
        if (originalPositions.TryGetValue(item, out var orig))
        {
            if (Vector3.Distance(item.transform.position, orig) > pickupDistanceThreshold)
                return true;
        }

        return false;
    }

    private void ShowEscalatedHints()
    {
        // Highlight missing items more strongly and show explicit hint text
        foreach (var item in requiredItems)
        {
            if (item == null) continue;
            if (!collected.Contains(item))
            {
                var h = item.GetComponent<Highlightable>();
                if (h != null)
                    h.Highlight(true, true);
            }
            else
            {
                var h = item.GetComponent<Highlightable>();
                if (h != null)
                    h.Highlight(false, false);
            }
        }

        if (feedbackManager != null)
            feedbackManager.ShowHint("Pick the highlighted items from the storage table.");
    }
    

    public override void CompleteTask()
    {
        if (IsCompleted) return;

    // Stop escalation and clear state
    if (escalationRoutine != null) StopCoroutine(escalationRoutine);
    originalPositions.Clear();

        float totalTime = Time.time - startTime;
        Debug.Log($"[T0] Completed in {totalTime:F1}s. Wrong picks: {wrongPickCount}");

        if (feedbackManager != null)
            StartCoroutine(CompleteAfterFeedback(feedbackManager, successMessage, 2f, true));
        else
            base.CompleteTask();
    }

    public override void ResetTask()
    {
    base.ResetTask();
    collected.Clear();
    wrongPickCount = 0;
    originalPositions.Clear();
    if (escalationRoutine != null) StopCoroutine(escalationRoutine);

        // Remove highlights
        foreach (var item in requiredItems)
        {
            if (item == null) continue;
            var h = item.GetComponent<Highlightable>();
            if (h != null)
                h.Highlight(false, false);
        }
    }

    public override string GetHint()
    {
        return "Pick the mop, bucket and caution sign from the storage table.";
    }

    public override void FailTask()
    {
    if (escalationRoutine != null) StopCoroutine(escalationRoutine);
        if (feedbackManager != null)
            StartCoroutine(CompleteAfterFeedback(feedbackManager, failMessage, 2f, false));
        else
            base.FailTask();
    }
}
