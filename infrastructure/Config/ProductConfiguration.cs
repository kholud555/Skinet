using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Infrastructure.Config
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Price).HasColumnType("decimal(18,2)");
            builder.Property(p => p.QuantityInStock).HasColumnType("int");
            builder.Property(p => p.Name).HasMaxLength(150);
            builder.Property(p => p.Description).HasMaxLength(250);
            builder.Property(p => p.Type).HasMaxLength(150);
            builder.Property(p => p.Brand).HasMaxLength(150);
        }
    }


}
