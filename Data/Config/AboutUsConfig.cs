using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlazorWithIdentity.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlazorWithIdentity.Data.Config
{
    public class AboutUsConfig : IEntityTypeConfiguration<AboutUs>
    {
        public void Configure(EntityTypeBuilder<AboutUs> builder)
        {
            builder.HasKey(x=>x.Id);
            builder.HasData(new AboutUs()
            {
                Id=1,
                Title="Hakkımızda",
                Description="Açıklama bu alana gelecek",
                Vision="Vizyonumuzu buraya yazacağız",
                Mission="Misyonumuzu buraya yazacağız."
            });
        }
    }
}