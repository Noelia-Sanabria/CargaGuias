using System;
using System.Collections.Generic;
using CargaGuias.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CargaGuias.Data.EF;

public partial class CargaGuiasContext : DbContext
{
    public CargaGuiasContext(DbContextOptions<CargaGuiasContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Configuracion> Configuracions { get; set; }

    public virtual DbSet<Destinatario> Destinatarios { get; set; }

    public virtual DbSet<Documento> Documentos { get; set; }

    public virtual DbSet<Tramite> Tramites { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Configuracion>(entity =>
        {
            entity.HasKey(e => e.IdConfiguracion).HasName("PRIMARY");

            entity.ToTable("Configuracion");

            entity.Property(e => e.IdConfiguracion).HasColumnName("id_configuracion");
            entity.Property(e => e.ContrasenaDgr)
                .HasMaxLength(255)
                .HasColumnName("contrasena_dgr");
            entity.Property(e => e.UsuarioDgr)
                .HasMaxLength(50)
                .HasColumnName("usuario_dgr");
        });

        modelBuilder.Entity<Destinatario>(entity =>
        {
            entity.HasKey(e => e.IdDestinatario).HasName("PRIMARY");

            entity.ToTable("Destinatario");

            entity.Property(e => e.IdDestinatario).HasColumnName("id_destinatario");
            entity.Property(e => e.Activo).HasColumnName("activo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
            entity.Property(e => e.NumeroWhatsapp)
                .HasMaxLength(50)
                .HasColumnName("numero_whatsapp");
        });

        modelBuilder.Entity<Documento>(entity =>
        {
            entity.HasKey(e => e.IdDocumento).HasName("PRIMARY");

            entity.ToTable("Documento");

            entity.HasIndex(e => e.IdTramite, "fk_documento_tramite");

            entity.Property(e => e.IdDocumento).HasColumnName("id_documento");
            entity.Property(e => e.IdTramite).HasColumnName("id_tramite");
            entity.Property(e => e.NombreArchivo)
                .HasMaxLength(255)
                .HasColumnName("nombre_archivo");
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(50)
                .HasColumnName("tipo_documento");
            entity.Property(e => e.UbicacionArchivo)
                .HasMaxLength(255)
                .HasColumnName("ubicacion_archivo");

            entity.HasOne(d => d.IdTramiteNavigation).WithMany(p => p.Documentos)
                .HasForeignKey(d => d.IdTramite)
                .HasConstraintName("fk_documento_tramite");
        });

        modelBuilder.Entity<Tramite>(entity =>
        {
            entity.HasKey(e => e.IdTramite).HasName("PRIMARY");

            entity.ToTable("Tramite");

            entity.HasIndex(e => e.IdUsuario, "fk_tramite_usuario");

            entity.HasIndex(e => e.NumeroCartaPorte, "numero_carta_porte").IsUnique();

            entity.Property(e => e.IdTramite).HasColumnName("id_tramite");
            entity.Property(e => e.AnioFiscal).HasColumnName("anio_fiscal");
            entity.Property(e => e.FechaFinalizacion)
                .HasColumnType("date")
                .HasColumnName("fecha_finalizacion");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.NumeroCartaPorte)
                .HasMaxLength(50)
                .HasColumnName("numero_carta_porte");
            entity.Property(e => e.NumeroTramiteDgr)
                .HasMaxLength(50)
                .HasColumnName("numero_tramite_dgr");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Tramites)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tramite_usuario");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity.ToTable("Usuario");

            entity.HasIndex(e => e.NombreUsuario, "nombre_usuario").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Contrasena)
                .HasMaxLength(255)
                .HasColumnName("contrasena");
            entity.Property(e => e.NombreUsuario)
                .HasMaxLength(50)
                .HasColumnName("nombre_usuario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
