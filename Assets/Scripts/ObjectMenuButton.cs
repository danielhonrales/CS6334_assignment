using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ObjectMenuButton : MonoBehaviour
{

    public ObjectMenu objectMenu;
    public RawImage rawImage;
    public bool hovered;
    [SerializeField] private UnityEvent OnClickEvent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (hovered) {
            rawImage.color = Color.yellow;
            // Enable button click
            if (Input.GetButtonDown("js5") || Input.GetKeyDown(KeyCode.T)) {
                OnClick();
            }
        } else {
            rawImage.color = Color.white;
        }
    }

    public void OnClick() {
        StartCoroutine(OnClickVisuals());
        OnClickEvent.Invoke();
    }

    private IEnumerator OnClickVisuals() {
        Color originalColor = rawImage.color;
        rawImage.color = Color.gray;
        yield return new WaitForSeconds(0.1f);
        rawImage.color = originalColor;
    }

    public void CloseMenu() {
        objectMenu.gameObject.SetActive(false);
        GameObject.Find("Character").GetComponent<CharacterMovement>().enabled = true;
        GameObject.Find("Character").GetComponent<GazeInteractor>().ResetRaycastLength();
    }

    public void Grab() {
        GameObject.Find("Character").GetComponent<ControllerInteractor>().GrabObject(objectMenu.parentObject);
        CloseMenu();
    }

    public void Store() {
        bool added = GameObject.Find("Inventory").GetComponent<InventoryController>().AddInventory(objectMenu.parentObject);
        if (!added) {
            rawImage.color = Color.red;
            StartCoroutine(objectMenu.AlertFullInventory());
        } else {
            CloseMenu();
        }
    }

    public void Destroy()
    {
        GameObject.Find("Character").GetComponent<ControllerInteractor>().destroyedObjects.Add(objectMenu.parentObject);
        objectMenu.parentObject.SetActive(false);
        CloseMenu();
    }
}
