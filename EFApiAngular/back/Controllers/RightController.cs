using HelloWorldApi.Dto;
using HelloWorldApi.EF.Public;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
namespace HelloWorldApi.Controllers
{


    [Route("api/[controller]")]
    public class RightController(MyDatabase db) : ControllerBase
    {
        [HttpGet("GetRights/{userId?}/{programmId?}")]
        public RightDto[] GetRights(int? userId, int? programmId)
        {
            var result = db.Rights.Include(a => a.Programm).Include(a => a.User).AsQueryable();

            if (userId.HasValue)
            {
                result = result.Where(a => a.User.Id == userId);
            }
            if (programmId.HasValue)
            {
                result = result.Where(a => a.Programm.Id == programmId);
            }

            return result.ToArray()
                .Select(a => new RightDto()
                {
                    Id = a.Id,
                    CanExecute = (a.Rights & 1) > 0,
                    CanEdit = (a.Rights & 2) > 0,
                    CanDelete = (a.Rights & 4) > 0,
                    CanCreate = (a.Rights & 8) > 0,
                    IdUser = a.User.Id,
                    IdProgramm = a.Programm.Id,
                }).ToArray();
        }

        [HttpPut("EditRights")]
        public void EditRights(int id) {

            
        
        }
    }
    
}
