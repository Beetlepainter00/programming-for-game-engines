
using UnityEngine;

[System.Serializable]
public class Tenant
{
    [Header("Basic Information")]
    public string tenantName;
    public int age;
    public int happiness = 100;

    [Header("Preferences")]
    public int preferredTemperature = 21;
    public int preferredRent = 500;
    public int noiseTolerance = 50;

    [Header("Current Living Conditions")]
    public int currentTemperature = 21;
    public int currentRent = 500;
    public int currentNoise = 0;

    [Header("Personality")]
    public string personality = "Friendly";

    [Header("Days Conditions Have Been Uncomfortable")]
    public int temperatureUncomfortableDays = 0;
    public int rentUncomfortableDays = 0;
    public int noiseUncomfortableDays = 0;

    [Header("Tenant Retention")]
    public int lowHappinessDays = 0;

    [Header("Preference Buffers")]
    public int temperatureBuffer = 0;
    public int rentBuffer = 0;
}
