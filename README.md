# web-admin-template-with-blazor-and-identity
Blazor ile kurumsal web site yönetim paneli başlangıç projesi. Identity ile hesap yönetimi hazır. Giriş seviye gerekli bilgiler yer alıyor. Template olarak kullanılacak bu proje hızlı admin paneli geliştirmek için kullanılabilir.

-   Migraations klasörü hazır. appsettings.json dosyasından sqlserver bağlantı dizenizi ekleyin. database update

-   Email ayarları için sadece email adresinizi ve google üzerinden alacağınız 16 hanelik uygulama şifresini girmeniz yeterli. 

-   ApplicationUser sınıfı genişletilmedi. İhtiyaca göre kullanıcı adı, soyadı, adres ve diğer gerekli bilgiler ile genişletilip profil sayfasından bu bilgilerin güncellenmesi sağlanabilir.

-   Proje entities, repositories ve services katmanlarından oluşan mvc ya da razor-pages projesine admin paneli olarak eklenebilir. Böylece ortak entity ve servis kullanılarak hızlı geliştirme sağlanabilir.

- Projeye gerekli entity ve servis katmanları eklenerek web uygulaması projesine dönüştürülebilir, örneğin: stok takip, servis takip, ön muhasebe... 

