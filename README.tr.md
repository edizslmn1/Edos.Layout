![Edos.Layout masaüstü kartları](layout.svg)

# Edos.Layout

[**Canlı demoyu dene**](https://edizslmn1.github.io/Edos.Layout/#tr) · [English](README.md) · [Konsol örneği](sample/Program.cs) · [Geri bildirim](https://github.com/edizslmn1/Edos.Layout/issues/new)

Masaüstü kartları ve gösterge panoları için C# yerleşim kitaplığı. Bir kartı büyüttüğünde komşuları için yer bulur. Kartlar sığmazsa tüm konumları korur.

**.NET 8 · .NET Standard 2.1 · MIT · Harici paket gerektirmez**

## İlk deneme

[Demoyu aç](https://edizslmn1.github.io/Edos.Layout/#tr) veya indirdiğin klasördeki `index.html` dosyasını tarayıcıda çalıştır. **Saat** kartını seç. Önce **Büyüt ve komşuları taşı**, sonra **Sığmayan boyutu dene** düğmesine bas. Kartların altında örnek C# çağrısını ve işlemin sonucunu göreceksin.

Kartları fareyle, dokunarak veya ok tuşlarıyla taşıyabilirsin. **Geri al** önceki düzeni getirir. **Sıkıştır** kartları soldan başlayarak sütunlara dizer. **Sıfırla** örneği başa döndürür.

Tarayıcı örneği, yerleşim işlemlerinin JavaScript uyarlamasıdır. [Konsol örneği](sample/Program.cs) doğrudan C# kitaplığını çalıştırır. Yerel demo çevrimdışı çalışır.

## Kurulum

[GitHub sürümlerinden](https://github.com/edizslmn1/Edos.Layout/releases) NuGet paketini indir. Kendi proje dizininde `packages` klasörüne koy ve proje dizininden çalıştır.

```sh
dotnet add package Edos.Layout --version 0.1.1 --source ./packages
```

Kaynak kodla çalışmak için doğrudan `src/Edos.Layout/Edos.Layout.csproj` dosyasına da başvuru ekleyebilirsin. Depodaki NuGet ayarları harici paket kaynaklarını kapatır.

## Çalışan bir örnek

```csharp
using System;
using System.Drawing;
using Edos.Layout;

var board = new Board(new Rectangle(0, 0, 32, 22), gap: 1);
board.TryAdd("Saat", new Size(8, 8), new Point(2, 2));
board.TryAdd("Hava", new Size(8, 8), new Point(12, 2));

if (board.TryResize("Saat", new Size(10, 9)))
    Console.WriteLine(board.Tiles["Hava"].X); // 13

bool sigdi = board.TryResize("Saat", new Size(32, 22));
Console.WriteLine(sigdi);                   // False
Console.WriteLine(board.Tiles["Hava"].X);   // 13
```

| İşlem | Davranış |
| --- | --- |
| `TryAdd` | Hedefe yakın, boş bir konum bulur. Ekran başlangıcı negatif olabilir. |
| `TryMove` | Eş boyutlu kartları `exchange: true` ile takas eder. Pozitif `pitch` ızgara ve kenarlara hizalamayı açar. |
| `TryResize` | Önce mevcut köşeyi korumayı dener. Çakışan kartları büyükten küçüğe taşır. |
| `TryReflow` | Ekran değiştiğinde konumları korumayı dener. Gerekirse kartları sıkıştırır. |
| `SlotSearch.TryFind` | Kartları yönetmeden uygun bir konum bulur. Takası çağıran uygulama yönetir. |

Tüm ölçüleri aynı birimde ver. Görev çubuğu gibi ayrılmış alanları çalışma sınırlarından çıkar. Ekran algılama, çizim ve kayıt işlemleri ana uygulamaya aittir.

## Sınırlar

Küçük panolar için tasarlandı. Arama maliyeti en kötü durumda engel sayısının küpüyle artar. Sıralı yerleştirme bazı olası düzenleri bulamayabilir. Panoyu tek bir iş parçacığından kullan. Kimlikler büyük ve küçük harfe duyarlıdır. `Tiles` en güncel konumları yansıtır. Geçersiz ölçüler hata üretir. Geçerli bir değişiklik sığmadığında işlem `false` döndürür.

## Test ve katkı

.NET 8 SDK ile depo dizininde çalıştır.

```sh
dotnet build src/Edos.Layout -c Release
dotnet run --project tests -c Release
dotnet run --project sample -c Release -- --interactive
```

Konsolda `move Notes 26 0`, `size Clock 17 5`, `pack` ve `quit` komutlarını dene. Testler 3.000 küçük panoda tüm geçerli konumları tarayarak sonucu karşılaştırır ve 500 düzenleme işlemini sınar.

[Geri bildirim](https://github.com/edizslmn1/Edos.Layout/issues/new) gönderirken pano boyutlarını, aralığı, başlangıç konumlarını ve beklediğin sonucu ekle. Demodaki bağlantı, örnek kart koordinatlarını içeren bir taslak açar. Göndermeden önce metni kontrol et.

[Katkı rehberi](CONTRIBUTING.md) · [Güvenlik](SECURITY.md) · [MIT lisansı](LICENSE)

Geliştirme ve test sırasında OpenAI Codex kullanıldı.
