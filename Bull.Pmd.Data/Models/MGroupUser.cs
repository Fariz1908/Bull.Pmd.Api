using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("M_Group_User")]
public partial class MGroupUser
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    [StringLength(1)]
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

    [InverseProperty("FidGroupUserNavigation")]
    public virtual ICollection<MEmployee> MEmployees { get; set; } = new List<MEmployee>();

    [InverseProperty("FidGroupUserNavigation")]
    public virtual ICollection<MGroupUserDept> MGroupUserDepts { get; set; } = new List<MGroupUserDept>();

    [InverseProperty("FidGroupUserNavigation")]
    public virtual ICollection<MGroupUserDetail> MGroupUserDetails { get; set; } = new List<MGroupUserDetail>();
}
