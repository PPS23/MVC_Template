using Entity.DTOs.General;
using Entity.DTOs.Users;
using Repository.Repositories;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Services.Users
{
    public class UserService
    {
        public UserService() 
        {

        }

        public List<UserDTO> GetAll()
        {
            List<UserDTO> users = new List<UserDTO>();
            try
            {
                UserRepository repository = new UserRepository();
                users = repository.GetAll();
            }
            catch(Exception ex) 
            {
                users = null;
                throw ex;
            }
            return users;
        }

        public PagedResult<UserDTO> GetAllPaged(int page, int pageSize)
        {
            PagedResult<UserDTO> result = new PagedResult<UserDTO>();
            try
            {
                if (page > 0 && pageSize > 0)
                {
                    UserRepository repository = new UserRepository();
                    result = repository.GetPagedUsers(page, pageSize);
                }
                else
                {
                    throw new Exception("Page and Page Size is required.");
                }
            }
            catch(Exception ex) 
            {
                throw ex;
            }

            return result;
        }

        public void AddUser(UserDTO userDTO)
        {
            try
            {
                if (userDTO == null)
                    throw new ArgumentNullException("All the fields are required.");

                if (string.IsNullOrWhiteSpace(userDTO.Name) || string.IsNullOrWhiteSpace(userDTO.LastName) || string.IsNullOrWhiteSpace(userDTO.Email) || string.IsNullOrWhiteSpace(userDTO.Password))
                    throw new ArgumentNullException("All the fields are required.");

                UserRepository repository = new UserRepository();
                var user = repository.GetByEmail(userDTO.Email);
                if (user == null || user.Id == 0)
                {
                    repository.AddUser(userDTO);
                }
                else
                {
                    throw new Exception("This email its already exists.");
                }
                
            }
            catch(Exception ex) 
            {
                throw ex;
            }
        }

        public void UpdateUser(UserDTO userDTO)
        {
            try
            {
                if (userDTO == null)
                    throw new ArgumentNullException("All the fields are required.");

                if (userDTO.Id <=0 || string.IsNullOrWhiteSpace(userDTO.Name) || string.IsNullOrWhiteSpace(userDTO.LastName) || string.IsNullOrWhiteSpace(userDTO.Email))
                    throw new ArgumentNullException("All the fields are required.");

                UserRepository repository = new UserRepository();
                UserDTO user = repository.GetById(userDTO.Id);

                if (string.IsNullOrWhiteSpace(userDTO.Password))
                {
                    userDTO.Password = user.Password;
                }

                if(userDTO.IsActive == null)
                    userDTO.IsActive = true;

                repository.UpdateUser(userDTO);
            }
            catch (Exception err)
            {
                throw err;
            }
        }

        public void DisableEnableUser(int id, bool enable)
        {
            if (id <= 0)
                throw new ArgumentNullException("User Id is required.");

            UserRepository repository = new UserRepository();
            repository.UpdateUserIsActive(id, enable);
        }

        public List<UserDTO> GetUsersByFilter(string filter)
        {
            List<UserDTO> results = new List<UserDTO>();
            try
            {
                if (!string.IsNullOrWhiteSpace(filter))
                {
                    UserRepository repository = new UserRepository();
                    results = repository.GetUsersByFilter(filter);
                }
                else
                {
                    throw new Exception("Filter is required.");
                }
            }
            catch (Exception err) 
            {
                results = null;
                throw err;
            }

            return results;
        }
    }
}
