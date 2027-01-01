using System;
using System.Collections;
using UnityEngine;

public class CamToSplit : MonoBehaviour
{
    public Camera MainCam;
    public Camera SplitCam;
    public Rect MainGarage;
    public Rect MainSelect;
    public Rect SplitGarage;
    public Rect SplitSelect;
    public float Cam2XToSplit;

    public float Cam2XToGarage;

    public GameObject Selector;
    public GameObject GarageMenu;
    public Transform oldcampos;
    public Transform newcampos;


    public float panDegree;

    public void SplitIt()
    {
        Debug.Log("Spliting");
        SplitCam.gameObject.SetActive(true);
        //StartCoroutine(Spliting());
        MainCam.rect = MainSelect;
        MainCam.transform.position = newcampos.position;
        SplitCam.rect = SplitSelect;
        Selector.SetActive(true);
    }
    public IEnumerator Spliting()
    {
        SplitCam.rect = new Rect(1 - panDegree*Time.deltaTime, 0, 1, 1);
        MainCam.rect = new Rect(MainCam.rect.x - panDegree*Time.deltaTime, 0, 1, 1);
        if (SplitCam.rect.x > Cam2XToSplit)
        {
            yield return new WaitForEndOfFrame();
            StartCoroutine(Spliting());
        }
        else
        {
            MainCam.rect = new Rect(-0.5f, 0, 1, 1);
            SplitCam.rect = new Rect(0.5f, 0, 1, 1);
        }
    }

    public void BackToGarage()
    {
        //StartCoroutine(Merge());
        MainCam.rect = MainGarage;
        MainCam.transform.position = oldcampos.position;
        SplitCam.rect = SplitGarage;
        GarageMenu.SetActive(true);
        SplitCam.gameObject.SetActive(false);
        Selector.SetActive(false);
    }
    public IEnumerator Merge()
    {
        SplitCam.rect = new Rect(1 + panDegree * Time.deltaTime, 0, 1, 1);
        if (SplitCam.rect.x < Cam2XToSplit)
        {
            yield return new WaitForEndOfFrame();
            StartCoroutine(Merge());
        }
        else
        {
            MainCam.rect = new Rect(0, 0, 1, 1);
            SplitCam.rect = new Rect(1, 0, 1, 1);
            SplitCam.gameObject.SetActive(false);
        }
    }
}
