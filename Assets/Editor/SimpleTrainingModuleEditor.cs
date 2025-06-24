using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SimpleTrainingModule))]
public class SimpleTrainingModuleEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        var taskBehavioursProp = serializedObject.FindProperty("taskBehaviours");

        EditorGUILayout.PropertyField(taskBehavioursProp, true);

        // Validate each assigned MonoBehaviour
        for (int i = 0; i < taskBehavioursProp.arraySize; i++)
        {
            var element = taskBehavioursProp.GetArrayElementAtIndex(i);
            var mb = element.objectReferenceValue as MonoBehaviour;
            if (mb != null && !(mb is VRTraining.Core.Interfaces.ITask))
            {
                EditorGUILayout.HelpBox(
                    $"{mb.GetType().Name} does not implement ITask!",
                    MessageType.Error
                );
            }
        }

        serializedObject.ApplyModifiedProperties();
    }
}