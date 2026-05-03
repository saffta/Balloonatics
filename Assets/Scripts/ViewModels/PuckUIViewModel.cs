using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class PuckUIViewModel : MonoBehaviour
{
    public static event Action<PuckUIViewModel> OnAimPuckEvent;

    [SerializeField]
    private float _arrowScaleFactor;

    private VisualElement _root;
    private VisualElement _dragStartCircle;
    private VisualElement _forceArrow;
    private VisualElement _opponentCircle;

    private readonly Dictionary<EntityId, DragGroup> _dragGroups = new();
    private readonly Dictionary<EntityId, OpponentGroup> _opponentGroups = new();

    private Vector3 _halfShift;
    private readonly Vector3 _screenScale = new(1, -1, 1);
    private Vector3 _dragCircleCenter;
    private float _arrowLengthPlusBuffer;

    private struct DragGroup
    {
        public readonly VisualElement Circle;
        public readonly DragArrow Arrow;
        public readonly EntityId PuckEntityId;
        public readonly Puck Puck;
        public bool Dragging;

        public DragGroup(VisualElement dragCircle, DragArrow forceArrow, EntityId puckEntityId, Puck puck)
        {
            Circle = dragCircle;
            Arrow = forceArrow;
            PuckEntityId = puckEntityId;
            Puck = puck;
            Dragging = false;
        }

        public override readonly string ToString()
        {
            return "Drag Group: " + PuckEntityId + " dragging:" + Dragging + " Arrow:" + Arrow.enabledInHierarchy;
        }
    }

    private struct OpponentGroup
    {
        public readonly VisualElement Circle;
        public readonly EntityId PuckEntityId;
        public readonly Puck Puck;

        public OpponentGroup(VisualElement circle, EntityId puckEntityId, Puck puck)
        {
            Circle = circle;
            PuckEntityId = puckEntityId;
            Puck = puck;
        }
    }

    // This function is called when the object becomes enabled and active
    private void OnEnable()
    {
        var uiDocument = GetComponent<UIDocument>();

        _root = uiDocument.rootVisualElement.Q<VisualElement>("root");
        _dragStartCircle = _root.Q<VisualElement>("DragArea");
        _forceArrow = _root.Q<DragArrow>("ForceArrow");
        _opponentCircle = _root.Q<VisualElement>("Opponent");
        // I HATE THAT I HAVE TO HARD CODE THIS. IT SHOULD BE EASY TO GET 
        _dragCircleCenter = new(32f, 32f);
        _arrowLengthPlusBuffer = 128 - 28;

        var halfWidth = Screen.width / 2f;
        var halfHeight = Screen.height / 2f;
        _halfShift = new(halfWidth, halfHeight, 0);
    }

    public void AddPuck(Puck puck)
    {
        var puckEntityId = puck.GetEntityId();
        if (_dragGroups.ContainsKey(puckEntityId))
        {
            // This group has already been added to the UI list
            UnhideAndUpdatePuckUI(_dragGroups[puckEntityId]);
            return;
        }

        // I really don't like that I need to do the cast, then shift, then multiply the y by -1.
        // There is probably a better way, but this is what I have for now.
        var screenCast = Camera.main.WorldToScreenPoint(puck.transform.position) - _halfShift;
        screenCast.Scale(_screenScale);

        // Make new Visual Elements
        var dragCircle = new VisualElement();
        _root.Add(dragCircle);
        var forceArrow = new DragArrow();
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
        //Debug.Log("Drag Group made " + _dragGroups.Count + " " + _dragGroups[puckEntityId]);
    }

    public void AddOpponentPuck(Puck puck)
    {
        var puckEntityId = puck.GetEntityId();
        if (_opponentGroups.ContainsKey(puckEntityId))
        {
            // This group has already been added to the UI list
            UnhideAndUpdatePuckUI(_opponentGroups[puckEntityId]);
            return;
        }

        // I really don't like that I need to do the cast, then shift, then multiply the y by -1.
        // There is probably a better way, but this is what I have for now.
        var screenCast = Camera.main.WorldToScreenPoint(puck.transform.position) - _halfShift;
        screenCast.Scale(_screenScale);

        // Make new Visual Elements
        var opponentCircle = new VisualElement();
        _root.Add(opponentCircle);
        // populate all the information for the new drag circle
        foreach (var className in _opponentCircle.GetClasses())
        {
            opponentCircle.AddToClassList(className);
        }
        opponentCircle.RemoveFromClassList("hidden");
        opponentCircle.style.translate = screenCast;

        _opponentGroups[puckEntityId] = new(opponentCircle, puckEntityId, puck);
    }

    public float GetPuckAimDirection(EntityId puckId)
    {
        if (!_dragGroups.ContainsKey(puckId))
        {
            // TODO: pull this from .... somewhere else?
            return 0;
        }
        var dragGroup = _dragGroups[puckId];
        var rotate = dragGroup.Arrow.resolvedStyle.rotate;
        var angle = rotate.angle.value;
        // Undoing the manipulation done in UpdateArrow
        //if (dragGroup.Arrow.ForceVector.y > 0)
        //{
        //    angle += 180f;
        //}
        //else
        //{
        //    angle = 180 - angle;
        //}
        //Debug.Log("GetPuckAimDir " + dragGroup.Arrow.ForceVector + " " + rotate.angle.value + "=>" + angle);
        return angle;
    }

    public float GetPuckAimForce(EntityId puckId)
    {
        if (!_dragGroups.ContainsKey(puckId))
        {
            // TODO: pull this from .... somewhere else?
            return 0;
        }
        var dragGroup = _dragGroups[puckId];
        return dragGroup.Arrow.resolvedStyle.scale.value.x;
    }

    public bool AllPucksAimed()
    {
        foreach(var dragGroup in _dragGroups.Values)
        {
            if (dragGroup.Arrow.ClassListContains("hidden"))
            {
                return false;
            }
        }
        return true;
    }

    public void UnhideAndUpdatePuckUIs()
    {
        foreach (var dragGroup in _dragGroups.Values)
        {
            UnhideAndUpdatePuckUI(dragGroup);
        }
        foreach (var opponentGroup in _opponentGroups.Values)
        {
            UnhideAndUpdatePuckUI(opponentGroup);
        }
    }

    private void UnhideAndUpdatePuckUI(DragGroup dragGroup)
    {
        var screenCast = Camera.main.WorldToScreenPoint(dragGroup.Puck.transform.position) - _halfShift;
        screenCast.Scale(_screenScale);

        dragGroup.Circle.style.translate = screenCast;
        dragGroup.Arrow.style.translate = screenCast;

        dragGroup.Circle.RemoveFromClassList("hidden");
    }

    private void UnhideAndUpdatePuckUI(OpponentGroup opponentGroup)
    {
        var screenCast = Camera.main.WorldToScreenPoint(opponentGroup.Puck.transform.position) - _halfShift;
        screenCast.Scale(_screenScale);

        opponentGroup.Circle.style.translate = screenCast;

        opponentGroup.Circle.RemoveFromClassList("hidden");
    }

    public void HidePuckUIs()
    {
        foreach(var dragGroup in _dragGroups.Values)
        {
            dragGroup.Circle.AddToClassList("hidden");
            dragGroup.Arrow.AddToClassList("hidden");
        }
        foreach (var opponentGroup in _opponentGroups.Values)
        {
            opponentGroup.Circle.AddToClassList("hidden");
        }
    }

    public void RemovePuckUI(EntityId puckId)
    {
        var dragGroup = _dragGroups[puckId];
        if (dragGroup.IsUnityNull())
        {
            return;
        }

        dragGroup.Circle.UnregisterCallback<PointerDownEvent>(StartDragOnCircle);
        dragGroup.Circle.UnregisterCallback<PointerMoveEvent>(PointerMovedOnCircle);
        _root.Remove(dragGroup.Circle);
        dragGroup.Arrow.UnregisterCallback<PointerMoveEvent>(PointerMovedOnArrow);
        dragGroup.Arrow.UnregisterCallback<PointerUpEvent>(EndDrag);
        _root.Remove(dragGroup.Arrow);

        _dragGroups.Remove(puckId);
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

    private void StartDragging(EntityId groupId)
    {
        var dragGroup = _dragGroups[groupId];
        dragGroup.Dragging = true;
        //Debug.Log("StartDragging set " + _dragGroups.Count + " " + dragGroup);

        // Show the force arrow.
        dragGroup.Arrow.SetEnabled(true);
        dragGroup.Arrow.RemoveFromClassList("hidden");
        dragGroup.Arrow.BringToFront();

        // This is absolute garbage. Why the hell can't I modify this group in place
        _dragGroups[groupId] = dragGroup;
    }

    private void StartDragOnCircle(PointerDownEvent evt)
    {
        var dragGroup = _dragGroups.First(x => x.Value.Circle == evt.target).Value;
        //Debug.Log("StartDragOnCircle " + evt.target + " " + _dragGroups.Count + " " + dragGroup);
        StartDragging(dragGroup.PuckEntityId);
        //Debug.Log("StartDragOnCircle after StartDragging " + dragGroup);

        // Scale and Rotate the Arrow based on pointer position
        UpdateArrow(evt.localPosition, dragGroup.PuckEntityId);
    }

    private void UpdateArrow(Vector3 pointerPositionLocalToCircle, EntityId groupId)
    {
        var dragGroup = _dragGroups[groupId];
        //Debug.Log("UpdateArrow " + pointerPositionLocalToCircle + " " + dragGroup.Puck + " " + dragGroup.Puck.transform + " Puck pos:" + dragGroup.Puck.transform.position + " " + _dragCircleCenter);
        var forceVector = pointerPositionLocalToCircle - dragGroup.Puck.transform.position - _dragCircleCenter;
        forceVector.z = 0f;
        //forceVector.y *= -1f;
        // arrow originally points Vector3.right
        var rot = Vector3.Angle(forceVector, Vector3.right);
        //Debug.Log("UpdateArrow " + forceVector + " " + rot);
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
        var forceScale = forceVector.magnitude / _arrowLengthPlusBuffer;
        //Debug.Log("Force Vector " + forceVector + " with magnitude " + forceVector.magnitude + " to scale " + forceScale);
        dragGroup.Arrow.style.scale = new Vector3(forceScale, 1f, 1f);
        dragGroup.Arrow.ForceVector = forceVector;
        //Debug.Log("UpdateArrow " + _dragGroups.Count + " " + dragGroup + " rotated to " + rot);
    }

    private void PointerMovedOnCircle(PointerMoveEvent evt)
    {
        var dragGroup = _dragGroups.First(x => x.Value.Circle == evt.target).Value;
        //Debug.Log("PointerMovedOnCircle " + _dragGroups.Count + " " + dragGroup);
        if (dragGroup.Dragging)
        {
            UpdateArrow(evt.localPosition, dragGroup.PuckEntityId);
        }
    }

    private void PointerMovedOnArrow(PointerMoveEvent evt)
    {
        var dragGroup = _dragGroups.First(x => x.Value.Arrow == evt.target).Value;
        //Debug.Log("PointerMovedOnArrow " + _dragGroups.Count + " " + dragGroup);
        if (dragGroup.Dragging)
        {
            UpdateArrow(dragGroup.Circle.WorldToLocal(evt.position), dragGroup.PuckEntityId);
        }
    }

    private void EndDrag(PointerUpEvent evt)
    {
        var dragGroupId = _dragGroups.FirstOrDefault(x => x.Value.Arrow == evt.target).Key;
        var dragGroup = _dragGroups[dragGroupId];
        //Debug.Log("EndDrag " + _dragGroups.Count + " " + dragGroup);
        dragGroup.Dragging = false;
        dragGroup.Arrow.SetEnabled(false);
        dragGroup.Arrow.SendToBack();

        // Absolute nonsense that I have to reassign it into the dictionary to get the setting to stick
        _dragGroups[dragGroupId] = dragGroup;

        OnAimPuckEvent?.Invoke(this);
    }
}
