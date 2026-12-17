using TMPro;
using UnityEngine;

public class UI_HealthBar : MonoBehaviour
{
   
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI bombText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        GameSession gameSession = GameSession.Instance;
        PlayerHealth playerHealth = gameSession.player.GetComponent<PlayerHealth>();
        PlayerMoney playerMoney = gameSession.player.GetComponent<PlayerMoney>();
        PlayerBombs playerBombs = gameSession.player.GetComponent<PlayerBombs>();
        playerHealth.OnAddHealth += PlayerHealth_OnAddHealth;
        playerHealth.OnHealthInit += PlayerHealth_OnHealthInit;
        playerMoney.OnMoneyInit += PlayerMoney_OnMoneyInit;
        playerMoney.OnAddMoney += PlayerMoney_OnAddMoney;
        playerBombs.OnAddBombs += PlayerBombs_OnAddBombs;
        playerBombs.OnBombsInit += PlayerBombs_OnBombsInit;
    }

    private void PlayerMoney_OnAddMoney(int money)
    {
        ModifyMoneyText(money);
    }

    private void ModifyMoneyText(int money)
    {
        moneyText.text = "Money: " + money.ToString();
    }

    private void PlayerMoney_OnMoneyInit(int money)
    {
        ModifyMoneyText(money);
    }

    private void PlayerHealth_OnHealthInit(int health)
    {
        ModifyHealthText(health);
    }

    private void ModifyHealthText(int health)
    {
        healthText.text = "Health: " + health.ToString();
    }

    private void PlayerHealth_OnAddHealth(int health)
    {
        ModifyHealthText(health);
    }

    private void PlayerBombs_OnAddBombs(int bombs)
    {
        ModifyBombText(bombs);
    }

    private void ModifyBombText(int bombs)
    {
        bombText.text = "Bombs: " + bombs.ToString();
    }

    private void PlayerBombs_OnBombsInit(int bombs)
    {
        ModifyBombText(bombs);
    }
}
