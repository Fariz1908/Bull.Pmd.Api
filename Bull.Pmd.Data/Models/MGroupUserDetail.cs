using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bull.Pmd.Data.Models;

[Table("M_Group_User_Detail")]
public partial class MGroupUserDetail
{
    [Key]
    public Guid Id { get; set; }

    [Column("Fid_Group_User")]
    public int FidGroupUser { get; set; }

    [Column("Fid_Menu")]
    public Guid FidMenu { get; set; }

    [Column("Add_Flag")]
    public bool? AddFlag { get; set; }

    [Column("Edit_Flag")]
    public bool? EditFlag { get; set; }

    [Column("Delete_Flag")]
    public bool? DeleteFlag { get; set; }

    [Column("View_Flag")]
    public bool? ViewFlag { get; set; }

    [Column("Print_Flag")]
    public bool? PrintFlag { get; set; }

    [ForeignKey("FidGroupUser")]
    [InverseProperty("MGroupUserDetails")]
    public virtual MGroupUser FidGroupUserNavigation { get; set; } = null!;

    [ForeignKey("FidMenu")]
    [InverseProperty("MGroupUserDetails")]
    public virtual MMenu FidMenuNavigation { get; set; } = null!;
}
