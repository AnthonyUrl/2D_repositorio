using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    Animator anim;
    Player player;
    PlayerMovement playerMovement;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        player = GetComponentInParent<Player>();
        playerMovement = player.GetComponent<PlayerMovement>();
    }

    public void Run(float movementInput)
    {
        FlipCharacter(movementInput);
        if(movementInput != 0)
        {
            anim.SetBool(Constants.ANIMATIONS.PLAYER.RUNNING_BOOL, true);
        }
        else
        {
            anim.SetBool(Constants.ANIMATIONS.PLAYER.RUNNING_BOOL, false);
        }
    }

    private void FlipCharacter(float movementInput)
    {
        if(movementInput > 0) // Derecha
        {
            player.transform.eulerAngles = Vector3.zero;
        }
        else if(movementInput < 0) // Izquierda
        {
            player.transform.eulerAngles = new Vector2(0, 180);
        }
    }

    public void Jump()
    {
        anim.SetTrigger(Constants.ANIMATIONS.PLAYER.JUMP_TRIGGER);
    }

    public void TriggerAttack()
    {
        FlipOnAttack();
        anim.SetTrigger(Constants.ANIMATIONS.PLAYER.ATTACK_TRIGGER);
    }

    private void FlipOnAttack()
    {
        if(playerMovement == null) return;

        float currentInput = playerMovement.CurrentHorizontalInput;

        if(!Mathf.Approximately(currentInput, 0f)) return;

        int dir = playerMovement.LastDirection;
        if(dir > 0)
        {
            player.transform.eulerAngles = Vector3.zero;
        }
        else if(dir < 0)
        {
            player.transform.eulerAngles = new Vector2(0, 180);
        }
    }

    public void Dash()
    {
        //print("Dashing animation!");
    }

    // Se ejecuta desde un evento de animacion
    public void AttackEvent() => player.AttackEvent();
}
