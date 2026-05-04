
using USER_CRUD_ONLY.DTOS;
using USER_CRUD_ONLY.Models;

namespace USER_CRUD_ONLY.Interfaces;

public interface IUserService
{
    List<User> GetAll();
    User GetById(int id);
    bool Delete(int id);
    User Create(CreateUserDto dto);
    User Update(int id,UpdateUserDto dto);
    List<User> Search(String name);
    
} 