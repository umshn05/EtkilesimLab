using UnityEngine;

// SIFIRLA PANELİ
// Butona basılınca listedeki nesneleri (toplar, raftaki nesneler, fener)
// ilk yerlerine döndürür.
// Kullanım: Sahnede boş bir nesneye ekleyin, "Nesneler" listesine
// sıfırlanacakları sürükleyin. Sonra panel butonunun OnClick() alanına
// bu nesneyi verip SahneSifirla > Sifirla() fonksiyonunu seçin.
public class SahneSifirla : MonoBehaviour
{
    [SerializeField] Transform[] nesneler;

    Vector3[] ilkPozisyonlar;
    Quaternion[] ilkRotasyonlar;

    void Start()
    {
        ilkPozisyonlar = new Vector3[nesneler.Length];
        ilkRotasyonlar = new Quaternion[nesneler.Length];
        for (int i = 0; i < nesneler.Length; i++)
        {
            ilkPozisyonlar[i] = nesneler[i].position;
            ilkRotasyonlar[i] = nesneler[i].rotation;
        }
    }

    public void Sifirla()
    {
        for (int i = 0; i < nesneler.Length; i++)
        {
            var rb = nesneler[i].GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            nesneler[i].SetPositionAndRotation(ilkPozisyonlar[i], ilkRotasyonlar[i]);
        }
    }
}
