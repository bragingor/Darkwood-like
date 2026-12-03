using UnityEngine;
using UnityEngine.UI;

public enum SlotTag { None, Head, Body, Weapon}

[CreateAssetMenu(menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    public Sprite sprite;
    public SlotTag itemTag;

    [Header("If the item can be equipped")]
    public GameObject equipmentPrefab;
    public int damage;
    public int durability;
}
