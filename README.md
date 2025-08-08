# Patikaflix Diziler Platformu - Pratik

Bu proje, kullanıcıdan **dizi bilgilerini alıp** bir listeye ekleyen ve liste üzerinden çeşitli sorgular yapan **C# Console** uygulamasıdır.

---

## 🎯 Amaç

* Kullanıcıdan dizi bilgilerini almak
* Girilen dizilerden **Komedi** türündekileri filtrelemek
* Komedi dizilerini sadece **Dizi Adı / Tür / Yönetmen** bilgileriyle göstermek
* Listeyi **önce dizi adına, sonra yönetmene** göre sıralamak

---

## 📋 Uygulama Özellikleri

1. Kullanıcı, **Dizi Adı, Yapım Yılı, Türü, Yayına Başlama Yılı, Yönetmen, İlk Platform** bilgilerini girer.
2. Kullanıcıya **yeni dizi eklemek istiyor musunuz?** sorusu sorulur.
3. Girilen tüm diziler ekranda listelenir.
4. **Komedi** türündeki diziler filtrelenir.
5. Filtrelenmiş liste, dizi adı ve yönetmen ismine göre sıralanarak gösterilir.
6. Komedi türünde dizi yoksa kullanıcıya uyarı verilir.

---

## 🛠 Kullanılan Teknolojiler

* **C#** (Console Application)
* **.NET Core / .NET Framework**
* LINQ sorguları

---

## 🚀 Çalıştırma

1. Projeyi bilgisayarınıza indirin veya kopyalayın.
2. Visual Studio veya VS Code ile açın.
3. Terminal veya "Start" butonu ile çalıştırın.
4. Konsol ekranındaki yönlendirmeleri takip edin.

---

## 📌 Örnek Çalışma

```
Dizinin Adı: Avrupa Yakası
Yapım Yılı: 2004
Türü: Komedi
Yayınlanmaya Başlama Yılı: 2004
Yönetmen: Yüksel Aksu
Yayınlandığı İlk Platform: Kanal D
Yeni bir dizi eklemek istiyor musunuz? (e/h): e

Dizinin Adı: Yaprak Dökümü
Yapım Yılı: 2006
Türü: Dram
Yayınlanmaya Başlama Yılı: 2006
Yönetmen: Serdar Akar
Yayınlandığı İlk Platform: Kanal D
Yeni bir dizi eklemek istiyor musunuz? (e/h): h

--- Tüm Diziler ---
Avrupa Yakası | Komedi | Yüksel Aksu
Yaprak Dökümü | Dram | Serdar Akar

--- Komedi Dizileri Listesi ---
Ad: Avrupa Yakası, Tür: Komedi, Yönetmen: Yüksel Aksu
```

---

## ✨ Notlar

* Tür karşılaştırmaları **büyük/küçük harf duyarsız** yapılır.
* Kullanıcı girişlerinde baştaki ve sondaki boşluklar temizlenir.
* LINQ ile sıralama yapılır: **OrderBy(d => d.Ad).ThenBy(d => d.Yonetmen)**
