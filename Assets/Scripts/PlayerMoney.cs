using System;
using UnityEngine;

public class PlayerMoney : MonoBehaviour
{
    public int initMoney = 0;
    public int coinForhealthThreshhold = 10;
    private int money;
    private PlayerHealth pHealth;
    public event Action<int> OnAddMoney;
    public event Action<int> OnMoneyInit;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        money = initMoney;
        OnMoneyInit?.Invoke(money);
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void AddMoney(int moneyToAdd)
    {
        money += moneyToAdd;
        CheckForHeal();
        OnAddMoney?.Invoke(money);
    }

    private void CheckForHeal()
    {
        if (money >= coinForhealthThreshhold)
        {
            money = money - coinForhealthThreshhold;
            if (pHealth != null)
            {
                HealPLayerForCoins();
            }
            else if (TryGetComponent<PlayerHealth>(out PlayerHealth healthComponent))
            {
                pHealth = healthComponent;
                HealPLayerForCoins();
            }
            else
            {
                Debug.LogError("Health Component is not in the same object as Player Money");
            }
        }
    }

    private void HealPLayerForCoins()
    {
        pHealth.AddHealth(pHealth.maxhealth);
    }
}
