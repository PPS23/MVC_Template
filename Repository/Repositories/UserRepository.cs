using Entity.DTOs.Auth;
using Entity.DTOs.General;
using Entity.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class UserRepository: BaseRepository
    {
        public UserRepository() 
        {

        }

        public PagedResult<UserDTO> GetPagedUsers(int page, int pageSize)
        {
            PagedResult<UserDTO> result = new PagedResult<UserDTO>();
            var parameters = new Dictionary<string, object>()
                {
                    { "@Page", page },
                    { "@PageSize", pageSize }
                };

            DataTable dt = GetDataWithStoredProcedure("sp_GetPagedUsers", parameters);

            List<UserDTO> users = new List<UserDTO>();
            int totalItems = 0;
            foreach (DataRow row in dt.Rows)
            {
                UserDTO user = new UserDTO();
                user.Id = Convert.ToInt32(row["Id"]);
                user.Name = row["Name"].ToString();
                user.LastName = row["LastName"].ToString();
                user.Email = row["Email"].ToString();
                user.IsActive = Convert.ToBoolean(row["IsActive"]);
                totalItems = Convert.ToInt32(row["TotalItems"]);
                users.Add(user);
            }

            result.Items = users;
            result.Page = page;
            result.PageSize = pageSize;
            result.TotalItems = totalItems;

            return result;

        }

        public LoginResponse GetLogin(LoginRequest request)
        {
            LoginResponse response = new LoginResponse();
            try
            {
                var parameters = new Dictionary<string, object>() 
                { 
                    { "@Email", request.Email},
                    { "@Password", request.Password}
                };

                DataTable dt = GetDataWithStoredProcedure("spGetLoginByEmailAndPassword", parameters);

                if (dt != null)
                {
                    foreach (DataRow item in dt.Rows)
                    {
                        response.Email = item["Email"].ToString();
                        response.FullName = item["FullName"].ToString();
                        response.IsActive = Convert.ToBoolean(item["IsActive"]);
                    }
                }
                else
                {
                    throw new Exception("Invalid Email or Password.");
                }
            }
            catch (Exception ex)
            {
                response = null;
                throw ex;
            }

            return response;
        }

        public List<UserDTO> GetAll()
        {
            List<UserDTO> users = new List<UserDTO>();
            try
            {
                DataTable dt = GetDataWithStoredProcedure("spGetAllUsers", null);

                if (dt != null)
                {
                    foreach (DataRow item in dt.Rows)
                    {
                        UserDTO userDTO = new UserDTO();
                        userDTO.Id = Convert.ToInt32(item["id"]);
                        userDTO.Name = item["Name"].ToString();
                        userDTO.LastName = item["LastName"].ToString();
                        userDTO.Email = item["Email"].ToString();
                        userDTO.IsActive = Convert.ToBoolean(item["IsActive"]);
                        users.Add(userDTO);
                    }
                }
                else
                {
                    throw new Exception("There are not users.");
                }
            }
            catch (Exception ex)
            {
                users = null;
                throw ex;
            }

            return users;
        }

        public UserDTO GetById(int id)
        {
            UserDTO userDTO = new UserDTO();
            try
            {
                var parameters = new Dictionary<string, object>
                {
                    { "@Id", id }
                };

                DataTable dt = GetDataWithStoredProcedure("spGetUserById", parameters);

                if (dt != null)
                {
                    foreach (DataRow item in dt.Rows)
                    {
                        userDTO.Id = Convert.ToInt32(item["id"]);
                        userDTO.Name = item["Name"].ToString();
                        userDTO.LastName = item["LastName"].ToString();
                        userDTO.Email = item["Email"].ToString();
                        userDTO.Password = item["Password"].ToString();
                        userDTO.IsActive = Convert.ToBoolean(item["IsActive"]);
                    }
                }
                else
                {
                    throw new Exception("The user ID " + id + " doesn't exists in database.");
                }
            }
            catch (Exception ex)
            {
                userDTO = null;
                throw ex;
            }

            return userDTO;
        }

        public UserDTO GetByEmail(string email)
        {
            UserDTO userDTO = new UserDTO();
            try
            {
                var parameters = new Dictionary<string, object> 
                {
                    { "@Email", email }
                };
                

                DataTable dt = GetDataWithStoredProcedure("spGetUserByEmail", parameters);

                if (dt != null)
                {
                    foreach (DataRow item in dt.Rows)
                    {
                        userDTO.Id = Convert.ToInt32(item["Id"]);
                        userDTO.Name = item["Name"].ToString();
                        userDTO.LastName = item["LastName"].ToString();
                        userDTO.Email = item["Email"].ToString();
                        userDTO.Password = item["Password"].ToString();
                        userDTO.IsActive = Convert.ToBoolean(item["IsActive"]);
                    }
                }
                else
                {
                    userDTO = null;
                }
            }
            catch (Exception ex)
            {
                userDTO = null;
                throw ex;
            }

            return userDTO;
        }

        public List<UserDTO> GetUsersByFilter(string filter)
        {
            List<UserDTO> results = new List<UserDTO>();
            try
            {
                var parameters = new Dictionary<string, object> 
                {
                    {"@Filter", filter }
                };
                

                DataTable dt = GetDataWithStoredProcedure("spSearchUserByFilter", parameters);
                if (dt != null)
                {
                    foreach (DataRow item in dt.Rows)
                    {
                        UserDTO userDTO = new UserDTO();
                        userDTO.Id = Convert.ToInt32(item["Id"]);
                        userDTO.Name = item["Name"].ToString();
                        userDTO.LastName = item["LastName"].ToString();
                        userDTO.Email = item["Email"].ToString();
                        userDTO.Password = item["Password"].ToString();
                        userDTO.IsActive = Convert.ToBoolean(item["IsActive"]);
                        results.Add(userDTO);
                    }
                }
                else
                {
                    results = null;
                }
            }
            catch (Exception ex)
            {
                results = null;
                throw ex;
            }

            return results;
        }

        public void AddUser(UserDTO userRequest)
        {
            try
            {
                var parameters = new Dictionary<string, object>
                {
                    { "@Name", userRequest.Name},
                    { "@LastName", userRequest.LastName},
                    { "@Email", userRequest.Email},
                    { "@Password", userRequest.Password}
                };
                

                ExecuteStoredProcedure("spAddUser", parameters);
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        public void DeleteUserById(int id)
        {
            try
            {
                var parameters = new Dictionary<string, object> 
                {
                    { "@Id", id }
                };

                ExecuteStoredProcedure("spDeleteUserById", parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateUser(UserDTO userRequest)
        {
            try
            {
                var parameters = new Dictionary<string, object>
                {
                    { "@Id", userRequest.Id },
                    { "@Name", userRequest.Name },
                    { "@LastName", userRequest.LastName },
                    {"@Email", userRequest.Email},
                    {"@Password", userRequest.Password},
                    { "@IsActive", userRequest.IsActive}
                };
                

                ExecuteStoredProcedure("spUpdateUser", parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateUserIsActive(int id, bool isActive)
        {
            try
            {
                var parameters = new Dictionary<string, object>
                {
                    { "@Id", id},
                    { "@IsActive", isActive}
                };


                ExecuteStoredProcedure("spUpdateUserIsActive", parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
