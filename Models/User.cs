using System.ComponentModel.DataAnnotations;

namespace UserMaintenance.Models
{
  public class User
{
  [Key]
  public int Id {get; set;}

  [Required]
  [StringLength(100)]
  public string Name {get; set;} = string.Empty;

  [Required]
  public string Username {get; set;} = string.Empty;

  [Required]
  [EmailAddress]
  public string Email {get; set;} = string.Empty;

  [Required]
  public string Role {get; set;} = string.Empty;


  [Required]
  [StringLength(100)]
  public string Password {get; set;} = string.Empty;
}
}

