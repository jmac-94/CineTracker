namespace CineTrack.Application;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(string username);
}
