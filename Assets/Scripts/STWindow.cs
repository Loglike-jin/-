using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class STWindow : EditorWindow
{
    private STGraphView _graphView;
    [MenuItem("ST Tools/Open ST Graph")]
    public static void OpenWindow()
    {
        STWindow window = GetWindow<STWindow>();
        window.titleContent = new GUIContent("ST StateTree");
    }
    private void OnEnable()
    {
        _graphView = new STGraphView();
        _graphView.StretchToParentSize();
        rootVisualElement.Add(_graphView);
    }
}