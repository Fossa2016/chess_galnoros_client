namespace Fossium.FossiumAuth
{
    using Fossium.FossiumAuth.Models;
    using System.Threading.Tasks;

    public interface ILogin
    {
        Task<LoginResponse> Login(string id, string password, bool rememberMe);
    }
}