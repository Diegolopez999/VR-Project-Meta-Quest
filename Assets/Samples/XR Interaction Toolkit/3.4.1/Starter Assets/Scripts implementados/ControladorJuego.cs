
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class ControladorJuego : MonoBehaviour
{
    [Header("Interfaces")]
    public GameObject canvasHUD;
    public GameObject canvasMenuInicial;
    public GameObject canvasGameOver;
    public GameObject canvasYouWin;
    public GameObject canvasDespedida;

    [Header("Textos del HUD")]
    public TMP_Text textoContador;
    public TMP_Text textoTiempo;

    [Header("Configuración de la partida")]
    public int totalObjetos = 8;
    public float tiempoInicial = 180f;

    [Header("Jugador VR")]
    public Transform xrOrigin;

    [Header("Despedida")]
    public float tiempoDespedida = 3f;

    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;

    private int objetosDestruidos = 0;
    private float tiempoRestante;
    private bool partidaActiva = false;
    private bool saliendo = false;

    private static bool reintentarAutomaticamente = false;

    private void Start()
    {
        if (xrOrigin != null)
        {
            posicionInicial = xrOrigin.position;
            rotacionInicial = xrOrigin.rotation;
        }
        else
        {
            Debug.LogWarning(
                "Asigna el XR Origin en ControladorJuego."
            );
        }

        tiempoRestante = tiempoInicial;

        if (canvasHUD != null)
            canvasHUD.SetActive(false);

        if (canvasGameOver != null)
            canvasGameOver.SetActive(false);

        if (canvasYouWin != null)
            canvasYouWin.SetActive(false);

        if (canvasDespedida != null)
            canvasDespedida.SetActive(false);

        if (reintentarAutomaticamente)
        {
            reintentarAutomaticamente = false;

            if (xrOrigin != null)
            {
                xrOrigin.SetPositionAndRotation(
                    posicionInicial,
                    rotacionInicial
                );
            }

            IniciarJuego();
        }
        else
        {
            if (canvasMenuInicial != null)
            {
                canvasMenuInicial.SetActive(true);
                ColocarMenuFrenteAlJugador();
            }

            ActualizarContador();
            ActualizarTiempo();
        }
    }

    private void Update()
    {
        if (!partidaActiva)
            return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            ActualizarTiempo();
            MostrarGameOver();
            return;
        }

        ActualizarTiempo();
    }

    public void IniciarJuego()
    {
        objetosDestruidos = 0;
        tiempoRestante = tiempoInicial;
        partidaActiva = true;

        if (canvasMenuInicial != null)
            canvasMenuInicial.SetActive(false);

        if (canvasGameOver != null)
            canvasGameOver.SetActive(false);

        if (canvasYouWin != null)
            canvasYouWin.SetActive(false);

        if (canvasHUD != null)
            canvasHUD.SetActive(true);

        if (canvasDespedida != null)
            canvasDespedida.SetActive(false);

        ActualizarContador();
        ActualizarTiempo();
    }

    public void RegistrarObjetoDestruido()
    {
        if (!partidaActiva)
            return;

        objetosDestruidos = Mathf.Min(
            objetosDestruidos + 1,
            totalObjetos
        );

        ActualizarContador();

        if (objetosDestruidos >= totalObjetos)
        {
            partidaActiva = false;

            if (canvasHUD != null)
                canvasHUD.SetActive(false);

            if (canvasYouWin != null)
                canvasYouWin.SetActive(true);
        }
    }

    private void ActualizarContador()
    {
        if (textoContador != null)
        {
            textoContador.text =
                "OBJETOS DESTRUIDOS: "
                + objetosDestruidos + "/" + totalObjetos;
        }
    }

    private void ActualizarTiempo()
    {
        if (textoTiempo == null)
            return;

        int minutos = Mathf.FloorToInt(tiempoRestante / 60f);
        int segundos = Mathf.FloorToInt(tiempoRestante % 60f);

        textoTiempo.text =
            "TIEMPO: "
            + minutos.ToString("00") + ":"
            + segundos.ToString("00");
    }

    private void MostrarGameOver()
    {
        partidaActiva = false;

        if (canvasHUD != null)
            canvasHUD.SetActive(false);

        if (canvasGameOver != null)
            canvasGameOver.SetActive(true);
    }

    public void ReiniciarJuego()
    {
        reintentarAutomaticamente = true;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void VolverAlMenu()
    {
        partidaActiva = false;

        if (canvasHUD != null)
            canvasHUD.SetActive(false);

        if (canvasGameOver != null)
            canvasGameOver.SetActive(false);

        if (canvasYouWin != null)
            canvasYouWin.SetActive(false);

        if (canvasMenuInicial != null)
        {
            canvasMenuInicial.SetActive(true);
            ColocarMenuFrenteAlJugador();
        }
    }

    private void ColocarMenuFrenteAlJugador()
    {
        if (canvasMenuInicial == null)
            return;

        PosicionarMenuVR posicionador =
            canvasMenuInicial.GetComponent<PosicionarMenuVR>();

        if (posicionador != null)
            posicionador.ColocarFrenteAlJugador();
    }

    public void SalirJuego()
    {
        if (saliendo)
            return;

        saliendo = true;
        partidaActiva = false;
        StartCoroutine(MostrarDespedidaYSalir());
    }

    private IEnumerator MostrarDespedidaYSalir()
    {
        if (canvasMenuInicial != null)
            canvasMenuInicial.SetActive(false);

        if (canvasHUD != null)
            canvasHUD.SetActive(false);

        if (canvasGameOver != null)
            canvasGameOver.SetActive(false);

        if (canvasYouWin != null)
            canvasYouWin.SetActive(false);

        if (canvasDespedida != null)
        {
            canvasDespedida.SetActive(true);
            yield return new WaitForSeconds(tiempoDespedida);
        }
        else
        {
            Debug.Log(
                "¡Gracias por jugar a Rompe Todo! ¡Hasta pronto!"
            );
        }

        Application.Quit();
    }

    public void MostrarCreditos()
    {
        Debug.Log(
            "Juego desarrollado para la Fase 3 de Realidad Virtual."
        );
    }
}
