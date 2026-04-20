using UnityEngine;
using UnityEngine.UIElements;

public class PuckController : MonoBehaviour
{
    [SerializeField]
    public float ArrowScaleFactor;

    private VisualElement _root;
    private VisualElement _dragStartCircle;
    private VisualElement _forceArrow;
    private bool _dragging = false;

    private Vector3 _halfShift;
    private readonly Vector3 _screenScale = new(1, -1, 1);
    private Vector3 _dragCircleCenter;

    // This function is called when the object becomes enabled and active
    private void OnEnable()
    {
        var uiDocument = GetComponentInChildren<UIDocument>();

        _root = uiDocument.rootVisualElement;
        _dragStartCircle = _root.Q<VisualElement>("DragArea");
        _dragStartCircle.RegisterCallback<PointerDownEvent>(StartDrag);
        // NONE OF THESE ARE GETTING USEFUL VALUES. IT'S A BUNCH OF NONSENSE
        //Debug.Log("initial size " + _dragStartCircle.resolvedStyle.width + " x " + _dragStartCircle.resolvedStyle.height
        //    + " " + _dragStartCircle.style.width + " x " + _dragStartCircle.style.height
        //    + " " + _dragStartCircle.resolvedStyle.minWidth + " x " + _dragStartCircle.resolvedStyle.minHeight
        //    + " " + _dragStartCircle.resolvedStyle.maxWidth + " x " + _dragStartCircle.resolvedStyle.maxHeight);
        //_dragCircleCenter = new(_dragStartCircle.resolvedStyle.width / 2f, _dragStartCircle.resolvedStyle.height / 2f);
        _dragCircleCenter = new(32f, 32f);

        _forceArrow = _root.Q<VisualElement>("ForceArrow");
        _forceArrow.RegisterCallback<PointerMoveEvent>(PointerMoved);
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
        // NOTE: Only useful if the object moves while dragging, which our pucks shouldn't be doing
        //if (_dragging)
        //{
        //    var dragPos = (Camera.main.WorldToScreenPoint(transform.position) - _halfShift);
        //    dragPos.Scale(_screenScale);
        //    Debug.Log("dragging " + transform.position + " " + dragPos);
        //    _root.style.translate = dragPos;
        //}
    }

    private void StartDrag(PointerDownEvent evt)
    {
        _dragging = true;

        // Show the force arrow.
        _forceArrow.SetEnabled(true);
        _forceArrow.RemoveFromClassList("hidden");

        // TODO: Rotate the force arrow so it points from the mouse position to the center of the puck
        Debug.Log("starting drag " + _root.resolvedStyle.translate + " " + evt.localPosition);
        UpdateArrow(evt.localPosition);

        // TODO: Capture PointerUpEvent from arrow to end dragging
    }

    private void UpdateArrow(Vector3 pointerLocalPosition)
    {
        var forceVector = pointerLocalPosition - transform.position - _dragCircleCenter;
        forceVector.z = 0f;
        //forceVector.y *= -1f;
        // arrow originally points Vector3.right
        var rot = Vector3.Angle(forceVector, Vector3.right);
        if (forceVector.y > 0f)
        {
            rot -= 180f;
        }
        else
        {
            rot = 180f - rot;
        }
        var rotate = new Rotate(rot, Vector3.forward);
        Debug.Log("force vec" + forceVector + " " + rot + " " + rotate);

        _forceArrow.style.rotate = new StyleRotate(rotate);
        Debug.Log("after rot " + _forceArrow.resolvedStyle.rotate);

        // TODO: Scale the force arrow based on the distance of the mouse to the center of the puck
        var forceScale = forceVector.magnitude * ArrowScaleFactor;
        _forceArrow.style.scale = new Vector3(forceScale, forceScale, forceScale);
    }

    private void PointerMoved(PointerMoveEvent evt)
    {
        UpdateArrow(evt.localPosition);
    }

    private void EndDrag(PointerUpEvent evt)
    {
        _dragging = false;
        _forceArrow.SetEnabled(false);
        _forceArrow.AddToClassList("hidden");
    }
}
