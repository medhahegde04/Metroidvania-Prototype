using UnityEngine;

public class ChestInteraction : MonoBehaviour
{
    private Animator anim;
    private bool isOpened = false;

    private Movement playerMovement;

    void Start()
    {
        anim = GetComponent<Animator>();

        playerMovement = FindFirstObjectByType<Movement>();
    }

    public void OpenChest()
    {
        if (isOpened)
            return;

        isOpened = true;
        anim.SetTrigger("Open");
        playerMovement.canDoubleJump = true;

        Debug.Log("Double jump unlocked!");
    }
}