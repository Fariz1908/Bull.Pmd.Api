using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("Tr_Duty_Officer")]
public partial class TrDutyOfficer
{
    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string Id { get; set; } = null!;

    [Column("Request_No")]
    [StringLength(255)]
    [Unicode(false)]
    public string? RequestNo { get; set; }

    [Column("Fid_Dept")]
    [StringLength(5)]
    [Unicode(false)]
    public string? FidDept { get; set; }

    public int? Type { get; set; }

    public int? Month { get; set; }

    public int? Year { get; set; }

    public int? Status { get; set; }

    [Column("File_Attach")]
    [StringLength(100)]
    [Unicode(false)]
    public string? FileAttach { get; set; }

    [Column("Created_By")]
    [StringLength(50)]
    [Unicode(false)]
    public string? CreatedBy { get; set; }

    [Column("Created_Date", TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }

    [Column("Modify_By")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ModifyBy { get; set; }

    [Column("Modify_Date", TypeName = "datetime")]
    public DateTime? ModifyDate { get; set; }

    [ForeignKey("FidDept")]
    [InverseProperty("TrDutyOfficers")]
    public virtual MDepartment? FidDeptNavigation { get; set; }

    [InverseProperty("FidDutyOfficerNavigation")]
    public virtual ICollection<TrDutyOfficerDetail> TrDutyOfficerDetails { get; set; } = new List<TrDutyOfficerDetail>();
}
