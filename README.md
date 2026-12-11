# OneNightShooter.Protocol

Ortak C# kaynakları `Runtime` altında bulunur. .NET projesi aynı kaynakları derler; Unity paketi kaynak olarak kullanır.

## .NET

.NET SDK ile depo kökünden:

```sh
dotnet build -c Release
```

Kök dizindeki `msgprotocol.csproj`, `Runtime` altındaki ortak kaynakları doğrudan derler.

DLL: `bin/Release/netstandard2.1/OneNightShooter.Protocol.dll`. Proje, NuGet üzerinden `RiptideNetworking.Riptide` 2.2.1 kullanır. Derleme, Riptide bağımlılığını DLL ile aynı çıktı dizinine kopyalar. DLL tek başına bağımlılıklarını içermez; doğrudan DLL kullanıyorsanız Riptide DLL dosyasını da birlikte dağıtın.

Bir konsol projesinden proje başvurusu (yolu kendi konumunuza göre değiştirin):

```xml
<ItemGroup>
  <ProjectReference Include="../msgprotocol/msgprotocol.csproj" />
</ItemGroup>
```

## Unity

Hedef Unity 6000.3 veya üstü ve .NET Standard 2.1 API uyumluluk profilidir. Git kurulu olmalıdır. Window > Package Manager > + > Add package from git URL üzerinden önce Riptide 2.2.1 kurun:

```text
https://github.com/RiptideNetworking/Riptide.git?path=/Packages/Core#2.2.1
```

Ardından aynı menüden bu paketi ekleyin:

```text
https://github.com/lbarcl/onenightshooter-protocol.git
```

Bir sürüm etiketi oluşturulduktan ve uzak depoya gönderildikten sonra o etikete sabitleme örneği (`v0.1.0` örnektir; etiketin mevcut olduğu varsayılmaz):

```text
https://github.com/lbarcl/onenightshooter-protocol.git#v0.1.0
```

Git adresleri yalnızca bu değişiklikler uzak depoda ilgili dal veya etikette bulunduğunda kullanılabilir. Riptide Unity paketi ayrı kurulmalıdır; `package.json` içinde Git bağımlılığı tanımlanmamıştır. Riptide kaynak paketinin derleme adı `RiptideNetworking` olup asmdef ona başvurur. Bir Unity projesine bu protokolü hem kaynak paket hem de DLL olarak eklemeyin; yinelenen türler ve derleme adları oluşur.

## Serileştirme ve uyumluluk

`HandshakeRequest.Serialize()` başlıksız bağlantı verisi oluşturur. `Serialize(MessageSendMode.Reliable)` veya `Serialize(MessageSendMode.Unreliable)`, `RelayMessageId.HandshakeRequest` kimliğini içeren gönderilebilir mesaj oluşturur. Notify mesajları kimlik taşımadığından desteklenmez. `Deserialize` her iki durumda da mesaj başlığı ve kimliği tüketildikten sonra yük verisini okur; normal mesajlarda bunu Riptide yapar.

Handshake yükü 16 bayttır: üç `short` sürüm alanı, yerel tarih/saat için `long` ticks ve UTC ofseti için `short` dakika. Böylece tarih/saat hassasiyeti ve ofset korunur. Bu biçim önceki Unix saniyesi ve ham bellek biçimleriyle uyumlu değildir; gönderici ve alıcı birlikte güncellenmelidir.
