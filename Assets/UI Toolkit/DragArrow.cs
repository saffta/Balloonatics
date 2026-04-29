using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

[UxmlElement]
public partial class DragArrow : VisualElement
{
    [UxmlAttribute]
    [CreateProperty]
    public Vector3 ForceVector { get; set; }
}
