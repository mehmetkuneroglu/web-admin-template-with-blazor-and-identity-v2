using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlazorWithIdentity.Data.Entities;

namespace BlazorWithIdentity.Data.Services
{
    public interface IAboutUsRepository : IRepositoryBase<AboutUs>
    {
        Task<AboutUs> FindById(int Id);
        Task<bool> UpdateAboutUs(AboutUs aboutUs);
    }
}