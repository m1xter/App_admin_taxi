using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace TaxiAdmin.Infrastructure.Persistence;

[Table("taxis")]
public class SupabaseTaxiRecord : BaseModel
{
    [PrimaryKey("id", false)]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("plate")]
    public string Plate { get; set; } = string.Empty;

    [Column("driver_name")]
    public string DriverName { get; set; } = string.Empty;

    [Column("status")]
    public string Status { get; set; } = "available";

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}
