using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlazorWithIdentity.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlazorWithIdentity.Data.Config
{
    public class SiteSettingsConfig : IEntityTypeConfiguration<SiteSetting>
    {
        public void Configure(EntityTypeBuilder<SiteSetting> builder)
        {
            builder.HasKey(x=>x.Id);
            builder.HasData(new SiteSetting()
            {
                Id=1,
                LogoUrl="/images/logo/zenesku-filigran.png",
                SiteName="BizimSite.com",
                MetaDescription = "Alemin en iyi web sitesi",
                Slogan = "Bizim Site Var Sorun Yok"
            });
        }
    }
}