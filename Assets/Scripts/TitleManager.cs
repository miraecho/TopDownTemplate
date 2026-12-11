using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleManager : MonoBehaviour
{
    public Slider volumeSlider;
    [SerializeField] private GameObject loadMenu;
    [SerializeField] private GameObject settingsMenu;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void NewGame() 
    {
        SceneManager.LoadScene(0);
    }

    public void ContinueGame() 
    {
        SceneManager.LoadScene(0);
    }

    public void QuitGame() 
    {
        Application.Quit();
    }

    public void VolumeChange() 
    {
        AudioListener.volume = volumeSlider.value; 
    }

    public void LoadMenuToggle()
    {
        if (loadMenu.activeSelf)
        {
            loadMenu.SetActive(false);
        }
        else 
        {
            loadMenu.SetActive(true);
        }
    }

    public void SettingsMenuToggle()
    {
        if (settingsMenu.activeSelf)
        {
            settingsMenu.SetActive(false);
        }
        else
        {
            settingsMenu.SetActive(true);
        }
    }
}
