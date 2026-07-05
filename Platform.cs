using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Platform
{
    // DatabaseGenerated(DatabaseGeneratedOption.None) prevents SQL Server from 
    // auto-generating IDs, allowing us to store the exact ID returned by the API.
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation property: One Platform can have many Wells
    public ICollection<Well> Wells { get; set; } = new List<Well>();
}