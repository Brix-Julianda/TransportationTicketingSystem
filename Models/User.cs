using System.ComponentModel.DataAnnotations;

namespace UserMaintenance.Models
{
  public class User
{
  [Key]
  public int Id {get; set;}

  [Required]
  [StringLength(100)]
  public string Name {get; set;}

  [Required]
  public string Username {get; set;}

  [Required]
  [EmailAddress]
  public string Email {get; set;}

  [Required]
  public string Role {get; set;}


  [Required]
  [StringLength(100)]
  public string Password {get; set;}
}
}

