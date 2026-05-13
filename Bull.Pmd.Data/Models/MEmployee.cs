using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("M_Employee")]
public partial class MEmployee
{
    [Key]
    public int Id { get; set; }

    [Column("Fid_Dept")]
    [StringLength(5)]
    [Unicode(false)]
    public string FidDept { get; set; } = null!;

    [Column("Fid_Post")]
    [StringLength(5)]
    [Unicode(false)]
    public string FidPost { get; set; } = null!;

    [Column("Fid_Group_User")]
    public int FidGroupUser { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Nik { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? Nickname { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Gender { get; set; }

    [Column("Join_Date", TypeName = "datetime")]
    public DateTime? JoinDate { get; set; }

    [Column("Marital_Status")]
    [StringLength(50)]
    [Unicode(false)]
    public string? MaritalStatus { get; set; }

    [Column("Fid_Religion")]
    public Guid? FidReligion { get; set; }

    public float? Leave { get; set; }

    [Column("Leave_Taken")]
    public float? LeaveTaken { get; set; }

    [Column("Block_Leave")]
    public float? BlockLeave { get; set; }

    [Column("Permit_Leave")]
    public float? PermitLeave { get; set; }

    [Column("Permit_Take")]
    public float? PermitTake { get; set; }

    [Column("Maternity_Take")]
    public float? MaternityTake { get; set; }

    [Column("Leave_LYear")]
    public float? LeaveLyear { get; set; }

    [Column("Leave_Taken_LYear")]
    public float? LeaveTakenLyear { get; set; }

    [Column("Block_Leave_LYear")]
    public float? BlockLeaveLyear { get; set; }

    [Column("Permit_Leave_LYear")]
    public float? PermitLeaveLyear { get; set; }

    [Column("Permit_Take_LYear")]
    public float? PermitTakeLyear { get; set; }

    [Column("Maternity_Take_LYear")]
    public float? MaternityTakeLyear { get; set; }

    [Column("Login_Name")]
    [StringLength(50)]
    [Unicode(false)]
    public string? LoginName { get; set; }

    [Column("Is_Active")]
    public bool? IsActive { get; set; }

    [Column("Is_Dept_Head")]
    public bool? IsDeptHead { get; set; }

    [Column("Is_Head_Office")]
    public bool? IsHeadOffice { get; set; }

    [Column("Fid_Absen")]
    [StringLength(50)]
    [Unicode(false)]
    public string? FidAbsen { get; set; }

    [Column("Block_Start", TypeName = "datetime")]
    public DateTime? BlockStart { get; set; }

    [Column("Block_Current")]
    public float? BlockCurrent { get; set; }

    [Column("Block_End", TypeName = "datetime")]
    public DateTime? BlockEnd { get; set; }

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

    [ForeignKey("FidDept")]
    [InverseProperty("MEmployees")]
    public virtual MDepartment FidDeptNavigation { get; set; } = null!;

    [ForeignKey("FidGroupUser")]
    [InverseProperty("MEmployees")]
    public virtual MGroupUser FidGroupUserNavigation { get; set; } = null!;

    [ForeignKey("FidPost")]
    [InverseProperty("MEmployees")]
    public virtual MPostDept FidPostNavigation { get; set; } = null!;

    [ForeignKey("FidReligion")]
    [InverseProperty("MEmployees")]
    public virtual MReligion? FidReligionNavigation { get; set; }

    [InverseProperty("FidEmployeeNavigation")]
    public virtual ICollection<MGroupTaskDetail> MGroupTaskDetails { get; set; } = new List<MGroupTaskDetail>();

    [InverseProperty("FidEmployeeNavigation")]
    public virtual ICollection<TrDutyOfficerDetail> TrDutyOfficerDetails { get; set; } = new List<TrDutyOfficerDetail>();
}
