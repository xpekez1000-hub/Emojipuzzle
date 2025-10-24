using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public enum EP_NodeState
{
    Noteset,
    Idle,
    Cacul,
    Result,
}
public class EP_Node : MonoBehaviour
{
    [SerializeField] private GameObject _borderGreen, _borderRed;
    [SerializeField] private SpriteRenderer _content;
    [SerializeField] private LineRenderer _line;
    [SerializeField] private Gradient _gradianGreen, _gradianRed;
    [SerializeField] private int _rowId;

    public int RowId => _rowId;
    public int _seflId;
    public int _oppId = -1;
    private EP_NodeState _state;
    public Action<EP_Node> _onClick;
   
    public void Setup(NodeData data)
    {
        _content.sprite = data.Spr;
        _seflId = data.MatchId;
        _state = EP_NodeState.Idle;
    }
    private void OnMouseDown()
    {
        if (_state != EP_NodeState.Idle)
            return;
        _onClick?.Invoke(this);
    }
    
    public void SetupNode()
    {
        _borderGreen.SetActive(true);
        _line.gameObject.SetActive(true);
    }
    public void ConnectNode(EP_Node node)
    {
        _line.SetPosition(0, transform.position);
        _line.SetPosition(1, node.transform.position);
        _line.colorGradient = _gradianGreen;
        _oppId = node._seflId;
    }
    public bool IsCorrect()
    {
        return _seflId == _oppId;
    }
    public bool IsConnect()
    {
        return _oppId != -1;
    }
    
    
}
