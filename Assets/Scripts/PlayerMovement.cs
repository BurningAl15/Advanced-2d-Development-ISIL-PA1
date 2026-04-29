using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private static readonly int IsMoving = Animator.StringToHash("isMoving");

    private static readonly int IsDamaged = Animator.StringToHash("isDamaged");

    private static readonly int IsDead = Animator.StringToHash("isDead");

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Knockback")]
    [SerializeField] private float knockbackForce = 8f;

    [SerializeField] private float knockbackDuration = 0.2f;

    [Header("References")]
    [SerializeField] private Animator anim;

    private Rigidbody2D rgb;
    private PlayerInput playerInput;

    private Vector2 moveInput;
    private Vector2 moveDirection;

    private float lookAt;
    private bool isKnockback;
    private float knockbackTimer;
    private bool isDead;
    
    private void Awake()
    {
        rgb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
    }

    private void FixedUpdate()
    {
        if (isDead)
            return;

        if (isKnockback)
        {
            knockbackTimer -= Time.fixedDeltaTime;

            if (knockbackTimer <= 0f)
            {
                isKnockback = false;
                anim.SetBool(IsDamaged, false);
            }
            return;
        }

        Move();
    }

    private void Move()
    {
        moveDirection = Vector2.ClampMagnitude(moveInput, 1f);

        if (moveDirection.x > 0)
            lookAt = 0;
        else if (moveDirection.x < 0)
            lookAt = 180;

        transform.eulerAngles = new Vector3(0, lookAt, 0);
        rgb.linearVelocity = moveDirection * moveSpeed;
        anim.SetBool(IsMoving, moveDirection.sqrMagnitude > 0.01f);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Vector2 knockbackDirection = ((Vector2)transform.position - (Vector2)other.transform.position).normalized;
            OnHurt(knockbackDirection);
        }
    }

    public void OnHurt(Vector2 knockbackDirection)
    {
        isKnockback = true;
        knockbackTimer = knockbackDuration;
        rgb.linearVelocity = knockbackDirection * knockbackForce;
        anim.SetBool(IsMoving, false);
        anim.SetBool(IsDamaged, true);
    }

    public void OnDeath()
    {
        isDead = true;
        rgb.linearVelocity = Vector2.zero;
        anim.SetBool(IsMoving, false);
        anim.SetBool(IsDamaged, false);
        anim.SetTrigger(IsDead);
    }
}
