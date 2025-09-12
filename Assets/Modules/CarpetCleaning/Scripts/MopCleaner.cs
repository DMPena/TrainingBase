using UnityEngine;

public class MopCleaner : MonoBehaviour
{
    // Event for when the spill is fully cleaned
    public event System.Action OnSpillCleaned;
    public SpillCleaner spillCleaner;

    public LayerMask spillLayerMask;

    public void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Spill"))
        {
            // Use mop tip transform (this.transform) and layer mask for raycast-based cleaning
            spillCleaner.CleanAtMopTip(this.transform, spillLayerMask);

            float percent = spillCleaner.GetCleanPercent();
            // Debug.Log($"Cleaning... {percent:P1} clean");

            if (percent > 0.95f)
            {
                // Debug.Log("Spill is cleaned!");
                OnSpillCleaned?.Invoke();
            }
        }
    }
}