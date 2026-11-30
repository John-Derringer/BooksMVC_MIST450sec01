using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BooksMVC_MIST450sec01.Models
{
    public class Book
    {
        [Key]
        public int Book___Id { get; set; }
        
        public string Name { get; set; }

        public string Description { get; set; }

        

        public string Author { get; set; }

        [DataType(DataType.Date)]
        [DisplayName("Published Date")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy")]
        public DateTime DatePublished { get; set; }

        public string Genre { get; set; }

        public decimal Price { get; set; }
    }
}
