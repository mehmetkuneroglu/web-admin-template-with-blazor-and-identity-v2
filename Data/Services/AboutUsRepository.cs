using BlazorWithIdentity.Components.Pages;
using BlazorWithIdentity.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlazorWithIdentity.Data.Services
{
    public class AboutUsRepository : RepositoryBase<AboutUs>, IAboutUsRepository
    {
        public AboutUsRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<AboutUs> FindById(int id)
        {
            var entity = await FindByConditionAsync(x=>x.Id==id,true);
            if(entity is null)
                throw new Exception("Bulunamadı");
            return entity;
        }

        public async Task<bool> UpdateAboutUs(AboutUs aboutUs)
        {
            var entity= await FindByConditionAsync(x=>x.Id==aboutUs.Id,true);
            if(entity is not null)
            {
                Update(aboutUs);   
                await SaveAsync();
                return true;           
            }
            return false;                
        }
    }
}