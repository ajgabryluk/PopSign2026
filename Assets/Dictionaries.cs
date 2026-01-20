using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using System.Linq;
using System.Collections.Generic;

public class Dictionaries : MonoBehaviour
{
    public VisualTreeAsset[] screens;
    private UIDocument uiDocument;
    private int currentScreen = 0;

    void Awake()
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
        uiDocument.visualTreeAsset = screens[index];
        
        var root = uiDocument.rootVisualElement;

        RegisterButtons(root);

        if (index == 0)
        {
            LoadDictionaryUI(root);
        }
    }

    void RegisterButtons(VisualElement root)
    {
        var categoriesButton = root.Q<VisualElement>("Frame-485");
        if (categoriesButton != null)
        {
            categoriesButton.RegisterCallback<ClickEvent>(evt => LoadScreen(1));
        }
        
        var allButton = root.Q<VisualElement>("Frame-459");
        if (allButton != null)
        {
            allButton.RegisterCallback<ClickEvent>(evt => LoadScreen(0));
        }
        
        var redButton = root.Q<VisualElement>("Frame-502");
        if (redButton != null)
        {
            redButton.RegisterCallback<ClickEvent>(evt => LoadScreen(2));
        }
            
        var backButton = root.Q<VisualElement>("Arrow-Arrow-Left-LG");
        if (backButton != null)
        {
            backButton.RegisterCallback<ClickEvent>(evt => LoadScreen(currentScreen - 1));
        }
        var saveButton = root.Q<VisualElement>("Save-Button");
        if (saveButton != null)
        {
            saveButton.RegisterCallback<ClickEvent>(evt => LoadScreen(3));
        }
        var practiceButton = root.Q<VisualElement>("Practice-Button");
        if (practiceButton != null)
        {
            practiceButton.RegisterCallback<ClickEvent>(evt => LoadScreen(4));
        }
        
        var colorsCategory = root.Q<VisualElement>("Frame-463");
        if (colorsCategory != null)
        {
            colorsCategory.RegisterCallback<ClickEvent>(evt => LoadScreen(5));
        }
        
        var savedTabButton = root.Q<VisualElement>("Frame-486");
        if (savedTabButton != null)
        {
            savedTabButton.RegisterCallback<ClickEvent>(evt => LoadScreen(6));
        }
    }

    void LoadDictionaryUI(VisualElement root)
    {
        var container = root.Q<VisualElement>("Frame-512"); // dictionary container
        if (container == null)
        {
            return;
        }

        TextAsset dictFile = Resources.Load<TextAsset>("signs-list");
        if (dictFile == null)
        {
            return;
        }

        string[] words = dictFile.text.Split(new[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);

        var groupedWords = words
            .Select(w => w.Trim())
            .Where(w => w.Length > 0)
            .GroupBy(w => char.ToUpper(w[0]))
            .OrderBy(g => g.Key);

        container.Clear();

        foreach (var group in groupedWords)
        {
            var header = new Label(group.Key.ToString());
            header.AddToClassList("letter-header");
        }
    }
}