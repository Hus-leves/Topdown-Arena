using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class FmodSound : MonoBehaviour
{
    public EventReference swingasd;

    private void Start()
    {
        RuntimeManager.PlayOneShot(swingasd);
    }

    
}
