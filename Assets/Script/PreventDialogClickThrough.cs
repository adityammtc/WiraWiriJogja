using UnityEngine;
using UnityEngine.EventSystems;
using Fungus;

public class PreventDialogClickThrough : MonoBehaviour
{
    private DialogInput dialogInput;

    void Start()
    {
        dialogInput = GetComponent<DialogInput>();
    }

    void Update()
    {
        if (dialogInput == null) return;

        // NEW LOGIC:
        // Only disable the Dialog if the mouse is OVER UI *AND* being CLICKED.
        // If just hovering (like after pressing Auto), keep it ENABLED so Auto Mode works.
        
        if (EventSystem.current.IsPointerOverGameObject() && Input.GetMouseButton(0))
        {
            dialogInput.enabled = false;
        }
        else
        {
            dialogInput.enabled = true;
        }
    }
}