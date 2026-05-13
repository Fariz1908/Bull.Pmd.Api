using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("M_Flow_Task")]
public partial class MFlowTask
{
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string Id { get; set; } = null!;

    [Column("Fid_Group_Task")]
    [StringLength(6)]
    [Unicode(false)]
    public string? FidGroupTask { get; set; }

    [Column("Fid_Task_Module")]
    [StringLength(5)]
    [Unicode(false)]
    public string? FidTaskModule { get; set; }

    [Column("Created_Date", TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }

    [Column("Created_By")]
    [StringLength(50)]
    [Unicode(false)]
    public string? CreatedBy { get; set; }

    [Column("Modified_Date", TypeName = "datetime")]
    public DateTime? ModifiedDate { get; set; }

    [Column("Modified_By")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ModifiedBy { get; set; }

    [Column("Is_Active")]
    public bool? IsActive { get; set; }

    [ForeignKey("FidGroupTask")]
    [InverseProperty("MFlowTasks")]
    public virtual MGroupTask? FidGroupTaskNavigation { get; set; }

    [ForeignKey("FidTaskModule")]
    [InverseProperty("MFlowTasks")]
    public virtual MFlowTaskModule? FidTaskModuleNavigation { get; set; }

    [InverseProperty("FidFlowTaskNavigation")]
    public virtual ICollection<MFlowTaskDetail> MFlowTaskDetails { get; set; } = new List<MFlowTaskDetail>();
}
