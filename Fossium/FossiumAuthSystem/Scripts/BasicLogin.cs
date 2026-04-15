namespace Fossium.FossiumAuth
{
    using Fossium;
    using Fossium.FossiumAuth.Models;
    using System;
    using System.Threading.Tasks;
    using UnityEngine;

    public class BasicLogin : ILogin
    {
        private const string ENDPOINT = "/api/auth/login";

        public async Task<LoginResponse> Login(string id, string password, bool rememberMe)
        {
            try
            {
                LoginRequest request = new LoginRequest
                {
                    UserId = id,
                    Password = password
                };

                LoginResponse response = await RequestHandler
                    .Post<LoginRequest, LoginResponse>(ENDPOINT, request);

                if (response == null)
                {
                    return new LoginResponse
                    {
                        Result = LoginResult.UserNotFound,
                        Message = "No response from server"
                    };
                }

                return response;
            }
            catch (Exception e)
            {
                Debug.LogException(e);

                return new LoginResponse
                {
                    Result = LoginResult.UserNotFound,
                    Message = e.Message
                };
            }
        }
    }
}