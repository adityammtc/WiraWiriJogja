using UnityEngine;
using UnityEngine.UI;

public class GameUIManager : MonoBehaviour
{
    [Header("Tutorial UI")]
    public GameObject tutorialPanel; // The big panel
    public GameObject helpButton;    // The top-left button

    [Header("Interaction UI")]
    public GameObject talkButton;    // The "Talk" button that appears

    void Start()
    {
        // 1. When scene starts, show tutorial automatically
        OpenTutorial();
    }

    public void OpenTutorial()
    {
        tutorialPanel.SetActive(true);
        helpButton.SetActive(false); // Hide help button while reading
        
        // PAUSE the game time so player can't move
        Time.timeScale = 0; 
    }

    public void CloseTutorial()
    {
        tutorialPanel.SetActive(false);
        helpButton.SetActive(true); // Show help button again
        
        // UNPAUSE the game
        Time.timeScale = 1;
    }

    // Call this to Show/Hide the talk button
    public void SetTalkButtonActive(bool isActive)
    {
        talkButton.SetActive(isActive);
    }
}