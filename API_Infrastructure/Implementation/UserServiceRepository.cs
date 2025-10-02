using API_Application.DTOs;
using API_Application.Interface;
using API_Infrastructure.Context;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace API_Infrastructure.Implementation
{
    public class UserServiceRepository: IUserServiceRepository
    {
        private readonly ConnectionDetails _ConnectionDetails;
        private readonly DapperContext _DapperContext;
        public UserServiceRepository(ConnectionDetails ConnectionDetails, DapperContext DapperContext)
        {
            _ConnectionDetails= ConnectionDetails;
            _DapperContext = DapperContext;
        }

        public async Task<UserResponse> GetLoginAsync(UserRequest userRequest,Dictionary<string,string> ExtraParams)
        {
            UserResponse resp = new UserResponse();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userRequest.UserId);
            parameters.Add("@Password", userRequest.Password);

            using var connection = _DapperContext.CreateConnection(_ConnectionDetails.ConStr);

            var rows = (await connection.QueryAsync<dynamic>(
                All_Proc.usp_ValidateUser,
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();
            if (rows.Any())
            {
                if (rows.FirstOrDefault()?.StatusCode== "1")
                {
                    resp.StatusCode = "1";
                    resp.StatusMessage = rows.FirstOrDefault()?.StatusMessage;
                }
                else
                {
                    resp.StatusCode = "0";
                    resp.StatusMessage = rows.FirstOrDefault()?.StatusMessage;
                }
            }
            else
            {
                resp.StatusCode = "1";
                resp.StatusCode = "Opps something went wrong, Error Occured.";
            }

            return resp;
        }


        public async Task<RefreshTokenResponse> SaveRefreshTokenAsync(RefreshTokenRequest refreshTokenRequest)
        {
            RefreshTokenResponse resp = new RefreshTokenResponse();

            var parameters = new DynamicParameters();
            parameters.Add("@Token", refreshTokenRequest.Token);
            parameters.Add("@ExpiresAt", refreshTokenRequest.ExpiresDate);
            parameters.Add("@UserId", refreshTokenRequest.UserId);
            parameters.Add("@CreatedByIp", "");
            parameters.Add("@RevokedByIp", "");

            using var connection = _DapperContext.CreateConnection(_ConnectionDetails.ConStr);

            var rows = (await connection.QueryAsync<dynamic>(
                All_Proc.Usp_RevokeAndInsertRefreshToken,
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            if (rows.Any())
            {
                var firstRow = rows.First();

                // SQL returns StatusCode as int, convert to string to match your model if needed
                var statusCodeStr = firstRow.StatusCode?.ToString();

                resp.StatusCode = statusCodeStr;
                resp.StatusMessage = firstRow.StatusMessage;
            }
            else
            {
                resp.StatusCode = "0";
                resp.StatusMessage = "Oops, something went wrong. Error occurred.";
            }

            return resp;
        }


    }
}
