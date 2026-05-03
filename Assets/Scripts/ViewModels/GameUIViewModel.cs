using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class GameUIViewModel : MonoBehaviour
{
    public PuckObjectController _puckObjectController;

    private UIDocument _uiDocument;
    private Button _launchButton;
    private VisualElement _playerStatus;
    private VisualElement _opponentStatus;
    private List<ProgressBar> _playerPuckHealth;
    private List<ProgressBar> _opponentPuckHealth;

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

        _playerStatus = _uiDocument.rootVisualElement.Q<VisualElement>("Player_Status_Container");
        _playerPuckHealth = _playerStatus.Query<ProgressBar>().ToList();
        _opponentStatus = _uiDocument.rootVisualElement.Q<VisualElement>("Opponent_Status_Container");
        _opponentPuckHealth = _opponentStatus.Query<ProgressBar>().ToList();

        PuckUIViewModel.OnAimPuckEvent += PuckUIController_OnAimPuckEvent;
    }

    private void OnDestroy()
    {
        PuckUIViewModel.OnAimPuckEvent -= PuckUIController_OnAimPuckEvent;
    }

    public void UpdatePuckHealth(int puckIndex, int newHealth)
    {
        var puckHealth = (puckIndex < _playerPuckHealth.Count ?
            _playerPuckHealth[puckIndex] :
            _opponentPuckHealth[puckIndex - _playerPuckHealth.Count]);
        puckHealth.value = newHealth;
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
