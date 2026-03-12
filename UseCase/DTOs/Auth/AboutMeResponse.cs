using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Auth
{
    public record AboutMeResponse(string Id, string UserName, IEnumerable<string> Roles);
}
