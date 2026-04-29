using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameUIViewModel : MonoBehaviour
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
        _launchButton.AddToClassList("hidden");

        PuckUIViewModel.OnAimPuckEvent += PuckUIController_OnAimPuckEvent;
    }

    private void OnDestroy()
    {
        PuckUIViewModel.OnAimPuckEvent -= PuckUIController_OnAimPuckEvent;
    }

    private void PuckUIController_OnAimPuckEvent(PuckUIViewModel puckUIController)
    {
        if (puckUIController.AllPucksAimed())
        {
            _launchButton.SetEnabled(true);
            _launchButton.RemoveFromClassList("hidden");
        }
    }

    private void LaunchPucks(ClickEvent evt)
    {
        _puckObjectController.LaunchPucks();
        _launchButton.SetEnabled(false);
        _launchButton.AddToClassList("hidden");
    }
}
