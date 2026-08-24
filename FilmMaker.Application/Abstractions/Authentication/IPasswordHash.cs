using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilmMaker.Application.Abstractions.Authentication
{
    public interface IPasswordHash
    {
        string Hash(string Password);
        bool IsHashed(string HashedPassword,string Password);
    }
}
