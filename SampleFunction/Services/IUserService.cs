using SampleFunction.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleFunction.Services
{
    public  interface IUserService
    {
        Task<User?> GetUserAsync();
    }
}
