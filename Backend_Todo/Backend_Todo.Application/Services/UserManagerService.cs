using Backend_Todo.Domain.Entities.User;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.IdentityModel.Tokens;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.IdentityModel.Tokens;
using Backend_Todo.Application.Interfaces;
using Backend_Todo.Domain.Enums;
using Backend_Todo.Common.Enums;
using Backend_Todo.Common.Utility;
using Backend_Todo.Common.Exceptions;

namespace Backend_Todo.Application.Services
{
    public class UserManagerService:IUserManagerService
    {
        private readonly IHttpContextAccessor _accessor;
        private const string _userId = "userId";
        private const string _userName = "userName";
        private const string _userEmail = "userEmail";
        private const string _userType = "userType";
        private const string _tokenVersion = "tokenVersion";

        public UserManagerService(IHttpContextAccessor accessor)
        {
            _accessor = accessor ?? throw new ArgumentNullException(nameof(accessor));
        }

        ///<summary>
        ///Generates teh token. 
        ///</summary>
        ///<param name="user">The user for whom to generate the token.</param>
        ///<param name="token">The generated token.</param>
        ///<returns></returns>
        public string GenerateToken(Users user, string tokenKey)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(tokenKey);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(_userId , user.Id.ToString()),
                    new Claim(_userName , user.Name),
                    new Claim(_userEmail , user.Email),
                    new Claim(_userType , user.UserType.ToString()),
                    new Claim(_tokenVersion , user.TokenVersion.ToString())
                }),
                Expires = DateTime.UtcNow.AddDays(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }


        ///<summary>
        ///Gets the user.
        /// </summary>
        /// <returns></returns>
        public ClaimsPrincipal GetUser()
        {
            return _accessor.HttpContext.User;
        }

        ///<summary> 
        ///Fetches the claim. 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="claimKey">The claim key.</param>
        /// <returns></returns>
        private T FetchClaim<T>(string claimKey)
        {
            ClaimsIdentity claimsIdentity = GetUser().Identity as ClaimsIdentity;
            if (claimsIdentity != null && claimsIdentity.Claims != null && claimsIdentity.Claims.Count() > 0)
                return (T)Convert.ChangeType(claimsIdentity.Claims.FirstOrDefault(c => c.Type == claimKey).Value, typeof(T));
            else
                return default(T);
        }


        ///<summary>
        ///Gets the user identifier. 
        /// </summary>
        /// <returns></returns>
        public long GetUserId()
        {
            return FetchClaim<long>(_userId);
        }

        ///<summary>
        ///Get the name of the user.
        /// </summary>
        /// <returns></returns>
        public string GetUserName()
        {
            return FetchClaim<string>(_userName);
        }

        ///<summary> 
        ///Gets the user email. 
        /// </summary>
        /// <returns></returns>
        public string GetUserEmail()
        {
            return FetchClaim<string>(_userEmail);
        }

        ///<summary>
        ///Gets the User type
        /// </summary>
        /// <returns> </returns>
        public UserType GetUserType()
        {
            string requestId = FetchClaim<string>(_userType);
           if(Enum.TryParse<UserType>(requestId , out UserType outResult))
            {
                return outResult;
            }
            throw new InternalServerException(ErrorMessages.AccessDenied.ToString(), ErrorMessages.AccessDenied.GetEnumDescription().ToString());
        }
        
        public string GetTokenVersion()
        {
            return FetchClaim<string>(_tokenVersion);
        }
    }
}