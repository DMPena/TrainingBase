using UnityEngine;
using UnityEngine.UI;
using VRTraining.Core.Interfaces;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using TMPro;



public class SimpleFeedbackManager : MonoBehaviour, IFeedback
{
    [Header("UI Feedback")]
    [SerializeField] private TextMeshProUGUI feedbackText;
    [SerializeField] private GameObject uiPanel;

    [Header("Audio Feedback")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip successClip;
    [SerializeField] private AudioClip errorClip;
    [SerializeField] private AudioClip hintClip;

    [Header("Haptic Feedback")]
    [SerializeField] private HapticImpulsePlayer impulsePlayer;
    //To do - target interactive controller left or right or both
    // [SerializeField] private float amplitude = 1.0f;
    // [SerializeField] private float duration = 0.3f;

    public void ShowHint(string hint)
    {

        if (impulsePlayer) TriggerHaptic(0.2f, 0.1f); // Light haptic
        Debug.Log($"[HINT] {hint}");
        if (uiPanel) uiPanel.SetActive(true);
        if (feedbackText) feedbackText.text = hint;
        if (audioSource && hintClip) audioSource.PlayOneShot(hintClip);
    }

    public void ShowSuccessFeedback(string message)
    {
        if (impulsePlayer) TriggerHaptic(0.5f, 0.2f); // Softer haptic
        if(uiPanel) uiPanel.SetActive(true);
        if (feedbackText)
        {
            feedbackText.text = message;
            feedbackText.color = Color.green;
            StartCoroutine(FadeOutText());
        }
            if (audioSource && successClip) audioSource.PlayOneShot(successClip);
        Debug.Log($"[SUCCESS] {message}");
    }

    IEnumerator FadeOutText()
    {
        yield return new WaitForSeconds(2f);
        if (feedbackText) feedbackText.text = "";
        if(uiPanel) uiPanel.SetActive(false);
    }

    public void ShowErrorFeedback(string message)
    {
        if (impulsePlayer) TriggerHaptic(0.7f, 0.3f); // Intense haptic
        if (feedbackText) feedbackText.text = message;
        if (audioSource && errorClip) audioSource.PlayOneShot(errorClip);
        Debug.LogError($"[ERROR] {message}");
    }

    public void ClearFeedback()
    {
        if (feedbackText) feedbackText.text = "";
        audioSource.Stop();
    }

    void TriggerHaptic(float amplitude, float duration)
    {
        if (impulsePlayer != null)
            impulsePlayer.SendHapticImpulse(amplitude, duration);
    }
}
