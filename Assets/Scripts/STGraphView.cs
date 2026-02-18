using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

public class STGraphView : GraphView
{
    public STGraphView()
    {
        Insert(0, new GridBackground());
        style.backgroundColor = new Color(0.12f, 0.12f, 0.12f);
        this.AddManipulator(new ContentDragger());
        this.AddManipulator(new ContentZoomer());
        style.flexGrow = 1;
    }
}