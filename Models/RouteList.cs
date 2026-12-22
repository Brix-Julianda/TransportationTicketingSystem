using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserMaintenance.Models
{
    [Table("RouteList")]
    public class RouteList
    {
        [Key]
        public int Id { get; set; }

        public int Route_Cd { get; set; }

        public string Route_Name { get; set; } = string.Empty;

        public string Island { get; set; } = string.Empty;
    }
}