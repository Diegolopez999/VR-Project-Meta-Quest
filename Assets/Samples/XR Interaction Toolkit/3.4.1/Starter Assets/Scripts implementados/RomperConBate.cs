

using UnityEngine;

public class RomperConBate : MonoBehaviour
{
    [Header("Resistencia del objeto")]
    public int golpesNecesarios = 3;

    [Header("Modelo roto")]
    public GameObject objetoRoto;

    [Header("Sonido de ruptura")]
    public AudioClip sonidoRuptura;

    [Range(0f, 5f)]
    public float volumen = 1f;

    private int golpesRecibidos = 0;
    private bool yaSeRompio = false;

    private ControladorJuego controladorJuego;

    private void Awake()
    {
        // Modified: usar el método actualizado de búsqueda en Unity.
        controladorJuego = FindAnyObjectByType<ControladorJuego>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (yaSeRompio)
            return;

        if (!collision.gameObject.CompareTag("Bate"))
            return;

        golpesRecibidos++;

        Debug.Log("Golpes recibidos: " + golpesRecibidos + "/" + golpesNecesarios);

        if (golpesRecibidos >= golpesNecesarios)
        {
            Romper();
        }
    }

    private void Romper()
    {
        if (yaSeRompio)
            return;

        yaSeRompio = true;

        if (sonidoRuptura != null)
        {
            AudioSource.PlayClipAtPoint(
                sonidoRuptura,
                transform.position,
                volumen
            );
        }

        if (objetoRoto != null)
        {
            objetoRoto.transform.position = transform.position;
            objetoRoto.SetActive(true);
        }

        // Modified: registrar la destrucción en el contador.
        if (controladorJuego != null)
        {
            controladorJuego.RegistrarObjetoDestruido();
        }
        else
        {
            Debug.LogWarning(
                "No se encontró ControladorJuego para actualizar el contador."
            );
        }

        gameObject.SetActive(false);
    }
}
