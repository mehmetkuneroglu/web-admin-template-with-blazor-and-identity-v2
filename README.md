# web-admin-template-with-blazor-and-identity v2
Blazor ile kurumsal web site yönetim paneli başlangıç projesi. Identity ile hesap yönetimi hazır. Giriş seviye gerekli bilgiler yer alıyor. Template olarak kullanılacak bu proje hızlı admin paneli geliştirmek için kullanılabilir.

-   Migraations klasörü hazır. appsettings.json dosyasından sqlserver bağlantı dizenizi ekleyin. database update

-   Email ayarları için sadece email adresinizi ve google üzerinden alacağınız 16 hanelik uygulama şifresini girmeniz yeterli. 

-   ApplicationUser sınıfı genişletilmedi. İhtiyaca göre kullanıcı adı, soyadı, adres ve diğer gerekli bilgiler ile genişletilip profil sayfasından bu bilgilerin güncellenmesi sağlanabilir.

-   Proje entities, repositories ve services katmanlarından oluşan mvc ya da razor-pages projesine admin paneli olarak eklenebilir. Böylece ortak entity ve servis kullanılarak hızlı geliştirme sağlanabilir.

- Projeye gerekli entity ve servis katmanları eklenerek web uygulaması projesine dönüştürülebilir, örneğin: stok takip, servis takip, ön muhasebe...

- v2 Güncellemesi

- Projenin ikinci versiyonunda hem repository ile çalışma mantığı hem doğrudan context kullanılarak çalışma mantığı işlendi.

- Bu versiyonda hem EditForm ve InputText gibi yerleşik componentler kullanılarak form oluşturuldu ve başarılı bir şekilde çalıştırıldı hem de klasik form ve input tagları kullanılarak form kullanımı ele alaındı.

- Projenin appsettings.json dosyasındaki connectionStrings ve email ayarlarını yaptıktan sonra database update diyerek veritabanını oluşturabilirsiniz. Eğer isterseniz migrations klasörünü silin ve yeniden oluşturduktan sonra veritabanı oluşturun. iletişim, hakkımızda ve site ayarları tablosunda seeddata ile hazır veriler gelecektir. Kendinize göre güncelleyebilirsiniz.

- Anasayfa ve dahsboard kısımları web sitenizin arayüzündeki ihtiyaçlara göre düzenlenmelidir.

- Eğer services klasöründeki repoları genişletmek ve repo ile çalışmayı sürdürmek isterseniz sitesettings ve socialmedia bölümlerini ekleyebilir ve bu sayfalardaki context kullanımlarını servis ile değiştirebilirsiniz.

