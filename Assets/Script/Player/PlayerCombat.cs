using Fusion;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCombat : NetworkBehaviour
{
    private AudioSource _audioSource;
    private Animator _animator;
    [SerializeField] private AudioClip attackClip;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private Slider healthSlider;

    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackRadius = 1.2f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float knockbackForce = 12f;

    [Networked, OnChangedRender(nameof(OnHealthChanged))] public int Health { get; set; }

    private float _localAttackCooldown;
    private const float AttackCooldownTime = 0.6f;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _animator = GetComponent<Animator>();
    }

    private void OnHealthChanged()
    {
        if (healthSlider != null)
            healthSlider.value = Health;
    }

    public override void Spawned()
    {
        Health = 100;
        if (healthSlider != null)
        {
            healthSlider.maxValue = 100;
            healthSlider.value = Health;
        }
    }

    public bool CanAttack()
    {
        return Time.time >= _localAttackCooldown;
    }

    [Rpc(RpcSources.InputAuthority, RpcTargets.All)]
    public void Rpc_Attack()
    {
        if (_audioSource != null && attackClip != null)
            _audioSource.PlayOneShot(attackClip);

        if (_animator != null)
            _animator.SetTrigger("Attack");

        if (!Object.HasStateAuthority) return;

        _localAttackCooldown = Time.time + AttackCooldownTime;

        Vector3 attackOrigin = transform.position + transform.forward * attackRange;
        var hitColliders = Physics.OverlapSphere(attackOrigin, attackRadius);

        foreach (var col in hitColliders)
        {
            if (col.transform.root == transform.root) continue;

            var combat = col.GetComponentInParent<PlayerCombat>();
            var movement = col.GetComponentInParent<PlayerMovement>();

            if (combat != null && combat != this)
            {
                combat.Health -= attackDamage;

                if (movement != null)
                {
                    Vector3 knockDir = (combat.transform.position - transform.position).normalized;
                    knockDir.y = 0f;
                    if (knockDir.sqrMagnitude < 0.01f)
                        knockDir = transform.forward;
                    movement.ApplyKnockback(knockDir.normalized * knockbackForce);
                }
                break;
            }
        }
    }

    [Rpc(RpcSources.InputAuthority, RpcTargets.All)]
    public void Rpc_Jump()
    {
        if (_audioSource != null && jumpClip != null)
            _audioSource.PlayOneShot(jumpClip);

        if (_animator != null)
            _animator.SetTrigger("Jump");
    }
}