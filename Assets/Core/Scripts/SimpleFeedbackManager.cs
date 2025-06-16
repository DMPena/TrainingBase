using UnityEngine;
using VRTraining.Core.Interfaces;

public class SimpleFeedbackManager : MonoBehaviour, IFeedback
{
    public void ShowHint(string hint)
    {
        Debug.Log($"[HINT] {hint}");
        // TODO: Show UI text popup, play audio, etc.
    }

    public void ShowSuccessFeedback(string message)
    {
        Debug.Log($"[SUCCESS] {message}");
        // TODO: Green glow, sound, etc.
    }

    public void ShowErrorFeedback(string message)
    {
        Debug.LogError($"[ERROR] {message}");
        // TODO: Red flash, buzzer sound, etc.
    }

    public void ClearFeedback()
    {
        throw new System.NotImplementedException();
    }
}
