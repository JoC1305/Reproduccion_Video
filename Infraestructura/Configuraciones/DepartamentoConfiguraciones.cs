namespace Infraestructura.Configuraciones;
using Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class DepartamentoConfiguraciones : IEntityTypeConfiguration<Departamento>
{
    public void Configure(EntityTypeBuilder<Departamento> builder){
        builder.ToTable("Departamentos");
        builder.HasKey(d => d.Id);
        builder
            .Property(d => d.Nombre)
            .HasConversion(n => n.Valor, s => new Nombre(s))
            .HasColumnName("Nombre")
            .HasMaxLength(100)
            .IsRequired();
        // builder.OwnsOne(d => d.Precio, p =>
        // {
        //     p.Property(p => p.Valor)
        //     .HasConversion(v => v, d => new Dinero(d, Moneda.USD))
        //         .HasColumnName("PrecioValor")
        //         .HasColumnType("decimal(18,2)")
        //         .IsRequired();
        //     p.Property(dp => dp.Moneda.Codigo)
        //         .HasConversion(m => m.Codigo, s => new Moneda(s))
        //         .HasColumnName("PrecioMoneda")
        //         .HasMaxLength(3)
        //         .IsRequired();
        // });
    }
}
