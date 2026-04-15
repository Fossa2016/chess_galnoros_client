//namespace FossiumSpeak.Networking
//{ 

//    using Fossium;
//    using FossiumSpeak;
//    using System.Collections.Generic;
//    using System.Threading.Tasks;
//    using UnityEngine;
//    using static Fossium.DC;
//    using System.Linq;
//    using System;

//    public class AuthorizationManager : MonoBehaviour
//    {
//        private static AuthorizationManager _instance;

//        public static AuthorizationManager Instance
//        {
//            get
//            {
//                if (_instance == null)
//                {
//                    GameObject obj = new GameObject("AuthorizationManager");
//                    _instance = obj.AddComponent<AuthorizationManager>();
//                    return _instance;
//                }
//                return _instance;
//            }
//        }

//        private void Awake()
//        {
//            if (_instance != null && _instance != this)
//            {
//                Destroy(gameObject);
//            }
//            _instance = this;
//            DontDestroyOnLoad(gameObject);

//            EventBus.Instance.OnTryCreateAccount += StartCreatingAccount;
//            EventBus.Instance.OnTryLogin += StartLogin;
//            EventBus.Instance.OnTrySetStats += StartSetStats<double>;
//            EventBus.Instance.OnTryGetStats += StartGetStats<double>;
//            EventBus.Instance.OnTryGetLeaderboard += StartGetLeaderboard;
//        }

//        public async void Initialize()
//        {
//            //await Task.Delay(6000);
//            //_ = SetUserData<int>(new() { { "ibo1", 1 }, { "ibo2", 2 }, { "ibo3", 12 } });
//            //_ = SetUserData<int>(new() { { "ibo1", 1 }, { "ibo2", 2 }, { "ibo3", 13 } });
//            //_ = SetUserData<int>(new() { { "ibo1", 1 }, { "ibo2", 2 }, { "ibo3", 14 } });
//            //_ = SetUserData<int>(new() { { "ibo1", 1 }, { "ibo2", 2 }, { "ibo3", 15 } });
//            //_ = SetUserData<int>(new() { { "ibo1", 1 }, { "ibo2", 2 }, { "ibo3", 16 } });
//            //_ = SetUserData<int>(new() { { "ibo1", 1 }, { "ibo2", 2 }, { "ibo3", 17 } });
//            //_ = SetUserData<int>(new() { { "ibo1", 1 }, { "ibo2", 2 }, { "ibo3", 18 } });
//            //_ = SetUserData<int>(new() { { "ibo1", 1 }, { "ibo2", 2 }, { "ibo3", 29 } });
//            //_ = GetUserData<int>(new() { "ibo1", "ibo2", "ibo3" } );
//        }
//        public async Task SetUserData<TDataType>(Dictionary<string, TDataType> data)
//        {
//            if (data == null || data.Count == 0)
//            {
//                Debug.LogWarning("Передан пустой словарь для SetUserData.");
//                return;
//            }

//            SetUserDataRequest<TDataType> setUserDataRequest = new SetUserDataRequest<TDataType>
//            {
//                data = data.Select(kvp => new Entry<TDataType>
//                {
//                    key = kvp.Key,
//                    value = kvp.Value
//                }).ToList()
//            };

//            SetUserDataResponse setUserDataResponse = await FossiumAPI.SetUserData<TDataType>(setUserDataRequest);

//            Debug.Log("Запрос по установке данных завершился с результатом: " + setUserDataResponse.result);
//        }

//        public async Task GetUserData<TDataType>(List<string> namesData)
//        {
//            Debug.Log("Получаем данные");

//            GetUserDataResponse<TDataType> getUserDataResponse = await FossiumAPI.GetUserData<TDataType>(
//                new GetUserDataRequest { namesData = namesData }
//            );

//            Debug.Log("Запрос по получению данных завершился с результатом: " + (getUserDataResponse == null ? "null" : getUserDataResponse.result.ToString()));

