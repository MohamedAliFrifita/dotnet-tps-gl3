namespace AspCoreFirstApp.Models;
using System.ComponentModel.DataAnnotations;
public class MembershipType 
{ 
    public int Id { get; set; } 
    [Required, StringLength(50)] 
    public string Name { get; set; } = ""; 
    public int DiscountPercent { get; set; } 
} 
  