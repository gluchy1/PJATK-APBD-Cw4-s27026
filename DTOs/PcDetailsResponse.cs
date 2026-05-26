namespace PJATK_APBD_Cw7_s27026.DTOs;

public record PcDetailsResponse(
    int Id,
    string Name,
    double Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock,
    IEnumerable<PcComponentResponse> Components);

public record PcComponentResponse(
    int Amount,
    ComponentResponse Component);

public record ComponentResponse(
    string Code,
    string Name,
    string Description,
    ComponentManufacturerResponse Manufacturer,
    ComponentTypeResponse Type);

public record ComponentManufacturerResponse(
    int Id,
    string Abbreviation,
    string FullName,
    DateOnly FoundationDate);

public record ComponentTypeResponse(
    int Id,
    string Abbreviation,
    string Name);
