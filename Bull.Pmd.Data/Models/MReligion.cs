using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("M_Religion")]
public partial class MReligion
{
    [Key]
    public Guid Id { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? Name { get; set; }

    [InverseProperty("FidReligionNavigation")]
    public virtual ICollection<MEmployee> MEmployees { get; set; } = new List<MEmployee>();
}
