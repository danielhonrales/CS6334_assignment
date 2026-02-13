using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ObjectMenu : MonoBehaviour
{

    public GameObject parentObject;
    public GameObject cameraObject;
    public GameObject fullInventoryAlert;
    public GameObject wheel;

    private Color originalColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        parentObject = transform.parent.gameObject;
        cameraObject = GameObject.Find("Main Camera");
        originalColor = wheel.GetComponent<RawImage>().color;
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(transform.position, cameraObject.transform.position) > 1) {
            OrientToPlayer();
        }
    }

    public IEnumerator AlertFullInventory() {
        fullInventoryAlert.SetActive(true);
        wheel.GetComponent<RawImage>().color = Color.red;
        yield return new WaitForSeconds(2);
        fullInventoryAlert.SetActive(false);
        wheel.GetComponent<RawImage>().color = originalColor;
    }

    void OnEnable()
    {
        parentObject = transform.parent.gameObject;
        cameraObject = GameObject.Find("Main Camera");

        OrientToPlayer();
    }

    public void OrientToPlayer() {
        transform.LookAt(cameraObject.transform);
        Vector3 targetPos = parentObject.transform.position + transform.forward;
        transform.position = targetPos;
        transform.LookAt(cameraObject.transform);
    }
}
