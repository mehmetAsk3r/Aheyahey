namespace DtoLayer.Identity;

public sealed record AdminSessionDto(string Id, string UserName, string[] Roles);