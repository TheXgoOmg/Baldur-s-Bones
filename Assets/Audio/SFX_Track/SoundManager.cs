using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [Header("Player")]
    [SerializeField] public SFXTrack hitPlayer;
    [SerializeField] public SFXTrack running;
    
    [Header("Enemies")]
    [SerializeField] public SFXTrack hitEnemy;
    [SerializeField] public SFXTrack enemyDeath;
    [SerializeField] public SFXTrack screamSkeleton;
    
    [Header("Weapons")]
    [SerializeField] public SFXTrack Wand1;
    [SerializeField] public SFXTrack Wand2;
    
    [Header("Market")]
    [SerializeField] public SFXTrack failedUpgrade;
    [SerializeField] public SFXTrack successUpgrade;
}
