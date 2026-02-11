using System;
using UnityEngine;

public class Tree : MonoBehaviour
{
    void Start()
    {
        if(Array.Exists(GameManager.questData?.predefine_objects, n => n == "TREE"))
        {
            gameObject.SetActive(true);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