//            if (getUserDataResponse != null && getUserDataResponse.result == RequestResult.Success)
//            {
//                Debug.Log("Всего данных получено: " + getUserDataResponse.data.Count);
//                foreach (Entry<TDataType> dataField in getUserDataResponse.data)
//                {
//                    Debug.Log(dataField.key + ": " + dataField.value);
//                }
//            }
//            else if (getUserDataResponse != null)
//            {
//                Debug.LogWarning("GetUserData вернул неуспех: " + getUserDataResponse.message);
//            }
//            else
//            {
//                Debug.LogError("GetUserData вернул null (сетевая ошибка или парсинг).");
//            }
//        }

//        public async Task<bool> CreateAccount(string id, string password, string name)
//        {
//            Debug.Log("Создаём аккаунт: " + id);

//            UserCreateRequest request = new UserCreateRequest { id = id, password = password, name = name };

//            UserCreateResponse response = await FossiumAPI.CreateAccount(request);

//            if (response != null)
//            {
//                if (response.success)
//                {
//                    Debug.Log("Аккаунт создан!");

//                    UI.Instance.InvokeAppearingNotification(C.Notifications.AccountCreated, AppearingNotification.TYPE_NOTIFICATION.Success, 2f, false);

//                    return true;
//                }
//                else
//                {
//                    Debug.LogError("Ошибка при создании аккаунта.");

//                    UI.Instance.InvokeAppearingNotification(C.Notifications.AccountWasntCreated, AppearingNotification.TYPE_NOTIFICATION.Failure, 2f, false);

//                    if (response.alreadyExists)
//                    {
//                        UI.Instance.InvokeAppearingNotification(C.Notifications.AccountAlreadyExist, AppearingNotification.TYPE_NOTIFICATION.Failure, 2f, false);

//                        Debug.Log("Статус создания: " + response.success);
//                        Debug.Log("Аккаунт с таким ID уже существует: " + response.alreadyExists);
//                        Debug.Log("Серверное сообщение: " + response.message);
//                    }
//                    else
//                    {
//                        Debug.Log("Аккаунт ещё не создан, но сервер вернул отрицательный ответ по созданию: " + response.message);
//                    }
//                }
//            }
//            else
//            {
//                {
//                    UI.Instance.InvokeAppearingNotification(C.Notifications.UnexpectedErrorWhileAccountCreating, AppearingNotification.TYPE_NOTIFICATION.Failure, 2f, false);

//                    Debug.LogError("CreateAccount: ответ сервера отсутствует (возможная ошибка сети или парсинга).");
//                }
//            }
//            return false;
//        }

//        public async Task<LoginResponse> Login(string id, string password)
//        {
//            Debug.Log("Логинимся: " + id);

//            LoginRequest request = new LoginRequest { UserId = id, password = password };

//            LoginResponse loginResponse = await FossiumAPI.Login(request);

//            if (loginResponse != null)
//            {
//                Debug.Log("Статус операции: " + loginResponse.result);

//                if (loginResponse.result == LoginResult.Success)
//                {
//                    string token = loginResponse.tokenInfo.token;

//                    Debug.Log("Получен токен: " + loginResponse.tokenInfo.token);
//                }
//                Debug.Log("Сообщение: " + loginResponse.message);
//            }
//            else
//            {
//                Debug.LogError("Login: ответ сервера отсутствует (возможная ошибка сети или парсинга).");
//            }

//            return loginResponse;
//        }

//        private static async Task GetLeaderboard(string nameStat, int topAmount)
//        {
//            Debug.Log($"Получаем лидерборд по статистике: " + nameStat);

//            GetLeaderboardRequest request = new GetLeaderboardRequest { nameStat = nameStat, topAmount = topAmount };

//            GetLeaderboardResponse<double> getLeadoerboardResponse = await FossiumAPI.GetLeaderboard(request);

//            Debug.Log("Запрос по получению лидерборда завершился с результатом: " + getLeadoerboardResponse.result);

//            if (getLeadoerboardResponse.result == RequestResult.Success)
//            {
//                Debug.Log("Всего полей лидерборда получено: " + getLeadoerboardResponse.data.Count);

//                foreach (var dataField in getLeadoerboardResponse.data)
//                {
//                    Debug.Log(dataField.key + ": " + dataField.value);
//                }
//            }
//        }


//        private async void StartCreatingAccount(string id, string password, string name, bool bRememberMe)
//        {
//            bool successfullCreatingAccount = await CreateAccount(id, password, name);

//            if (!successfullCreatingAccount) return;

