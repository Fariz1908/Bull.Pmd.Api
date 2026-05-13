using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("M_Module")]
public partial class MModule
{
    [Key]
    [StringLength(7)]
    [Unicode(false)]
    public string Id { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? Name { get; set; }

    [InverseProperty("FidModuleNavigation")]
    public virtual ICollection<MMenu> MMenus { get; set; } = new List<MMenu>();
}
