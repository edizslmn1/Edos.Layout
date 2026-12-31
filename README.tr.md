# Edos.Layout

**0.1.0 · C# · .NET 8 ve .NET Standard 2.1**  |  [English](README.md)

Edos.Layout, masaüstü kartlarının konumlarını hesaplar. Bir kartı büyüttüğünde komşularına yer arar. Yer bulamazsa önceki düzeni korur. İkinci ekranın başlangıç koordinatı negatif olabilir. Kartların çizimini ve kullanıcı ayarlarını ana uygulama yönetir.

## Örneği çalıştır

.NET 8 SDK kurulu bir bilgisayarda proje klasöründen çalıştır.

```sh
dotnet build src/Edos.Layout -c Release
dotnet run --project tests -c Release
dotnet run --project sample -c Release -- --interactive
```

| Komut | Beklenen sonuç |
| --- | --- |
| `move Notes 26 0` | Notes ile Timer yer değiştirir. |
| `size Clock 17 5` | Clock büyür, yakınındaki kartlar taşınır. |
| `size Clock 48 12` | Diğer kartlara yer kalmadığı için düzen korunur. |
| `pack` | Kartlar sol üstten başlayarak yeniden dizilir. |
| `quit` | Örnek kapanır. |

## Uygulamana ekle

Projenden `src/Edos.Layout/Edos.Layout.csproj` dosyasına başvuru ekle. [Örnek kodda](sample/Program.cs) görüldüğü gibi kullanılabilir ekran alanını ve kartlar arası boşluğu belirleyerek bir `Board` oluştur. Tüm ölçüleri aynı birimde ver.

`TryAdd`, `TryMove`, `TryResize` ve `TryReflow` işlemlerinin dönüş değerini kontrol et. Son konumları `Tiles` üzerinden oku. Aynı boyutta iki kartın yer değiştirmesi için `exchange: true` kullan. Yalnızca boş bir konum arıyorsan `SlotSearch.TryFind` yeterlidir.

## Sınırlar

Yerleşim sırasında kartların sırası önemlidir. Algoritma bazı dar alanlarda olası bir düzeni bulamayabilir. En kötü durumda yapılan işlem sayısı kart sayısının küpüyle artar. Bu nedenle küçük masaüstü panoları için tasarlandı. Ekran algılama, görüntüleme ve dosyaya kayıt uygulamaya aittir.

Yerleşim motoru, konsol örneği ve testler [MIT lisansıyla](LICENSE) yayımlanmıştır. Geliştirme ve test sırasında OpenAI Codex kullanıldı. Projeye üçüncü taraf paketleri dahil edilmedi.
