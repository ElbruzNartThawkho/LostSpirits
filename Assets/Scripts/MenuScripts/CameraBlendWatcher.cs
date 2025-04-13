using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;

public class CameraBlendWatcher : MonoBehaviour
{
    public UnityEvent OnBlendComplete;

    private CinemachineBrain brain;

    private void Awake()
    {
        brain = Camera.main.GetComponent<CinemachineBrain>();
    }

    private void Update()
    {
        if (brain.IsBlending == false && !eventFired && gameObject.activeSelf)
        {
            eventFired = true;
            OnBlendComplete?.Invoke();
        }
    }

    private bool eventFired = false;

    public void ResetWatcher()
    {
        eventFired = false;
    }
}
