using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class GameMusic : MonoBehaviour
{
    [SerializeField] private StudioEventEmitter music;
    [SerializeField] private int timeAlive;

    public EventReference ambient;

    private float t;

    private void Start()
    {
        music.Play();
    }

    private void Update()
    {
        t += Time.deltaTime;
        if (t >= 1f)
        {
            t = 0f;
            timeAlive++;
            RuntimeManager.StudioSystem.setParameterByName("TimeAlive", timeAlive);
        }
    }
}
