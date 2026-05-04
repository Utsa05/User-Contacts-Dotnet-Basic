
using USER_CRUD_ONLY.Data;
using USER_CRUD_ONLY.DTOS;
using USER_CRUD_ONLY.Interfaces;
using USER_CRUD_ONLY.Models;

namespace USER_CRUD_ONLY.Services;

public class UserService(AppDbContext context) : IUserService
{
    private readonly AppDbContext _context = context;

    public User Create(CreateUserDto dto)
    {
        var newUser= new User
        {
            Name=dto.Name,
            Email=dto.Email
        };

        _context.Users.Add(newUser);
        _context.SaveChanges();

        return newUser;
    }

    public bool Delete(int id)
    {
        var user=_context.Users.Find(id);

        if (user == null) return false;

        _context.Users.Remove(user);
        _context.SaveChanges();

       return true;
    }

    public List<User> GetAll()
    {
        return [.. _context.Users];
    }

    public User GetById(int id)
    {
        var user=_context.Users.Find(id);
        if(user==null) return null;
        
        return user ;
    }

    public List<User> Search(string name)
    {
        List<User>searchedUser= [.. _context.Users.Where(users=>users.Name.ToLower().Contains(name.ToLower()))];

        return searchedUser;
    }

    public User Update(int id, UpdateUserDto dto)
    {
       var user = _context.Users.Find(id);
       if (user==null) return null;
       user.Name =dto.Name;
       user.Email=dto.Email;
       
       return user;
    }
}