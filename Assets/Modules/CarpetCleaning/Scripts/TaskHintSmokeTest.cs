using System.Collections;
using UnityEngine;
using VRTraining.Core.Interfaces;

// Simple smoke test you can attach to a GameObject in the editor to
// verify hint behavior in Training vs Exam modes.
public class TaskHintSmokeTest : MonoBehaviour
{
    [Header("Test objects")]
    public T1_AssessSpill assessTaskPrefab; // assign prefabs or scene instances
    public T2_PlaceCautionSign signTaskPrefab;

    public SimpleTrainingModeProvider modeProvider;

    // Short delay to make test quick — you can set it in inspector to e.g. 2 seconds
    public float testHintDelay = 2f;

    private IFeedback fakeFeedback;

    IEnumerator Start()
    {
        // Create a minimal fake feedback manager that logs calls
        fakeFeedback = new ConsoleFeedback();

        // Ensure we have a mode provider
        if (modeProvider == null)
        {
            var go = new GameObject("SimpleTrainingModeProvider");
            modeProvider = go.AddComponent<SimpleTrainingModeProvider>();
        }

        // Run test in training mode then exam mode
        Debug.Log("--- Smoke test: TRAINING MODE ---");
        modeProvider.SwitchMode(ModuleType.Training);
        yield return RunTasksOnce(true);

        Debug.Log("--- Smoke test: EXAM MODE ---");
        modeProvider.SwitchMode(ModuleType.Exam);
        yield return RunTasksOnce(false);

        Debug.Log("Smoke test finished.");
    }

    IEnumerator RunTasksOnce(bool training)
    {
        // Instantiate tasks (can be prefabs or existing scene objects - we instantiate copies to be safe)
        T1_AssessSpill t1 = null;
        T2_PlaceCautionSign t2 = null;

        if (assessTaskPrefab != null) t1 = Instantiate(assessTaskPrefab);
        if (signTaskPrefab != null) t2 = Instantiate(signTaskPrefab);

        // If prefabs not provided, try to find existing in scene
        if (t1 == null)
        {
            var found = Resources.FindObjectsOfTypeAll<T1_AssessSpill>();
            if (found != null && found.Length > 0) t1 = found[0];
        }
        if (t2 == null)
        {
            var found2 = Resources.FindObjectsOfTypeAll<T2_PlaceCautionSign>();
            if (found2 != null && found2.Length > 0) t2 = found2[0];
        }

        // Configure quick test settings
        if (t1 != null)
        {
            t1.SetModeProvider(modeProvider, modeProvider);
            // override the base delay to testHintDelay via reflection (since it's protected)
            typeof(AbstractTask).GetField("hintDelay", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public).SetValue(t1, testHintDelay);
            // set a fake feedback manager if it has one
            var fbField = typeof(T1_AssessSpill).GetField("feedbackManager", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
            if (fbField != null) fbField.SetValue(t1, fakeFeedback);
        }

        if (t2 != null)
        {
            t2.SetModeProvider(modeProvider, modeProvider);
            typeof(AbstractTask).GetField("hintDelay", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public).SetValue(t2, testHintDelay);
            var fbField = typeof(T2_PlaceCautionSign).GetField("feedbackManager", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
            if (fbField != null) fbField.SetValue(t2, fakeFeedback);

            // Create a small dummy caution sign object if needed
            if (t2.cautionSign == null)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = "SmokeTest_CautionSign";
                go.transform.position = Camera.main ? Camera.main.transform.position + Camera.main.transform.forward * 2f : Vector3.forward * 2f;
                t2.cautionSign = go;
            }
        }

        // Start both tasks and wait enough time to allow hint to fire
        if (t1 != null) t1.StartTask();
        if (t2 != null) t2.StartTask();

        // Wait testHintDelay + small buffer
        yield return new WaitForSeconds(testHintDelay + 1f);

        // Clean up created objects (if we instantiated them)
        if (assessTaskPrefab != null && t1 != null) Destroy(t1.gameObject);
        if (signTaskPrefab != null && t2 != null) Destroy(t2.gameObject);

        yield return null;
    }

    // Minimal fake feedback implementation that logs ShowHint calls
    class ConsoleFeedback : IFeedback
    {
        public Coroutine ShowErrorFeedback(string message, float duration) { Debug.Log($"[FakeFeedback] Error: {message}"); return null; }
        public Coroutine ShowSuccessFeedback(string message, float duration) { Debug.Log($"[FakeFeedback] Success: {message}"); return null; }
        public void ShowHint(string message) { Debug.Log($"[FakeFeedback] Hint: {message}"); }
        public void ClearFeedback() { Debug.Log($"[FakeFeedback] Clear"); }
    }
}
