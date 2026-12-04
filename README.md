# OneNightShooter.Protocol

Ortak C# kaynakları `Packages/com.onenightshooter.protocol/Runtime` altında bulunur. .NET projesi aynı kaynakları derler; Unity paketi kaynak olarak kullanır.

## .NET

.NET SDK ile depo kökünden:

```sh
dotnet build DotNet/msgprotocol.csproj -c Release
```

Kök dizindeki `msgprotocol.csproj`, eski proje başvuruları ve kökten `dotnet build` için uyumluluk girişidir. İki proje aynı derlemeyi üretir; bir tüketici projesinde yalnızca birine başvurun.

DLL: `DotNet/bin/Release/netstandard2.1/OneNightShooter.Protocol.dll`. Proje, NuGet üzerinden `RiptideNetworking.Riptide` 2.2.1 kullanır. DLL tek başına bağımlılıklarını içermez; doğrudan DLL kullanıyorsanız Riptide bağımlılığını da sağlayın.

Bir konsol projesinden proje başvurusu (yolu kendi konumunuza göre değiştirin):

```xml
<ItemGroup>
  <ProjectReference Include="../msgprotocol/DotNet/msgprotocol.csproj" />
</ItemGroup>
```

## Unity

Hedef Unity 6000.3 veya üstü ve .NET Standard 2.1 API uyumluluk profilidir. Git kurulu olmalıdır. Window > Package Manager > + > Add package from git URL üzerinden önce Riptide 2.2.1 kurun:

```text
https://github.com/RiptideNetworking/Riptide.git?path=/Packages/Core#2.2.1
```

Ardından aynı menüden bu paketi ekleyin:

```text
https://github.com/lbarcl/onenightshooter-protocol.git?path=/Packages/com.onenightshooter.protocol
```

Bir sürüm etiketi oluşturulduktan ve uzak depoya gönderildikten sonra o etikete sabitleme örneği (`v0.1.0` örnektir; etiketin mevcut olduğu varsayılmaz):

```text
https://github.com/lbarcl/onenightshooter-protocol.git?path=/Packages/com.onenightshooter.protocol#v0.1.0
```

Git adresleri yalnızca bu değişiklikler uzak depoda ilgili dal veya etikette bulunduğunda kullanılabilir. Riptide Unity paketi ayrı kurulmalıdır; `package.json` içinde Git bağımlılığı tanımlanmamıştır. Riptide kaynak paketinin derleme adı `RiptideNetworking` olup asmdef ona başvurur. Bir Unity projesine bu protokolü hem kaynak paket hem de DLL olarak eklemeyin; yinelenen türler ve derleme adları oluşur.

## Serileştirme ve uyumluluk

`Message.Serializer<T>` ve `Deserializer<T>` yalnızca `unmanaged` yapılarla çalışır. `MemoryMarshal` ile yapının ham bellek baytları aktarılır, uzunluk eklenmez ve yalnızca little-endian işlemciler desteklenir. Alan sırası, tür boyutları, dolgu ve yapı yerleşimi gönderen ile alıcıda aynı olmalıdır; sürüm veya platform değişimlerinde bu temsili doğrulayın. Aynı boyuttaki farklı yapılar yalnızca boyut kontrolüyle ayırt edilemez: doğru mesaj kimliğini ve türünü eşleştirmek uygulamanın sorumluluğundadır. `string` gibi yönetilen başvurular içeren mevcut bağlantı yapıları bu genel serileştiricide kullanılamaz.
