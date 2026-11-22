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

        animator.SetBool("isCrouch", Player.Instance.isCrouch);
        animator.SetFloat("moveValue", Player.Instance.input.MoveValue.x + Player.Instance.input.MoveValue.y);
    }

    private void Flip()
    {
        float moveX = Player.Instance.input.MoveValue.x;
        if (moveX > 0)
        {
            sprite.flipX = true;
            animator.SetBool("isSide", true);
        }
        else if (moveX < 0)
        {
            sprite.flipX = false;
            animator.SetBool("isSide", true);
        }
        else
        {
            animator.SetBool("isSide", false);
        }
    }
}
