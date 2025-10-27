using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class ResultPopup : MonoBehaviour
{
    [SerializeField] private Image _slide;
    [SerializeField] private TMP_Text _percentText;
    [SerializeField] private float _duration;
    [SerializeField] private GameObject _donetion;

    // Start is called before the first frame update
   private IEnumerator Start()
    {
        float start = User.Percent - 0.5f;
        float end = User.Percent;
        float timer = 0;
        float delta = (end - start) * Time.deltaTime / _duration;
        _slide.fillAmount = start;
        while(timer < _duration)
        {
            _slide.fillAmount += delta;
            timer += Time.deltaTime;
            int percent = (int)(_slide.fillAmount * 100f);
            _percentText.text = $"{percent}%";
            yield return null;
        }
        Debug.Log("done load");
    }

   


}
