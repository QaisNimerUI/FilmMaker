using FilmMaker.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilmMaker.Application.Abstractions.Authentication
{
    public interface IJwtGenerator
    {
        string GenerateToken(User user);
    }
}
