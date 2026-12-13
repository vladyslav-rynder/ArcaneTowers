using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Transform targetTransform;
    private IDamageable targetDamageable;
    private Vector3 lastTargetPos;
    private float damage;
    private float speed = 7f;
    private bool isPlayer;

    private static Sprite cachedCircleSprite;

    public static void Spawn(Vector3 startPos, IDamageable target, float dmg, float projSpeed, Color color, bool playerSource, Sprite customSprite = null, float scale = 0.5f)
    {
        GameObject go = new GameObject("Projectile");
        go.transform.position = startPos;
        go.transform.localScale = new Vector3(scale, scale, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();

        if (customSprite != null)
        {
            sr.sprite = customSprite;
            sr.color = Color.white;
        }
        else
        {
            sr.sprite = GetCircleSprite();
            sr.color = color;
        }

        sr.sortingOrder = 50;

        Projectile proj = go.AddComponent<Projectile>();
        proj.targetDamageable = target;
        proj.targetTransform = target != null ? target.Transform : null;
        proj.lastTargetPos = target != null && target.Transform != null ? target.Transform.position : startPos;
        proj.damage = dmg;
        proj.speed = projSpeed;
        proj.isPlayer = playerSource;

        proj.RotateTowardsTarget();
    }

    private void Update()
    {
        if (targetTransform != null)
        {
            lastTargetPos = targetTransform.position;
        }

        RotateTowardsTarget();
        transform.position = Vector3.MoveTowards(transform.position, lastTargetPos, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, lastTargetPos) <= 0.15f)
        {
            HitTarget();
        }
    }

    private void RotateTowardsTarget()
    {
        Vector3 dir = lastTargetPos - transform.position;
        if (dir.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            float rotationOffset = -90f;

            transform.rotation = Quaternion.Euler(0f, 0f, angle + rotationOffset);
        }
    }

    private void HitTarget()
    {
        if (targetDamageable != null && targetDamageable.IsAlive)
        {
            targetDamageable.TakeDamage(damage);
        }
        Destroy(gameObject);
    }

    private static Sprite GetCircleSprite()
    {
        if (cachedCircleSprite != null) return cachedCircleSprite;

        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = size * 0.5f;
        float radius = size * 0.45f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                tex.SetPixel(x, y, dist <= radius ? Color.white : Color.clear);
            }
        }
        tex.Apply();

        cachedCircleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return cachedCircleSprite;
    }
}