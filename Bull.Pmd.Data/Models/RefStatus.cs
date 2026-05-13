using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("Ref_Status")]
public partial class RefStatus
{
    [Key]
    public Guid Id { get; set; }

    [Column("Fid_Task_Module")]
    [StringLength(5)]
    [Unicode(false)]
    public string? FidTaskModule { get; set; }

    public int? Value { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Description { get; set; }

    [ForeignKey("FidTaskModule")]
    [InverseProperty("RefStatuses")]
    public virtual MFlowTaskModule? FidTaskModuleNavigation { get; set; }
}
