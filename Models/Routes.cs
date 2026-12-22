using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace UserMaintenance.Models
{
  public class Routes
  {
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]

    public string RouteName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Route { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateTime RouteDate { get; set; }

    [Required]
    [StringLength(100)]
    public string Driver {get; set;} = string.Empty;

    [Required]
    public TimeOnly BoardingTime { get; set; }

    [Required]
    public TimeOnly DepartureTime { get; set; }

    [Required]
    [StringLength(20)]
    public string RouteStatus { get; set; } = "Available";

  }
}

