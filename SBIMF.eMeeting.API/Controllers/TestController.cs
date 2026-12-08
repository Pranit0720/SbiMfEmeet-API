using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Master.UserMasterComponent;
using SBIMF.eMeeting.DTO.Master.UserMaster;

namespace SBIMF.eMeeting.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly UserMasterComponent _userMasterComponent; // Your service interface

        public TestController(UserMasterComponent userMasterComponent)
        {
            _userMasterComponent = userMasterComponent;
        }

        [HttpGet("null-ref")]
        public IActionResult NullReferenceTest()
        {
            // ❌ This will throw a NullReferenceException
            string value = null;
            var length = value.Length;
            return Ok(length);
        }

        [HttpGet("divide-by-zero")]
        public IActionResult DivideByZeroTest()
        {
            // ❌ This will throw a DivideByZeroException
            int a = 10, b = 0;
            var result = a / b;
            return Ok(result);
        }

        [HttpGet("sql-error")]
        public IActionResult SqlErrorTest()
        {
            // ❌ This will throw a SqlException (you can test invalid query if DbContext is injected)
            throw new InvalidOperationException("Simulated SQL connection failure.");
        }

        [HttpGet("custom")]
        public IActionResult CustomError()
        {
            throw new ApplicationException("Custom test exception for logging.");
        }

        [HttpGet("test-invalid-op")]
        public IActionResult TestInvalidOp()
        {
            throw new InvalidOperationException("This is a test invalid operation error!");
        }



        //[HttpPost("add-test-user")]
        //public async Task<IActionResult> AddTestUser()
        //{
        //    try
        //    {
        //        var newUser = new UserCreateDto
        //        {
        //            FirstName = "Test",
        //            LastName = "User",
        //            UserName = "atharva", // this username should already exist in DB to force SP error
        //            Password = "Pass@123",
        //            ConfirmPassword = "Pass@123",
        //            CreatedBy = Guid.NewGuid(),
        //            UpdatedBy = Guid.NewGuid(),
        //            IsActive = true,
        //            EmailID1 = "duplicate@test.com", // assuming your SP checks for duplicate email
        //            EntityId = "some-entity-guid",
        //        };

        //        // This will internally call your SP that might throw SqlException
        //        var data = await _userMasterComponent.InsertUserDetails(newUser);

        //        return Ok(new { message = "User added successfully!" });
        //    }
        //    catch (Exception ex)
        //    {
        //        // If global middleware is configured, this will also be caught and logged there
        //        // You can temporarily log here for manual testing
        //        Console.WriteLine($"Caught error in controller: {ex.Message}");
        //        throw; // let middleware handle it globally
        //    }
        //}


    }
}
