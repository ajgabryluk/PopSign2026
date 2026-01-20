using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    public VisualTreeAsset[] screens;
    private UIDocument uiDocument;
    private int currentScreen = 0;
    
    public ScreenController screenController;

    private void OnEnable()
    {
        //var root = GetComponent<UIDocument>().rootVisualElement;
        //var dictButton = root.Q<VisualElement>("NavDict");
        
        //dictButton.RegisterCallback<ClickEvent>(evt => screenController.ShowDictionary());
    }

    void Start()
    {
        uiDocument = GetComponent<UIDocument>();
        LoadScreen(0);
    }
    
    void LoadScreen(int index)
    {
        if (index < 0 || index >= screens.Length)
        {
            return;
        }
        currentScreen = index;
        var newRoot = screens[index].CloneTree();
        uiDocument.rootVisualElement.Clear();
        uiDocument.rootVisualElement.Add(newRoot);
        
        var continueButton = newRoot.Q<VisualElement>("Continue-Button");
        if (continueButton != null)
        {
            continueButton.RegisterCallback<ClickEvent>(evt => LoadScreen(currentScreen + 1));
        }
        var tapButton = newRoot.Q<VisualElement>("tapRectangle");
        if (tapButton != null)
        {
            tapButton.RegisterCallback<ClickEvent>(evt => LoadScreen(currentScreen + 1));
        }
        
        var skipButton = newRoot.Q<VisualElement>("Skip-Tutorial-Button");
        if (skipButton != null)
        {
            skipButton.RegisterCallback<ClickEvent>(evt => LoadScreen(screens.Length - 1));
        }

        var levelButton = newRoot.Q<VisualElement>("Level-Button");
        if (levelButton != null) {
            levelButton.RegisterCallback<ClickEvent>(evt => SceneManager.LoadSceneAsync("GameScreen"));
        }

        // set up navbar button functionality AFTER loading screen (root has been cleared)
        //var dictButton = newRoot.Q<VisualElement>("NavDict");
        //if (dictButton != null)
        //{
        //dictButton.RegisterCallback<ClickEvent>(evt => screenController.ShowDictionary());
        //}

        //var homeButton = newRoot.Q<VisualElement>("NavHome");
        //if (homeButton != null) 
        //{
        //homeButton.RegisterCallback<ClickEvent>(evt => screenController.ShowHome());
        //}
    }

}
