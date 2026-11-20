using TMPro;
using UnityEngine;

public class UI_HealthBar : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public PlayerMoney playerMoney;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI moneyText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        playerHealth.OnAddHealth += PlayerHealth_OnAddHealth;
        playerHealth.OnHealthInit += PlayerHealth_OnHealthInit;
        playerMoney.OnMoneyInit += PlayerMoney_OnMoneyInit;
        playerMoney.OnAddMoney += PlayerMoney_OnAddMoney;
    }

    private void PlayerMoney_OnAddMoney(int money)
    {
        moneyText.text = "Money: " + money.ToString();
    }

    private void PlayerMoney_OnMoneyInit(int money)
    {
        moneyText.text = "Money: " + money.ToString();
    }

    void Start()
    {
        
    }

    private void PlayerHealth_OnHealthInit(int health)
    {
        healthText.text = "Health: " + health.ToString();
    }

    private void PlayerHealth_OnAddHealth(int health)
    {
        healthText.text = "Health: " + health.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
