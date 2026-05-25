using System.ComponentModel.DataAnnotations;

namespace PJATK_APBD_CW4_s30650.DTOs;

public record UpdatePCRequest(
    [Required]
    [MaxLength(50)] string Name,
    float Weight ,
    int Warranty,
    DateTime CreatedAt,
    int Stock
    );