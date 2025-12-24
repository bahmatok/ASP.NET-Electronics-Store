using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using WEB_353503_BAHMAT.UI.HelperClasses;

namespace WEB_353503_BAHMAT.UI.Services.Authentication
{
    public class KeycloakTokenAccessor : ITokenAccessor
    {
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IOptions<KeycloakData> _options;
        private readonly HttpClient _httpClient;

        public KeycloakTokenAccessor(
            IHttpContextAccessor contextAccessor,
            IOptions<KeycloakData> options,
            HttpClient httpClient)
        {
            _contextAccessor = contextAccessor;
            _options = options;
            _httpClient = httpClient;
        }

        public async Task SetAuthorizationHeaderAsync(HttpClient httpClient, bool isClient)
        {
            string token = isClient
                ? await GetClientTokenAsync()
                : await GetUserTokenAsync();

            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", token);
        }

        private async Task<string> GetUserTokenAsync()
        {
            var context = _contextAccessor.HttpContext;
            if (context == null)
            {
                throw new InvalidOperationException("HttpContext недоступен");
            }

            var authSession = await context.AuthenticateAsync("keycloak");
            if (authSession?.Principal == null)
            {
                throw new UnauthorizedAccessException("Пользователь неавторизован");
            }

            return await context.GetTokenAsync("keycloak", "access_token") 
                ?? throw new UnauthorizedAccessException("Токен доступа не найден");
        }

        private async Task<string> GetClientTokenAsync()
        {
            // Keycloak token endpoint
            var requestUri = $"{_options.Value.Host}/realms/{_options.Value.Realm}/protocol/openid-connect/token";

            // Http request content
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("client_id", _options.Value.ClientId),
                new KeyValuePair<string, string>("grant_type", "client_credentials"),
                new KeyValuePair<string, string>("client_secret", _options.Value.ClientSecret)
            });

            // send request
            var response = await _httpClient.PostAsync(requestUri, content);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Ошибка получения токена клиента: {response.StatusCode}. {errorContent}");
            }

            // extract access token from response
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonObject.Parse(jsonString)?["access_token"]?.GetValue<string>() 
                ?? throw new InvalidOperationException("Токен не найден в ответе");
        }
    }
}

