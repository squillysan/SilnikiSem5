using UnityEngine;
using System;

public class PlayerHealth : MonoBehaviour
{
    public int maxhealth = 10;
    private int health;
    public event Action Death;
    public event Action<int> OnAddHealth;
    public event Action<int> OnHealthInit;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxhealth;
        OnHealthInit?.Invoke(health);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddHealth(int healthToAdd)
    { 
        health += healthToAdd;
        OnAddHealth?.Invoke(health);
        if (health > maxhealth)
        { 
            health = maxhealth;
        }
        else if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Death?.Invoke();

    }

}
