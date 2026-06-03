using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeybindingSprites : SingletonMono<KeybindingSprites>
{
    [SerializeField]
    private D_KeybindingSprites data;
    private Dictionary<string, Sprite> spriteDict;
    private void Awake()
    {
        DontDestroyOnLoad(this);
        Init();
    }
    private void Init()
    {
        spriteDict = new Dictionary<string, Sprite>();
        foreach (var sprite in data.sprites)
        {
            spriteDict.Add(sprite.name, sprite);
        }
    }
    public bool GetSpriteFormKeyName(string keyName, out Sprite sprite)
    {
        sprite = null;
        if (spriteDict == null) return false;
        if (spriteDict.ContainsKey(keyName))
        {
            sprite = spriteDict[keyName];
            return true;
        }
        return false;
    }
}