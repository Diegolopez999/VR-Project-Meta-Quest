

using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class RomperMaceta : MonoBehaviour
{
    [Header("Maceta rota")]
    public GameObject macetaRota;

    [Header("Sonido de ruptura")]
    public AudioClip sonidoRuptura;

    [Range(0f, 5f)]
    public float volumen = 1f;

    private XRGrabInteractable grabInteractable;
    private ControladorJuego controladorJuego;

    private bool fueAgarrada = false;
    private bool fueSoltada = false;
    private bool yaSeRompio = false;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        controladorJuego = FindAnyObjectByType<ControladorJuego>();
    }

    private void OnEnable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(AlAgarrar);
            grabInteractable.selectExited.AddListener(AlSoltar);
        }
    }

    private void OnDisable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(AlAgarrar);
            grabInteractable.selectExited.RemoveListener(AlSoltar);
        }
    }

    private void AlAgarrar(SelectEnterEventArgs args)
    {
        fueAgarrada = true;
        fueSoltada = false;
    }

    private void AlSoltar(SelectExitEventArgs args)
    {
        fueSoltada = true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (yaSeRompio || !fueAgarrada || !fueSoltada)
            return;

        RomperMacetaAhora();
    }

    private void RomperMacetaAhora()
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

        if (macetaRota != null)
        {
            macetaRota.transform.position = transform.position;
            macetaRota.SetActive(true);
        }

        // Modified: registrar la maceta destruida en el contador.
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
