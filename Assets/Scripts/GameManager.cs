using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Text coinText;
    int coins;

    public void AddCoin()
    {
        coins++;
        coinText.text = coins.ToString();
    }
}
