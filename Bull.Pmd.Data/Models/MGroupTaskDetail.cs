using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("M_Group_Task_Detail")]
public partial class MGroupTaskDetail
{
    [Key]
    public Guid Id { get; set; }

    [Column("Fid_Group_Task")]
    [StringLength(6)]
    [Unicode(false)]
    public string FidGroupTask { get; set; } = null!;

    [Column("Fid_Employee")]
    public int FidEmployee { get; set; }

    [Column("Is_Active")]
    public bool? IsActive { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Type { get; set; }

    [ForeignKey("FidEmployee")]
    [InverseProperty("MGroupTaskDetails")]
    public virtual MEmployee FidEmployeeNavigation { get; set; } = null!;

    [ForeignKey("FidGroupTask")]
    [InverseProperty("MGroupTaskDetails")]
    public virtual MGroupTask FidGroupTaskNavigation { get; set; } = null!;
}
