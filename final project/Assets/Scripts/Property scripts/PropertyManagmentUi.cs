
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PropertyManagementUI : MonoBehaviour
{
    [Header("Managers")]
    public PropertyManager propertyManager;
    public GameManager gameManager;

    [Header("Screens")]
    public GameObject managePropertyScreen;

    [Header("Text References")]
    public TMP_Text propertyInfoText;
    public TMP_Text propertyTenantsText;
    public TMP_Text propertyStatusText;
    public TMP_Text managedPropertyInfoText;
    public TMP_Text temperatureText;
    public TMP_Text noiseText;

    [Header("Buttons")]
    public Button previousPropertyButton;
    public Button nextPropertyButton;

    private int currentPropertyIndex = 0;

    void OnEnable()
    {
        RefreshDisplay();
    }

    void Start()
    {
        if (managePropertyScreen != null)
            managePropertyScreen.SetActive(false);
    }

    public void PreviousProperty()
    {
        if (propertyManager == null || propertyManager.ownedHouses.Count == 0)
            return;

        currentPropertyIndex--;

        if (currentPropertyIndex < 0)
            currentPropertyIndex = propertyManager.ownedHouses.Count - 1;

        if (propertyStatusText != null)
            propertyStatusText.text = "";

        RefreshDisplay();
    }

    public void NextProperty()
    {
        if (propertyManager == null || propertyManager.ownedHouses.Count == 0)
            return;

        currentPropertyIndex++;

        if (currentPropertyIndex >= propertyManager.ownedHouses.Count)
            currentPropertyIndex = 0;

        if (propertyStatusText != null)
            propertyStatusText.text = "";

        RefreshDisplay();
    }

    public void ManageSelectedProperty()
    {
        if (propertyManager == null || propertyManager.ownedHouses.Count == 0)
            return;

        managePropertyScreen.SetActive(true);
        RefreshManagedProperty();
    }

    public void BackToProperties()
    {
        managePropertyScreen.SetActive(false);
        RefreshDisplay();
    }

    public void IncreaseTemperature()
    {
        House house = GetSelectedHouse();
        if (house == null) return;

        house.temperature++;
        UpdateTenantConditions(house);
        RefreshManagedProperty();
        RefreshDisplay();
    }

    public void DecreaseTemperature()
    {
        House house = GetSelectedHouse();
        if (house == null) return;

        house.temperature--;
        UpdateTenantConditions(house);
        RefreshManagedProperty();
        RefreshDisplay();
    }

    private House GetSelectedHouse()
    {
        if (propertyManager == null || propertyManager.ownedHouses.Count == 0)
            return null;

        currentPropertyIndex = Mathf.Clamp(
            currentPropertyIndex,
            0,
            propertyManager.ownedHouses.Count - 1
        );

        return propertyManager.ownedHouses[currentPropertyIndex];
    }

    private void UpdateTenantConditions(House house)
    {
        foreach (Tenant tenant in house.tenants)
        {
            tenant.currentTemperature = house.temperature;
        }
    }

    private int GetExtraUtilityCost(House house)
    {
        if (gameManager == null)
            return 0;

        int temperatureDifference = Mathf.Abs(
            house.temperature - gameManager.averageTemperature
        );

        int temperatureSteps = temperatureDifference /
            Mathf.Max(1, gameManager.degreesPerUtilityStep);

        int extraCost = temperatureSteps *
            gameManager.utilityCostPerTemperatureStep;

        return Mathf.Min(
            extraCost,
            gameManager.maximumExtraUtilityCost
        );
    }

    private string GetUtilityCostText(House house)
    {
        int extraCost = GetExtraUtilityCost(house);
        int totalCost = house.utilityCost + extraCost;

        return
            "\nBase Utility Cost: $" + house.utilityCost.ToString("N0") +
            "\nTemperature Surcharge: $" + extraCost.ToString("N0") +
            "\nEstimated Total Daily Utilities: $" + totalCost.ToString("N0");
    }

    private void RefreshManagedProperty()
    {
        House house = GetSelectedHouse();
        if (house == null) return;

        managedPropertyInfoText.text =
            house.houseName +
            "\n\nPurchase Price: $" + house.purchasePrice.ToString("N0") +
            "\nArea: " + house.areaType +
            "\nTenants: " + house.tenants.Count +
            " / " + house.maximumTenants +
            GetUtilityCostText(house);

        temperatureText.text = "Temperature: " + house.temperature + "°C";
        noiseText.text = "Noise Level: " + house.noiseLevel;
    }

    public void RefreshDisplay()
    {
        if (propertyManager == null)
            return;

        if (propertyManager.ownedHouses.Count == 0)
        {
            propertyInfoText.text = "You don't own any properties yet.";
            propertyTenantsText.text = "No tenants.";
            previousPropertyButton.interactable = false;
            nextPropertyButton.interactable = false;
            return;
        }

        currentPropertyIndex = Mathf.Clamp(
            currentPropertyIndex,
            0,
            propertyManager.ownedHouses.Count - 1
        );

        House house = propertyManager.ownedHouses[currentPropertyIndex];

        propertyInfoText.text =
            house.houseName +
            "\n\nProperty " + (currentPropertyIndex + 1) +
            " of " + propertyManager.ownedHouses.Count +
            "\n\nPURCHASE INFORMATION" +
            "\nPurchase Price: $" + house.purchasePrice.ToString("N0") +
            "\nArea: " + house.areaType +
            "\n\nPROPERTY CONDITIONS" +
            "\nTemperature: " + house.temperature + "°C" +
            "\nNoise Level: " + house.noiseLevel +
            "\n\nOCCUPANCY" +
            "\nTenants: " + house.tenants.Count +
            " / " + house.maximumTenants +
            "\nIllegal Suite: " +
            (house.hasIllegalSuite ? "Yes" : "No") +
            "\n\nFINANCES" +
            GetUtilityCostText(house);

        if (house.tenants.Count == 0)
        {
            propertyTenantsText.text = "No tenants currently living here.";
        }
        else
        {
            propertyTenantsText.text = "CURRENT TENANTS\n";

            foreach (Tenant tenant in house.tenants)
            {
                propertyTenantsText.text +=
                    "\n" + tenant.tenantName +
                    " - Happiness: " + tenant.happiness + "%";
            }
        }

        previousPropertyButton.interactable =
            propertyManager.ownedHouses.Count > 1;

        nextPropertyButton.interactable =
            propertyManager.ownedHouses.Count > 1;
    }
}
