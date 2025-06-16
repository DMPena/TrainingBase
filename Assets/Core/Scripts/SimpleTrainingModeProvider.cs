using UnityEngine;
using VRTraining.Core.Interfaces;

public class SimpleTrainingModeProvider : MonoBehaviour, ITrainingModeProvider
{
    [SerializeField] private ModuleType currentMode = ModuleType.Training;

    public bool AllowRetry => currentMode == ModuleType.Training;
    public bool ShowHints => currentMode == ModuleType.Training;
    public bool ProvideImmediateFeedback => currentMode == ModuleType.Training;
    public ModuleType CurrentMode => currentMode;

    public bool IsInTrainingMode() => currentMode == ModuleType.Training;

    public void SwitchMode(ModuleType newMode)
    {
        currentMode = newMode;
        Debug.Log($"[TrainingModeProvider] Switched to {newMode}");
    }

    public void ToggleMode()
    {
        SwitchMode(currentMode == ModuleType.Training ? ModuleType.Exam : ModuleType.Training);
    }

}
