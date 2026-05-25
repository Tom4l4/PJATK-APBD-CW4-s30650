namespace PJATK_APBD_CW4_s30650.DTOs;

public record PCsDetailsResponse(
    int Id,
    string Name,
    float Weight ,
    int Warranty,
    DateTime CreatedAt,
    int Stock,
    IEnumerable<PCComponentResponse> PcComponents);