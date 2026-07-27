using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelloWorldApi.Dto
{
    public class ProgrammDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}
