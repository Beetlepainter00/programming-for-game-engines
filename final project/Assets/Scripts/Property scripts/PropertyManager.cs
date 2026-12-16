
using UnityEngine;
using System.Collections.Generic;

public class PropertyManager : MonoBehaviour
{
    [Header("Managers")]
    public GameManager gameManager;

    [Header("Owned Properties")]
    public List<House> ownedHouses = new List<House>();

    [Header("Tenant Generation")]
    public string[] tenantNames =
    {
        "Bobby", "Santino", "Gabrial", "Nova",
        "Divine", "Tanner", "Kayori", "Guillermo",
        "Vishish", "Sidhesh", "Minh", "Francisca",
        "Darren", "Miguel", "Tianyi"
    };

    public string[] personalities =
    {
        "Friendly", "Quiet", "Messy", "Social",
        "Reserved", "Demanding"
    };

    void Awake()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();
    }

    void Start()
    {
        CreateStartingHouse();
    }

    void CreateStartingHouse()
    {
        House startingHouse = new House();

        startingHouse.houseName = "First House";
        startingHouse.purchasePrice = 10000;
        startingHouse.areaType = "City";
        startingHouse.temperature = 21;
        startingHouse.noiseLevel = 20;
        startingHouse.maximumTenants = 2;
        startingHouse.utilityCost = 100;

        Tenant startingTenant = new Tenant();

        startingTenant.tenantName = "Bobby";
        startingTenant.age = 28;
        startingTenant.happiness = 100;
        startingTenant.preferredTemperature = 21;
        startingTenant.preferredRent = 500;
        startingTenant.noiseTolerance = 50;
        startingTenant.currentTemperature = 21;
        startingTenant.currentRent = 500;
        startingTenant.currentNoise = 20;
        startingTenant.personality = "Friendly";

        // Force fresh buffer assignment for the starting tenant.
        startingTenant.temperatureBuffer = 0;
        startingTenant.rentBuffer = 0;

        AssignTenantBuffers(startingTenant);

        startingHouse.tenants.Add(startingTenant);
        startingHouse.currentTenants = startingHouse.tenants.Count;

        ownedHouses.Add(startingHouse);

        Debug.Log("Starting house and tenant created!");
    }

    public Tenant CreateRandomTenant()
    {
        Tenant newTenant = new Tenant();

        newTenant.tenantName = tenantNames[
            Random.Range(0, tenantNames.Length)
        ];

        newTenant.age = Random.Range(18, 70);
        newTenant.happiness = Random.Range(50, 100);

        newTenant.preferredTemperature = Random.Range(16, 27);
        newTenant.preferredRent = Random.Range(300, 901);
        newTenant.noiseTolerance = Random.Range(20, 81);

        newTenant.personality = personalities[
            Random.Range(0, personalities.Length)
        ];

        AssignTenantBuffers(newTenant);

        return newTenant;
    }

    private void AssignTenantBuffers(Tenant tenant)
    {
        if (tenant == null)
            return;

        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        if (gameManager != null)
        {
            gameManager.AssignTenantBuffers(tenant);
        }
        else
        {
            Debug.LogWarning(
                "PropertyManager could not find GameManager. " +
                "Tenant buffers were not assigned."
            );
        }
    }

    public bool AddTenantToHouse(int houseIndex, Tenant tenant)
    {
        if (houseIndex < 0 || houseIndex >= ownedHouses.Count)
            return false;

        if (tenant == null)
            return false;

        House house = ownedHouses[houseIndex];

        if (house.tenants.Count >= house.maximumTenants)
        {
            Debug.Log("This property is already full!");
            return false;
        }

        AssignTenantBuffers(tenant);

        tenant.currentTemperature = house.temperature;
        tenant.currentNoise = house.noiseLevel;

        house.tenants.Add(tenant);
        house.currentTenants = house.tenants.Count;

        Debug.Log(tenant.tenantName + " moved into " + house.houseName);

        return true;
    }

    public bool RemoveTenantFromHouse(int houseIndex, int tenantIndex)
    {
        if (houseIndex < 0 || houseIndex >= ownedHouses.Count)
            return false;

        House house = ownedHouses[houseIndex];

        if (tenantIndex < 0 || tenantIndex >= house.tenants.Count)
            return false;

        string removedName = house.tenants[tenantIndex].tenantName;

        house.tenants.RemoveAt(tenantIndex);
        house.currentTenants = house.tenants.Count;

        Debug.Log(removedName + " was removed from " + house.houseName);

        return true;
    }

    public void AddHouse(House house)
    {
        if (house != null && !ownedHouses.Contains(house))
            ownedHouses.Add(house);
    }

    public void RemoveHouse(House house)
    {
        if (ownedHouses.Contains(house))
            ownedHouses.Remove(house);
    }

    public int GetTotalProperties()
    {
        return ownedHouses.Count;
    }
}
