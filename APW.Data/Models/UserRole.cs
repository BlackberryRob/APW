using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APW.Data.Models;

[Keyless]
public partial class UserRole
{
    [Column(TypeName = "numeric(18, 0)")]
    public decimal? Id { get; set; }

    [Column("RoldID", TypeName = "numeric(18, 0)")]
    public decimal? RoldId { get; set; }

    [Column("UserID", TypeName = "numeric(18, 0)")]
    public decimal? UserId { get; set; }
}
