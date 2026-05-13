using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("M_Post_Dept")]
public partial class MPostDept
{
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string Id { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Description { get; set; }

    [Column("Fid_Dept")]
    [StringLength(5)]
    [Unicode(false)]
    public string FidDept { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string? Setting { get; set; }

    public int? Level { get; set; }

    public int? Head { get; set; }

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

    [ForeignKey("FidDept")]
    [InverseProperty("MPostDepts")]
    public virtual MDepartment FidDeptNavigation { get; set; } = null!;

    [InverseProperty("FidPostNavigation")]
    public virtual ICollection<MEmployee> MEmployees { get; set; } = new List<MEmployee>();
}
