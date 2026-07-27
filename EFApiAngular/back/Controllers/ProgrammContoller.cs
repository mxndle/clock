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

    
    [Route("api/[controller]")]
    public class ProgrammController(MyDatabase db) : ControllerBase
    {
        [HttpGet("GetProgramms/{search?}")]
        public ProgrammDto[] GetProgramms(string? search)
        {
            if (string.IsNullOrEmpty(search))
                return db.Programms.ToArray()
                    .Select(a => new ProgrammDto()
                    {
                        Id = a.Id,
                        Name = a.Name,
                    }).ToArray(); ;
            return db.Programms.Where(a => a.Name != null && a.Name.ToLower().Contains(search.ToLower()))
                .ToArray()
                .Select(a => new ProgrammDto()
                {
                    Id = a.Id,
                    Name = a.Name,
                }).ToArray();
        }

        [HttpPost("AddProgramm")]
        public bool AddProgramm([FromBody] ProgrammDto dto)
        {
            if (string.IsNullOrEmpty(dto.Name))
                return false;
            var programm = new Programm() { Name = dto.Name };
            db.Programms.Add(programm);
            db.SaveChanges();
            return true;
        }
        [HttpDelete("DeleteProgramm/{id}")]
        public bool DeleteProgramm(int id)
        {
            var programm = db.Programms.Where(a => a.Id == id).FirstOrDefault();
            if (programm == null)
                return false;
            db.Programms.Remove(programm);
            db.SaveChanges();
            return true;
        }
        [HttpPut("UpdateProgramm")]
        public bool UpdateProgramm([FromBody] ProgrammDto dto)
        {
            if (string.IsNullOrEmpty(dto.Name))
                return false;

            var programm = db.Programms.Where(a => a.Id == dto.Id).FirstOrDefault();
            if (programm == null)
                return false;
            programm.Name = dto.Name;
            db.SaveChanges();
            return true;
        }
    }


}
