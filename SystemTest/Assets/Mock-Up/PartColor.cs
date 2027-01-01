using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PartColor : MonoBehaviour
{
    public Arm RArmToPaint;
    public bool IsRArm;
    public Arm LArmToPaint;
    public bool IsLArm;
    public Leg LegToPaint;
    public bool IsLeg;
    public Head HeadToPaint;
    public bool IsHead;
    public Chest ChestToPaint;
    public bool IsChest;
    public PartPainter painter;
    public PainterOption _thisType;

    public float activationdelay;
    public bool _isSelected;
    public bool _Activated;
    public bool _CanBeSelected;

    public Animator _pulsControl;
    public AudioSource Sound;
    public AudioClip ActSound;
    public ConsoleControls controls;
    public PartSelector selector;

    public Color color;
    public int ReqScore;
    public TextMeshProUGUI ReqText;
    public Image colorCatalog;
    public GameObject candado;

    void Start()
    {
        colorCatalog.color = color;

        if (ReqScore > LifeTraker.Instance.RunScore)
        {
            candado.SetActive(true);
            _CanBeSelected = false;
            ReqText.text= ReqScore.ToString();

        }
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && _isSelected && !_Activated)
        {
            _Activated = true;
            StartCoroutine(Action());
        }
    }
    public void Select()
    {
        _pulsControl.SetBool("Selected", true);
        _isSelected = true;

        if (_thisType == PainterOption.Color1)
        {
            if (IsRArm)
            {
                RArmToPaint.SetColor1(color);
            }

            if (IsLArm)
            {
                LArmToPaint.SetColor1(color);
            }
            
            if (IsLeg)
            {
                LegToPaint.SetColor1(color);
            }
            
            if (IsHead)
            {
                HeadToPaint.SetColor1(color);
            } 

            if (IsChest)
            {
                ChestToPaint.SetColor1(color);
            }
        }

        if (_thisType == PainterOption.Color2)
        {
            if (IsRArm)
            {
                RArmToPaint.SetColor2(color);
            }

            if (IsLArm)
            {
                LArmToPaint.SetColor2(color);
            }

            if (IsLeg)
            {
                LegToPaint.SetColor2(color);
            }

            if (IsHead)
            {
                HeadToPaint.SetColor2(color);
            }

            if (IsChest)
            {
                ChestToPaint.SetColor2(color);
            }
        }
        
        if (_thisType == PainterOption.Back || _thisType == PainterOption.Pass || _thisType == PainterOption.End)
        {
            if (IsRArm)
            {
                RArmToPaint.SetColor();
            }

            if (IsLArm)
            {
                LArmToPaint.SetColor();
            }

            if (IsLeg)
            {
                LegToPaint.SetColor();
            }

            if (IsHead)
            {
                HeadToPaint.SetColor();
            }

            if (IsChest)
            {
                ChestToPaint.SetColor();
            }
        }
    }
    public void DeSelect()
    {
        _pulsControl.SetBool("Selected", false);
        _isSelected = false;
    }
    public void Clean()
    {
        IsRArm = false;
        IsLArm = false;
        IsLeg = false;
        IsHead = false;
        IsChest = false;
        RArmToPaint = null;
        LArmToPaint = null;
        LegToPaint = null;
        HeadToPaint = null;
        ChestToPaint = null;
    }
    public IEnumerator Action()
    {
        _pulsControl.SetTrigger("Click");
        Sound.PlayOneShot(ActSound);

        yield return new WaitForSeconds(activationdelay);

        if (_thisType == PainterOption.Color1)
        {
            if (IsRArm)
            {
                ColorCordination.Instance.Rightcolor1 =color;
            }

            if (IsLArm)
            {
                ColorCordination.Instance.Leftcolor1 = color;
            }

            if (IsLeg)
            {
                ColorCordination.Instance.Legscolor1 = color;
            }

            if (IsHead)
            {
                ColorCordination.Instance.Headcolor1 = color;
            }

            if (IsChest)
            {
                ColorCordination.Instance.Chestcolor1 = color;
            }

            _Activated = false;
            painter.nextColumn();
        }
        if (_thisType == PainterOption.Color2)
        {
            if (IsRArm)
            {
                ColorCordination.Instance.Rightcolor2 = color;
            }

            if (IsLArm)
            {
                ColorCordination.Instance.Leftcolor2 = color;
            }

            if (IsLeg)
            {
                ColorCordination.Instance.Legscolor2 = color;
            }

            if (IsHead)
            {
                ColorCordination.Instance.Headcolor2 = color;
            }

            if (IsChest)
            {
                ColorCordination.Instance.Chestcolor2 = color;
            }
            selector.IsOn = true;
            _Activated = false;
            controls.IsColoring = false;
            painter.End();
        }
        if (_thisType == PainterOption.Pass)
        {
            _Activated = false;
            painter.nextColumn();
        }
        if (_thisType == PainterOption.End)
        {
            selector.IsOn = true;
            _Activated = false;
            controls.IsColoring = false;
            painter.End();
        }
        if(_thisType == PainterOption.Back)
        {
            _Activated = false;
            painter.backColumn();
        }
    }
}
public enum PainterOption
{
    Color1, Color2, Pass, End, Back
}
