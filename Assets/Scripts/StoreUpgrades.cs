using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoreUpgrades : MonoBehaviour
{
    [Header("Components")]
    public TMP_Text priceText;
    public TMP_Text incomeInfoText;
    public Button button;

    [Header("Generator values")]
    public int startPrice =15;
    public float upgradePriceMultiplier;
    public float cookiesPerUpgrade;

    [Header("Managers")]
    public GameManager gameManager;

    int level = 0;

    private void Start()
    {
        UpdateUI();
    }

    public void ClickAction()
    {
        int price = CalculatedPrice();
        bool purchaseSuccess = gameManager.PurchaseAction(price);
        if (purchaseSuccess)
        {
            level++;
            UpdateUI();
        }
    }

    public void UpdateUI()
    {
        priceText.text = CalculatedPrice().ToString();
        incomeInfoText.text = level.ToString() + " x " + cookiesPerUpgrade + "/s";
        bool canAfford = gameManager.count >= CalculatedPrice();
        button.interactable = canAfford;
    }

    int CalculatedPrice()
    {
        int prince = Mathf.RoundToInt(startPrice * Mathf.Pow(upgradePriceMultiplier, level));
        return prince;
    }
    public float CalculateIncomePerSecond()
    {
        return cookiesPerUpgrade * level;
    }

}
