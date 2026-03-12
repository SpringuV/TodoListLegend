namespace Application.DTOs.Auth
{
    public record AboutMeResponse(string Id, string UserName, IEnumerable<string> Roles);
}
