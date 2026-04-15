namespace Fossium.FossiumAuth
{
    using Fossium;
    using Fossium.FossiumAuth.Models;
    using System;
    using System.Threading.Tasks;
    using UnityEngine;

    public class BasicAccountCreator : ICreateAccount
    {
        private const string ENDPOINT = "/api/auth/register";

        public async Task<RegisterResponse> CreateAccount(
            string id, string password, string name, bool rememberMe)
        {
            try
            {
                RegisterRequest request = new RegisterRequest
                {
                    UserId = id,
                    Password = password,
                    Name = name
                };

                RegisterResponse response = await RequestHandler
                    .Post<RegisterRequest, RegisterResponse>(ENDPOINT, request);

                if (response == null)
                {
                    return new RegisterResponse
                    {
                        Success = false,
                        Message = "No response from server"
                    };
                }

                return response;
            }
            catch (Exception e)
            {
                Debug.LogException(e);

                return new RegisterResponse
                {
                    Success = false,
                    Message = e.Message
                };
            }
        }
    }
}