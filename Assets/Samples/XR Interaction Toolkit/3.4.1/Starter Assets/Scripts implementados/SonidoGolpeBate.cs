using UnityEngine;

public class SonidoGolpeBate : MonoBehaviour
{
    [Header("Sonidos de golpe")]
    public AudioClip sonidoTV;
    public AudioClip sonidoSilla;
    public AudioClip sonidoMesa;
    public AudioClip sonidoSofa;
    public AudioClip sonidoMaceta;

    [Header("Configuración")]
    [Range(0f, 1f)]
    public float volumen = 1f;

    private void OnCollisionEnter(Collision collision)
    {
        AudioClip sonido = null;

        if (collision.gameObject.CompareTag("TV"))
            sonido = sonidoTV;
        else if (collision.gameObject.CompareTag("Silla"))
            sonido = sonidoSilla;
        else if (collision.gameObject.CompareTag("Mesa"))
            sonido = sonidoMesa;
        else if (collision.gameObject.CompareTag("Sofa"))
            sonido = sonidoSofa;
        else if (collision.gameObject.CompareTag("Maceta"))
            sonido = sonidoMaceta;

        if (sonido != null)
        {
            AudioSource.PlayClipAtPoint(
                sonido,
                collision.contacts[0].point,
                volumen
            );
        }
    }
}