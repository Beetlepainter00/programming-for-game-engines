
using UnityEngine;
using TMPro;
using System.Text;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("Game Statistics")]
    public int money = 1000;
    public int day = 1;
    public int Debt = 25000;

    [Header("Financial Records")]
    public int lastRentCollected = 0;
    public int lastUtilityExpenses = 0;
    public int lastDailyProfit = 0;

    [Header("Managers")]
    public PropertyManager propertyManager;
    public UIManager uiManager;

    [Header("HUD References")]
    public TMP_Text moneyText;
    public TMP_Text dayText;
    public TMP_Text debtText;

    [Header("Daily Summary")]
    public GameObject dailySummaryScreen;
    public TMP_Text summaryTitle;
    public TMP_Text incomeText;
    public TMP_Text expensesText;
    public TMP_Text profitText;
    public TMP_Text happinessText;
    public GameObject detailsPanel;
    public TMP_Text detailsText;

    [Header("Temperature Buffer Settings")]
    [Min(0)] public int minimumTemperatureBuffer = 5;
    [Min(0)] public int maximumTemperatureBuffer = 10;

    [Header("Rent Buffer Settings")]
    [Min(0)] public int minimumRentBuffer = 50;
    [Min(0)] public int maximumRentBuffer = 150;

    [Header("Temperature Utility Costs")]
    public int averageTemperature = 21;
    [Min(1)] public int degreesPerUtilityStep = 2;
    [Min(0)] public int utilityCostPerTemperatureStep = 50;
    [Min(0)] public int maximumExtraUtilityCost = 200;

    [Header("Tenant Retention")]
    public int happinessLeaveThreshold = 20;
    public int daysBeforeTenantLeaves = 3;

    private bool gameOver = false;

    void Start()
    {
        dailySummaryScreen.SetActive(false);
        detailsPanel.SetActive(false);

        AssignTenantBuffers();
        UpdateUI();
    }

    int GetRandomBuffer(int minimum, int maximum)
    {
        minimum = Mathf.Max(0, minimum);
        maximum = Mathf.Max(0, maximum);

        if (maximum < minimum)
        {
            int temporary = minimum;
            minimum = maximum;
            maximum = temporary;
        }

        return Random.Range(minimum, maximum + 1);
    }

    // Assigns buffers to one tenant using GameManager settings.
    public void AssignTenantBuffers(Tenant tenant)
    {
        if (tenant == null)
            return;

        if (tenant.temperatureBuffer <= 0)
        {
            tenant.temperatureBuffer = GetRandomBuffer(
                minimumTemperatureBuffer,
                maximumTemperatureBuffer
            );
        }

        if (tenant.rentBuffer <= 0)
        {
            tenant.rentBuffer = GetRandomBuffer(
                minimumRentBuffer,
                maximumRentBuffer
            );
        }
    }

    // Assigns buffers to all tenants that do not already have them.
    public void AssignTenantBuffers()
    {
        if (propertyManager == null)
            return;

        foreach (House house in propertyManager.ownedHouses)
        {
            foreach (Tenant tenant in house.tenants)
            {
                AssignTenantBuffers(tenant);
            }
        }
    }

    public int CalculateExtraUtilityCost(House house)
    {
        if (house == null)
            return 0;

        int temperatureDifference = Mathf.Abs(
            house.temperature - averageTemperature
        );

        int temperatureSteps = temperatureDifference /
            Mathf.Max(1, degreesPerUtilityStep);

        int extraCost = temperatureSteps *
            utilityCostPerTemperatureStep;

        return Mathf.Min(extraCost, maximumExtraUtilityCost);
    }

    public int GetEstimatedUtilityCost(House house)
    {
        if (house == null)
            return 0;

        return house.utilityCost + CalculateExtraUtilityCost(house);
    }

    public void AdvanceDay()
    {
        if (gameOver)
            return;

        AssignTenantBuffers();

        int rentCollected = 0;
        int utilityExpenses = 0;

        int totalHappinessBefore = 0;
        int totalHappinessAfter = 0;
        int totalTenants = 0;

        StringBuilder breakdown = new StringBuilder();

        breakdown.AppendLine("INCOME");

        foreach (House house in propertyManager.ownedHouses)
        {
            breakdown.AppendLine("\n" + house.houseName);

            List<Tenant> tenantsToRemove = new List<Tenant>();

            foreach (Tenant tenant in house.tenants)
            {
                int happinessBefore = tenant.happiness;

                rentCollected += tenant.currentRent;

                int happinessChange = 0;

                // TEMPERATURE
                int temperatureDifference = Mathf.Abs(
                    tenant.currentTemperature - tenant.preferredTemperature
                );

                int temperatureOutsideBuffer = Mathf.Max(
                    0, temperatureDifference - tenant.temperatureBuffer
                );

                if (temperatureOutsideBuffer == 0)
                {
                    happinessChange += 1;
                    tenant.temperatureUncomfortableDays = 0;
                }
                else
                {
                    tenant.temperatureUncomfortableDays++;

                    if (temperatureOutsideBuffer <= 4)
                        happinessChange -= 1;
                    else if (temperatureOutsideBuffer <= 6)
                        happinessChange -= 2;
                    else if (temperatureOutsideBuffer <= 9)
                        happinessChange -= 3;
                    else
                        happinessChange -= 5;

                    happinessChange -= Mathf.Min(
                        tenant.temperatureUncomfortableDays - 1, 5
                    );
                }

                // RENT
                int rentDifference = Mathf.Abs(
                    tenant.currentRent - tenant.preferredRent
                );

                int differenceOutsideBuffer = Mathf.Max(
                    0, rentDifference - tenant.rentBuffer
                );

                if (differenceOutsideBuffer == 0)
                {
                    happinessChange += 1;
                    tenant.rentUncomfortableDays = 0;
                }
                else if (tenant.currentRent < tenant.preferredRent)
                {
                    // Cheaper rent increases happiness.
                    tenant.rentUncomfortableDays = 0;

                    if (differenceOutsideBuffer <= tenant.preferredRent * 0.1f)
                        happinessChange += 2;
                    else if (differenceOutsideBuffer <= tenant.preferredRent * 0.25f)
                        happinessChange += 3;
                    else if (differenceOutsideBuffer <= tenant.preferredRent * 0.5f)
                        happinessChange += 4;
                    else
                        happinessChange += 5;
                }
                else
                {
                    // More expensive rent decreases happiness.
                    tenant.rentUncomfortableDays++;

                    if (differenceOutsideBuffer <= tenant.preferredRent * 0.1f)
                        happinessChange -= 1;
                    else if (differenceOutsideBuffer <= tenant.preferredRent * 0.25f)
                        happinessChange -= 2;
                    else if (differenceOutsideBuffer <= tenant.preferredRent * 0.5f)
                        happinessChange -= 4;
                    else
                        happinessChange -= 5;

                    happinessChange -= Mathf.Min(
                        tenant.rentUncomfortableDays - 1, 5
                    );
                }

                // NOISE
                int noiseDifference = Mathf.Abs(
                    tenant.currentNoise - tenant.noiseTolerance
                );

                if (tenant.currentNoise <= tenant.noiseTolerance)
                {
                    happinessChange += 1;
                    tenant.noiseUncomfortableDays = 0;
                }
                else
                {
                    tenant.noiseUncomfortableDays++;

                    if (noiseDifference <= 5)
                        happinessChange -= 1;
                    else if (noiseDifference <= 15)
                        happinessChange -= 2;
                    else if (noiseDifference <= 30)
                        happinessChange -= 3;
                    else
                        happinessChange -= 5;

                    happinessChange -= Mathf.Min(
                        tenant.noiseUncomfortableDays - 1, 5
                    );
                }

                tenant.happiness = Mathf.Clamp(
                    tenant.happiness + happinessChange, 0, 100
                );

                int actualChange = tenant.happiness - happinessBefore;

                totalHappinessBefore += happinessBefore;
                totalHappinessAfter += tenant.happiness;
                totalTenants++;

                // Player-facing tenant information.
                // Buffer values remain hidden.
                breakdown.AppendLine(
                    tenant.tenantName +
                    "\n  Rent: $" + tenant.currentRent.ToString("N0") +
                    "\n  Preferred Rent: $" + tenant.preferredRent.ToString("N0") +
                    "\n  Happiness: " + happinessBefore + "% -> " +
                    tenant.happiness + "% (" +
                    (actualChange >= 0 ? "+" : "") +
                    actualChange + ")" +
                    "\n  Uncomfortable Days:" +
                    "\n    Temperature: " + tenant.temperatureUncomfortableDays +
                    "\n    Rent: " + tenant.rentUncomfortableDays +
                    "\n    Noise: " + tenant.noiseUncomfortableDays
                );

                // TENANT RETENTION
                if (tenant.happiness <= happinessLeaveThreshold)
                {
                    tenant.lowHappinessDays++;

                    if (tenant.lowHappinessDays >= daysBeforeTenantLeaves)
                    {
                        breakdown.AppendLine(
                            "\n" + tenant.tenantName +
                            " moved out due to low happiness!"
                        );

                        tenantsToRemove.Add(tenant);
                    }
                    else
                    {
                        breakdown.AppendLine(
                            tenant.tenantName +
                            " is at risk of leaving! (" +
                            (daysBeforeTenantLeaves - tenant.lowHappinessDays) +
                            " days remaining)"
                        );
                    }
                }
                else
                {
                    tenant.lowHappinessDays = 0;
                }
            }

            // REMOVE TENANTS AFTER THE LOOP
            foreach (Tenant tenant in tenantsToRemove)
            {
                house.tenants.Remove(tenant);
            }

            house.currentTenants = house.tenants.Count;

            // BASE UTILITIES AND TEMPERATURE EXTRA COST
            int extraTemperatureCost = CalculateExtraUtilityCost(house);
            int totalHouseUtilityCost = house.utilityCost + extraTemperatureCost;

            utilityExpenses += totalHouseUtilityCost;

            breakdown.AppendLine(
                "Base Utilities: -$" + house.utilityCost.ToString("N0")
            );

            breakdown.AppendLine(
                "Temperature Surcharge: -$" +
                extraTemperatureCost.ToString("N0")
            );

            breakdown.AppendLine(
                "Total Utilities: -$" +
                totalHouseUtilityCost.ToString("N0")
            );
        }

        int profit = rentCollected - utilityExpenses;

        lastRentCollected = rentCollected;
        lastUtilityExpenses = utilityExpenses;
        lastDailyProfit = profit;

        money += profit;
        day++;

        UpdateUI();

        // CHECK FOR BANKRUPTCY
        if (money <= 0)
        {
            gameOver = true;
            dailySummaryScreen.SetActive(false);
            detailsPanel.SetActive(false);

            if (uiManager != null)
                uiManager.ShowDefeat();

            return;
        }

        int averageHappinessBefore = totalTenants > 0
            ? totalHappinessBefore / totalTenants : 0;

        int averageHappinessAfter = totalTenants > 0
            ? totalHappinessAfter / totalTenants : 0;

        int averageHappinessChange =
            averageHappinessAfter - averageHappinessBefore;

        summaryTitle.text = "Day " + day + " Summary";

        incomeText.text =
            "Income: <color=#00FF00>+$" +
            rentCollected.ToString("N0") + "</color>";

        expensesText.text =
            "Expenses: <color=#FF4444>-$" +
            utilityExpenses.ToString("N0") + "</color>";

        profitText.text =
            "Net Profit: <color=" +
            (profit >= 0 ? "#00FF00" : "#FF4444") + ">" +
            (profit >= 0 ? "+" : "-") + "$" +
            Mathf.Abs(profit).ToString("N0") + "</color>";

        happinessText.text =
            "Average Happiness: " +
            averageHappinessBefore + "% -> " +
            "<color=" +
            (averageHappinessChange > 0 ? "#00FF00" :
            averageHappinessChange < 0 ? "#FF4444" : "#FFD700") + ">" +
            averageHappinessAfter + "% (" +
            (averageHappinessChange >= 0 ? "+" : "") +
            averageHappinessChange + ")" +
            "</color>";

        breakdown.AppendLine("\nTOTALS");
        breakdown.AppendLine("Income: $" + rentCollected.ToString("N0"));
        breakdown.AppendLine("Expenses: $" + utilityExpenses.ToString("N0"));
        breakdown.AppendLine("Profit: $" + profit.ToString("N0"));

        breakdown.AppendLine("\nTENANT HAPPINESS");
        breakdown.AppendLine(
            "Average: " + averageHappinessBefore + "% -> " +
            averageHappinessAfter + "%"
        );

        detailsText.text = breakdown.ToString();

        detailsPanel.SetActive(false);
        dailySummaryScreen.SetActive(true);
    }

    public void ShowDetails()
    {
        if (gameOver)
            return;

        detailsPanel.SetActive(true);
    }

    public void HideDetails()
    {
        detailsPanel.SetActive(false);
    }

    public void ContinueGame()
    {
        if (gameOver)
            return;

        dailySummaryScreen.SetActive(false);
    }

    public void UpdateUI()
    {
        moneyText.text = "Money: $" + money.ToString("N0");
        dayText.text = "Day: " + day.ToString("N0");
        debtText.text = "Current Debt: $" + Debt.ToString("N0");
    }
}
