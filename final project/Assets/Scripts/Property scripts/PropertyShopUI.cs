
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class PropertyShopUI : MonoBehaviour
{
    [Header("Managers")]
    public PropertyManager propertyManager;
    public GameManager gameManager;
    public PropertyManagementUI propertyManagementUI;

    [Header("Screen")]
    public GameObject propertyShopScreen;

    [Header("Text")]
    public TMP_Text shopPropertyInfoText;
    public TMP_Text shopStatusText;

    [Header("Buttons")]
    public Button previousButton;
    public Button nextButton;
    public Button buyButton;

    private List<House> availableProperties = new List<House>();
    private int currentPropertyIndex = 0;

    void Start()
    {
        CreateAvailableProperties();
        RefreshDisplay();
    }

    void CreateAvailableProperties()
    {
        availableProperties.Clear();

        House house1 = new House();
        house1.houseName = "Small Suburban House";
        house1.purchasePrice = 10000;
        house1.areaType = "Rural";
        house1.temperature = 20;
        house1.noiseLevel = 10;
        house1.maximumTenants = 2;
        house1.utilityCost = 100;
        availableProperties.Add(house1);

        House house2 = new House();
        house2.houseName = "City Apartment";
        house2.purchasePrice = 15000;
        house2.areaType = "City";
        house2.temperature = 21;
        house2.noiseLevel = 40;
        house2.maximumTenants = 3;
        house2.utilityCost = 150;
        availableProperties.Add(house2);

        House house3 = new House();
        house3.houseName = "Large Family House";
        house3.purchasePrice = 20000;
        house3.areaType = "Rural";
        house3.temperature = 21;
        house3.noiseLevel = 15;
        house3.maximumTenants = 4;
        house3.utilityCost = 200;
        availableProperties.Add(house3);
    }

    public void OpenShop()
    {
        propertyShopScreen.SetActive(true);
        shopStatusText.text = "";
        RefreshDisplay();
    }

    public void CloseShop()
    {
        propertyShopScreen.SetActive(false);
    }

    public void PreviousProperty()
    {
        if (availableProperties.Count == 0)
            return;

        currentPropertyIndex--;

        if (currentPropertyIndex < 0)
            currentPropertyIndex = availableProperties.Count - 1;

        shopStatusText.text = "";
        RefreshDisplay();
    }

    public void NextProperty()
    {
        if (availableProperties.Count == 0)
            return;

        currentPropertyIndex++;

        if (currentPropertyIndex >= availableProperties.Count)
            currentPropertyIndex = 0;

        shopStatusText.text = "";
        RefreshDisplay();
    }

    public void BuyProperty()
    {
        if (availableProperties.Count == 0)
            return;

        House house = availableProperties[currentPropertyIndex];

        if (gameManager.money < house.purchasePrice)
        {
            shopStatusText.text = "You don't have enough money!";
            return;
        }

        gameManager.money -= house.purchasePrice;

        propertyManager.AddHouse(house);

        availableProperties.RemoveAt(currentPropertyIndex);

        if (currentPropertyIndex >= availableProperties.Count)
            currentPropertyIndex = 0;

        gameManager.UpdateUI();

        if (propertyManagementUI != null)
            propertyManagementUI.RefreshDisplay();

        shopStatusText.text =
            house.houseName + " purchased successfully!";

        RefreshDisplay();
    }

    void RefreshDisplay()
    {
        if (availableProperties.Count == 0)
        {
            shopPropertyInfoText.text =
                "There are no more properties available.";

            buyButton.interactable = false;
            previousButton.interactable = false;
            nextButton.interactable = false;

            return;
        }

        House house = availableProperties[currentPropertyIndex];

        shopPropertyInfoText.text =
            house.houseName +
            "\n\nPrice: $" + house.purchasePrice.ToString("N0") +
            "\nArea: " + house.areaType +
            "\nTemperature: " + house.temperature + "°C" +
            "\nNoise Level: " + house.noiseLevel +
            "\nMaximum Tenants: " + house.maximumTenants +
            "\nUtility Cost: $" + house.utilityCost.ToString("N0");
            

        buyButton.interactable = true;

        previousButton.interactable =
            availableProperties.Count > 1;

        nextButton.interactable =
            availableProperties.Count > 1;
    }
}
