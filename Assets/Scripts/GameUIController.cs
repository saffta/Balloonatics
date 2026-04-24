using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameUIController : MonoBehaviour
{
    public PuckObjectController _puckObjectController;

    private UIDocument _uiDocument;
    private Button _launchButton;

    // Awake is called when the script instance is being loaded
    private void Awake()
    {
        _uiDocument = GetComponent<UIDocument>();
        if (_uiDocument == null)
        {
            Debug.LogError("No UIDocument found on MainMenuManager");
            return;
        }

        _launchButton = _uiDocument.rootVisualElement.Q<Button>("Launch_Button");
        _launchButton.RegisterCallback<ClickEvent>(LaunchPucks);

        PuckUIController.OnAimPuckEvent += PuckUIController_OnAimPuckEvent;
    }

    private void OnDestroy()
    {
        PuckUIController.OnAimPuckEvent -= PuckUIController_OnAimPuckEvent;
    }

    private void PuckUIController_OnAimPuckEvent(PuckUIController puckUIController)
    {
        if (puckUIController.AllPucksAimed())
        {
            _launchButton.SetEnabled(true);
        }
    }

    private void LaunchPucks(ClickEvent evt)
    {
        _puckObjectController.LaunchPucks();
        _launchButton.SetEnabled(false);
    }
}
