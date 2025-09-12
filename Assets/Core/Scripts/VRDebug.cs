using UnityEngine;
using UnityEngine.UI;

public class VRDebug : MonoBehaviour
{

    public GameObject UI;

    public GameObject UIAnchor;
    private bool UIActive;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UI.SetActive(false);
        UIActive = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
