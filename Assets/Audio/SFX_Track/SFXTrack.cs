using UnityEngine;

[CreateAssetMenu(fileName = "NewSFXTrack", menuName = "Sounds/SFX")]
public class SFXTrack : ScriptableObject
{
    public string trackName;
    public AudioClip clip;
    public float volume = 1f;
}