using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// MASA 4 - El feneri
// Fener elde tutulurken (Select) tetiğe basılınca (Activate) ışık açılır/kapanır.
// Kullanım: Fenere XR Grab Interactable ekleyin, çocuk nesne olarak bir
// Spot Light koyun, isteğe bağlı bir Audio Source'a tık sesi verin,
// sonra bu betiği ekleyip alanları doldurun.
[RequireComponent(typeof(XRGrabInteractable))]
public class ElFeneri : MonoBehaviour
{
    [SerializeField] Light isik;
    [SerializeField] AudioSource tikSesi;          // Boş bırakılabilir
    [SerializeField] bool baslangictaAcik = false;

    XRGrabInteractable grab;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        if (isik != null) isik.enabled = baslangictaAcik;
    }

    void OnEnable()  => grab.activated.AddListener(TetikBasildi);
    void OnDisable() => grab.activated.RemoveListener(TetikBasildi);

    void TetikBasildi(ActivateEventArgs _)
    {
        if (isik == null) return;
        isik.enabled = !isik.enabled;
        if (tikSesi != null) tikSesi.Play();
    }
}
