
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class House
{
    [Header("Basic Information")]
    public string houseName;
    public int purchasePrice = 10000;

    [Header("Location")]
    public string areaType = "City";

    [Header("Living Conditions")]
    public int temperature = 21;
    public int noiseLevel = 0;

    [Header("Occupancy")]
    public int maximumTenants = 2;
    public int currentTenants = 0;
    public int NumberOfSuites = 1;
    public bool hasIllegalSuite = false;

    [Header("Finances")]
    public int utilityCost = 100;

    [Header("Tenants")]
    public List<Tenant> tenants = new List<Tenant>();
}
