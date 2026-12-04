using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veterinaria.Domain.Entities;

namespace Veterinaria.Infrastructure.Data.Configurations;

public class MascotaConfiguration : IEntityTypeConfiguration<Mascota>
{
    public void Configure(EntityTypeBuilder<Mascota> b)
    {
        b.ToTable("mascotas");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        b.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(60).IsRequired();
        b.Property(x => x.Especie).HasColumnName("especie").HasMaxLength(40).IsRequired();
        b.Property(x => x.Raza).HasColumnName("raza").HasMaxLength(60);
        b.Property(x => x.FechaNacimiento).HasColumnName("fecha_nacimiento");
        b.Property(x => x.Peso).HasColumnName("peso").HasPrecision(5, 2);
        b.Property(x => x.Activa).HasColumnName("activa");
    }
}