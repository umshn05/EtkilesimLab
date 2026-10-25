using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// MASA 1 - Renk küpü
// Üzerine gelince (Hover) sarı, seçilince (Select) yeşil olur.
// El uzaklaşınca ilk rengine döner.
// Kullanım: Küpe XR Simple Interactable ekleyin, sonra bu betiği ekleyin.
[RequireComponent(typeof(XRSimpleInteractable))]
public class RenkDegistir : MonoBehaviour
{
    [SerializeField] Renderer hedef;   // Boşsa küpün kendi Renderer'ı kullanılır
    [SerializeField] Color hoverRengi = Color.yellow;
    [SerializeField] Color selectRengi = Color.green;

    XRSimpleInteractable interactable;
    Color ilkRenk;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        if (hedef == null) hedef = GetComponent<Renderer>();
        ilkRenk = hedef.material.color;
    }

    void OnEnable()
    {
        interactable.hoverEntered.AddListener(HoverBasladi);
        interactable.hoverExited.AddListener(HoverBitti);
        interactable.selectEntered.AddListener(SelectBasladi);
        interactable.selectExited.AddListener(SelectBitti);
    }

    void OnDisable()
    {
        interactable.hoverEntered.RemoveListener(HoverBasladi);
        interactable.hoverExited.RemoveListener(HoverBitti);
        interactable.selectEntered.RemoveListener(SelectBasladi);
        interactable.selectExited.RemoveListener(SelectBitti);
    }

    void HoverBasladi(HoverEnterEventArgs _) { if (!interactable.isSelected) Boya(hoverRengi); }
    void HoverBitti(HoverExitEventArgs _)    { if (!interactable.isSelected) Boya(ilkRenk); }
    void SelectBasladi(SelectEnterEventArgs _) => Boya(selectRengi);
    void SelectBitti(SelectExitEventArgs _)  => Boya(interactable.isHovered ? hoverRengi : ilkRenk);

    void Boya(Color renk) => hedef.material.color = renk;
}
