using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private PlayerInput input;
    public DesaparecerPlatforms[] plataformas;

    Rigidbody rb;

    private Vector2 inputMovement;
    private Vector3 direccion;


    public bool isGrounded;

    [Header("Variables")]

    [SerializeField] float speed;
    [SerializeField] float jumpForce;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        input = GetComponent<PlayerInput>();
    }

    private void Update()
    {
       inputMovement = input.actions["Move"].ReadValue<Vector2>();

       direccion.x = inputMovement.x;
       direccion.z = inputMovement.y;
    }

    private void FixedUpdate()
    {
        if (isGrounded)
        {
            rb.AddForce(direccion * speed, ForceMode.Impulse);
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            print("Hola");
        }
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("respawn"))
        {
            transform.position = Vector3.up * 3;
            rb.linearVelocity = Vector3.zero;

            foreach(DesaparecerPlatforms plataforma in plataformas)
            {
                plataforma.Respawn();
            }
        }
        if (collision.gameObject.CompareTag("Suelo"))
        {
            isGrounded = true;
        }
    }
}
