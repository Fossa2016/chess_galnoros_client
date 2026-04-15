namespace Fossium.FossiumAuth
{
    using System;

    public interface ISessionProvider
    {
        string Token { get; }
        bool IsLoggedIn { get; }
        void SetSession(string token, DateTime? expireTime);
        void ClearSession();
    }

    public class SessionProvider : ISessionProvider
    {
        public string Token { get; private set; }
        public DateTime? ExpireTime { get; private set; }

        public bool IsLoggedIn =>
            !string.IsNullOrEmpty(Token)
            && ExpireTime.HasValue
            && ExpireTime.Value > DateTime.UtcNow;

        public void SetSession(string token, DateTime? expireTime)
        {
            Token = token;
            ExpireTime = expireTime;
        }

        public void ClearSession()
        {
            Token = null;
            ExpireTime = null;
        }
    }
}