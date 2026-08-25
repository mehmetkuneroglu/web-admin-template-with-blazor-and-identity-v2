using System.Reflection;
using BlazorWithIdentity.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlazorWithIdentity.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<AboutUs> AboutUs{get; set;}
    public DbSet<Contact> Contacts{get; set;}
    public DbSet<SiteSetting> SiteSettings{get; set;}
    public DbSet<SocialMedia> SocialMedias{get; set;}
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
