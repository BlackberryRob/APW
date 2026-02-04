using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APW.Data.Models;

public partial class Supplier
{
    [Key]
    [Column("SupplierID")]
    public int SupplierId { get; set; }

    [StringLength(255)]
    public string? SupplierName { get; set; }

    [StringLength(255)]
    public string? ContactName { get; set; }

    [StringLength(255)]
    public string? ContactTitle { get; set; }

    [StringLength(255)]
    public string? Phone { get; set; }

    [StringLength(1000)]
    public string? Address { get; set; }

    [StringLength(255)]
    public string? City { get; set; }

    [StringLength(255)]
    public string? Country { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastModified { get; set; }

    [StringLength(255)]
    public string? ModifiedBy { get; set; }

    [InverseProperty("Supplier")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
