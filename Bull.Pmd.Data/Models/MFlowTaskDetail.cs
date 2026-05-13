using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("M_Flow_Task_Detail")]
public partial class MFlowTaskDetail
{
    [Key]
    public Guid Id { get; set; }

    [Column("Fid_Flow_Task")]
    [StringLength(6)]
    [Unicode(false)]
    public string FidFlowTask { get; set; } = null!;

    [Column("Fid_Group_Task")]
    [StringLength(6)]
    [Unicode(false)]
    public string FidGroupTask { get; set; } = null!;

    public int Position { get; set; }

    [Column("Special_Condition")]
    public bool? SpecialCondition { get; set; }

    [Column("Is_Active")]
    public bool? IsActive { get; set; }

    [ForeignKey("FidFlowTask")]
    [InverseProperty("MFlowTaskDetails")]
    public virtual MFlowTask FidFlowTaskNavigation { get; set; } = null!;

    [ForeignKey("FidGroupTask")]
    [InverseProperty("MFlowTaskDetails")]
    public virtual MGroupTask FidGroupTaskNavigation { get; set; } = null!;
}
