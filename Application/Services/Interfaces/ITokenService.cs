using Application.DTOs.Token;

namespace Application.Services.Interfaces;

public interface ITokenService
{
    string GenerateToken(TokenDto user);
}