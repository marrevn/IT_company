using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace IT_Company.Models;

public partial class ItCompanyContext : DbContext
{
    public ItCompanyContext()
    {
    }

    public ItCompanyContext(DbContextOptions<ItCompanyContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Position> Positions { get; set; }

    public virtual DbSet<Priority> Priorities { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<StatusesProject> StatusesProjects { get; set; }

    public virtual DbSet<StatusesTask> StatusesTasks { get; set; }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserProject> UserProjects { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=it_company;Username=postgres;Password=1111");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Position>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("positions_pkey");

            entity.ToTable("positions");

            entity.HasIndex(e => e.PositionName, "uq_position_positions_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PositionName).HasColumnName("position_name");
        });

        modelBuilder.Entity<Priority>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("prioritets_pkey");

            entity.ToTable(" priorities");

            entity.HasIndex(e => e.PriorityName, "uq_ priorities_priority_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PriorityName).HasColumnName("priority_name");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("projects_pkey");

            entity.ToTable("projects");

            entity.HasIndex(e => e.ProjectName, "uq_projects_project_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateOfStart).HasColumnName("date_of_start");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IdStatus).HasColumnName("id_status");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.ProjectName).HasColumnName("project_name");

            entity.HasOne(d => d.StatusesProject).WithMany(p => p.Projects)
                .HasForeignKey(d => d.IdStatus)
                .HasConstraintName("fk_projects_to_statuses_projects");

            entity.HasOne(d => d.User).WithMany(p => p.Projects)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_projects_to_users");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("role_in_projects_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.RoleName, "uq_roles_role_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RoleName).HasColumnName("role_name");
        });

        modelBuilder.Entity<StatusesProject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("statuses_projects_pkey");

            entity.ToTable("statuses_projects");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusProjectName).HasColumnName("status_project_name");
        });

        modelBuilder.Entity<StatusesTask>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("statuses_pkey");

            entity.ToTable("statuses_tasks");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusTaskName).HasColumnName("status_task_name");
        });

        modelBuilder.Entity<Task>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tasks_pkey");

            entity.ToTable("tasks");

            entity.HasIndex(e => e.IdPrioritet, "fki_fk_user_in_projects_to_prioritets");

            entity.HasIndex(e => e.IdStatus, "fki_fk_user_in_projects_to_statuses");

            entity.HasIndex(e => e.IdUser, "fki_fk_user_in_projects_to_user_in_projects");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateOfCreate).HasColumnName("date_of_create");
            entity.Property(e => e.DateOfEnd).HasColumnName("date_of_end");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IdPrioritet).HasColumnName("id_prioritet");
            entity.Property(e => e.IdStatus).HasColumnName("id_status");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.NameTask).HasColumnName("name_task");

            entity.HasOne(d => d.Priority).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.IdPrioritet)
                .HasConstraintName("fk_tasks_to_priorities");

            entity.HasOne(d => d.StatusesTask).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.IdStatus)
                .HasConstraintName("fk_tasks_to_statuses_tasks");

            entity.HasOne(d => d.UserProject).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tasks_to_user_projects");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.IdPosition, "fki_fk_users_to_positions");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.FullName).HasColumnName("full_name");
            entity.Property(e => e.IdPosition).HasColumnName("id_position");
            entity.Property(e => e.Pass).HasColumnName("pass");

            entity.HasOne(d => d.Position).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdPosition)
                .HasConstraintName("fk_users_to_positions");
        });

        modelBuilder.Entity<UserProject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_in_projects_pkey");

            entity.ToTable("user_projects");

            entity.HasIndex(e => e.IdProject, "fki_fk_user_in_projects_to_projects");

            entity.HasIndex(e => e.IdRole, "fki_fk_user_in_projects_to_role_in_projects");

            entity.HasIndex(e => e.IdManager, "fki_fk_user_in_projects_to_users");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdManager).HasColumnName("id_manager");
            entity.Property(e => e.IdProject).HasColumnName("id_project");
            entity.Property(e => e.IdRole).HasColumnName("id_role");

            entity.HasOne(d => d.User).WithMany(p => p.UserProjects)
                .HasForeignKey(d => d.IdManager)
                .HasConstraintName("fk_user_projects_to_users");

            entity.HasOne(d => d.Project).WithMany(p => p.UserProjects)
                .HasForeignKey(d => d.IdProject)
                .HasConstraintName("fk_user_projects_to_projects");

            entity.HasOne(d => d.Role).WithMany(p => p.UserProjects)
                .HasForeignKey(d => d.IdRole)
                .HasConstraintName("fk_user_projects_to_roles");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
