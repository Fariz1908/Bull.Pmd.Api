using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("M_Flow_Task_Module")]
public partial class MFlowTaskModule
{
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string Id { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    [InverseProperty("FidTaskModuleNavigation")]
    public virtual ICollection<MFlowTask> MFlowTasks { get; set; } = new List<MFlowTask>();

    [InverseProperty("FidTaskModuleNavigation")]
    public virtual ICollection<RefStatus> RefStatuses { get; set; } = new List<RefStatus>();
}
