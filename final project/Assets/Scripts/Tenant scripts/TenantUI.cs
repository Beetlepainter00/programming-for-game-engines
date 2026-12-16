
using UnityEngine;
using TMPro;

public class TenantUI : MonoBehaviour
{
    public PropertyManager propertyManager;
    public TMP_Text tenantInfoText;

    private int currentHouseIndex = 0;
    private int currentTenantIndex = 0;

    void OnEnable()
    {
        currentHouseIndex = 0;
        currentTenantIndex = 0;
        ShowTenant();
    }

    public void NextTenant()
    {
        if (propertyManager.ownedHouses.Count == 0)
            return;

        currentTenantIndex++;

        if (currentTenantIndex >= propertyManager.ownedHouses[currentHouseIndex].tenants.Count)
        {
            currentTenantIndex = 0;
            currentHouseIndex++;

            if (currentHouseIndex >= propertyManager.ownedHouses.Count)
                currentHouseIndex = 0;
        }

        ShowTenant();
    }

    public void PreviousTenant()
    {
        if (propertyManager.ownedHouses.Count == 0)
            return;

        currentTenantIndex--;

        if (currentTenantIndex < 0)
        {
            currentHouseIndex--;

            if (currentHouseIndex < 0)
                currentHouseIndex = propertyManager.ownedHouses.Count - 1;

            currentTenantIndex = propertyManager.ownedHouses[currentHouseIndex].tenants.Count - 1;
        }

        ShowTenant();
    }

    public void ShowTenant()
    {
        if (propertyManager == null || tenantInfoText == null)
            return;

        if (propertyManager.ownedHouses.Count == 0)
        {
            tenantInfoText.text = "No properties owned.";
            return;
        }

        House house = propertyManager.ownedHouses[currentHouseIndex];

        if (house.tenants.Count == 0)
        {
            tenantInfoText.text = "No tenants living here.";
            return;
        }

        Tenant tenant = house.tenants[currentTenantIndex];

        tenantInfoText.text =
            tenant.tenantName +
            "\nAge: " + tenant.age +
            "\nHappiness: " + tenant.happiness + "%" +
            "\n\nLiving Conditions" +
            "\nTemperature: " + tenant.currentTemperature + "°C" +
            "\nNoise: " + tenant.currentNoise +
            "\nRent: $" + tenant.currentRent.ToString("N0") +
            "\n\nPreferences" +
            "\nPreferred Temperature: " + tenant.preferredTemperature + "°C" +
            "\nPreferred Rent: $" + tenant.preferredRent.ToString("N0") +
            "\nNoise Tolerance: " + tenant.noiseTolerance +
            "\n\nPersonality: " + tenant.personality;
    }
}
