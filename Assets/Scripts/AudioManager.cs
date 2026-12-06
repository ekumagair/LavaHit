using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioObject[] audioObjects;

    public static AudioManager Instance { private set; get; }

    public enum SFX
    {
        None = -1,
        StonesFalling = 0,
        ButtonMechanical = 1,
        DroppingRocks = 2,
        ImpactStone = 3,
    }

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void PlaySFX(SFX sfx)
    {
        if (sfx == SFX.None)
        {
            return;
        }

        if (Camera.main != null)
        {
            PlaySFXAtPosition(sfx, Camera.main.transform.position);
        }
        else
        {
            PlaySFXAtPosition(sfx, transform.position);
        }
    }

    public void PlaySFXAtPosition(SFX sfx, Vector3 pos)
    {
        int sfxIndex = (int)sfx;

        if (audioObjects == null || sfxIndex < 0 || sfxIndex >= audioObjects.Length || audioObjects[sfxIndex] == null)
            return;

        var sndInstance = Instantiate(audioObjects[sfxIndex]);
        sndInstance.transform.SetParent(transform);
        sndInstance.transform.position = pos;
        sndInstance.PlayAudio();
    }
}
