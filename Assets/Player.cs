using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float gravity = -9.81f;

    public Transform cameraTransform;
    public float mouseSensitivity = 100f;

    private CharacterController controller;
    private Vector3 velocity;
    private float xRotation = 0f;
    public int HP = 100;
    public TMP_Text text;
    public TMP_Text score;
    public int MaxSc = 20;
    int s = 0;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        MinusHP();
        UpdateScoreText();
    }

    void Update()
    {
        Move();
        Look();
    }

    void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * moveSpeed * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void Look()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void MinusHP()
    {
        text.text = HP.ToString();
    }

   public void HPplayer(int damage)
   {
       HP -= damage;
       text.text = HP.ToString();
       if(HP <= 0)
        {
            SceneManager.LoadScene("SceneD");
        }
   }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Heal"))
        {
            HP += 20;
        }
    }

    public void AddScore(int amount)
    {
        s += amount;
        UpdateScoreText();

        if (s >= MaxSc)
        {
            SceneManager.LoadScene("SceneW");
        }
    }

    void UpdateScoreText()
    {
        if (score != null)
            score.text = "Score: " + s;
    }
}

