using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StateTree", menuName = "ST_Tools/StateTree")]
public class STGraphData : ScriptableObject
{
    [HideInInspector] public List<string> nodeNames = new List<string>(); 
}