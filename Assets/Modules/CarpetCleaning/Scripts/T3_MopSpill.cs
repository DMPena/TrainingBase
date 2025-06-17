using System.Collections;
using System.Numerics;
using UnityEngine;
using VRTraining.Core.Interfaces;
using Vector3 = UnityEngine.Vector3;

public class T3_MopSpill : MonoBehaviour, ITask
{
    public string TaskID => "T3_MopSpill";
    public string TaskName => "MopSpill";
    public string Description => "Mop the spill";
    public bool IsCompleted { get; private set; }

    public bool IsOptional => false;

    // public void StartTask() => StartCoroutine();

    public void CompleteTask() { IsCompleted = true; Debug.Log("Spill assessed."); }
    public void ResetTask() => IsCompleted = false;
    public string GetHint() => "Look directly at the spill.";

    public void FailTask()
    {
        throw new System.NotImplementedException();
    }

    public void StartTask()
    {
        throw new System.NotImplementedException();
    }
}
