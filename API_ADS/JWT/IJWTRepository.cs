using System.Security.Claims;

namespace API_ADS.JWT
{
    public interface IJWTRepository
    {
        string GenerateToken(string? portSessionID, string encryptKey);
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token, string portSessionID);
        bool VerifyValidToken(string token);
        bool VerifyExpiredToken(string token);
        string GenerateTFADeviceTrustToken(string? conInfoID, string token);
        string GetTFATrustId(string token, ref string conInfoID);
    }
}
