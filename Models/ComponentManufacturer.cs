using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PJATK_APBD_CW4_s30650.Models;

[Table("ComponentManufacturers")]
public class ComponentManufacturer
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(30)]
    public string Abbreviation { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(300)]
    public string FullName { get; set; } = string.Empty;
    public DateTime FoundationDate { get; set; }
    
    public IEnumerable<Component> Components { get; set; } = [];
}