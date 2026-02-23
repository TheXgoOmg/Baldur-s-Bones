using UnityEngine;

[CreateAssetMenu(fileName = "NewMusicTrack", menuName = "Sounds/Music Track")]
public class MusicTrack : ScriptableObject
{
    public string trackName;
    public AudioClip clip;
    public float volume = 1f;
}