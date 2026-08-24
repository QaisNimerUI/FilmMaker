using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilmMaker.Application.Abstractions.Authentication
{
    public interface ICurrentUserService
    {
        long UserId { get; }
        string? Role { get; }
        bool IsAuthenticated { get; }
    }
}
