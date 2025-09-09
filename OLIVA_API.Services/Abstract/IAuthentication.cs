using OLIVA_API.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OLIVA_API.Services.Abstract
{
    public interface IAuthentication
    {
        int AddRole(string roleName);
        List<Role> GetAllRoles();
    }
}
