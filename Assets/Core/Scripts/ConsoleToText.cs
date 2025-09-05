using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ConsoleToText : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI debugText;
    string output = "";
    string stack = "";

    [SerializeField] public int maxChars = 250;


    private void OnEnable()
    {
        Application.logMessageReceived += HandleLog;
        ClearLog();
    }

    private void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;
        Debug.Log("Log Enabled");
    }

    private void HandleLog(string condition, string stackTrace, LogType type)
    {
        output = condition + "\n" + output;
        stack = stackTrace;
        TrimOldestLines();
    }

    private void OnGUI()
    {
        debugText.text = output;
        TrimOldestLines();
    }

    private void ClearLog()
    {
        output = "";
    }

    // TODO: implement TrimOldestLines
    void TrimOldestLines()
    {
        if (string.IsNullOrEmpty(output)) return;

        // Keep removing the last (oldest) line until output length fits within maxChars.
        while (output.Length > maxChars)
        {
            int lastNewline = output.LastIndexOf('\n');
            if (lastNewline <= 0)
            {
                // No newline found or only one line exists: truncate the newest content to maxChars.
                if (output.Length > maxChars)
                    output = output.Substring(0, maxChars);
                break;
            }
            // Remove the oldest line (everything after the last newline).
            output = output.Substring(0, lastNewline);
        }

        // Update the displayed text (keep UI in sync).
        if (debugText != null)
            debugText.text = output;
    }
}
