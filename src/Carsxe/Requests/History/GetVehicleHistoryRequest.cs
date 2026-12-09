using System.ComponentModel.DataAnnotations;
using Carsxe.Models.Enums;

namespace Carsxe.Requests.History;

/// <summary>
/// The inputs of the GetVehicleHistory operation.
/// </summary>
public sealed record GetVehicleHistoryRequest
{
    /// <summary>
    /// The 17 character long vehicle identification number.
    /// </summary>
    [StringLength(17, MinimumLength = 17)]
    public required string Vin { get; init; }

    /// <summary>
    /// The format of the response. One of <c>json</c> or <c>xml</c>.
    /// </summary>
    public FormatVariantJgsrfi? Format { get; init; }
}
