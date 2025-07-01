using UnityEngine;
using VRTraining.Core.Interfaces;

public abstract class AbstractTask : MonoBehaviour, ITask
{
   public abstract string TaskID { get; }
    public abstract string TaskName { get; }
    public abstract string Description { get; }
    public abstract bool IsOptional { get; }

    public bool IsCompleted { get; protected set; }

    public event System.Action OnTaskCompleted;

    public virtual void StartTask() { }
    public virtual void CompleteTask()
    {
        IsCompleted = true;
        Debug.Log($"[Task] {TaskName} completed!");
        OnTaskCompleted?.Invoke();
    }
    public virtual void ResetTask()
    {
        IsCompleted = false;
        Debug.Log($"[Task] {TaskName} reset.");
    }
    public abstract string GetHint();
    public virtual void FailTask()
    {
        Debug.LogWarning($"[Task] {TaskName} failed.");
    }

    protected Highlightable highlightTarget;

    protected virtual void SetHighlightTarget(GameObject target)
    {
        highlightTarget = target ? target.GetComponent<Highlightable>() : null;
    }

    protected void SetHighlight(bool value, bool useOutlineOnly)
    {
        if (highlightTarget != null)
            highlightTarget.Highlight(value);
            highlightTarget.SetUseOutlineOnly(useOutlineOnly);
            
    }
    [SerializeField] protected MonoBehaviour modeProviderSource;
    protected ITrainingModeProvider modeProvider;

    protected virtual void Awake()
    {
        if (modeProviderSource != null)
            modeProvider = modeProviderSource as ITrainingModeProvider;
    }

    protected bool IsTrainingMode => modeProvider != null && modeProvider.CurrentMode == ModuleType.Training;
}
