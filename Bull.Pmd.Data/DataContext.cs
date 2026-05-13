using Bull.Pmd.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Bull.Pmd.Data;

public partial class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options)
        : base(options)
    {
    }

    public virtual DbSet<MCompany> MCompanies { get; set; }

    public virtual DbSet<MDepartment> MDepartments { get; set; }

    public virtual DbSet<MEmployee> MEmployees { get; set; }

    public virtual DbSet<MFlowTask> MFlowTasks { get; set; }

    public virtual DbSet<MFlowTaskDetail> MFlowTaskDetails { get; set; }

    public virtual DbSet<MFlowTaskModule> MFlowTaskModules { get; set; }

    public virtual DbSet<MGroupTask> MGroupTasks { get; set; }

    public virtual DbSet<MGroupTaskDetail> MGroupTaskDetails { get; set; }

    public virtual DbSet<MGroupUser> MGroupUsers { get; set; }

    public virtual DbSet<MGroupUserDept> MGroupUserDepts { get; set; }

    public virtual DbSet<MGroupUserDetail> MGroupUserDetails { get; set; }

    public virtual DbSet<MMenu> MMenus { get; set; }

    public virtual DbSet<MModule> MModules { get; set; }

    public virtual DbSet<MPostDept> MPostDepts { get; set; }

    public virtual DbSet<MReligion> MReligions { get; set; }

    public virtual DbSet<RefStatus> RefStatuses { get; set; }

    public virtual DbSet<RefUser> RefUsers { get; set; }

    public virtual DbSet<TrDutyOfficer> TrDutyOfficers { get; set; }

    public virtual DbSet<TrDutyOfficerDetail> TrDutyOfficerDetails { get; set; }

    public virtual DbSet<TrTask> TrTasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MCompany>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(false, "DF_M_Company_Is_Active");
        });

        modelBuilder.Entity<MDepartment>(entity =>
        {
            entity.HasOne(d => d.FidCompanyNavigation).WithMany(p => p.MDepartments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_Department_M_Company");
        });

        modelBuilder.Entity<MEmployee>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BlockCurrent).HasDefaultValue(0f, "DF_M_EMPLOYEE_EMP_BLOCKCURRENT");
            entity.Property(e => e.BlockEnd).HasDefaultValue(new DateTime(1900, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "DF_M_EMPLOYEE_EMP_BLOCKEND");
            entity.Property(e => e.BlockLeave).HasDefaultValue(0f, "DF_M_EMPLOYEE_EMP_BLOCKLEAVE");
            entity.Property(e => e.BlockLeaveLyear).HasDefaultValue(0f, "DF_M_EMPLOYEE_EMP_BLOCKLEAVE_LYEAR");
            entity.Property(e => e.BlockStart).HasDefaultValue(new DateTime(1900, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "DF_M_EMPLOYEE_EMP_BLOCKSTART");
            entity.Property(e => e.FidGroupUser).HasDefaultValue(3, "DF_M_EMPLOYEE_EMP_GROUPUSER");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_M_EMPLOYEE_STATUS_DATA");
            entity.Property(e => e.IsDeptHead).HasDefaultValue(false, "DF_M_EMPLOYEE_IS_DEPT_HEAD");
            entity.Property(e => e.IsHeadOffice).HasDefaultValue(true, "DF_M_EMPLOYEE_HEAD_OFFICE");
            entity.Property(e => e.Leave).HasDefaultValue(0f, "DF_M_EMPLOYEE_EMP_LEAVE");
            entity.Property(e => e.LeaveLyear).HasDefaultValue(0f, "DF_M_EMPLOYEE_EMP_LEAVE_LYEAR");
            entity.Property(e => e.LeaveTaken).HasDefaultValue(0f, "DF_M_EMPLOYEE_EMP_LEAVETAKEN");
            entity.Property(e => e.LeaveTakenLyear).HasDefaultValue(0f, "DF_M_EMPLOYEE_EMP_LEAVETAKEN_LYEAR");
            entity.Property(e => e.MaternityTake).HasDefaultValue(0f, "DF_M_EMPLOYEE_EMP_MATERNITYTAKE");
            entity.Property(e => e.MaternityTakeLyear).HasDefaultValue(0f, "DF_M_EMPLOYEE_EMP_MATERNITYTAKE_LYEAR");
            entity.Property(e => e.PermitLeave).HasDefaultValue(0f, "DF_M_EMPLOYEE_EMP_PERMITLEAVE");
            entity.Property(e => e.PermitLeaveLyear).HasDefaultValue(0f, "DF_M_EMPLOYEE_EMP_PERMITLEAVE_LYEAR");
            entity.Property(e => e.PermitTake).HasDefaultValue(0f, "DF_M_EMPLOYEE_EMP_PERMITTAKE");
            entity.Property(e => e.PermitTakeLyear).HasDefaultValue(0f, "DF_M_EMPLOYEE_EMP_PERMITTAKE_LYEAR");

            entity.HasOne(d => d.FidDeptNavigation).WithMany(p => p.MEmployees)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_Employee_M_Department");

            entity.HasOne(d => d.FidGroupUserNavigation).WithMany(p => p.MEmployees)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_Employee_M_Group_User");

            entity.HasOne(d => d.FidPostNavigation).WithMany(p => p.MEmployees)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_Employee_M_Post_Dept");

            entity.HasOne(d => d.FidReligionNavigation).WithMany(p => p.MEmployees).HasConstraintName("FK_M_Employee_M_Religion");
        });

        modelBuilder.Entity<MFlowTask>(entity =>
        {
            entity.HasOne(d => d.FidGroupTaskNavigation).WithMany(p => p.MFlowTasks).HasConstraintName("FK_M_Flow_Task_M_Group_Task");

            entity.HasOne(d => d.FidTaskModuleNavigation).WithMany(p => p.MFlowTasks).HasConstraintName("FK_M_Flow_Task_M_Flow_Task_Module");
        });

        modelBuilder.Entity<MFlowTaskDetail>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.FidFlowTaskNavigation).WithMany(p => p.MFlowTaskDetails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_Flow_Task_Detail_M_Flow_Task");

            entity.HasOne(d => d.FidGroupTaskNavigation).WithMany(p => p.MFlowTaskDetails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_Flow_Task_Detail_M_Group_Task");
        });

        modelBuilder.Entity<MGroupTaskDetail>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.FidEmployeeNavigation).WithMany(p => p.MGroupTaskDetails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_Group_Task_Detail_M_Employee");

            entity.HasOne(d => d.FidGroupTaskNavigation).WithMany(p => p.MGroupTaskDetails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Group_Task_Detail_Group_Task");
        });

        modelBuilder.Entity<MGroupUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_M_GROUPUSER");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Type).HasDefaultValue("0", "DF_M_GROUPUSER_GROUP_TYPE");
        });

        modelBuilder.Entity<MGroupUserDept>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.FidDeptNavigation).WithMany(p => p.MGroupUserDepts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_Group_User_Dept_M_Department1");

            entity.HasOne(d => d.FidGroupUserNavigation).WithMany(p => p.MGroupUserDepts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_Group_User_Dept_M_Group_User1");
        });

        modelBuilder.Entity<MGroupUserDetail>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.FidGroupUserNavigation).WithMany(p => p.MGroupUserDetails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_Detail_User_Header");

            entity.HasOne(d => d.FidMenuNavigation).WithMany(p => p.MGroupUserDetails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_Detail_M_Menu");
        });

        modelBuilder.Entity<MMenu>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.FidModuleNavigation).WithMany(p => p.MMenus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_Menu_M_Module");
        });

        modelBuilder.Entity<MPostDept>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_M_POSTDEPT");

            entity.HasOne(d => d.FidDeptNavigation).WithMany(p => p.MPostDepts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_Post_Dept_M_Department");
        });

        modelBuilder.Entity<MReligion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pkey_M_Religion");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<RefStatus>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.FidTaskModuleNavigation).WithMany(p => p.RefStatuses).HasConstraintName("FK_Ref_Status_M_Flow_Task_Module");
        });

        modelBuilder.Entity<RefUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Pkey_Ref_User");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<TrDutyOfficer>(entity =>
        {
            entity.HasOne(d => d.FidDeptNavigation).WithMany(p => p.TrDutyOfficers).HasConstraintName("FK_Tr_Duty_Officer_M_Department");
        });

        modelBuilder.Entity<TrDutyOfficerDetail>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.FidDutyOfficerNavigation).WithMany(p => p.TrDutyOfficerDetails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tr_Duty_Officer_Details_Tr_Duty_Officer");

            entity.HasOne(d => d.FidEmployeeNavigation).WithMany(p => p.TrDutyOfficerDetails).HasConstraintName("FK_Tr_Duty_Officer_Details_M_Employee");
        });

        modelBuilder.Entity<TrTask>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
