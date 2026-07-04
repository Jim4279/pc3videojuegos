using UnityEngine;
using UnityEngine.InputSystem; // Obligatorio para usar el nuevo sistema

public class CharacterController : MonoBehaviour
{
    public float velocidad = 5f;
    private Rigidbody2D rb;
    
    // Creamos una acción de movimiento
    private InputAction movimientoAction;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // 1. Inicializamos la acción
        movimientoAction = new InputAction("Movimiento");
        
        // 2. Mapeamos las teclas WASD y las flechas para generar un Vector2 (X, Y)
        movimientoAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/s")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/a")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/d")
            .With("Right", "<Keyboard>/rightArrow");

        // 3. Activamos la escucha del teclado
        movimientoAction.Enable();
    }

    void OnDestroy()
    {
        // Es una buena práctica apagar la acción cuando el objeto se destruye
        if (movimientoAction != null)
        {
            movimientoAction.Disable();
        }
    }

    void Update()
    {
        if (rb != null)
        {
            // El nuevo sistema nos entrega el movimiento de X e Y ya combinado y normalizado
            Vector2 inputMovimiento = movimientoAction.ReadValue<Vector2>();
            
            // Aplicamos la velocidad directamente al Rigidbody2D
            rb.linearVelocity = inputMovimiento * velocidad;
        }
    }
}