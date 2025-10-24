using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class NodeData
{
    public Sprite Spr;
    public int MatchId;
}
[CreateAssetMenu(fileName = "LevelData",menuName ="Level/LevelData")]
public class LevelData : ScriptableObject
{
    [SerializeField] private List<NodeData> _row1;
    [SerializeField] private List<NodeData> _row2;
    public List<NodeData> Row1 => _row1;
    public List<NodeData> Row2 => _row2;
    
   
}
