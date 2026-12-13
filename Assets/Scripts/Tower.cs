using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour, IDamageable
{
    [Header("Faction & Identity")]
    public bool isPlayer;
    public bool isCore;

    [Header("Stats")]
    public float maxHp = 500f;
    public float hp = 500f;
    public float attackRange = 3.2f;
    public float damage = 35f;
    public float attackInterval = 1f;

    [Header("Visuals & Audio")]
    public Sprite projectileSprite;
    public float projectileScale = 0.6f;
    public Color projectileColor = new Color(1f, 0.9f, 0.2f);

    [Header("Collision & Layout (Configured in Prefab)")]
    public float towerRadius = 1.05f;
    public float healthBarOffsetY = 1.25f;
    public float healthBarWidth = 0.52f;

    private float attackTimer;
    private HealthBar healthBar;

    public bool IsPlayer => isPlayer;
    public TargetCategory Category => TargetCategory.Building;
    public bool IsAlive => hp > 0f;
    public float CurrentHp => hp;
    public float MaxHp => maxHp;
    public Transform Transform => transform;

    private void Awake()
    {
        hp = maxHp;
        if (isCore && towerRadius <= 1.05f) towerRadius = 1.45f;
        if (isCore && healthBarOffsetY <= 1.25f) healthBarOffsetY = 1.55f;
        if (isCore && healthBarWidth <= 0.52f) healthBarWidth = 0.75f;
    }

    private void Start()
    {
        Color barColor = isPlayer ? new Color(0.2f, 0.75f, 1f) : new Color(1f, 0.35f, 0.35f);
        healthBar = HealthBar.Create(transform, healthBarOffsetY, healthBarWidth, 0.038f, barColor);
        healthBar.SetHealth(hp, maxHp);
    }

    private void Update()
    {
        if (!IsAlive) return;
        if (GameManager.Instance != null && GameManager.Instance.MatchEnded) return;

        attackTimer -= Time.deltaTime;
        if (attackTimer > 0f) return;

        IDamageable target = FindTarget();
        if (target != null)
        {
            AttackTarget(target);
            attackTimer = attackInterval;
        }
    }

    private IDamageable FindTarget()
    {
        IDamageable best = null;
        float bestDistance = attackRange;

        foreach (Unit unit in FindObjectsByType<Unit>())
        {
            if (!unit.IsAlive || unit.IsPlayer == isPlayer) continue;
            float dist = Vector2.Distance(transform.position, unit.transform.position);
            if (dist <= bestDistance)
            {
                bestDistance = dist;
                best = unit;
            }
        }

        return best;
    }

    private void AttackTarget(IDamageable target)
    {
        Audio.PlayTowerShot(isCore);
        Color color = isPlayer ? new Color(0.3f, 0.8f, 1f) : new Color(1f, 0.4f, 0.3f);
        Projectile.Spawn(transform.position, target, damage, 8f, color, isPlayer, projectileSprite, projectileScale);
    }

    public void TakeDamage(float amount)
    {
        if (!IsAlive) return;

        hp = Mathf.Max(0f, hp - amount);
        if (healthBar != null) healthBar.SetHealth(hp, maxHp);

        if (hp <= 0f)
        {
            Audio.PlayTowerDestroy();
            gameObject.SetActive(false);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnTowerDestroyed(this);
            }
        }
        else
        {
            Audio.PlayTowerHit();
        }
    }

    public void Heal(float amount)
    {
        // Can't heal tower
    }
}
