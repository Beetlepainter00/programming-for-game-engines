
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject overviewScreen;
    public GameObject propertiesScreen;
    public GameObject tenantsScreen;
    public GameObject financesScreen;
    public GameObject tenantDetailsScreen;
    public GameObject debtPaymentScreen;
    public GameObject victoryScreen;
    public GameObject defeatScreen;

    public void ShowOverview()
    {
        HideAllScreens();
        overviewScreen.SetActive(true);
    }

    public void ShowProperties()
    {
        HideAllScreens();
        propertiesScreen.SetActive(true);
    }

    public void ShowTenants()
    {
        HideAllScreens();
        tenantsScreen.SetActive(true);
    }

    public void ShowFinances()
    {
        HideAllScreens();
        financesScreen.SetActive(true);
    }

    public void ShowTenantDetails()
    {
        HideAllScreens();
        tenantDetailsScreen.SetActive(true);
    }

    public void ShowDebtPayment()
    {
        HideAllScreens();
        debtPaymentScreen.SetActive(true);
    }

    public void ShowVictory()
    {
        HideAllScreens();
        victoryScreen.SetActive(true);
    }

    public void ShowDefeat()
    {
        HideAllScreens();
        defeatScreen.SetActive(true);
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Game exited.");
    }

    void HideAllScreens()
    {
        overviewScreen.SetActive(false);
        propertiesScreen.SetActive(false);
        tenantsScreen.SetActive(false);
        financesScreen.SetActive(false);
        tenantDetailsScreen.SetActive(false);
        debtPaymentScreen.SetActive(false);
        victoryScreen.SetActive(false);
        defeatScreen.SetActive(false);
    }
}
