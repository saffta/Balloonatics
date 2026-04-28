using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuViewModel : MonoBehaviour
{
    private UIDocument _uiDocument;
    private Button _playButton;
    private Button _quitButton;

    // Awake is called when the script instance is being loaded
    private void Awake()
    {
        _uiDocument = GetComponent<UIDocument>();
        if (_uiDocument == null)
        {
            Debug.LogError("No UIDocument found on MainMenuManager");
            return;
        }

        _playButton = _uiDocument.rootVisualElement.Q<Button>("Play_Button");
        _playButton.RegisterCallback<ClickEvent>(LoadGameScene);
        _quitButton = _uiDocument.rootVisualElement.Q<Button>("Quit_Button");
        _quitButton.RegisterCallback<ClickEvent>(QuitGame);
    }

    private void OnDestroy()
    {
        _playButton.UnregisterCallback<ClickEvent>(LoadGameScene);
        _quitButton.UnregisterCallback<ClickEvent>(QuitGame);
    }

    private void LoadGameScene(ClickEvent evt)
    {
        SceneManager.LoadScene("GameplayScene");
    }

    private void QuitGame(ClickEvent evt)
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
