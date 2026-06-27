using FinalProject.DTO;
using FinalProject.Interfaces;
using FinalProject.Model;
using FinalProject.Repository;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace FinalProject.Services
{
    public class AuthService : IAuthService
    {
        private readonly InterfaceUnitOfWork unitOfWork;
        public AuthService(InterfaceUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public bool register(RegisterDTO rdto)
        {
            var UEmail = unitOfWork.User.GetByEmail(rdto.Email);
            if (UEmail != null)
            {
                return false;
            }
            string hashPassword = BCrypt.Net.BCrypt.HashPassword(rdto.PasswordHash);
            var newUser = new User
            {
                FullName = rdto.FullName,
                Email = rdto.Email,
                PasswordHash = hashPassword,
                Roles = rdto.Roles
            };
            unitOfWork.User.Add(newUser);
            unitOfWork.SaveAll();
            return true;
        }


        public LoginResultDTO Login(loginDTO ldto)
        {
            var UEmail = unitOfWork.User.GetByEmail(ldto.Email);
            if (UEmail == null)
            {
               
                return null;
            }
            bool UPassword = BCrypt.Net.BCrypt.Verify(ldto.Password, UEmail.PasswordHash);
            if (!UPassword)
            {
               
                return null;
            }
            var luser = new LoginResultDTO { 
            FullName=UEmail.FullName,
            Email=UEmail.Email,
            Role=UEmail.Roles.ToString()
            };

            string Token(LoginResultDTO loginResultDTO)
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var Key = Encoding.UTF8.GetBytes("IEEE Final Project Secret Key for SmartEvent Hub");
                var token = tokenHandler.CreateToken(
                    new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
                    {
                        Subject = new System.Security.Claims.ClaimsIdentity
                          (new[]
                            {
                        new Claim(ClaimTypes.Email, loginResultDTO.Email),
                        new Claim(ClaimTypes.Role, loginResultDTO.Role),
                            }

                          ),
                        Expires = DateTime.UtcNow.AddMinutes(200),
                        SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials
                        (
                            new SymmetricSecurityKey(Key),
                            SecurityAlgorithms.HmacSha256Signature
                        )
                    }
                    );
                var jwt = tokenHandler.WriteToken(token);
                return jwt;
            }
            luser.Token = Token(luser);


            return luser;
        } 
      
       

    }
}
