using InIT_backend_02.HackArena.Configuration;
using InIT_backend_02.HackArena.Contracts;
using InIT_backend_02.HackArena.Models;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson;
using System.Text;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace InIT_backend_02.HackArena.Services
{
	public class RegisterApiService : IRegisterApiService
	{
		private readonly HttpClient httpClient;
		private readonly string registerApiUrl;
		private readonly ILogger<RegisterApiService> logger;
		private readonly string apiKey;

		public RegisterApiService(ILogger<RegisterApiService> logger)
		{
			this.httpClient = new HttpClient();
			this.registerApiUrl = GetRegisterApiUrl();
			this.logger = logger;
			this.apiKey = GetApiKey();
		}

		private string GetApiKey()
        {
            string apiKey = Environment.GetEnvironmentVariable("INIT_API_KEY");
            if (apiKey.IsNullOrEmpty())
            {
                throw new Exception("INIT_API_KEY is not set.");
            }
			return apiKey;
        }

		private string GetRegisterApiUrl()
        {
            string registerApiUrl = Environment.GetEnvironmentVariable("INIT_REGISTER_API_URL");
            if (registerApiUrl.IsNullOrEmpty())
            {
                throw new Exception("INIT_REGISTER_API_URL is not set.");
            }
			return registerApiUrl;
        }

		public async Task<ObjectId> GetUserIdByEmailAsync(string email, string token)
		{
			var request = new HttpRequestMessage(HttpMethod.Get, this.registerApiUrl + "/register/user/email/" + email);

			request.Headers.Add("Cookie", $"jwt={token}");

			var response = await httpClient.SendAsync(request);
			var results = await response.Content.ReadAsStringAsync();

			GetUserModel json = JsonSerializer.Deserialize<GetUserModel>(results);

			return ObjectId.Parse(json.UserId);
		}

		public async Task<ObjectId> CreateNewUserAsync(string email, ObjectId teamId, string teamName, bool addNotification = true)
		{
			var request = new HttpRequestMessage(HttpMethod.Post, this.registerApiUrl + "/register/team/invitation");

			request.Headers.Add("INIT-API-KEY", this.apiKey);


			CreateNewUserModel model = new CreateNewUserModel { Email = email, TeamId = teamId.ToString(), TeamName = teamName, AddNotification = addNotification };
			var json = JsonSerializer.Serialize(model, AppJsonContext.Default.CreateNewUserModel);

			request.Content = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await httpClient.SendAsync(request);
			var result = await response.Content.ReadAsStringAsync();

			var userModel = JsonSerializer.Deserialize(result, AppJsonContext.Default.GetUserModel);

			return ObjectId.Parse(userModel.UserId);
		}
	}
}
