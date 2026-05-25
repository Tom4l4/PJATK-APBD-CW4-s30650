using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PJATK_APBD_CW4_s30650.Models;

[Table("PCComponents"), PrimaryKey(nameof(PCId), nameof(ComponentCode))]
public class PCComponent
{
    public int PCId { get; set; }
    
    [Required]
    [Column(TypeName = "char(10)")]
    public string ComponentCode { get; set; }  = string.Empty;
    public int Amount { get; set; }

    [ForeignKey(nameof(PCId))]
    public PC Pcs { get; set; } = null!;
    
    [ForeignKey(nameof(ComponentCode))]
    public Component Component { get; set; } = null!;
}