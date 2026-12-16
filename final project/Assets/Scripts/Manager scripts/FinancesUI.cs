
using UnityEngine;
using TMPro;

public class FinancesUI : MonoBehaviour
{
    [Header("Managers")]
    public GameManager gameManager;

    [Header("Financial Text")]
    public TMP_Text rentIncomeText;
    public TMP_Text utilityExpensesText;
    public TMP_Text dailyProfitText;

    void OnEnable()
    {
        RefreshDisplay();
    }

    public void RefreshDisplay()
    {
        if (gameManager == null)
            return;

        rentIncomeText.text =
            "Rent Income: +$" +
            gameManager.lastRentCollected.ToString("N0");

        utilityExpensesText.text =
            "Utility Expenses: -$" +
            gameManager.lastUtilityExpenses.ToString("N0");

        int profit = gameManager.lastDailyProfit;

        dailyProfitText.text =
            "Daily Profit: " +
            (profit >= 0 ? "+" : "-") +
            "$" + Mathf.Abs(profit).ToString("N0");
    }
}
