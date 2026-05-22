using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    public List<GameObject> enemiesInScreen;
    public Text coinText;
    int coins;

    public void AddCoin()
    {
        coins++;
        coinText.text = coins.ToString();
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.K))
        {
            KillEnemiesInScreen();
        }
    }

    public void KillEnemiesInScreen()
    {
        foreach(GameObject enemies in enemiesInScreen)
        {
            Destroy(enemies);
        }
    }
}
