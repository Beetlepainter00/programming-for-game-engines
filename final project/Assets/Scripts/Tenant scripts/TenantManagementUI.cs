
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TenantManagementUI : MonoBehaviour
{
    [Header("Managers")]
    public PropertyManager propertyManager;

    [Header("Text References")]
    public TMP_Text houseInfoText;
    public TMP_Text tenantInfoText;
    public TMP_Text statusText;

    [Header("Buttons")]
    public Button previousHouseButton;
    public Button nextHouseButton;
    public Button previousTenantButton;
    public Button nextTenantButton;
    public Button addTenantButton;
    public Button removeTenantButton;
    public Button increaseRentButton;
    public Button decreaseRentButton;

    [Header("Rent Settings")]
    public int rentChangeAmount = 50;

    private int currentHouseIndex = 0;
    private int currentTenantIndex = 0;

    void OnEnable()
    {
        currentHouseIndex = 0;
        currentTenantIndex = 0;
        RefreshDisplay();
    }

    public void PreviousHouse()
    {
        if (propertyManager == null ||
            propertyManager.ownedHouses.Count == 0)
            return;

        currentHouseIndex--;

        if (currentHouseIndex < 0)
            currentHouseIndex = propertyManager.ownedHouses.Count - 1;

        currentTenantIndex = 0;

        if (statusText != null)
            statusText.text = "";

        RefreshDisplay();
    }

    public void NextHouse()
    {
        if (propertyManager == null ||
            propertyManager.ownedHouses.Count == 0)
            return;

        currentHouseIndex++;

        if (currentHouseIndex >= propertyManager.ownedHouses.Count)
            currentHouseIndex = 0;

        currentTenantIndex = 0;

        if (statusText != null)
            statusText.text = "";

        RefreshDisplay();
    }

    public void PreviousTenant()
    {
        House house = GetSelectedHouse();

        if (house == null || house.tenants.Count == 0)
            return;

        currentTenantIndex--;

        if (currentTenantIndex < 0)
            currentTenantIndex = house.tenants.Count - 1;

        RefreshDisplay();
    }

    public void NextTenant()
    {
        House house = GetSelectedHouse();

        if (house == null || house.tenants.Count == 0)
            return;

        currentTenantIndex++;

        if (currentTenantIndex >= house.tenants.Count)
            currentTenantIndex = 0;

        RefreshDisplay();
    }

    public void AddTenant()
    {
        House house = GetSelectedHouse();

        if (house == null)
            return;

        if (house.tenants.Count >= house.maximumTenants)
        {
            statusText.text = "This property is full!";
            RefreshDisplay();
            return;
        }

        Tenant newTenant = propertyManager.CreateRandomTenant();

        bool added = propertyManager.AddTenantToHouse(
            currentHouseIndex, newTenant
        );

        if (added)
        {
            currentTenantIndex = house.tenants.Count - 1;

            statusText.text =
                newTenant.tenantName + " moved into " +
                house.houseName + "!";
        }
        else
        {
            statusText.text = "Unable to add tenant.";
        }

        RefreshDisplay();
    }

    public void RemoveTenant()
    {
        House house = GetSelectedHouse();

        if (house == null)
            return;

        if (house.tenants.Count == 0)
        {
            statusText.text = "There are no tenants to remove.";
            return;
        }

        string removedName = house.tenants[currentTenantIndex].tenantName;

        propertyManager.RemoveTenantFromHouse(
            currentHouseIndex, currentTenantIndex
        );

        currentTenantIndex = Mathf.Clamp(
            currentTenantIndex, 0, house.tenants.Count - 1
        );

        statusText.text = removedName + " has been removed.";

        RefreshDisplay();
    }

    public void IncreaseRent()
    {
        House house = GetSelectedHouse();

        if (house == null || house.tenants.Count == 0)
            return;

        Tenant tenant = house.tenants[currentTenantIndex];

        tenant.currentRent += rentChangeAmount;

        statusText.text =
            tenant.tenantName + "'s rent increased by $" +
            rentChangeAmount.ToString("N0") + ".";

        RefreshDisplay();
    }

    public void DecreaseRent()
    {
        House house = GetSelectedHouse();

        if (house == null || house.tenants.Count == 0)
            return;

        Tenant tenant = house.tenants[currentTenantIndex];

        int previousRent = tenant.currentRent;

        tenant.currentRent = Mathf.Max(
            0, tenant.currentRent - rentChangeAmount
        );

        int actualDecrease = previousRent - tenant.currentRent;

        statusText.text =
            tenant.tenantName + "'s rent decreased by $" +
            actualDecrease.ToString("N0") + ".";

        RefreshDisplay();
    }

    private House GetSelectedHouse()
    {
        if (propertyManager == null ||
            propertyManager.ownedHouses.Count == 0)
            return null;

        currentHouseIndex = Mathf.Clamp(
            currentHouseIndex,
            0,
            propertyManager.ownedHouses.Count - 1
        );

        return propertyManager.ownedHouses[currentHouseIndex];
    }

    public void RefreshDisplay()
    {
        House house = GetSelectedHouse();

        if (house == null)
        {
            houseInfoText.text = "No properties owned.";
            tenantInfoText.text = "No tenants available.";

            UpdateButtons(false, false, false);
            return;
        }

        houseInfoText.text =
            house.houseName +
            "\nProperty: " + (currentHouseIndex + 1) +
            " / " + propertyManager.ownedHouses.Count +
            "\nOccupancy: " + house.tenants.Count +
            " / " + house.maximumTenants +
            "\nArea: " + house.areaType +
            "\nTemperature: " + house.temperature + "°C" +
            "\nNoise: " + house.noiseLevel;

        if (house.tenants.Count == 0)
        {
            currentTenantIndex = 0;
            tenantInfoText.text = "No tenants living here.";
        }
        else
        {
            currentTenantIndex = Mathf.Clamp(
                currentTenantIndex, 0, house.tenants.Count - 1
            );

            Tenant tenant = house.tenants[currentTenantIndex];

            tenantInfoText.text =
                tenant.tenantName +
                "\nTenant: " + (currentTenantIndex + 1) +
                " / " + house.tenants.Count +
                "\nAge: " + tenant.age +
                "\nHappiness: " + tenant.happiness + "%" +
                "\nRent: $" + tenant.currentRent.ToString("N0") +
                "\nPersonality: " + tenant.personality +
                "\n\nPREFERENCES" +
                "\nTemperature: " + tenant.preferredTemperature + "°C" +
                "\nPreferred Rent: $" + tenant.preferredRent.ToString("N0") +
                "\nNoise Tolerance: " + tenant.noiseTolerance;
        }

        bool hasTenants = house.tenants.Count > 0;
        bool hasRoom = house.tenants.Count < house.maximumTenants;

        bool canDecreaseRent = hasTenants &&
            house.tenants[currentTenantIndex].currentRent > 0;

        UpdateButtons(hasTenants, hasRoom, canDecreaseRent);
    }

    private void UpdateButtons(
        bool hasTenants,
        bool hasRoom,
        bool canDecreaseRent
    )
    {
        if (propertyManager == null)
            return;

        if (previousHouseButton != null)
            previousHouseButton.interactable =
                propertyManager.ownedHouses.Count > 1;

        if (nextHouseButton != null)
            nextHouseButton.interactable =
                propertyManager.ownedHouses.Count > 1;

        if (previousTenantButton != null)
            previousTenantButton.interactable = hasTenants;

        if (nextTenantButton != null)
            nextTenantButton.interactable = hasTenants;

        if (addTenantButton != null)
            addTenantButton.interactable = hasRoom;

        if (removeTenantButton != null)
            removeTenantButton.interactable = hasTenants;

        if (increaseRentButton != null)
            increaseRentButton.interactable = hasTenants;

        if (decreaseRentButton != null)
            decreaseRentButton.interactable = canDecreaseRent;
    }
}
