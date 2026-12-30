using UnityEngine;
using UnityEngine.InputSystem;

public class AdinToySprite : MonoBehaviour
{
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Vector2 facing;
    public float speed = 3f;

    void Awake()
    {
        // Set the Animator
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Walk()
    {
        if (anim == null || spriteRenderer == null)
        {
            return;
        }

        if (facing != Vector2.zero)
        {
            anim.SetFloat("XInput", facing.x);
            anim.SetFloat("YInput", facing.y);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null)
        {
            float x = 0f;
            float y = 0f;

            if (Keyboard.current.leftArrowKey.isPressed)
            {
                anim.SetBool("isWalking", true);
                x = -1f;
            }
            else
            {
                anim.SetBool("isWalking", false);
            }

            if (Keyboard.current.rightArrowKey.isPressed)
            {
                anim.SetBool("isWalking", true);
                x = 1f;
            }
            else
            {
                anim.SetBool("isWalking", false);
            }

            facing = new Vector2(x, y).normalized;
        }
        Walk();
    }

    private void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = facing * speed;
        }
    }
}