//            StartLogin(id, password, bRememberMe);
//        }
//        private async void StartLogin(string id, string password, bool bRememberMe)
//        {
//            LoginResponse loginResponse = await Login(id, password);

//            if (loginResponse == null)
//            {
//                Debug.Log("Неудачная авторизация, нет ответа либо он не корректен");
//                UI.Instance.InvokeAppearingNotification(C.Notifications.NoServerDestination, AppearingNotification.TYPE_NOTIFICATION.Failure, 2f, false);
//                return;
//            }            

//            EventBus.Instance.LoginningResult();

//            if (loginResponse.result != LoginResult.Success)
//            {
//                Debug.Log("Неудачная авторизация, результат операции: " + loginResponse.result);

//                UI.Instance.InvokeAppearingNotification(C.Notifications.LoginFailure, AppearingNotification.TYPE_NOTIFICATION.Failure, 2f, false);

//                if (loginResponse.result == LoginResult.InvalidPassword)
//                {
//                    UI.Instance.InvokeAppearingNotification(C.Notifications.InvalidPassword, AppearingNotification.TYPE_NOTIFICATION.Failure, 2f, false);

//                    return;
//                }
//                return;
//            }

//            EventBus.Instance.GotActualCredentials(loginResponse.clientInfo); // может, ещё бы loginResponse.clientInfo проверить на null, но по идее такого быть не должно...

//            if (loginResponse.tokenInfo == null)
//            {
//                Debug.Log("Неудачная авторизация, сервер не выдал данные токена");
//                UI.Instance.InvokeAppearingNotification(C.Notifications.LoginFailure, AppearingNotification.TYPE_NOTIFICATION.Failure, 2f, false);
//                return;
//            }

//            if (string.IsNullOrEmpty(loginResponse.tokenInfo.token)) 
//            {
//                Debug.Log("Неудачная авторизация, токен пуст");
//                UI.Instance.InvokeAppearingNotification(C.Notifications.LoginFailure, AppearingNotification.TYPE_NOTIFICATION.Failure, 2f, false);
//                return;
//            }

//            if (bRememberMe)
//            {
//                SaveLoadManager.SaveTokenPrefs(loginResponse.tokenInfo);
//                SaveLoadManager.SaveUserCredentialsPrefs(loginResponse.clientInfo);

//                Debug.Log("Сохранили на устройство токен и учётные данные");
//            }
//            else
//            {
//                SaveLoadManager.DelatePreviousToken();
//            }

//            EventBus.Instance.TryExitRoom();

//            if (PanelGeneralAuth.Instance != null)
//            {
//                PanelGeneralAuth.Instance.ClosePanelAuth();
//            }

//            UI.Instance.InvokeAppearingNotification(C.Notifications.LoginSuccess, AppearingNotification.TYPE_NOTIFICATION.Success, 2f, false);

//            FossiumAPI.SetTokenInfo(loginResponse.tokenInfo);

//            Debug.Log("Авторизовались успешно, открываем соединение с сервером");

//            FossiumManager.Instance.ConnectToServerAndStartPingFlow();
//        }

//        public bool IsTokenExpired(TokenInfo tokenInfo)
//        {
//            Debug.Log("Время истечения токена: " + tokenInfo.expireTime.Value);
//            Debug.Log("Текущее время (UTC):    " + DateTime.UtcNow);

//            if (tokenInfo?.expireTime == null)
//                return true;

//            return DateTime.UtcNow >= tokenInfo.expireTime.Value;
//        }

//        private async void StartSetStats<TDataType>(Dictionary<string, TDataType> data)
//        {
//            await SetUserData<TDataType>(data);
//        }
//        private async void StartGetStats<TDataType>(List<string> namesData)
//        {
//            await GetUserData<TDataType>(namesData);
//        }
//        private async void StartGetLeaderboard(string nameStat, int topAmount)
//        {
//            await GetLeaderboard(nameStat, topAmount);
//        }

//        private void OnDestroy()
//        {
//            if (ProcessClosing.appIsClosing) return;

//            EventBus.Instance.OnTryCreateAccount -= StartCreatingAccount;
//            EventBus.Instance.OnTryLogin -= StartLogin;
//        }
//    }
//}
