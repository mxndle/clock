
using HelloWorldApi.Dto;
using HelloWorldApi.EF.Public;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;

//using (database db = new database())
//{
//    var Users = db.Users.ToList();
//}
namespace HelloWorldApi.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(MyDatabase db): ControllerBase
    {
        [HttpGet("GetUsers/{search?}")]
        public UserDto[] GetUsers(string? search)
        {
            if (string.IsNullOrEmpty(search))
                return db.Users.ToArray()
                    .Select(a => new UserDto()
                    {
                        Id = a.Id,
                        Name = a.Name,
                    }).ToArray(); ;
            return db.Users.Where(a => a.Name != null && a.Name.ToLower().Contains(search.ToLower()))
                .ToArray()
                .Select(a => new UserDto()
                {
                    Id = a.Id,
                    Name = a.Name,
                }).ToArray();
        }

        [HttpPost("AddUser")]
        public bool AddUser([FromBody] UserDto dto)
        {
            if (string.IsNullOrEmpty(dto.Name))
                return false;
            var user = new User() { Name = dto.Name };
            db.Users.Add(user);
            db.SaveChanges();
            return true;
        }
        [HttpDelete("DeleteUser/{id}")]
        public bool DeleteUser(int id)
        {
            var user = db.Users.Where(a => a.Id == id).FirstOrDefault();
            if (user == null)
                return false;
            db.Users.Remove(user);
            db.SaveChanges();
            return true;
        }
        [HttpPut("UpdateUser")]
        public bool UpdateUser([FromBody] UserDto dto)
        {
            if (string.IsNullOrEmpty(dto.Name))
                return false;

            var user = db.Users.Where(a => a.Id == dto.Id).FirstOrDefault();
            if (user == null)
                return false;
            user.Name = dto.Name;
            db.SaveChanges();
            return true;
        }
    }


}