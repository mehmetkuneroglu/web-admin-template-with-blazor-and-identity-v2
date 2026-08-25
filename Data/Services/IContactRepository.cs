using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlazorWithIdentity.Data.Entities;

namespace BlazorWithIdentity.Data.Services
{
    public interface IContactRepository : IRepositoryBase<Contact>
    {
        Task<Contact> FindById(int Id);
        Task<bool> UpdateContact(Contact aboutUs);
    }
}