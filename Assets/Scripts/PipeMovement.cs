using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    public float speed = 3f;
    public float deadZone = -15f; // Coordenada X donde el tubo se destruirá

    void Update()
    {
        // Mueve el tubo hacia la izquierda
        transform.position += Vector3.left * speed * Time.deltaTime;

        // Destruye el tubo si sale de la pantalla por la izquierda
        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }
}