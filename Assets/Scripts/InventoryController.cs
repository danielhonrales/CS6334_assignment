using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryController : MonoBehaviour
{

    public GameObject cameraObject;
    public GameObject mainMenu;
    public List<GameObject> inventory;
    public GameObject inventoryMenu;
    public List<GameObject> menuSlots;
    public int currentSlot = 0;
    public List<Texture> textures;
    public bool interactable;

    public CharacterMovement characterMovement;
    public ControllerInteractor controllerInteractor;
    public GazeInteractor gazeInteractor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventory = new();
        interactable = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (inventoryMenu.activeSelf && interactable) {
            int verticalJs = (Input.GetAxis("Vertical") == 0) ? 0 : Math.Sign(Input.GetAxis("Vertical") * -1);
            if (verticalJs != 0) {
                StartCoroutine(CooldownMenu());
                SetSlot((currentSlot + verticalJs) % menuSlots.Count);
            }

            if (Input.GetButton("js5") || Input.GetKeyDown(KeyCode.Q)) {
                StartCoroutine(CooldownMenu());
                SelectSlot();
            }
        }
    }

    public bool AddInventory(GameObject gameObject) {
        if (inventory.Count < 3) {
            inventory.Add(gameObject);
            gameObject.SetActive(false);
            return true;
        } else {
            return false;
        }
    }

    public void OpenInventory() {
        StartCoroutine(CooldownMenu());
        inventoryMenu.SetActive(true);
        mainMenu.SetActive(false);  
        controllerInteractor.UngrabObject();
        gazeInteractor.teleportation.NoTerrainHit();

        foreach (GameObject slot in menuSlots) {
            slot.GetComponent<Image>().color = Color.white;
        }

        for (int i = 0; i < inventory.Count; i++) {
            GameObject sprite = menuSlots[i].transform.Find("Sprite").gameObject;
            sprite.SetActive(true);
            if (inventory[i].name.Contains("TrashCube")) {
                sprite.GetComponent<RawImage>().texture = textures[0];
            } else if (inventory[i].name.Contains("Tumbleweed")) {
                sprite.GetComponent<RawImage>().texture = textures[1];
            }
        }

        for (int i = inventory.Count; i < menuSlots.Count; i++) {
            GameObject sprite = menuSlots[i].transform.Find("Sprite").gameObject;
            sprite.SetActive(false);
        }

        SetSlot(0);
    }

    public void SetSlot(int newSlot) {
        if (newSlot < 0) {
            newSlot = menuSlots.Count + newSlot;
        }
        menuSlots[currentSlot].GetComponent<Image>().color = Color.white;
        currentSlot = newSlot;
        menuSlots[newSlot].GetComponent<Image>().color = Color.yellow;
    }

    public void SelectSlot() {
        CloseMenu();
        if (currentSlot < inventory.Count) {
            GameObject selectedObject = inventory[currentSlot];
            inventory.Remove(selectedObject);
            selectedObject.SetActive(true);
            controllerInteractor.GrabObject(selectedObject);
        }
    }

    public void CloseMenu() {
        characterMovement.enabled = true;
        controllerInteractor.enabled = true;
        gazeInteractor.enabled = true;
        inventoryMenu.SetActive(false);
    }

    public IEnumerator CooldownMenu() {
        interactable = false;
        yield return new WaitForSeconds(0.25f);
        interactable = true;
    }

    void OnEnable()
    {
        StartCoroutine(CooldownMenu());
        interactable = true;
    }
}
