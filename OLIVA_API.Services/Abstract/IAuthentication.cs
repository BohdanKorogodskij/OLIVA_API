using OLIVA_API.Entities;

namespace OLIVA_API.Services.Abstract
{
    public interface IAuthentication
    {
        int AddRole(string roleName);
        List<Role> GetAllRoles();
    }
}
