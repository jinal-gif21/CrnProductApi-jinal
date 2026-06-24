using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRNProductApi.Application.Repository
{
    public interface IJwtService
    {
        string GenerateToken(string userName, string role);
    }
}
