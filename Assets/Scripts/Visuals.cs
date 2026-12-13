using System.Collections.Generic;
using UnityEngine;

public static class Visuals
{
    private static readonly Dictionary<string, Sprite[]> frameCache = new Dictionary<string, Sprite[]>();

    public static Sprite LoadSpriteSafe(string resourcePath)
    {
        return Resources.Load<Sprite>(resourcePath);
    }

    public static string GetFolderForUnit(string unitId)
    {
        switch (unitId.ToLower())
        {
            case "warrior":
                return "warrior";
            case "archer":
                return "archer";
            case "golem":
                return "golem";
            case "drone":
                return "drone";
            default:
                return unitId.ToLower();
        }
    }

    public static Sprite[] GetUnitAnimationFrames(string unitId, string actionPrefix, bool isPlayer)
    {
        string folder = GetFolderForUnit(unitId);
        string side = isPlayer ? "from" : "to";
        string cacheKey = $"{folder}_{actionPrefix}_{side}";

        if (frameCache.TryGetValue(cacheKey, out Sprite[] cached) && cached != null && cached.Length > 0 && cached[0] != null)
        {
            return cached;
        }

        string path1 = $"Sprites/cards/{folder}/{actionPrefix}_{side}_1";
        string path2 = $"Sprites/cards/{folder}/{actionPrefix}_{side}_2";

        Sprite f1 = LoadSpriteSafe(path1);
        Sprite f2 = LoadSpriteSafe(path2);

        if (f1 != null && f2 != null)
        {
            Sprite[] frames = new Sprite[] { f1, f2 };
            frameCache[cacheKey] = frames;
            return frames;
        }
        else if (f1 != null)
        {
            Sprite[] frames = new Sprite[] { f1, f1 };
            frameCache[cacheKey] = frames;
            return frames;
        }
        else if (f2 != null)
        {
            Sprite[] frames = new Sprite[] { f2, f2 };
            frameCache[cacheKey] = frames;
            return frames;
        }

        return null;
    }

    public static Sprite[] GetUnitWalkFrames(string unitId, bool isPlayer) => GetUnitAnimationFrames(unitId, "run", isPlayer);
    public static Sprite[] GetUnitAttackFrames(string unitId, bool isPlayer) => GetUnitAnimationFrames(unitId, "attack", isPlayer);
    public static Sprite[] GetUnitDeathFrames(string unitId, bool isPlayer) => GetUnitAnimationFrames(unitId, "die", isPlayer);
    public static Sprite[] GetGolemWalkFrames(bool isPlayer) => GetUnitWalkFrames("golem", isPlayer);

    public static Sprite GetUnitSprite(string unitId, bool isPlayer)
    {
        Sprite[] walk = GetUnitWalkFrames(unitId, isPlayer);
        if (walk != null && walk.Length > 0 && walk[0] != null)
            return walk[0];

        return GetFallbackSprite(isPlayer ? new Color(0.2f, 0.7f, 1f) : new Color(1f, 0.3f, 0.35f));
    }

    public static void ApplyUnitVisuals(Unit unit, string unitId, bool isPlayer)
    {
        Sprite[] walk = GetUnitWalkFrames(unitId, isPlayer);
        Sprite[] attack = GetUnitAttackFrames(unitId, isPlayer);
        Sprite[] die = GetUnitDeathFrames(unitId, isPlayer);

        unit.walkFrames = walk;
        unit.attackFrames = attack;
        unit.deathFrames = die;
        unit.frameDuration = 0.28f;

        SpriteRenderer sr = unit.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            if (walk != null && walk.Length > 0 && walk[0] != null)
                sr.sprite = walk[0];
            else
                sr.sprite = GetUnitSprite(unitId, isPlayer);

            sr.color = Color.white;
            sr.sortingOrder = unit.category == TargetCategory.Air ? 6 : 3;
        }

        Transform existingShadow = unit.transform.Find("Shadow");
        if (existingShadow != null)
        {
            Object.Destroy(existingShadow.gameObject);
        }
    }

    private static Sprite GetFallbackSprite(Color c)
    {
        Texture2D tex = Texture2D.whiteTexture;
        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
    }
}