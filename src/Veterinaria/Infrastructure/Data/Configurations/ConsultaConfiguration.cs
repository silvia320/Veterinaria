using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veterinaria.Domain.Entities;

namespace Veterinaria.Infrastructure.Data.Configurations;

public class ConsultaConfiguration : IEntityTypeConfiguration<Consulta>
{
    public void Configure(EntityTypeBuilder<Consulta> b)
    {
        b.ToTable("consultas");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        b.Property(x => x.MascotaId).HasColumnName("mascota_id");
        b.Property(x => x.Fecha).HasColumnName("fecha").HasColumnType("timestamp without time zone").HasDefaultValueSql("now()");
        b.Property(x => x.Veterinario).HasColumnName("veterinario").HasMaxLength(100).IsRequired();
        b.Property(x => x.Diagnostico).HasColumnName("diagnostico").IsRequired();
        b.Property(x => x.Tratamiento).HasColumnName("tratamiento");
        b.Property(x => x.Costo).HasColumnName("costo").HasPrecision(8, 2).HasDefaultValueSql("0");
        b.HasOne(x => x.Mascota).WithMany().HasForeignKey(x => x.MascotaId).OnDelete(DeleteBehavior.Cascade);
    }
}