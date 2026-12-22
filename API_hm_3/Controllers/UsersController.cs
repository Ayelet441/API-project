using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Service;
using System.Reflection.PortableExecutable;
using System.Text.Json;
//fix: Removed the duplicate using line, DTOs is already imported above

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API_hm_3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService userService;
        private readonly ILogger<UsersController> _logger;
        private readonly IMapper _mapper;

        public UsersController(IUserService userService, ILogger<UsersController> logger, IMapper mapper)
        {
            this.userService = userService;
            _logger = logger;
            _mapper = mapper;
        }
        
        // GET api/<LoginController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTOResponse>> Get(int id)
        {
            User user = await userService.GetUserById(id);
            if (user != null)
            {
                UserDTOResponse userDTOResponse = _mapper.Map<User,UserDTOResponse>(user);
                return Ok(userDTOResponse);
            }
            return NotFound();
        }

        // POST api/<LoginController>
        [HttpPost]
        //The assignment asks all functions to use async/await: return Task<ActionResult<UserDTOResponse>> and await the service call
        public ActionResult<UserDTOResponse> Post([FromBody] UserDTORequest userDTORegister)
        {
            User user = _mapper.Map<UserDTORequest, User>(userDTORegister);
            UserDTOResponse userDTOResponse = _mapper.Map<User, UserDTOResponse>(userService.AddUser(user));
            return CreatedAtAction(nameof(Get), new { Id = userDTOResponse.userId }, userDTOResponse);
        }

        // POST api/<LoginController>
        [HttpPost("login")]
        public async Task<ActionResult<UserDTOResponseLogin>> Login([FromBody] UserDTOLogin userDTOLogin)
        {
            _logger.LogInformation($"Login attemped with User Name, {userDTOLogin.email} and password {userDTOLogin.password}");
            User user = _mapper.Map<UserDTOLogin, User>(userDTOLogin);
            UserDTOResponseLogin userDTOResponseLogin = _mapper.Map<User, UserDTOResponseLogin>(await userService.Login(user));
            if(userDTOResponseLogin != null)
                return CreatedAtAction(nameof(Get), new { Id = userDTOResponseLogin.userId }, userDTOResponseLogin);
            //The assignment asks login with a wrong password to return 204: should this be NoContent()?
            return NotFound("שם משתמש או סיסמא אינם נכונים");
        }

        // PUT api/<LoginController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult<UserDTOResponse>> Put(int id, [FromBody] UserDTORequest userToUpdate)
        {
            User user = _mapper.Map<UserDTORequest, User>(userToUpdate);
            user.UserId = id;
            UserDTOResponse userDTOResponse = _mapper.Map<User, UserDTOResponse>( await userService.UpdateUser(user));
            if (userDTOResponse == null)
                return NotFound();
            return Ok(userDTOResponse);
        }
    }
}
