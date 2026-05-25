namespace PJATK_APBD_CW4_s30650.DTOs;

public record PCResponse(
    int Id,
    string Name,
    float Weight ,
    int Warranty,
    DateTime CreatedAt,
    int Stock
);