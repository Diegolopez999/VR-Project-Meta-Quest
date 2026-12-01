
using UnityEngine;

public class PosicionarMenuVR : MonoBehaviour
{
    [Header("Cámara del jugador")]
    public Transform camaraJugador;

    [Header("Configuración del menú")]
    public float distancia = 2f;
    public float altura = 0f;

    private void Start()
    {
        ColocarFrenteAlJugador();
    }

    public void ColocarFrenteAlJugador()
    {
        if (camaraJugador == null)
        {
            Debug.LogError("Asigna la Main Camera.");
            return;
        }

        // Usar la dirección ACTUAL del visor.
        Vector3 direccion = camaraJugador.forward;
        direccion.y = 0f;

        if (direccion.sqrMagnitude < 0.001f)
            direccion = Vector3.forward;

        direccion.Normalize();

        Vector3 posicion = camaraJugador.position
                         + direccion * distancia;

        posicion.y = camaraJugador.position.y + altura;

        transform.SetPositionAndRotation(
            posicion,
            Quaternion.LookRotation(-direccion)
        );

        // Corregir el frente del Canvas.
        transform.Rotate(0f, 180f, 0f, Space.Self);
    }
}
