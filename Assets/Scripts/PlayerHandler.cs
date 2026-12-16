using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHandler : MonoBehaviour
{
    public static PlayerHandler Singletone;

    [HideInInspector] public int health = 100, damage = 50;
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private float speed;
    [SerializeField] private float pickUpradius;
    [SerializeField] private LayerMask weaponLayer;

    private Vector2 movement;
    [HideInInspector] public static Vector2 mousePos;

    private Rigidbody2D _rb;
    private Animator _anim;

    private void Awake()
    {
        Singletone = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>();
        _anim.SetBool("walking", false);
        inventoryPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        LookAt(mousePos);

    }

    private void FixedUpdate()
    {
        if (Vector2.Distance(transform.position, mousePos) < 0.5)
            return;
        _rb.linearVelocity = transform.rotation * new Vector2(movement.x, movement.y) * speed * Time.fixedDeltaTime;
    }

    private void OnMove(InputValue inputValue)
    {
        movement = inputValue.Get<Vector2>();
        _anim.SetBool("walking", Mathf.Abs(movement.x) > 0 || Mathf.Abs(movement.y) > 0);
    }

    private void OnLook(InputValue inputValue)
    {
        mousePos = Camera.main.ScreenToWorldPoint(inputValue.Get<Vector2>());
    }

    private void OnInteract(InputValue inputValue)
    {
        
        var weapon = Physics2D.OverlapCircle(transform.position, pickUpradius, weaponLayer);
        
        if (weapon?.gameObject != null && weapon?.gameObject.tag == "Pick-up")
        {
            /*
            weapon.gameObject.transform.SetParent(transform, true);
            weapon.gameObject.GetComponent<BoxCollider2D>().enabled = false;
            weapon.gameObject.layer = 0;
            */
            Inventory.Singleton.PickUpItem(weapon.gameObject.GetComponent<ItemPickUpObjectEquivalance>().equivalentItem);
            Destroy(weapon.gameObject);
        }
    }

    private void OnAttack(InputValue inputValue)
    {
        _anim.SetTrigger("preparingToAttack");
    }

    private void OnExit(InputValue inputValue)
    {
        inventoryPanel.SetActive(!inventoryPanel.activeSelf);
    }

    private void LookAt(Vector3 target)
    {
        float lookAngle = AngleBetweenTwoPoints(transform.position, target);

        transform.eulerAngles = new Vector3(0, 0, lookAngle + 90f);
    }

    private float AngleBetweenTwoPoints(Vector3 a, Vector3 b)
    {
        return Mathf.Atan2(a.y - b.y, a.x - b.x) * Mathf.Rad2Deg;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, pickUpradius);
    }

    public void WeaponSetFromInventory(InventoryItem item/*, InventorySlot slot*/)
    {
        if (item == null) return;
        Debug.Log("Weapon has been set from inventory");

        damage = item.myItem.damage;
        //_anim
    }
}
