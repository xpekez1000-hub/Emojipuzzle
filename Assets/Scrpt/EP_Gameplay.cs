using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EP_Gameplay : MonoBehaviour
{
    [SerializeField] private List<EP_Node> _row1;
    [SerializeField] private List<EP_Node> _row2;
    [SerializeField] private TMP_Text _levelDisplay;
    private LevelData _levelData;
    private EP_Node _node1, _node2;
    void Start()
    {
        _levelData = Resources.Load<LevelData>($"Lv{User.LevelId}");
        for(int i = 0; i < _row1.Count; i++)
        {
            _row1[i].Setup(_levelData.Row1[i]);
            _row1[i]._onClick += ClickNode;
        }
        for(int i = 0; i < _row2.Count; i++)
        {
            _row2[i].Setup(_levelData.Row2[i]);
            _row2[i]._onClick += ClickNode;
        }

    }
  
    private bool CheckWin()
    {
        foreach (var node in _row1)
        {
            if (!node.IsCorrect())
                return false;
        }
        foreach (var node in _row2)
        {
            if (!node.IsCorrect())
                return false;
        }
        return true;
    }


    private bool CheckAllConnect()
    {
        foreach (var node in _row1)
        {
            if (!node.IsConnect())
                return false;
        }
        foreach (var node in _row2)
        {
            if (!node.IsConnect())
                return false;
        }
        return true;
    }

        public void ClickNode(EP_Node node)
    {
        if (_node1 == null)
        {
            _node1 = node;
            _node1.SetupNode();
        }
        else if(_node1.RowId != node.RowId)
        {
            _node2 = node;
            _node1.ConnectNode(_node2);
            _node2._oppId = _node1._seflId;

            if (CheckAllConnect())
            {
                if (CheckWin())
                {
                    Win();
                }
                else
                {
                    Lose();
                }
            }

            _node1 = null;
            _node2 = null;
        }
    }

    void Win()
    {
        Debug.Log("Win");
        User.LevelId++;
        SceneManager.LoadScene("EmojiPuzze", LoadSceneMode.Single);
    }
   
    void Lose()
    {
        Debug.Log("lose");
        SceneManager.LoadScene("EmojiPuzze", LoadSceneMode.Single);
    }
}
