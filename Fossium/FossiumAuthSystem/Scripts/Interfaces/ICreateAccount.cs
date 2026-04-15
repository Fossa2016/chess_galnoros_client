namespace Fossium.FossiumAuth
{
    using Fossium.FossiumAuth.Models;
    using System.Threading.Tasks;

    public interface ICreateAccount
    {
        Task<RegisterResponse> CreateAccount(string id, string password, string name, bool rememberMe);
    }
}