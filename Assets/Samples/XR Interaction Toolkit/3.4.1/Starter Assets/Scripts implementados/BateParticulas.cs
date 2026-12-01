using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BateParticulas : MonoBehaviour
{
    public ParticleSystem particulas;

    private XRGrabInteractable grabInteractable;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(AlAgarrar);
        grabInteractable.selectExited.AddListener(AlSoltar);
    }

    void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(AlAgarrar);
        grabInteractable.selectExited.RemoveListener(AlSoltar);
    }

    void AlAgarrar(SelectEnterEventArgs args)
    {
        if (particulas != null)
            particulas.Stop();
    }

    void AlSoltar(SelectExitEventArgs args)
    {
        if (particulas != null)
            particulas.Play();
    }
}