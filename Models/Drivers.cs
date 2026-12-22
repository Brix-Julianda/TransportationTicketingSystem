using System.ComponentModel.DataAnnotations;

namespace UserMaintenance.Models
{
  public class Drivers
  {
    [Key]
    public int Id {get; set;}

    [Required]
    [StringLength(100)]
    public string DriverName {get; set;} = string.Empty;

    [StringLength(100)]
    [Required]
    public string VehicleModel {get; set;} = string.Empty;

    [StringLength(20)]
    [Required]
    public string PlateNumber {get; set;} = string.Empty;

  }
}