using UnityEngine;

public class DisposeZone : MonoBehaviour
{
    [Tooltip("Tag or component name used on mop tip (default: MopTip)")]
    [SerializeField] private string mopTag = "MopTip";

    [Tooltip("Optional: reference to T4 task to notify")]
    [SerializeField] private T4_DisposeWater taskToNotify;

    [Tooltip("How long the mop must remain inside (seconds). Set 0 for immediate.")]
    [SerializeField] private float requiredDwellTime = 0f;

    private float dwellTimer = 0f;
    private bool mopInside = false;

    private void Reset()
    {
        // ensure the collider on this GameObject is a trigger for correct behavior
        var c = GetComponent<Collider>();
        if (c != null) c.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsMopTip(other)) return;
        mopInside = true;
        dwellTimer = 0f;

        if (requiredDwellTime <= 0f)
        {
            NotifyEntered();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsMopTip(other)) return;
        mopInside = false;
        dwellTimer = 0f;
        NotifyExited();
    }

    private void Update()
    {
        if (!mopInside || requiredDwellTime <= 0f) return;
        dwellTimer += Time.deltaTime;
        if (dwellTimer >= requiredDwellTime)
        {
            NotifyEntered();
            // prevent repeated notifications
            requiredDwellTime = 0f;
        }
    }

    private bool IsMopTip(Collider other)
    {
        if (!string.IsNullOrEmpty(mopTag))
            return other.CompareTag(mopTag);
        // fallback: detect by component
        return other.GetComponent<MopCleaner>() != null;
    }

    private void NotifyEntered()
    {
        if (taskToNotify != null)
        {
            taskToNotify.SetHoveringCorrectPlaceTrue();
            taskToNotify.OnWaterDisposed();
        }
    }

    private void NotifyExited()
    {
        if (taskToNotify != null) taskToNotify.SetHoveringCorrectPlaceFalse();
    }
}
