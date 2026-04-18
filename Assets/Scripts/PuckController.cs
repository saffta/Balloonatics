using UnityEngine;
using UnityEngine.UIElements;

public class PuckController : MonoBehaviour
{
    private VisualElement _root;
    private VisualElement _dragStartCircle;
    private VisualElement _forceArrow;
    private bool _dragging = false;

    private Vector3 _halfShift;
    private readonly Vector3 _screenScale = new(1, -1, 1);

    // This function is called when the object becomes enabled and active
    private void OnEnable()
    {
        var uiDocument = GetComponentInChildren<UIDocument>();

        _root = uiDocument.rootVisualElement;
        _dragStartCircle = _root.Q<VisualElement>("DragArea");
        _dragStartCircle.RegisterCallback<PointerDownEvent>(StartDrag);

        _forceArrow = _root.Q<VisualElement>("ForceArrow");
        _forceArrow.RegisterCallback<PointerUpEvent>(EndDrag);

        var halfWidth = Screen.width / 2f;
        var halfHeight = Screen.height / 2f;
        _halfShift = new(halfWidth, halfHeight, 0);

        // root needs to be recentered over the puck mesh on enable, because it will just default
        // to the center of the screen.
        RecenterUI();
    }

    private void RecenterUI()
    {
        // I really don't like that I need to do the cast, then shift, then multiply the y by -1.
        // There is probably a better way, but this is what I have for now.
        var screenCast = Camera.main.WorldToScreenPoint(transform.position) - _halfShift;
        screenCast.Scale(_screenScale);
        _root.style.translate = screenCast;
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
            var dragPos = (Camera.main.WorldToScreenPoint(transform.position) - _halfShift);
            dragPos.Scale(_screenScale);
            Debug.Log("dragging " + transform.position + " " + dragPos);
            _root.style.translate = dragPos;
        }
    }

    private void StartDrag(PointerDownEvent evt)
    {
        //var dragPos = Camera.main.WorldToScreenPoint(transform.position);
        Debug.Log("starting drag " + _root.resolvedStyle.translate);
        _dragging = true;

        // Show the force arrow.
        _forceArrow.SetEnabled(true);
        _forceArrow.RemoveFromClassList("hidden");

        // TODO: Rotate the force arrow so it points from the mouse position to the center of the puck

        // TODO: Scale the force arrow based on the distance of the mouse to the center of the puck

        // TODO: Capture PointerUpEvent from arrow to end dragging
    }

    private void EndDrag(PointerUpEvent evt)
    {
        _dragging = false;
        _forceArrow.SetEnabled(false);
        _forceArrow.AddToClassList("hidden");
    }
}
