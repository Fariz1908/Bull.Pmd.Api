using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("M_Department")]
public partial class MDepartment
{
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string Id { get; set; } = null!;

    [Column("Fid_Company")]
    [StringLength(50)]
    [Unicode(false)]
    public string FidCompany { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    [Column("Fid_Dept_Parent")]
    [StringLength(5)]
    [Unicode(false)]
    public string? FidDeptParent { get; set; }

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

    [ForeignKey("FidCompany")]
    [InverseProperty("MDepartments")]
    public virtual MCompany FidCompanyNavigation { get; set; } = null!;

    [InverseProperty("FidDeptNavigation")]
    public virtual ICollection<MEmployee> MEmployees { get; set; } = new List<MEmployee>();

    [InverseProperty("FidDeptNavigation")]
    public virtual ICollection<MGroupUserDept> MGroupUserDepts { get; set; } = new List<MGroupUserDept>();

    [InverseProperty("FidDeptNavigation")]
    public virtual ICollection<MPostDept> MPostDepts { get; set; } = new List<MPostDept>();

    [InverseProperty("FidDeptNavigation")]
    public virtual ICollection<TrDutyOfficer> TrDutyOfficers { get; set; } = new List<TrDutyOfficer>();
}
