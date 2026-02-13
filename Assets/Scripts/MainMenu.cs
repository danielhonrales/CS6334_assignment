using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{

    public List<MainMenuButton> menuButtons = new();
    public int currentButton = 0;
    public bool interactable = true;

    public List<int> speeds = new(){5, 10, 20};
    public int currentSpeed = 0;

    public List<int> raycastLengths = new(){1, 10, 50};
    public int currentRaycastLength = 0;
    public InventoryController inventory;
    
    public CharacterMovement characterMovement;
    public ControllerInteractor controllerInteractor;
    public GazeInteractor gazeInteractor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetButton(0);
    }

    // Update is called once per frame
    void Update()
    {
        if (interactable) {
            int verticalJs = (Input.GetAxis("Vertical") == 0) ? 0 : Math.Sign(Input.GetAxis("Vertical") * -1);

            if (verticalJs != 0) {
                StartCoroutine(CooldownMenu());
                SetButton((currentButton + verticalJs) % menuButtons.Count);
            }

            if (Input.GetButton("js5") || Input.GetKeyDown(KeyCode.Q)) {
                StartCoroutine(CooldownMenu());
                menuButtons[currentButton].OnClick();
            }
        }
    }

    public void SetButton(int newButton) {
        if (newButton < 0) {
            newButton = menuButtons.Count + newButton;
        }
        menuButtons[currentButton].GetComponent<Image>().color = Color.white;
        currentButton = newButton;
        menuButtons[currentButton].GetComponent<Image>().color = Color.yellow;
    }

    public void CloseMenu() {
        characterMovement.enabled = true;
        controllerInteractor.enabled = true;
        gazeInteractor.enabled = true;
        gameObject.SetActive(false);
    }

    public IEnumerator CooldownMenu() {
        interactable = false;
        yield return new WaitForSeconds(0.25f);
        interactable = true;
    }

    void OnEnable()
    {
        interactable = true;
    }
}
