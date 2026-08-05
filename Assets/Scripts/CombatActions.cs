using UnityEngine;
using UnityEngine.InputSystem;

public class CombatActions : MonoBehaviour
{
    public SwordHitbox swordHitbox;

    private Animator animator;

    public float attackCooldown = 1f;
    private float nextAttackTime = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && Time.time >= nextAttackTime)
        {
            Attack();
        }
    }

    void Attack()
    {
        animator.SetTrigger("Attack");

        // Enable sword damage during the attack animation
        swordHitbox.EnableHitbox();

        // Start cooldown
        nextAttackTime = Time.time + attackCooldown;
    }

    // This is called by an Animation Event at the end of the attack animation
    public void EndAttack()
    {
        swordHitbox.DisableHitbox();
    }
}