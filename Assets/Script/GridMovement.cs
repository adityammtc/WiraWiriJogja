using UnityEngine;
using System.Collections;

public class GridMovement : MonoBehaviour
{
    public float moveSpeed = 5.0f;
    public float gridSize = 1.0f;
    public GameUIManager uiManager;

    [Header("Rotation")]
    [Tooltip("Apakah karakter berputar menghadap arah gerak?")]
    public bool rotateToFaceDirection = true;
    [Tooltip("Kecepatan rotasi (semakin tinggi semakin cepat)")]
    public float rotationSpeed = 10f;

    private bool isMoving = false;
    public bool canMove = true;

    private Vector3 targetPosition;
    private Vector3 startPosition;
    private Vector3 lastMoveDirection = Vector3.forward;

    private NPCInteractable currentTargetNPC;

    void Update()
    {
        CheckForNPC();

        if (Time.timeScale == 0) return;
        if (isMoving || !canMove) return;

        // Smooth rotation towards last move direction
        if (rotateToFaceDirection && lastMoveDirection != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(lastMoveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotationSpeed);
        }

        Vector3 direction = Vector3.zero;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) direction = Vector3.forward;
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) direction = Vector3.back;
        else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) direction = Vector3.left;
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) direction = Vector3.right;

        if (direction != Vector3.zero)
        {
            lastMoveDirection = direction;
            StartCoroutine(Move(direction));
        }
    }

    void CheckForNPC()
    {
        int layerMask = 1 << LayerMask.NameToLayer("Interactable");

        // Check all 4 directions for nearby NPC, prioritize facing direction
        Vector3[] directions = { lastMoveDirection, Vector3.forward, Vector3.back, Vector3.left, Vector3.right };

        foreach (Vector3 dir in directions)
        {
            if (Physics.Raycast(transform.position, dir, out RaycastHit hit, gridSize, layerMask))
            {
                NPCInteractable npc = hit.collider.GetComponent<NPCInteractable>();
                if (npc != null)
                {
                    uiManager.SetTalkButtonActive(true);
                    currentTargetNPC = npc;
                    return;
                }
            }
        }

        uiManager.SetTalkButtonActive(false);
        currentTargetNPC = null;
    }

    public void OnTalkButtonClick()
    {
        if (currentTargetNPC != null)
        {
            FreezeMovement();
            uiManager.SetTalkButtonActive(false);
            currentTargetNPC.Interact();
        }
    }

    private IEnumerator Move(Vector3 direction)
    {
        isMoving = true;
        startPosition = transform.position;
        targetPosition = startPosition + (direction * gridSize);

        if (IsPathBlocked(targetPosition))
        {
            isMoving = false;
            yield break;
        }

        // Snap rotation immediately when starting to move
        if (rotateToFaceDirection)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        float elapsedTime = 0;
        while (elapsedTime < 1f)
        {
            transform.position = Vector3.Lerp(startPosition, targetPosition, elapsedTime);
            elapsedTime += Time.deltaTime * moveSpeed;
            yield return null;
        }

        transform.position = targetPosition;
        isMoving = false;
    }

    private bool IsPathBlocked(Vector3 targetPos)
    {
        Vector3 direction = targetPos - transform.position;
        int layerMask = (1 << LayerMask.NameToLayer("Obstacle")) | (1 << LayerMask.NameToLayer("Interactable"));
        return Physics.Raycast(transform.position, direction, gridSize, layerMask);
    }

    public void FreezeMovement() { canMove = false; }
    public void UnfreezeMovement() { canMove = true; }
}
