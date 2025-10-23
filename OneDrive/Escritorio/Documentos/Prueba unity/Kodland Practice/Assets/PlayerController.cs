using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject bullet; // Prefab del proyectil
    [SerializeField] private Transform rifleStart;
    [SerializeField] private Transform playerCamera; // Cámara del jugador
    [SerializeField] private Text HpText;
    [SerializeField] private GameObject GameOver;
    [SerializeField] private GameObject Victory;

    [Header("Stats & Movement")]
    [SerializeField, Range(0f, 100f)] private float maxHealth = 100f;
    [SerializeField] private float health = 100f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float gravity = -9.81f;

    private CharacterController controller;
    private float verticalVelocity;
    private float pitch;
    private bool isAlive = true;

    // Buffer para OverlapSphereNonAlloc (clic derecho)
    private Collider[] overlapBuffer = new Collider[16];

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        health = Mathf.Clamp(health, 0f, maxHealth);
        UpdateHealthUI();

        // Bloquear cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Asignar cámara si no se configuró
        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;
    }

    void Update()
    {
        if (!isAlive) return;

        HandleMouseLook();
        HandleMovement();
        HandleShooting();
        HandleRightClickAreaDestroy();
    }

    private void HandleMouseLook()
    {
        float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
        float my = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mx);
        pitch -= my;
        pitch = Mathf.Clamp(pitch, -89f, 89f);

        if (playerCamera != null)
            playerCamera.localEulerAngles = new Vector3(pitch, 0f, 0f);
    }

    private void HandleMovement()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -1f;

        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        controller.Move(move * moveSpeed * Time.deltaTime);
    }

    private void HandleShooting()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (bullet != null && rifleStart != null)
            {
                GameObject proj = Instantiate(bullet, rifleStart.position, rifleStart.rotation);
                var b = proj.GetComponent<Bullet>();
                if (b != null)
                {
                    // Usa la forward del cañón
                    b.setDirection(rifleStart.forward);
                }
            }
        }
    }

    private void HandleRightClickAreaDestroy()
    {
        if (Input.GetMouseButtonDown(1))
        {
            int count = Physics.OverlapSphereNonAlloc(transform.position, 2f, overlapBuffer);
            for (int i = 0; i < count; i++)
            {
                var c = overlapBuffer[i];
                if (c != null && c.CompareTag("Enemy"))
                {
                    Destroy(c.gameObject);
                }
            }
        }
    }

    public void ChangeHealth(int hp)
    {
        if (!isAlive) return;

        health = Mathf.Clamp(health + hp, 0f, maxHealth);
        UpdateHealthUI();

        if (health <= 0f)
            Lost();
    }

    private void UpdateHealthUI()
    {
        if (HpText != null)
            HpText.text = Mathf.RoundToInt(health).ToString();
    }

    public void Win()
    {
        if (!isAlive) return;

        isAlive = false;
        if (Victory != null)
            Victory.SetActive(true);

        var look = GetComponent<PlayerLook>();
        if (look != null)
            Destroy(look);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Lost()
    {
        if (!isAlive) return;

        isAlive = false;
        if (GameOver != null)
            GameOver.SetActive(true);

        var look = GetComponent<PlayerLook>();
        if (look != null)
            Destroy(look);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isAlive || other == null) return;

        if (other.CompareTag("Heal"))
        {
            ChangeHealth(50);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Finish"))
        {
            Win();
        }
        else if (other.CompareTag("Enemy"))
        {
            Lost();
        }
    }
}
