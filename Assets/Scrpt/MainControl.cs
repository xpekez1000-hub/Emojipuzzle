using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class MainControl : MonoBehaviour
{
    [SerializeField] private Image _slideHandle;
    [SerializeField] private float _duration;
    private IEnumerator Start()
    {
        float value = 0;
        while(value < 1)
        {
            value += Time.deltaTime / _duration;
            _slideHandle.fillAmount = value;
            yield return null;
        }
        Debug.Log("done loading");
    }
    // Start is called before the first frame update
    
}
