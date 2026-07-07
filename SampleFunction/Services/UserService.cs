using SampleFunction.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace SampleFunction.Services
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpCLient;
        public UserService(HttpClient httpClient)
        {
            _httpCLient = httpClient;
        }
        public async Task<User?> GetUserAsync()
        {
            var response = await _httpCLient.GetFromJsonAsync<User>("https://jsonplaceholder.typicode.com/users/1");
            return response;
        }
    }
}
