using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Obyv.Models;

public partial class ObyvContext : DbContext
{
    public ObyvContext()
    {
    }

    public ObyvContext(DbContextOptions<ObyvContext> options)
        : base(options)
    {
    }

    public virtual DbSet<EdinicIzmereniya> EdinicIzmereniyas { get; set; }

    public virtual DbSet<KategoriyaTovara> KategoriyaTovaras { get; set; }

    public virtual DbSet<Postavshik> Postavshiks { get; set; }

    public virtual DbSet<Proizvoditel> Proizvoditels { get; set; }

    public virtual DbSet<PunktVidachi> PunktVidachis { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SostavZakaza> SostavZakazas { get; set; }

    public virtual DbSet<StatusZakaza> StatusZakazas { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Zakaz> Zakazs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=ECHIPSCOMPUTER\\SQLEXPRESS;Database=Obyv;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EdinicIzmereniya>(entity =>
        {
            entity.ToTable("EdinicIzmereniya");
        });

        modelBuilder.Entity<KategoriyaTovara>(entity =>
        {
            entity.ToTable("KategoriyaTovara");
        });

        modelBuilder.Entity<Postavshik>(entity =>
        {
            entity.ToTable("Postavshik");
        });

        modelBuilder.Entity<Proizvoditel>(entity =>
        {
            entity.ToTable("Proizvoditel");

            entity.Property(e => e.Proizvoditel1).HasColumnName("Proizvoditel");
        });

        modelBuilder.Entity<PunktVidachi>(entity =>
        {
            entity.ToTable("PunktVidachi");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Role");
        });

        modelBuilder.Entity<SostavZakaza>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SostavZakaza");

            entity.Property(e => e.ArticulTovara).HasMaxLength(50);

            entity.HasOne(d => d.ArticulTovaraNavigation).WithMany()
                .HasForeignKey(d => d.ArticulTovara)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SostavZakaza_Tovar");

            entity.HasOne(d => d.NomerZakazaNavigation).WithMany()
                .HasForeignKey(d => d.NomerZakaza)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SostavZakaza_Zakaz");
        });

        modelBuilder.Entity<StatusZakaza>(entity =>
        {
            entity.ToTable("StatusZakaza");
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.ArticulTovara);

            entity.ToTable("Tovar");

            entity.Property(e => e.ArticulTovara).HasMaxLength(50);

            entity.HasOne(d => d.IdEdinicaIzmereniyaNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.IdEdinicaIzmereniya)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tovar_EdinicIzmereniya");

            entity.HasOne(d => d.IdKategoriyaNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.IdKategoriya)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tovar_KategoriyaTovara");

            entity.HasOne(d => d.IdPostavshikNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.IdPostavshik)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tovar_Postavshik");

            entity.HasOne(d => d.IdProizvoditelNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.IdProizvoditel)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tovar_Proizvoditel");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.Fio).HasColumnName("FIO");

            entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Role");
        });

        modelBuilder.Entity<Zakaz>(entity =>
        {
            entity.HasKey(e => e.NomerZakaza);

            entity.ToTable("Zakaz");

            entity.Property(e => e.DataDostavki).HasColumnType("datetime");
            entity.Property(e => e.DataZakaza).HasColumnType("datetime");

            entity.HasOne(d => d.IdAdressPunktaNavigation).WithMany(p => p.Zakazs)
                .HasForeignKey(d => d.IdAdressPunkta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Zakaz_PunktVidachi");

            entity.HasOne(d => d.IdStatusNavigation).WithMany(p => p.Zakazs)
                .HasForeignKey(d => d.IdStatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Zakaz_StatusZakaza");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
