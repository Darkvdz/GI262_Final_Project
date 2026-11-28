using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer sprite;


    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();

        sprite = animator.GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        // for testing
        // animator.SetBool("isCrouch", true);
    }

    private void Update()
    {
        Flip();


        bool crouch = Player.Instance.isCrouch || Player.Instance.forceCrouch;
        //print($"Crouch : {crouch}");

        animator.SetBool("isCrouch", crouch);

        if (Player.Instance.input.MoveValue.x != 0 || Player.Instance.input.MoveValue.y != 0)
        {
            animator.SetInteger("moveValue", 1);
        }
        else
        {
            animator.SetInteger("moveValue", 0);
        }
    }

    private void Flip()
    {
        float moveX = Player.Instance.input.MoveValue.x;

        //print(moveX);
        if (moveX > 0)
        {
            sprite.flipX = true;
            animator.SetBool("isSide", true);
            animator.SetInteger("moveX", 1);
        }
        else if (moveX < 0)
        {
            sprite.flipX = false;
            animator.SetBool("isSide", true);
            animator.SetInteger("moveX", 1);
        }
        else
        {
            animator.SetInteger("moveX", 0);
            animator.SetBool("isSide", false);
        }
    }
}
