using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace PRIMA_RuleEngine.Models
{
    public partial class PRIMARuleEngineDBContext : DbContext
    {
        public PRIMARuleEngineDBContext()
        {
        }

        public PRIMARuleEngineDBContext(DbContextOptions<PRIMARuleEngineDBContext> options)
            : base(options)
        {
        }

        public virtual DbSet<PRIMA_Field_Master> PRIMA_Field_Masters { get; set; } = null!;
        public virtual DbSet<PRIMA_RuleCondition> PRIMA_RuleConditions { get; set; } = null!;
        public virtual DbSet<PRIMA_RuleResult> PRIMA_RuleResults { get; set; } = null!;
        public virtual DbSet<PRIMA_Rule_Master> PRIMA_Rule_Masters { get; set; } = null!;
        public virtual DbSet<PRIMA_UseCase_Input> PRIMA_UseCase_Inputs { get; set; } = null!;
        public virtual DbSet<PRIMA_UseCase_Master> PRIMA_UseCase_Masters { get; set; } = null!;
        public virtual DbSet<PRIMA_UseCase_Output> PRIMA_UseCase_Outputs { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=iom-prima-server-poc.database.windows.net;Database=IOM_POC;User Id=iom-prima-sql-admin;Password=Test@123456;MultipleActiveResultSets=true;TrustServerCertificate=True;Encrypt=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PRIMA_Field_Master>(entity =>
            {
                entity.HasKey(e => e.FM_FieldId)
                    .HasName("PK__PRIMA_Fi__8E33BD400ED036D2");

                entity.ToTable("PRIMA_Field_Master");

                entity.Property(e => e.FM_CreatedOn)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FM_DataType)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.FM_FieldName)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.FM_IsActive).HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<PRIMA_RuleCondition>(entity =>
            {
                entity.HasKey(e => e.RC_RuleConditionId)
                    .HasName("PK__PRIMA_Ru__CD6802A5BAA55D2F");

                entity.ToTable("PRIMA_RuleCondition");

                entity.Property(e => e.RC_CreatedOn)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.RC_IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.RC_Operator)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.RC_RuleConditionValue)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.FM_Field)
                    .WithMany(p => p.PRIMA_RuleConditions)
                    .HasForeignKey(d => d.FM_FieldId)
                    .HasConstraintName("FK__PRIMA_Rul__FM_Fi__46E78A0C");

                entity.HasOne(d => d.RM_Rule)
                    .WithMany(p => p.PRIMA_RuleConditions)
                    .HasForeignKey(d => d.RM_RuleId)
                    .HasConstraintName("FK__PRIMA_Rul__RM_Ru__45F365D3");

                entity.HasOne(d => d.UCM_UseCase)
                    .WithMany()
                    .HasForeignKey(d => d.UCM_UseCaseId);
            });

            modelBuilder.Entity<PRIMA_RuleResult>(entity =>
            {
                entity.HasKey(e => e.RR_RuleResultId)
                    .HasName("PK__PRIMA_Ru__868EDC02F868F8AA");

                entity.ToTable("PRIMA_RuleResult");

                entity.Property(e => e.RR_ResultValue)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.RM_Rule)
                    .WithMany(p => p.PRIMA_RuleResults)
                    .HasForeignKey(d => d.RM_RuleId);

                entity.HasOne(d => d.UCO_Output)
                    .WithMany(p => p.PRIMA_RuleResults)
                    .HasForeignKey(d => d.UCO_Id);
            });

            modelBuilder.Entity<PRIMA_Rule_Master>(entity =>
            {
                entity.HasKey(e => e.RM_RuleId)
                    .HasName("PK__PRIMA_Ru__296F710C8AA4005D");

                entity.ToTable("PRIMA_Rule_Master");

                entity.Property(e => e.RM_CreatedOn)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.RM_Description)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RM_IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.RM_RuleName)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.UCM_UseCase)
                    .WithMany(p => p.PRIMA_Rule_Masters)
                    .HasForeignKey(d => d.UCM_UseCaseId)
                    .HasConstraintName("FK__PRIMA_Rul__RM_Is__3D5E1FD2");
            });

            modelBuilder.Entity<PRIMA_UseCase_Input>(entity =>
            {
                entity.HasKey(e => e.UCI_Id)
                    .HasName("PK__PRIMA_Us__1B88A98782A55B3B");

                entity.ToTable("PRIMA_UseCase_Input");

                entity.HasOne(d => d.FM_Field)
                    .WithMany(p => p.PRIMA_UseCase_Inputs)
                    .HasForeignKey(d => d.FM_FieldId)
                    .HasConstraintName("FK__PRIMA_Use__FM_Fi__5EBF139D");

                entity.HasOne(d => d.UCM_UseCase)
                    .WithMany(p => p.PRIMA_UseCase_Inputs)
                    .HasForeignKey(d => d.UCM_UseCaseId)
                    .HasConstraintName("FK__PRIMA_Use__UCM_U__5DCAEF64");
            });

            modelBuilder.Entity<PRIMA_UseCase_Master>(entity =>
            {
                entity.HasKey(e => e.UCM_UseCaseId)
                    .HasName("PK__PRIMA_Us__BCDBF6043393FAB2");

                entity.ToTable("PRIMA_UseCase_Master");

                entity.Property(e => e.UCM_CreatedOn)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.UCM_Description)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.UCM_IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.UCM_UseCaseCode)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<PRIMA_UseCase_Output>(entity =>
            {
                entity.HasKey(e => e.UCO_Id);

                entity.ToTable("PRIMA_UseCase_Output");

                entity.Property(e => e.UCO_ResultKey)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.UCM_UseCase)
                    .WithMany(p => p.PRIMA_UseCase_Outputs)
                    .HasForeignKey(d => d.UCM_UseCaseId);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
