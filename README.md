# NYP Lab Projesi – Akıllı Ev Simülatörü

**Öğrenci:** Gürkan Kılınç
**Öğrenci No:** 1306240134
**Ders:** Nesne Yönelimli Programlama (Lab)


---

## Hafta 3 — Bildirim Sistemi (`hafta3.cs`)

### Yapı

```
Program ── yalnızca menüyü yönetir
CihazYoneticisi ── cihazları yönetir (ekle, bul, listele, aç, kapat, ayarla)
   └── IBildirimServisi kullanır  ←  KonsolBildirimServisi
Cihaz (abstract) ← Lamba, Klima, GuvenlikSistemi
Lamba, Klima ── IAyarlanabilir
```

### Sorular

**CihazYoneticisi neden oluşturuldu?**
Hafta 2'de `Program` sınıfı hem menüyü yönetiyor hem de cihaz listesini tutup cihazları buluyor, açıyor, kapatıyor ve ayarlıyordu. Bu kadar sorumluluk tek bir sınıfta toplanınca kodu değiştirmek ve test etmek zorlaşıyordu. `CihazYoneticisi` cihazlarla ilgili bütün işleri üstlendi. Böylece `Program` yalnızca kullanıcıyla konuşan menüye dönüştü.

**CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?**
`CihazYoneticisi`, somut `KonsolBildirimServisi` sınıfını değil `IBildirimServisi` arayüzünü tanır. Bildirimin konsola mı, SMS'e mi, e-postaya mı gideceği onu ilgilendirmez; yalnızca `BildirimGonder` çağırır. İleride `SmsBildirimServisi` gibi yeni bir sınıf eklendiğinde `CihazYoneticisi`'nde hiçbir değişiklik yapılmaz.

**Bildirim servisi neden constructor üzerinden verilmektedir?**
Bu yönteme bağımlılık enjeksiyonu (Dependency Injection) denir. `CihazYoneticisi` servisi kendi içinde `new` ile oluşturmadığı için hangi servisin kullanılacağına dışarıdaki kod karar verir (`Main` içinde `new CihazYoneticisi(new KonsolBildirimServisi())`). Constructor'dan almak, yöneticinin bildirim servisi olmadan oluşturulamamasını da garanti eder. Servisi değiştirmek için yalnızca oluşturulan nesneyi değiştirmek yeterlidir; test sırasında sahte bir servis de verilebilir.

**Kullanılan SOLID prensipleri nelerdir? Kullanım amaçları nedir?**

| Prensip | Projede nerede | Amacı |
|---|---|---|
| **S** – Single Responsibility (Tek Sorumluluk) | `Program` → menü; `CihazYoneticisi` → cihaz işlemleri; `KonsolBildirimServisi` → bildirim; `Lamba` / `Klima` / `GuvenlikSistemi` → yalnızca kendi durumları (bildirimle ilgilenmezler) | Her sınıfın değişmek için tek bir nedeni olsun |
| **O** – Open/Closed (Açık/Kapalı) | Yeni bir bildirim yöntemi, `IBildirimServisi`'ni uygulayan yeni bir sınıfla eklenir. Yeni bir cihaz türü de `Cihaz` sınıfından türetilerek eklenir | Sistem genişlemeye açık, mevcut kodun değiştirilmesine kapalı olsun |
| **L** – Liskov Substitution (Yerine Geçme) | `Lamba`, `Klima` ve `GuvenlikSistemi` aynı `List<Cihaz>` içinde `Cihaz` gibi kullanılır. `IBildirimServisi`'nin her uygulaması birbirinin yerine verilebilir | Alt sınıflar üst türün yerine sorunsuz kullanılabilsin |
| **I** – Interface Segregation (Arayüz Ayrımı) | `IAyarlanabilir` yalnızca ayarlanabilen `Lamba` ve `Klima` tarafından uygulanır. `GuvenlikSistemi` ihtiyacı olmayan bir metodu uygulamak zorunda kalmaz. `IBildirimServisi` tek metotlu küçük bir arayüzdür | Sınıflar kullanmadıkları metotlara zorlanmasın |
| **D** – Dependency Inversion (Bağımlılığın Tersine Çevrilmesi) | `CihazYoneticisi` somut sınıfa değil `IBildirimServisi` soyutlamasına bağlıdır ve bu bağımlılık constructor ile dışarıdan verilir | Üst seviye modüller alt seviye ayrıntılara değil soyutlamalara bağlı olsun |
