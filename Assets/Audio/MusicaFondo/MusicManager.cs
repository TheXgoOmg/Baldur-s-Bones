using UnityEngine;

public class MusicManager : MonoBehaviour
{

    private AudioSource musicSource;
    
    [Header("Play")]
    [SerializeField] private MusicTrack playTrack;
    
    [Header("Catálogo")]
    [SerializeField] private MusicTrack menuMusic;
    [SerializeField] private MusicTrack gameplayMusic;
    [SerializeField] private MusicTrack marketMusic;
    [SerializeField] private MusicTrack gameOverMusic;
    
    private MusicTrack currentTrack;

    public MusicTrack MenuMusic => menuMusic;
    public MusicTrack GameplayMusic => gameplayMusic;
    public MusicTrack MarketMusic => marketMusic;
    public MusicTrack GameOverMusic => gameOverMusic;

    public static MusicManager Instance { get; private set; }

    [SerializeField] private AudioSource audioSource;
    // ... tus otras variables (MusicTrack, etc.) ...

    private void Awake()
    {
        // Si ya hay un manager, destruimos el nuevo para que no se duplique la música
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Para que no muera al cambiar de escena
    }

    private void Start()
    {
        musicSource = GetComponent<AudioSource>();
        PlayTrack(playTrack);
    }

    public void PlayTrack(MusicTrack track)
    {
        if (currentTrack == track) 
            return;

        currentTrack = track;
        Debug.Log("track: "+track);
        StartCoroutine(FadeTo(track.clip, track.volume));
        
        Debug.Log("'"+track.clip.name+"' sonando");
    }

    private System.Collections.IEnumerator FadeTo(AudioClip nextClip, float targetVolume)
    {
        while (musicSource.volume > 0.1f)
        {
            musicSource.volume -= Time.deltaTime;
            yield return null;
        }

        musicSource.clip = nextClip;
        musicSource.Play();

        // Fade in
        while (musicSource.volume < targetVolume)
        {
            musicSource.volume += Time.deltaTime;
            yield return null;
        }
    }
}