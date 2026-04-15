    using Fossium.FossiumAuth.Models;
using Newtonsoft.Json;
using System;
using System.IO;
using UnityEngine;
using Zenject;
using Chess.Settings;

public class SaveLoadManager
{
    private static string _tokenSavedName = "access_token";
    private static string _tokenExpiryName = "token_expiry";

    private static string _userNameName = "user_name";
    private static string _userIdName = "user_id";
    private static string _settingsFileName = "UserSettings.json";

    public void SaveTokenPrefs(TokenInfo tokenInfo)
    {
        PlayerPrefs.SetString(_tokenSavedName, tokenInfo.Token);
        long expiryUnix = new DateTimeOffset((DateTime)tokenInfo.ExpireTime).ToUnixTimeSeconds();
        PlayerPrefs.SetString(_tokenExpiryName, expiryUnix.ToString());
        PlayerPrefs.Save();
    }
    public void SaveUserCredentialsPrefs(UserClientInfo clientInfo)
    {
        PlayerPrefs.SetString(_userNameName, clientInfo.UserName);
        PlayerPrefs.SetString(_userIdName, clientInfo.UserId);
        PlayerPrefs.Save();
    }

    public void SaveSettings(GameSettings settings) 
    {
        Save(settings, _settingsFileName);
    }

    public GameSettings LoadSettings()
    {
        return Load<GameSettings>(_settingsFileName);
    }

    public void DelatePreviousToken()
    {
        PlayerPrefs.SetString(_tokenSavedName, null);
        PlayerPrefs.SetString(_tokenExpiryName, null);

        PlayerPrefs.Save();
    }

    public TokenInfo LoadTokenPrefs()
    {
        string token = PlayerPrefs.GetString(_tokenSavedName, null);

        // Если токен отсутствует — уходим
        if (string.IsNullOrEmpty(token))
        {
            Debug.Log("Токен не найден");
            return null;
        }

        Debug.Log("Найден сохранённый токен");

        // Загружаем Unix expiry
        string expiryRaw = PlayerPrefs.GetString(_tokenExpiryName, null);

        // Преобразуем Unix → UTC DateTime
        long unix = long.Parse(expiryRaw);
        DateTime expiryUtc = DateTimeOffset.FromUnixTimeSeconds(unix).UtcDateTime;
            
        return new TokenInfo()
        {
            Token = token,
            ExpireTime = expiryUtc
        };
    }

    public UserClientInfo LoadUserCredentialsPrefs()
    {
        string userId = PlayerPrefs.GetString(_userIdName, null);
        string userName = PlayerPrefs.GetString(_userNameName, null);

        return new UserClientInfo()
        {
            UserId = userId,
            UserName = userName
        };
    }

    // методы ниже необходимо вынести в условный SaveLoadHandler
        
    private void Save<T>(T data, string fileName)
    {
        string json = JsonConvert.SerializeObject(data);

        string path = Path.Combine(Application.persistentDataPath, fileName);

        File.WriteAllText(path, json);

        Debug.Log("Saved to: " + path);
    }

    private T Load<T>(string fileName)
    {
        string path = Path.Combine(Application.persistentDataPath, fileName);

        if (!File.Exists(path))
        {
            Debug.LogWarning("File not found: " + path);
            return default;
        }

        string json = File.ReadAllText(path);
        return JsonConvert.DeserializeObject<T>(json);
    }
}
