using UnityEngine;

public class ChestInteraction : MonoBehaviour
{
    private Animator anim;
    private bool isOpened = false;
    private Movement playerMovement;

    public enum Ability
    {
        DoubleJump,
        Sprint
    }

    public Ability abilityToUnlock;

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

        if (abilityToUnlock == Ability.DoubleJump)
        {
            playerMovement.canDoubleJump = true;
            Debug.Log("Double jump unlocked!");
        }

        else if (abilityToUnlock == Ability.Sprint)
        {
            playerMovement.canSprint = true;
            Debug.Log("Sprint unlocked!");
        }
    }
}
