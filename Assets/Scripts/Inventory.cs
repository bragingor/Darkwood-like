using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class Inventory : MonoBehaviour
{
    public static Inventory Singleton;
    public static InventoryItem carriedItem;

    [SerializeField] InventorySlot[] inventorySlots;

    [SerializeField] Transform draggablesTransform;
    [SerializeField] InventoryItem itemPrefab;

    [Header("Item List")]
    [SerializeField] Item[] items;

    [Header("Debug")]
    [SerializeField] Button giveItemBtn;

    [HideInInspector] public InventorySlot weaponItem;


    private void Awake()
    {
        Singleton = this;
        giveItemBtn.onClick.AddListener(delegate { SpawnInventoryItem(); });
    }

    public void SpawnInventoryItem(Item item = null)
    {
        Item _item = item;
        if (_item == null)
        {
            int random = Random.Range(0, items.Length);
            _item = items[random];
        }

        for (int i = 0; i < inventorySlots.Length; i++)
        {
            if (inventorySlots[i].myItem == null)
            {
                Instantiate(itemPrefab, inventorySlots[i].transform).Initialize(_item, inventorySlots[i]);
                break;
            }
        }
    }

    public void PickUpItem(Item item)
    {
        if (item == null)
        {
            Debug.LogError("Empty item, nothing to pick-up!");
            return;
        }

        for (int i = 0; i < inventorySlots.Length; i++)
        {
            if (inventorySlots[i].myItem == null)
            {
                Instantiate(itemPrefab, inventorySlots[i].transform).Initialize(item, inventorySlots[i]);
                break;
            }
        }
    }

    private void Update()
    {
        if (carriedItem == null) return;

        carriedItem.transform.position = PlayerHandler.mousePos;
    }

    public void SetCarriedItem(InventoryItem item)
    {
        if (carriedItem != null)
        {
            if (item.activeSlot.myTag != SlotTag.None && item.activeSlot.myTag != carriedItem.myItem.itemTag) return;
            item.activeSlot.SetItem(carriedItem);
        }

        if (item.activeSlot.myTag != SlotTag.None)
        {
            EquipEquipment(item.activeSlot.myTag, null);
        }

        carriedItem = item;
        carriedItem.canvasGroup.blocksRaycasts = false;
        item.transform.SetParent(draggablesTransform);
    }

    public void SetNewItemInventoryPanelPickUp()
    {

    }

    public void EquipEquipment(SlotTag tag, InventoryItem item = null)
    {
        switch (tag)
        {
            case SlotTag.Head:
                if (item == null)
                {
                    //Destroy item.eqipmentPrefab on the player object
                    Debug.Log("Unequiped helmet on " + tag);
                }
                else
                {
                    //Instantiate item.equipmentPrefab on the player object
                    Debug.Log("Equipped" + item.myItem.name + " on " + tag);
                }
                break;
            case SlotTag.Body:
                break;
            case SlotTag.None:
                break;
            case SlotTag.Weapon:
                if (item == null)
                {

                }
                else
                {
                    //PlayerHandler.Singletone.WeaponSetFromInventory(item);
                    //weaponItem
                    PlayerHandler.Singletone.damage = item.myItem.damage;
                }
                break;
        }
    }
}
