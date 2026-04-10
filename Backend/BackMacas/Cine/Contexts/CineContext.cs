using System;
using System.Collections.Generic;
using Cine.Models;
using Microsoft.EntityFrameworkCore;

namespace Cine.Contexts;

public partial class CineContext : DbContext
{
    public CineContext()
    {
    }

    public CineContext(DbContextOptions<CineContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Pelicula> Peliculas { get; set; }

    public virtual DbSet<pelicula_salacine> pelicula_salacines { get; set; }

    public virtual DbSet<sala_cine> sala_cines { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=MACAS;Database=cine;User ID=sa;Password=sa;Trusted_Connection=False;MultipleActiveResultSets=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pelicula>(entity =>
        {
            entity.HasKey(e => e.id_pelicula).HasName("PK__Pelicula__B5017F4D47E3356C");

            entity.ToTable("Pelicula");

            entity.Property(e => e.estado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("activa");
            entity.Property(e => e.nombre)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<pelicula_salacine>(entity =>
        {
            entity.HasKey(e => e.id_pelisala).HasName("PK__pelicula__3B7A791E2B690F6C");

            entity.ToTable("pelicula_salacine");

            entity.HasOne(d => d.id_peliculaNavigation).WithMany(p => p.pelicula_salacines)
                .HasForeignKey(d => d.id_pelicula)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_pelicula_salacine_pelicula");

            entity.HasOne(d => d.id_salacineNavigation).WithMany(p => p.pelicula_salacines)
                .HasForeignKey(d => d.id_salacine)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_pelicula_salacine_sala");
        });

        modelBuilder.Entity<sala_cine>(entity =>
        {
            entity.HasKey(e => e.id_sala).HasName("PK__sala_cin__D18B015BDAB87EFD");

            entity.ToTable("sala_cine");

            entity.Property(e => e.estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("activa");
            entity.Property(e => e.nombre)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
