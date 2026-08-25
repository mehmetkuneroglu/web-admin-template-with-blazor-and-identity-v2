using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlazorWithIdentity.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlazorWithIdentity.Data.Config
{
    public class ContactConfig : IEntityTypeConfiguration<Contact>
    {      
        public void Configure(EntityTypeBuilder<Contact> builder)
        {
            builder.HasKey(x=>x.Id);
            builder.HasData(new Contact()
            {
                Id=1,
                PhoneNumber1="0500 400 30 20",
                PhoneNumber2="0500 400 30 20",
                Email="ornek@email.com",
                WebSite="website.com",
                City= "Isparta",
                District="Yalvaç",
                Address="Çarşı mah. Kültür Merkezi. 1.Kat",
                PostalCode= "32460",
                Location="bulunamadı"
            });
        }
    }
}