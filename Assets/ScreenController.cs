using UnityEngine;

public class ScreenController : MonoBehaviour
{

    public GameObject homeScreen;

    public GameObject dictionaryScreen;

    public void ShowHome()
    {
        homeScreen.SetActive(true);
        dictionaryScreen.SetActive(false);
    }
    
    public void ShowDictionary()
    {
        homeScreen.SetActive(false);
        dictionaryScreen.SetActive(true);
    }
}
