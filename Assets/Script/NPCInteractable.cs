using UnityEngine;
using Fungus; // Required to talk to Fungus

public class NPCInteractable : MonoBehaviour
{
    [Header("Fungus Settings")]
    public Flowchart targetFlowchart; // Drag the Flowchart object here
    public string blockName = "Start"; // The exact name of the Block to run

    public void Interact()
    {
        if (targetFlowchart != null && !string.IsNullOrEmpty(blockName))
        {
            // Execute the specific block in the Flowchart
            targetFlowchart.ExecuteBlock(blockName);
        }
        else
        {
            Debug.LogError("Flowchart or Block Name is missing on " + gameObject.name);
        }
    }
}