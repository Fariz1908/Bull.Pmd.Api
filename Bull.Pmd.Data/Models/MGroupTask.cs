using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("M_Group_Task")]
public partial class MGroupTask
{
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string Id { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? Description { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Type { get; set; }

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

    [InverseProperty("FidGroupTaskNavigation")]
    public virtual ICollection<MFlowTaskDetail> MFlowTaskDetails { get; set; } = new List<MFlowTaskDetail>();

    [InverseProperty("FidGroupTaskNavigation")]
    public virtual ICollection<MFlowTask> MFlowTasks { get; set; } = new List<MFlowTask>();

    [InverseProperty("FidGroupTaskNavigation")]
    public virtual ICollection<MGroupTaskDetail> MGroupTaskDetails { get; set; } = new List<MGroupTaskDetail>();
}
