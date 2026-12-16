
using UnityEngine;
using TMPro;

public class DebtPaymentUI : MonoBehaviour
{
    [Header("Managers")]
    public GameManager gameManager;
    public UIManager uiManager;

    [Header("UI References")]
    public TMP_InputField paymentInput;
    public TMP_Text statusText;

    void OnEnable()
    {
        if (statusText != null)
            statusText.text = "";
    }

    public void PayDebt()
    {
        if (gameManager == null || paymentInput == null || statusText == null)
            return;

        int payment;

        if (!int.TryParse(paymentInput.text, out payment))
        {
            statusText.text = "Enter a valid payment amount.";
            return;
        }

        if (payment <= 0)
        {
            statusText.text = "Payment must be greater than zero.";
            return;
        }

        if (gameManager.Debt <= 0)
        {
            statusText.text = "Your debt is already paid off!";
            return;
        }

        if (payment > gameManager.money)
        {
            statusText.text = "You don't have enough money!";
            return;
        }

        if (payment > gameManager.Debt)
        {
            statusText.text =
                "You only owe $" +
                gameManager.Debt.ToString("N0") + ".";
            return;
        }

        gameManager.money -= payment;
        gameManager.Debt -= payment;

        gameManager.UpdateUI();

        paymentInput.text = "";

        if (gameManager.Debt <= 0)
        {
            if (uiManager != null)
                uiManager.ShowVictory();
            else
                statusText.text = "Debt fully paid! You're free!";
        }
        else
        {
            statusText.text =
                "Payment successful! $" +
                payment.ToString("N0") +
                " paid toward your debt.";
        }
    }
}
