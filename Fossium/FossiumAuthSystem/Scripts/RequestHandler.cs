using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Fossium
{

    public static class RequestHandler
    {
        private static readonly HttpClient http = new HttpClient();
        private static readonly string baseUrl = Config.ApiURL; // твой сервер

        // ====================== GET ======================
        public static async Task<TResponse> Get<TResponse>(string endpoint,
                                                           Action<TResponse> onSuccess = null,
                                                           Action<string> onError = null) where TResponse : class
        {
            string url = baseUrl + endpoint;

            try
            {
                HttpResponseMessage response = await http.GetAsync(url);
                string responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    string errorMsg = $"GET {url} failed: {response.StatusCode} — {responseBody}";
                    Debug.LogError(errorMsg);
                    onError?.Invoke(errorMsg);
                    return null;
                }

                if (string.IsNullOrWhiteSpace(responseBody))
                {
                    string errorMsg = "Empty response body";
                    Debug.LogError(errorMsg);
                    onError?.Invoke(errorMsg);
                    return null;
                }

                try
                {
                    TResponse result = JsonUtility.FromJson<TResponse>(responseBody);
                    onSuccess?.Invoke(result);
                    return result;
                }
                catch (Exception ex)
                {
                    string errorMsg = $"Failed to deserialize GET {url} → {typeof(TResponse).Name}: {ex.Message}\n{responseBody}";
                    Debug.LogError(errorMsg);
                    onError?.Invoke(errorMsg);
                    return null;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = $"GET {url} exception: {ex.Message}";
                Debug.LogError(errorMsg);
                onError?.Invoke(errorMsg);
                return null;
            }
        }

        // ====================== POST ======================
        public static async Task<TResponse> Post<TRequest, TResponse>(string endpoint,
                                                                      TRequest body,
                                                                      string token = null,
                                                                      Action<TResponse> onSuccess = null,
                                                                      Action<string> onError = null) where TResponse : class

        {
            string url = baseUrl + endpoint;
            string json = JsonConvert.SerializeObject(body);
            using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Content = content;

                // 💡 Добавляем токен, если он есть
                if (!string.IsNullOrEmpty(token))
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);


                HttpResponseMessage response = await http.SendAsync(request);
                string responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    string errorMsg = $"POST {url} failed: {response.StatusCode} — {responseBody}";
                    Debug.LogError(errorMsg);
                    onError?.Invoke(errorMsg);
                    return null;
                }

                if (string.IsNullOrWhiteSpace(responseBody))
                {
                    onError?.Invoke("Empty response body");
                    return null;
                }

                try
                {
                    TResponse result = JsonConvert.DeserializeObject<TResponse>(responseBody);
                    onSuccess?.Invoke(result);
                    return result;
                }
                catch (Exception ex)
                {
                    string errorMsg = $"Failed to deserialize {typeof(TResponse).Name}: {ex.Message}\n{responseBody}";
                    Debug.LogError(errorMsg);
                    onError?.Invoke(errorMsg);
                    return null;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = $"POST {url} exception: {ex.Message}";
                Debug.LogError(errorMsg);
                onError?.Invoke(errorMsg);
                return null;
            }
        }

        public static async Task<bool> PostSimple<TRequest>(string endpoint,
                                                            TRequest body,
                                                            Action onSuccess = null,
                                                            Action<string> onError = null)
        {
            string url = baseUrl + endpoint;
            string json = JsonUtility.ToJson(body);
            using StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                HttpResponseMessage response = await http.PostAsync(url, content);
                string responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    Debug.Log($"✅ POST {url} OK ({(int)response.StatusCode})");
                    onSuccess?.Invoke();
                    return true;
                }
                else
                {
                    string error = $"❌ {response.StatusCode}: {responseBody}";
                    Debug.LogError(error);
                    onError?.Invoke(error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                string error = $"⚠️ POST {url} exception: {ex.Message}";
                Debug.LogError(error);
                onError?.Invoke(error);
                return false;
            }
        }
    }
}
