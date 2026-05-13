using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("M_Group_User_Dept")]
public partial class MGroupUserDept
{
    [Key]
    public Guid Id { get; set; }

    [Column("Fid_Group_User")]
    public int FidGroupUser { get; set; }

    [Column("Fid_Dept")]
    [StringLength(5)]
    [Unicode(false)]
    public string FidDept { get; set; } = null!;

    [ForeignKey("FidDept")]
    [InverseProperty("MGroupUserDepts")]
    public virtual MDepartment FidDeptNavigation { get; set; } = null!;

    [ForeignKey("FidGroupUser")]
    [InverseProperty("MGroupUserDepts")]
    public virtual MGroupUser FidGroupUserNavigation { get; set; } = null!;
}
