using BlazorWithIdentity.Components.Pages;
using BlazorWithIdentity.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlazorWithIdentity.Data.Services
{
    public class ContactRepository : RepositoryBase<Contact>, IContactRepository
    {
        public ContactRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Contact> FindById(int id)
        {
            var entity = await FindByConditionAsync(x=>x.Id==id,true);
            if(entity is null)
                throw new Exception("Bulunamadı");
            return entity;
        }

        public async Task<bool> UpdateContact(Contact contact)
        {
            var entity = await FindByConditionAsync(x=>x.Id==contact.Id,true);
            if(entity is not null)
            {
                Update(contact);   
                await SaveAsync(); 
                return true;
            }
            return false;                
        }
    }
}