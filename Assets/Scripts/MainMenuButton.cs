using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class MainMenuButton : MonoBehaviour
{

    [SerializeField] private UnityEvent OnClickEvent;
    public MainMenu mainMenu;
    public TMP_Text buttonText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainMenu.gazeInteractor.raycastLength = mainMenu.raycastLengths[mainMenu.currentRaycastLength];
        mainMenu.characterMovement.speed = mainMenu.speeds[mainMenu.currentSpeed];
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnClick() {
        OnClickEvent.Invoke();
    }

    public void Resume() {
        mainMenu.CloseMenu();
    }

    public void RaycastLength() {
        mainMenu.currentRaycastLength = (mainMenu.currentRaycastLength + 1) % mainMenu.raycastLengths.Count;
        buttonText.text = "Raycast Length: " + mainMenu.raycastLengths[mainMenu.currentRaycastLength].ToString() + "m";
        mainMenu.gazeInteractor.raycastLength = mainMenu.raycastLengths[mainMenu.currentRaycastLength];
    }

    public void Speed() {
        List<string> speedLabels = new(){"Low", "Medium", "High"};
        mainMenu.currentSpeed = (mainMenu.currentSpeed + 1) % mainMenu.speeds.Count;
        mainMenu.characterMovement.speed = mainMenu.speeds[mainMenu.currentSpeed];
        buttonText.text = "Speed: " + speedLabels[mainMenu.currentSpeed];
    }

    public void Inventory() {
        GameObject.Find("Inventory").GetComponent<InventoryController>().OpenInventory();
    }

    public void Quit() {
        Application.Quit();
    }
}
