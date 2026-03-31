using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform healthBar;
    public int health = 50;

    
    public void TakeDamage(int damage)
    {
        
        health -= damage;

        health = Mathf.Clamp(health, 0, 100);
        healthBar.localScale = new Vector3(health /50f,healthBar.localScale.y, 1);

        print("Enemy took " + damage + " damage. Remaining health: " + health);
        if (health <= 0)
        {
            //TODO: Add death animation, sound effects, etc.
            //TODO: Drop loot, give player experience points, etc.
            Destroy(gameObject);
        }
    }

    public bool isDead()
    {
        return health <= 0;
    }
}
