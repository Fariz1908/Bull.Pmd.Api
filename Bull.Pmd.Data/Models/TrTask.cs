using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("Tr_Task")]
public partial class TrTask
{
    [Key]
    public Guid Id { get; set; }

    [Column("Fid_Task_Module")]
    [StringLength(5)]
    [Unicode(false)]
    public string? FidTaskModule { get; set; }

    public int? Seq { get; set; }

    [Column("Fid_Task")]
    [StringLength(10)]
    [Unicode(false)]
    public string? FidTask { get; set; }

    [Column("Fid_Employee")]
    public int? FidEmployee { get; set; }

    [Column("Fid_Group_Task")]
    [StringLength(6)]
    [Unicode(false)]
    public string? FidGroupTask { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Remark { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column("Assign_To")]
    [StringLength(50)]
    [Unicode(false)]
    public string? AssignTo { get; set; }

    [Column("Created_By")]
    [StringLength(100)]
    public string CreatedBy { get; set; } = null!;

    [Column("Created_Date", TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [Column("Modified_By")]
    [StringLength(100)]
    public string? ModifiedBy { get; set; }

    [Column("Modified_Date", TypeName = "datetime")]
    public DateTime? ModifiedDate { get; set; }
}
