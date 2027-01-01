using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ButtumColor : ButtomAction
{
    public Color color;

    public Image colorCatalog;
    public GameObject candado;


    public int ReqScore;


    public PartsToPaint partsToPaint;
    public void Awake()
    {
        if(colorCatalog!=null) colorCatalog.color = color;

        if (ReqScore > LifeTraker.Instance.RunScore)
        {
            candado.SetActive(true);
            _CanBeSelected = false;
        } 
    }

    public override void Start()
    {
        if (_label != null) _label.text = ReqScore.ToString();
        if (ReqScore == -1) _label.text = "Back";
    }
    public override void Select()
    {
        base.Select();
        if(_thisType == ButtomType.Color1)
        {
            partsToPaint.PaintColor1(color);
        }
        if (_thisType == ButtomType.Color2)
        {
            partsToPaint.PaintColor2(color);
        }
        if (_thisType == ButtomType.ColorBack)
        {
            partsToPaint.PaintThem();
        }
    }

    public override void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && _isSelected && !_Activated)
        {
            _Activated = true;
            StartCoroutine(SetColor());
        }
    }
    public IEnumerator SetColor()
    {
        _pulsControl.SetTrigger("Click");
        if (_thisType == ButtomType.Color1)
        {
            ColorCordination.Instance.Rightcolor1 = color;
            ColorCordination.Instance.Leftcolor1 = color;
            ColorCordination.Instance.Headcolor1 = color;
            ColorCordination.Instance.Legscolor1 = color;
            ColorCordination.Instance.Chestcolor1 = color;
        }
        if (_thisType == ButtomType.Color2)
        {
            ColorCordination.Instance.Rightcolor2 = color;
            ColorCordination.Instance.Leftcolor2 = color;
            ColorCordination.Instance.Headcolor2 = color;
            ColorCordination.Instance.Legscolor2 = color;
            ColorCordination.Instance.Chestcolor2 = color;
        }

        yield return new WaitForSeconds(activationdelay);

        ResetMenu();
        DeSelect();
        _Activated = false;   
        ChangeMenu();
    }
}
