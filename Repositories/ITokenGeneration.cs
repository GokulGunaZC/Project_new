using Microsoft.AspNetCore.Identity;

namespace Project_new.Repositories
{
    public interface ITokenGeneration
    {
        string LoginUser(IdentityUser identityUser,List<string> strings);
    }
}
