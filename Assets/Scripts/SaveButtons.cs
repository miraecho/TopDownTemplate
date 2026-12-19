using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveButtons : MonoBehaviour
{
    public void ButtonClick(int s) 
    {
        GameObject.FindGameObjectWithTag("SaveManager").GetComponent<SaveController>().SaveGame(s);
    }
}
