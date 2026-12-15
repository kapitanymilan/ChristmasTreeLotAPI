using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChristmasTreeLotAPI.Models;



public partial class Tree
{
    [Key]
    public int Id { get; set; }

    [StringLength(40)]
    public string Species { get; set; } = null!;

    [StringLength(50)]
    public string Grower { get; set; } = null!;

    public int HeightCm { get; set; }

    public int Price { get; set; }

    public bool IsPotted { get; set; }

    public bool IsSold { get; set; }
}
