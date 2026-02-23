using UnityEngine;

public class InfoEnemy : MonoBehaviour
{
    [SerializeField] private int boneRewards;

    public int BoneRewards
    {
        get => boneRewards;
        set => boneRewards = value;
    }
}
