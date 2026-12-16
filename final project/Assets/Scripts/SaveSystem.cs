
using UnityEngine;
using System.IO;
using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    public int money;
    public int day;
    public int debt;
    public List<House> ownedHouses;
}

public class SaveSystem : MonoBehaviour
{
    [Header("Managers")]
    public GameManager gameManager;
    public PropertyManager propertyManager;

    private string SavePath
    {
        get
        {
            return Path.Combine(
                Application.persistentDataPath,
                "save.json"
            );
        }
    }

    public void SaveGame()
    {
        if (gameManager == null || propertyManager == null)
        {
            Debug.LogError("SaveSystem is missing a manager reference.");
            return;
        }

        SaveData data = new SaveData();

        data.money = gameManager.money;
        data.day = gameManager.day;
        data.debt = gameManager.Debt;
        data.ownedHouses = propertyManager.ownedHouses;

        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(SavePath, json);

        Debug.Log("Game saved successfully!");
    }

    public void LoadGame()
    {
        if (gameManager == null || propertyManager == null)
        {
            Debug.LogError("SaveSystem is missing a manager reference.");
            return;
        }

        if (!File.Exists(SavePath))
        {
            Debug.Log("No save file found.");
            return;
        }

        string json = File.ReadAllText(SavePath);

        SaveData data = JsonUtility.FromJson<SaveData>(json);

        if (data == null || data.ownedHouses == null)
        {
            Debug.LogError("Save file could not be loaded.");
            return;
        }

        gameManager.money = data.money;
        gameManager.day = data.day;
        gameManager.Debt = data.debt;

        propertyManager.ownedHouses =
            new List<House>(data.ownedHouses);

        gameManager.UpdateUI();

        Debug.Log("Game loaded successfully!");
    }

    public void DeleteSave()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
            Debug.Log("Save file deleted.");
        }
        else
        {
            Debug.Log("No save file to delete.");
        }
    }

    public bool HasSaveFile()
    {
        return File.Exists(SavePath);
    }
}
