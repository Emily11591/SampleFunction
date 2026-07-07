using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using SampleFunction.Services;

namespace SampleFunction
{
    public class UserFunction
    {
        private readonly ILogger<UserFunction> _logger;
        private readonly IUserService _userService;

        public UserFunction(ILogger<UserFunction> logger,IUserService userService)
        {
            _logger = logger;
            _userService = userService;  
        }

        [Function("GetUserFunction")]
        public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get",Route = "user")] HttpRequest req)
        {
            var user = await _userService.GetUserAsync();
            
            _logger.LogInformation("C# HTTP trigger function processed a request.");
            return new OkObjectResult(user);
           
        }
    }
}
