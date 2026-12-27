# 🥽 Etkileşim Laboratuvarı: VR Etkileşimlerinin Temelleri

Sanal Gerçeklik dersi grup projesi. Unity ve XR Interaction Toolkit (XRI) ile hazırlanan bu VR sahnesinde dört masa ve bir arayüz paneli var. Her masa temel bir VR etkileşim kavramını gösteriyor.

![Unity](https://img.shields.io/badge/Unity-6.3%20LTS-black?logo=unity)
![XRI](https://img.shields.io/badge/XR%20Interaction%20Toolkit-3.x-blue)
![C#](https://img.shields.io/badge/C%23-3%20betik-green)

## 📌 Proje hakkında

VR'da kullanıcı sadece izlemez: uzanır, tutar, iter, fırlatır. Bu projede bu etkileşimlerin Unity'de nasıl kurulduğunu küçük ve anlaşılır örneklerle gösteriyoruz.

- 9 etkileşimli nesne, 6 prefab, 3 kısa C# betiği
- Masa 2 ve Masa 3 tamamen kodsuz, yalnızca bileşen ayarlarıyla çalışıyor
- VR gözlüğü olmadan, XR Interaction Simulator ile test edilebiliyor

## 🧪 Sahnede neler var?

| Bölüm | Ne yapar? | Kavram | Kod |
|---|---|---|---|
| **Masa 1: Renk küpü** | Üzerine gelince sarı, seçilince yeşil olur | Hover, Select | `RenkDegistir.cs` |
| **Masa 2: Top masası** | Toplar tutulur, taşınır, sepete fırlatılır | Direct, Grab, Throw | Kodsuz |
| **Masa 3: Uzak raf** | Kupa, kitap ve şişe ışınla seçilip ele çekilir | Ray, Far Casting | Kodsuz |
| **Masa 4: El feneri** | Tutulan fenerin ışığı tetikle açılıp kapanır | Select, Activate | `ElFeneri.cs` |
| **Sıfırla paneli** | Yedi nesneyi ilk yerine döndürür | VR arayüzü (UI) | `SahneSifirla.cs` |

## 🚀 Kurulum

**Gereksinimler:** Unity Hub ve Unity 6.3 LTS (`6000.3.27f1`)

1. Depoyu bilgisayarınıza indirin:
   ```bash
   git clone https://github.com/umshn05/EtkilesimLab
   ```
2. Unity Hub'da **Add > Add project from disk** ile proje klasörünü seçin.
3. Projeyi `6000.3.27f1` sürümüyle açın. İlk açılışta paketlerin yüklenmesi biraz sürebilir.
4. Project penceresinde `EtkilesimLab` sahnesini aratıp açın.
5. **Play** tuşuna basın.

## 🎮 Kontroller

| Kontrolcü girdisi | İşlev | Simülatördeki etiket |
|---|---|---|
| Grip (yan tetik) | Nesneyi tutma (Select) | Grab |
| Trigger (işaret parmağı) | Tutulan nesneyi kullanma (Activate), menüde tıklama | UI Press |
| Sol thumbstick | Yürüme | Move |
| Sağ thumbstick | Dönme, ışınlanma | Turn, Blink |

Gözlük yoksa XR Interaction Simulator ile fare ve klavye kullanılır. Hangi tuşun ne yaptığı Play modunda ekrandaki panelde görünür.

## 🏗️ Mimari

Her etkileşimde dört parça birlikte çalışır:

- **XR Origin:** Oyuncuyu temsil eder, gözlük ve kontrolcü konumunu sahneye taşır.
- **Interactor:** Hedef nesneyi bulur ve etkileşimi başlatır. Projede iki elde de Near-Far Interactor var: yakında elle, uzakta ışınla çalışır.
- **Interactable:** Etkileşime giren nesnedir (küp, toplar, raf nesneleri, fener).
- **Interaction Manager:** Hangi Interactor'ın hangi nesneyle etkileşeceğine karar verir.

### Sahne hiyerarşisi

```text
EtkilesimLab
├── Oda               → Zemin, 4 duvar
├── Masa1_RenkKupu    → Tabla, küp
├── Masa2_Toplar      → Tabla, 3 top
├── HedefSepeti       → Topların atıldığı sepet
├── Masa3_UzakRaf     → Raf, kupa, kitap, şişe
├── Masa4_ElFeneri    → Tabla, el feneri
├── SifirlaPaneli     → Panel, buton
└── XR Origin Hands   → Kamera, kontrolcüler, eller
```

Projeye ait dosyalar `Assets/_Proje` klasöründedir.

### Betikler

- **`RenkDegistir.cs`**: Hover ve Select olaylarını dinler, küpün rengini değiştirir.
- **`ElFeneri.cs`**: `activated` olayını dinler, ışığı açıp kapatır ve tık sesini çalar.
- **`SahneSifirla.cs`**: Yedi nesnenin ilk konum ve açısını kaydeder. Butona basılınca hızlarını sıfırlayıp yerlerine koyar.

## 🛠️ Karşılaştığımız problemler

| Problem | Neden | Çözüm |
|---|---|---|
| Top masadan geçiyordu | Kesikli çarpışma kontrolü (Discrete) | Continuous Dynamic kullanıldı |
| Toplar sepetten çıkıyordu | İnce kenarlar hızlı topu tutamıyordu | Kenarlar gizli blok duvarlarla güçlendirildi |
| Fener ters tutuluyordu | Tutma noktasının yönü tersti | `TutmaNoktasi` Y ekseninde 180° döndürüldü |
| Fener tutulamıyordu | Aynı nesnede iki Interactable vardı | XR Simple Interactable kaldırıldı |

> **Not:** Simülatörde Console'da çıkan sarı "Failed to get haptic capabilities" uyarısı zararsızdır. Simüle kontrolcüde titreşim motoru yoktur.

## 👥 Ekip

| İsim | Görev |
|---|---|
| **Umut Şahin** | Unity projesi: sahne planı, oda, hiyerarşi, Masa 1, 2 ve 3 |
| **Zeynep Uğurlu** | Unity projesi: Masa 4, fizik, Sıfırla paneli, simülatör, test |
| **Meliha Damla Coşkun** | Sunum ve teori: etkileşim görevleri, tarihçe, mimari, XR Origin |
| **Denizhan Çil** | Sunum ve teori: Interactor, Near-Far, VR arayüzü, Interactable, girdi, durumlar |
| **Metehan Yüksek** | Sunum ve teori: olaylar ve kod, geri bildirim, gezinme, güncel teknolojiler |

## 📚 Kaynaklar

- [Unity XR Interaction Toolkit dokümantasyonu](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.5/manual/index.html)
- [XR Interaction Toolkit Examples](https://github.com/Unity-Technologies/XR-Interaction-Toolkit-Examples)
- LaViola, Kruijff, McMahan, Bowman, Poupyrev. *3D User Interfaces: Theory and Practice*, 2. baskı (2017)
- Sutherland, I. E. (1968). *A head-mounted three dimensional display*. AFIPS Fall Joint Computer Conference
- LaViola, J. J. (2000). *A discussion of cybersickness in virtual environments*. ACM SIGCHI Bulletin 32(1)
