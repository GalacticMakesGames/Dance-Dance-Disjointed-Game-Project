using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public GameObject controlsScreen;

    private bool controlsScreenActive = false;

    void Start()
    {
        controlsScreen.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && controlsScreenActive == true)
        {
            controlsScreen.SetActive(false);
            controlsScreenActive = false;
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene");
        Debug.Log("Start Game");
    }

    public void ControlsMenu()
    {
        controlsScreen.SetActive(true);
        controlsScreenActive = true;
    }

    public void Exit()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }

    public void ControlsMenuBackButton()
    {
        controlsScreen.SetActive(false);
        controlsScreenActive = false;
    }
}
