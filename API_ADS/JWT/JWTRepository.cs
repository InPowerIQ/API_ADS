/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Dinesh Kumar M                      20-May-2022              		    Initial - JWT Token Implemented - GenerateToken , GetPrincipalFromExpiredToken , 
                                                                        VerifyValidToken , VerifyExpiredToken 

Govindaraj M                        11-OCT-2022              		    JWT Token Implemented - GenerateTFADeviceTrustToken , GetTFATrustId

BharatiSenthil Kumar C,             31-Jan-2025                         Implement Appsettings Encryption.
Dinesh Kumar M

------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_ADS.AES_Service;
using DAL_ADS.Extension;
using DAL_ADS.Helpers;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API_ADS.JWT
{
    public class JWTRepository : IJWTRepository
    {
        private IHttpContextAccessor _httpContextAccessor { get; set; }
        private readonly IConfiguration _configuration;
        public JWTRepository(IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor)
        {
            this._configuration = configuration;
            this._httpContextAccessor = httpContextAccessor;
        }

        public string GenerateToken(string? portSessionID, string encryptKey)
        {
            try
            {
                string? sessionID = _httpContextAccessor?.HttpContext?.Request.Headers["AspSessionID"].FirstOrDefault();
                string? userAgent = _httpContextAccessor?.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault();
                string? deviceToken = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceToken"].FirstOrDefault();
                string encryptedBrowserDetails = "";
                string encryptedDeviceToken = "";
                string encryptedSessionID = "";
                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, "Token"))
                {
                    encryptedBrowserDetails = aesEncrypt.ToEnc(userAgent.ToString());
                    encryptedDeviceToken = aesEncrypt.ToEnc(deviceToken.ToString());
                    encryptedSessionID = aesEncrypt.ToEnc(sessionID.ToString());
                }

                // Else we generate JSON Web Token
                var tokenHandler = new JwtSecurityTokenHandler();
                var tokenKey = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:Key"));

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                      new Claim("Info1",portSessionID),
                      new Claim("Info2",encryptedBrowserDetails),
                      new Claim("Info3",encryptedDeviceToken),
                      new Claim("Info4",encryptedSessionID)
                    }),
                    Audience = _configuration["JWT:Audience"],
                    Issuer = _configuration["JWT:Issuer"],
                    Expires = DateTime.UtcNow.AddMinutes(Convert.ToInt64(_configuration["TokenExpiryMinutes"])),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(tokenKey), SecurityAlgorithms.HmacSha256Signature)
                };
                var token = tokenHandler.CreateToken(tokenDescriptor);
                return tokenHandler.WriteToken(token);
            }
            catch (Exception ex)
            {
                LogService.AddLogForLogin(ex, portSessionID);
                return null;
            }
        }

        public ClaimsPrincipal GetPrincipalFromExpiredToken(string token, string portSessionID)
        {
            try
            {
                var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:Key"));

                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _configuration["JWT:Issuer"],
                    ValidAudience = _configuration["JWT:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero

                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

                JwtSecurityToken jwtSecurityToken = securityToken as JwtSecurityToken;
                if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new SecurityTokenException("Invalid token");
                }
                return principal;
            }
            catch (Exception ex)
            {
                LogService.AddLogForLogin(ex, portSessionID);
                return null;
            }
        }

        //Verify the Token is Valid
        public bool VerifyValidToken(string token)
        {
            try
            {
                var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:Key"));

                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _configuration["JWT:Issuer"],
                    ValidAudience = _configuration["JWT:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

                JwtSecurityToken jwtSecurityToken = securityToken as JwtSecurityToken;
                if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new SecurityTokenException("Invalid token");
                }

                if (jwtSecurityToken.ValidTo > DateTime.UtcNow)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        //Verify the Token is expired and it expied within 15mins
        public bool VerifyExpiredToken(string token)
        {
            try
            {
                var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:Key"));
                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _configuration["JWT:Issuer"],
                    ValidAudience = _configuration["JWT:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

                JwtSecurityToken jwtSecurityToken = securityToken as JwtSecurityToken;
                if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new SecurityTokenException("Invalid token");
                }

                if (jwtSecurityToken.ValidTo < DateTime.UtcNow)
                {
                    if (jwtSecurityToken.ValidTo.AddMinutes(Convert.ToInt64(_configuration["TokenExpiryValidUpto"])) < DateTime.UtcNow)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public string GenerateTFADeviceTrustToken(string? conInfoID, string token)
        {
            try
            {
                string encryptedConInfoID = "";
                string encryptKey = Environment.GetEnvironmentVariable("TFADeviceTrustTokenEncryptKey");
                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                {
                    encryptedConInfoID = aesEncrypt.ToEnc(conInfoID);
                }
                var tokenHandler = new JwtSecurityTokenHandler();
                var tokenKey = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:Key"));

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                      new Claim("Info1",encryptedConInfoID)
                    }),
                    Audience = _configuration["JWT:Audience"],
                    Issuer = _configuration["JWT:Issuer"],
                    Expires = DateTime.UtcNow.AddMonths(Convert.ToInt32(_configuration["TFADeviceTrustTokenExpiryMonths"])),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(tokenKey), SecurityAlgorithms.HmacSha256Signature)
                };
                var trustToken = tokenHandler.CreateToken(tokenDescriptor);
                return tokenHandler.WriteToken(trustToken);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public string GetTFATrustId(string token, ref string conInfoID)
        {
            try
            {
                var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:Key"));

                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _configuration["JWT:Issuer"],
                    ValidAudience = _configuration["JWT:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

                JwtSecurityToken jwtSecurityToken = securityToken as JwtSecurityToken;
                if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new SecurityTokenException("Invalid token");
                }

                if (jwtSecurityToken.ValidTo < DateTime.UtcNow)
                {
                    return "COOKIE-EXPIRED";
                }
                else
                {
                    var cliamList = principal.Claims.ToList();

                    if (cliamList.Count == 0)
                        return "COOKIE-INVALID";
                    else
                    {
                        string info1 = cliamList.FirstOrDefault(x => x.Type == "Info1").Value;
                        string encryptKey = Environment.GetEnvironmentVariable("TFADeviceTrustTokenEncryptKey");
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                        {
                            conInfoID = aesEncrypt.ToDec(info1);
                        }
                        return "SUCCESS";
                    }
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
