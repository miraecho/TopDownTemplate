using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    public float enemyHealth = 3;

    public void TakeDamage(float damage)
    {
        enemyHealth -= damage;

        if (enemyHealth <= 0)
        {
            EnemyDie();
        }
    }

    public void HealEnemy(float heal)
    {
        enemyHealth += heal;
    }

    public void EnemyDie() 
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "PlayerWeapon") 
        {
            TakeDamage(1);
        }
    }
}
