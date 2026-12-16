using System.ComponentModel.DataAnnotations;

namespace IoTPlatform.Web.Models;

public class CreateMaintenanceLogViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid device ID.")]
    public int DeviceAssetId { get; set; }

    [Required(ErrorMessage = "Maintenance date is required.")]
    public DateTime MaintenanceDate { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Technician name is required.")]
    public string Technician { get; set; } = string.Empty;

    [Required(ErrorMessage = "Maintenance notes are required.")]
    public string Notes { get; set; } = string.Empty;
}