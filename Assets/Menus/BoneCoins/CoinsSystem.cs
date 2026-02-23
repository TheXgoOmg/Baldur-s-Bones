using TMPro;
using UnityEngine;

public class CoinsSystem : MonoBehaviour
{
    private int quantity;
    private TextMeshProUGUI coinsText;
    
    void Start()
    {
        quantity = PlayerPrefs.GetInt("BoneCoins", 0);
        coinsText= gameObject.GetComponentInChildren<TextMeshProUGUI>();
        coinsText.text = quantity.ToString();
    }
    
    public int Quantity
    {
        get => quantity;
        set
        {
            quantity = value;
            coinsText.text = quantity.ToString();
            PlayerPrefs.SetInt("BoneCoins", quantity);
            PlayerPrefs.Save();
        }
    }

    public void AddCoins(int add)
    {
        quantity += add;
        PlayerPrefs.SetInt("BoneCoins", PlayerPrefs.GetInt("BoneCoins") + add);
        coinsText.text = quantity.ToString();
    }

    public bool SubtractCoins(int subtract)
    {
        if (subtract <= quantity)
        {
            quantity -= subtract;
            PlayerPrefs.SetInt("BoneCoins", PlayerPrefs.GetInt("BoneCoins") - subtract);
            coinsText.text = quantity.ToString();
            return true;
        }
        else
        {
            return false;
        }
    }
}
