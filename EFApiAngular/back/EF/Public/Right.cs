using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelloWorldApi.EF.Public
{
    [Table("rights")]
    public class Right
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("rights")]

        public int Rights { get; set; }
        
        public User User { get; set; }
      
        public Programm Programm { get; set; }
    }
}
