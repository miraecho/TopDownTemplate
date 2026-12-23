using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class PlayerStats : MonoBehaviour
{
    public float playerHealth = 3;
    
    public void TakeDamage(float damage) 
    {
        playerHealth -= damage;

        if (playerHealth <= 0) 
        {
            GameOver();
        }
    }

    public void HealPlayer(float heal) 
    {
        playerHealth += heal;
    }

    private void GameOver() 
    {
        //Game Over Code
    }
}
