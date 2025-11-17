using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    public class BuggyController : BaseApiController
    {
        private readonly DataContext _context;

        public BuggyController(DataContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpGet("auth")]
        //If Not Loggin Return 401 Unauthorized
        public ActionResult<string> GetSecret()
        {
            return "secret text";
        }

        [HttpGet("not-found")]
        //Return 404 Not Found
        public ActionResult<AppUser> GetNotFound()
        {
            var thing = _context.Users.Find(-1);
            if (thing == null) return NotFound();
            return thing;
        }

        [HttpGet("server-error")]
        //Return (500 Internal Server Error)
        public ActionResult<string> GetServerError()
        {
            var thing = _context.Users.Find(-1); // Return Null
            //System.NullReferenceException: Object reference not set to an instance of an object.
            var thingToReturn = thing.ToString(); 
            return thingToReturn;
        }

        [HttpGet("bad-request")]
         //Return 400 Bad Request With Message 
        public ActionResult<string> GetBadRequest()
        {
            return BadRequest("This was not a good request");
        }
    }
}