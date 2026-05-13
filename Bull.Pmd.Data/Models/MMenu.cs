using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("M_Menu")]
public partial class MMenu
{
    [Key]
    public Guid Id { get; set; }

    [Column("Fid_Module")]
    [StringLength(7)]
    [Unicode(false)]
    public string FidModule { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? Title { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Url { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Icon { get; set; }

    [Column("Fid_Parent")]
    public Guid? FidParent { get; set; }

    [ForeignKey("FidModule")]
    [InverseProperty("MMenus")]
    public virtual MModule FidModuleNavigation { get; set; } = null!;

    [InverseProperty("FidMenuNavigation")]
    public virtual ICollection<MGroupUserDetail> MGroupUserDetails { get; set; } = new List<MGroupUserDetail>();
}
