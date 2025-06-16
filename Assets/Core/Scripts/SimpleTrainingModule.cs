using System.Collections.Generic;
using UnityEngine;
using VRTraining.Core.Interfaces;

public class SimpleTrainingModule : MonoBehaviour, IModule
{
    [SerializeField] private List<MonoBehaviour> taskBehaviours;

    private List<ITask> tasks = new();

    public string ModuleName => "Cleaning";

    public string ModuleID => "module_001";

    public ModuleType ModuleType => ModuleType.Training;

    private void Awake()
    {
        // Cast all MonoBehaviours to ITask
        foreach (var mb in taskBehaviours)
        {
            if (mb is ITask task)
                tasks.Add(task);
        }
    }

    public List<ITask> GetAllTasks() => tasks;

    public void StartModule() => Debug.Log("Training Module Started");
    public void EndModule() => Debug.Log("Training Module Ended");
}
