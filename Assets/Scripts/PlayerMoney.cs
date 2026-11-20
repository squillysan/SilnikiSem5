using System;
using UnityEngine;

public class PlayerMoney : MonoBehaviour
{
    public int initMoney = 0;
    private int money;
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
        OnAddMoney?.Invoke(money);
    }

}
