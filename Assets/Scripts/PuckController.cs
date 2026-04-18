using UnityEngine;
using UnityEngine.UIElements;

public class PuckController : MonoBehaviour
{
    private VisualElement _dragStartCircle;
    private bool _dragging = false;

    // This function is called when the object becomes enabled and active
    private void OnEnable()
    {
        var uiDocument = GetComponent<UIDocument>();

        _dragStartCircle = uiDocument.rootVisualElement.Q<Button>("DragArea");
        _dragStartCircle.RegisterCallback<PointerDownEvent>(StartDrag);
    }

    // This function is called when the behaviour becomes disabled or inactive
    private void OnDisable()
    {
        _dragStartCircle.UnregisterCallback<PointerDownEvent>(StartDrag);
    }

    // Update is called once per frame
    void Update()
    {
        if (_dragging)
        {

        }
    }

    private void StartDrag(PointerDownEvent evt)
    {

    }
}
