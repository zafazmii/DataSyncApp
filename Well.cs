using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Well
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(50)]
    public string Status { get; set; } = string.Empty;

    public double Latitude { get; set; }   
    public double Longitude { get; set; }  
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Foreign Key mapping back to Platform
    public int PlatformId { get; set; }

    [ForeignKey(nameof(PlatformId))]
    public Platform Platform { get; set; } = null!;
}
