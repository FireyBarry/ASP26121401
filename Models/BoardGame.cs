using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASP26121401.Models;

public partial class BoardGame
{
    [Key]
    public int Id { get; set; }

    [StringLength(80)]
    public string Title { get; set; } = null!;

    [StringLength(50)]
    public string Publisher { get; set; } = null!;

    public int MinPlayers { get; set; }

    public int MaxPlayers { get; set; }

    public int PlayingTime { get; set; }

    public int MinAge { get; set; }

    public bool IsAvailable { get; set; }
}
