using UnityEngine;

public class Continue : MonoBehaviour, IDataPersistence
{
    public GameObject continueButton;
    public DataPersistenceManager manager;
    public void LoadData(GameData data)
    {
        continueButton.SetActive(data.continueButtonActive);
    }

    public void SaveData(ref GameData data)
    {
        if (continueButton.activeSelf == true)
        {
            data.continueButtonActive = true;
        }
        else
        {
            data.continueButtonActive = false;
        }
    }

    public void Enable()
    {
        continueButton.SetActive(true);
        manager.SaveGame();
    }
}
