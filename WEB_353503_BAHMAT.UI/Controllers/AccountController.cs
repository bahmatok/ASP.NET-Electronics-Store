using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WEB_353503_BAHMAT.UI.HelperClasses;
using WEB_353503_BAHMAT.UI.Models;
using WEB_353503_BAHMAT.UI.Services.Authentication;
using WEB_353503_BAHMAT.UI.Services.FIleService;

namespace WEB_353503_BAHMAT.UI.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly HttpClient _httpClient;
        private readonly ITokenAccessor _tokenAccessor;
        private readonly IOptions<KeycloakData> _options;
        private readonly LocalFileService _fileService;

        public AccountController(
            IHttpContextAccessor contextAccessor,
            HttpClient httpClient,
            ITokenAccessor tokenAccessor,
            IOptions<KeycloakData> options,
            LocalFileService fileService)
        {
            _contextAccessor = contextAccessor;
            _httpClient = httpClient;
            _tokenAccessor = tokenAccessor;
            _options = options;
            _fileService = fileService;
        }

        [HttpGet("register")]
        public IActionResult Register()
        {
            return View(new RegisterUserViewModel());
        }

        [HttpPost("register")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterUserViewModel user)
        {
            if (ModelState.IsValid)
            {
                if (user == null)
                {
                    return BadRequest();
                }

                try
                {
                    await _tokenAccessor.SetAuthorizationHeaderAsync(_httpClient, true);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Ошибка авторизации: {ex.Message}");
                    return View(user);
                }

                var avatarUrl = "Images/default-profile-picture.png";

                // сохранить Avatar, если аватар был передан при регистрации
                if (user.Avatar != null)
                {
                    avatarUrl = await _fileService.SaveFileAsync(user.Avatar);
                }

                // Подготовка данных нового пользователя
                var newUser = new CreateUserModel
                {
                    Attributes = new Dictionary<string, string> { { "avatar", avatarUrl } },
                    Email = user.Email,
                    Username = user.Email,
                    Enabled = true,
                    EmailVerified = true,
                    Credentials = new List<UserCredentials>
                    {
                        new UserCredentials { Value = user.Password }
                    }
                };

                // Keycloak user endpoint
                var requestUri = $"{_options.Value.Host}/admin/realms/{_options.Value.Realm}/users";

                // Подготовить контент запроса
                var serializerOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                var userData = JsonSerializer.Serialize(newUser, serializerOptions);
                HttpContent content = new StringContent(userData, Encoding.UTF8, "application/json");

                // Отправить запрос
                var response = await _httpClient.PostAsync(requestUri, content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", $"Ошибка регистрации: {response.StatusCode}. {errorContent}");
                    return View(user);
                }
            }

            return View(user);
        }

        public async Task Login()
        {
            await HttpContext.ChallengeAsync(
                "keycloak",
                new AuthenticationProperties { RedirectUri = Url.Action("Index", "Home") });
        }

        [HttpPost]
        public async Task Logout()
        {
            // Очищаем корзину при выходе пользователя
            HttpContext.Session.Remove("cart");
            
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignOutAsync("keycloak",
                new AuthenticationProperties { RedirectUri = Url.Action("Index", "Home") });
        }
    }

    class UserCredentials
    {
        public string Type { get; set; } = "password";
        public bool Temporary { get; set; } = false;
        public string Value { get; set; } = string.Empty;
    }

    class CreateUserModel
    {
        public Dictionary<string, string> Attributes { get; set; } = new();
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Enabled { get; set; } = true;
        public bool EmailVerified { get; set; } = true;
        public List<UserCredentials> Credentials { get; set; } = new();
    }
}

