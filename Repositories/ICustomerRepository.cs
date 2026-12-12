using HotelSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HotelSystem.Repositories
{
    public interface ICustomerRepository
    {
        Task<List<Customer>> GetAllCustomers();
    }
}