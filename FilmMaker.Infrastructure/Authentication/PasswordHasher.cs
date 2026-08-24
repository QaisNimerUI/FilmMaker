using FilmMaker.Application.Abstractions.Authentication;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilmMaker.Infrastructure.Authentication
{
    public sealed class PasswordHasher : IPasswordHash
    {
        private readonly PasswordHasher<object> _passwordHasher = new();

        public string Hash(string Password)
        {
            var HashedPassword = _passwordHasher.HashPassword(new object(),Password);
            return HashedPassword;
        }

        public bool IsHashed(string HashedPassword, string Password)
        {
            var IsHashedPassword = _passwordHasher.VerifyHashedPassword(new object(), HashedPassword, Password);
            /*
                return IsHashedPassword == PasswordVerificationResult.Success ||IsHashedPassword == PasswordVerificationResult.SuccessRehashNeeded;
             */
            return IsHashedPassword is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
        }
    }
}
