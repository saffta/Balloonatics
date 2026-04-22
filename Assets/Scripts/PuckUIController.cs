using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class PuckUIController : MonoBehaviour
{
    [SerializeField]
    public float ArrowScaleFactor;

    private VisualElement _root;
    private VisualElement _dragStartCircle;
    private VisualElement _forceArrow;

    private Dictionary<EntityId, DragGroup> _dragGroups = new();

    private Vector3 _halfShift;
    private readonly Vector3 _screenScale = new(1, -1, 1);
    private Vector3 _dragCircleCenter;

    private struct DragGroup
    {
        public readonly VisualElement Circle;
        public readonly VisualElement Arrow;
        public readonly EntityId PuckEntityId;
        public readonly GameObject Puck;
        public bool Dragging;

        public DragGroup(VisualElement dragCircle, VisualElement forceArrow, EntityId puckEntityId, GameObject puck)
        {
            Circle = dragCircle;
            Arrow = forceArrow;
            PuckEntityId = puckEntityId;
            Puck = puck;
            Dragging = false;
        }

        public override string ToString()
        {
            return "Drag Group: " + PuckEntityId + " dragging:" + Dragging + " Arrow:" + Arrow.enabledInHierarchy;
        }
    }

    // This function is called when the object becomes enabled and active
    private void OnEnable()
    {
        var uiDocument = GetComponent<UIDocument>();

        _root = uiDocument.rootVisualElement.Q<VisualElement>("root");
        _dragStartCircle = _root.Q<VisualElement>("DragArea");
        _forceArrow = _root.Q<VisualElement>("ForceArrow");

        var halfWidth = Screen.width / 2f;
        var halfHeight = Screen.height / 2f;
        _halfShift = new(halfWidth, halfHeight, 0);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _dragCircleCenter = new(_dragStartCircle.resolvedStyle.width / 2f, _dragStartCircle.resolvedStyle.height / 2f, 0f);
    }

    public void AddPuck(GameObject puck)
    {
        var puckEntityId = puck.GetEntityId();
        // I really don't like that I need to do the cast, then shift, then multiply the y by -1.
        // There is probably a better way, but this is what I have for now.
        var screenCast = Camera.main.WorldToScreenPoint(puck.transform.position) - _halfShift;
        screenCast.Scale(_screenScale);

        // Make new Visual Elements
        var dragCircle = new VisualElement();
        _root.Add(dragCircle);
        var forceArrow = new VisualElement();
        _root.Add(forceArrow);

        // populate all the information for the new drag circle
        foreach (var className in _dragStartCircle.GetClasses())
        {
            dragCircle.AddToClassList(className);
        }
        dragCircle.RemoveFromClassList("hidden");
        dragCircle.RegisterCallback<PointerDownEvent>(StartDragOnCircle);
        dragCircle.RegisterCallback<PointerMoveEvent>(PointerMovedOnCircle);
        dragCircle.BringToFront();
        dragCircle.style.translate = screenCast;

        // populate all the information for the new force arrow
        foreach (var className in _forceArrow.GetClasses())
        {
            forceArrow.AddToClassList(className);
        }
        forceArrow.RegisterCallback<PointerMoveEvent>(PointerMovedOnArrow);
        forceArrow.RegisterCallback<PointerUpEvent>(EndDrag);
        forceArrow.SendToBack();
        forceArrow.style.translate = screenCast;

        _dragGroups[puckEntityId] = new(dragCircle, forceArrow, puckEntityId, puck);
    }

    // This function is called when the behaviour becomes disabled or inactive
    private void OnDisable()
    {
        foreach (var dragGroup in _dragGroups.Values)
        {
            dragGroup.Circle.UnregisterCallback<PointerDownEvent>(StartDragOnCircle);
            dragGroup.Circle.UnregisterCallback<PointerMoveEvent>(PointerMovedOnCircle);
            dragGroup.Arrow.UnregisterCallback<PointerMoveEvent>(PointerMovedOnArrow);
            dragGroup.Arrow.UnregisterCallback<PointerUpEvent>(EndDrag);
        }
    }

    private void StartDragging(ref DragGroup dragGroup)
    {
        dragGroup.Dragging = true;
        Debug.Log("StartDragging set " + dragGroup);

        // Show the force arrow.
        dragGroup.Arrow.SetEnabled(true);
        dragGroup.Arrow.RemoveFromClassList("hidden");
        dragGroup.Arrow.BringToFront();
    }

    private void StartDragOnCircle(PointerDownEvent evt)
    {
        var dragGroup = _dragGroups.First(x => x.Value.Circle == evt.target).Value;
        Debug.Log("StartDragOnCircle " + evt.target + " " + dragGroup);
        StartDragging(ref dragGroup);

        // Scale and Rotate the Arrow based on pointer position
        UpdateArrow(evt.localPosition, ref dragGroup);
    }

    private void UpdateArrow(Vector3 pointerPositionLocalToCircle, ref DragGroup dragGroup)
    {
        var forceVector = pointerPositionLocalToCircle - dragGroup.Puck.transform.position - _dragCircleCenter;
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

        dragGroup.Arrow.style.rotate = new StyleRotate(rotate);

        // Scale the force arrow based on the distance of the mouse to the center of the puck
        var forceScale = forceVector.magnitude * ArrowScaleFactor;
        dragGroup.Arrow.style.scale = new Vector3(forceScale, 1f, 1f);
    }

    private void PointerMovedOnCircle(PointerMoveEvent evt)
    {
        var dragGroup = _dragGroups.First(x => x.Value.Circle == evt.target).Value;
        Debug.Log("PointerMovedOnCircle " + dragGroup);
        if (dragGroup.Dragging)
        {
            UpdateArrow(evt.localPosition, ref dragGroup);
        }
    }

    private void PointerMovedOnArrow(PointerMoveEvent evt)
    {
        var dragGroup = _dragGroups.First(x => x.Value.Arrow == evt.target).Value;
        Debug.Log("PointerMovedOnArrow " + dragGroup);
        if (dragGroup.Dragging)
        {
            UpdateArrow(dragGroup.Circle.WorldToLocal(evt.position), ref dragGroup);
        }
    }

    private void EndDrag(PointerUpEvent evt)
    {
        var dragGroup = _dragGroups.FirstOrDefault(x => x.Value.Arrow == evt.target).Value;
        Debug.Log("EndDrag " + dragGroup);
        dragGroup.Dragging = false;
        dragGroup.Arrow.SetEnabled(false);
        dragGroup.Arrow.SendToBack();
    }
}
