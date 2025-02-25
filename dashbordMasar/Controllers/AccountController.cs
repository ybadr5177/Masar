using DAL;
using DAL.Identity;
using dashbordMasar.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using dashbordMasar.Errors;

namespace dashbordMasar.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly SignInManager<IdentityUser> _signInManger;
        private readonly ITokenService _tokenService;
        //private readonly IMapper _mapper;

        public AccountController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            SignInManager<IdentityUser> signInManger,
            ITokenService tokenService
            /*IMapper mapper*/)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _signInManger = signInManger;
            _tokenService = tokenService;
            //_mapper = mapper;
        }

        [HttpGet]
        public  IActionResult login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null) return Unauthorized(new ApiResponse(401));
            var result = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (result)
            {
                var repo = await _signInManager.PasswordSignInAsync(user, loginDto.Password, loginDto.RememberMe, false);
                if (repo.Succeeded)
                {
                    var Token = await _tokenService.CreateToken(user, _userManager);
                    return RedirectToAction("Index", "Mstar");
                }
                return Unauthorized(new ApiResponse(401));
            }
            Unauthorized(new ApiResponse(400));
            return View();

        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerDto)
        {
            if (CheckEmailExistAsync(registerDto.Email).Result.Value)
            {
                return new BadRequestObjectResult(new ApiValidationErrorResponse() { Errors = new[] { "Email address is in use" } });
            }
            var user = new IdentityUser()
            {
                Email = registerDto.Email,
                UserName = registerDto.Email.Split('@')[0],
                PhoneNumber = registerDto.PhoneNumber,
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded) return BadRequest(new ApiResponse(400));

            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public async Task<ActionResult<bool>> CheckEmailExistAsync(string email)
        {

            var em = await _userManager.FindByEmailAsync(email) != null;
            return Ok(em);
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
        //[Authorize]
        //[HttpGet]
        //public async Task<IActionResult> GetCurrentUser()
        //{
        //    var email = User.FindFirstValue(ClaimTypes.Email);
        //    var user = await _userManager.FindByEmailAsync(email);
        //    return Ok(new UserDto()
        //    {
        //        Email = email,
        //        DisplayName = user.DisplayName,
        //        Token = await _tokenService.CreateToken(user, _userManager)
        //    });
        //}

        //[Authorize]
        //[HttpGet("address")]
        //public async Task<IActionResult> GetUserAddress()
        //{
        //    var user = await _userManager.FindUserWithAddressByEmailAsync(User);

        //    return Ok(_mapper.Map<Address, AddressDto>(user.Address));
        //}

        //[Authorize]
        //[HttpPut("address")]
        //public async Task<IActionResult> UpdateUserAddress(AddressDto newAddress)
        //{
        //    var email = User.FindFirstValue(ClaimTypes.Email);
        //    var user = await _userManager.FindByEmailAsync(email);

        //    user.Address = _mapper.Map<AddressDto, Address>(newAddress);

        //    var result = await _userManager.UpdateAsync(user);

        //    if (!result.Succeeded) return BadRequest(new ApiValidationErrorResponse() { Errors = new[] { "An error occured during updating the address" } });

        //    return Ok(newAddress);
        //}
    }
}
