using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("Tr_Duty_Officer_Details")]
public partial class TrDutyOfficerDetail
{
    [Key]
    public Guid Id { get; set; }

    [Column("Fid_Duty_Officer")]
    [StringLength(10)]
    [Unicode(false)]
    public string FidDutyOfficer { get; set; } = null!;

    [Column("Start_Date", TypeName = "datetime")]
    public DateTime? StartDate { get; set; }

    [Column("End_Date", TypeName = "datetime")]
    public DateTime? EndDate { get; set; }

    [Column("Fid_Employee")]
    public int? FidEmployee { get; set; }

    [Column("Job_Desc", TypeName = "text")]
    public string? JobDesc { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Sign { get; set; }

    [ForeignKey("FidDutyOfficer")]
    [InverseProperty("TrDutyOfficerDetails")]
    public virtual TrDutyOfficer FidDutyOfficerNavigation { get; set; } = null!;

    [ForeignKey("FidEmployee")]
    [InverseProperty("TrDutyOfficerDetails")]
    public virtual MEmployee? FidEmployeeNavigation { get; set; }
}
