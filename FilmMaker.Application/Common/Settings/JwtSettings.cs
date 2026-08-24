using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilmMaker.Application.Common.Settings
{
    public sealed class JwtSettings
    {
        public const string SectionName = "Jwt";

        public string Secret { get; init; } = string.Empty;

        public string Issuer { get; init; } = string.Empty;

        public string Audience { get; init; } = string.Empty;

        public int ExpirationMinutes { get; init; }
    }
}
