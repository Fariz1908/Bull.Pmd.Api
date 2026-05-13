using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data.Models;

[Table("M_Company")]
public partial class MCompany
{
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string Id { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string? Name { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Address { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Fax { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? City { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Group { get; set; }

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

    [InverseProperty("FidCompanyNavigation")]
    public virtual ICollection<MDepartment> MDepartments { get; set; } = new List<MDepartment>();
}
