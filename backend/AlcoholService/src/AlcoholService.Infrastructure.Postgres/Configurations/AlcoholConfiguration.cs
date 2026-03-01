using AlcoholService.Entities;
using AlcoholService.Entities.ValueObjects.Alcohols;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlcoholService.Infrastructure.Postgres.Configurations
{
    public class AlcoholConfiguration : IEntityTypeConfiguration<Alcohol>
    {
        public void Configure(EntityTypeBuilder<Alcohol> builder)
        {
            builder.ToTable("alcohols");

            builder.HasKey(a => a.Id).HasName("pk_alcohols");

            builder.Property(a => a.Id)
                .HasConversion(a => a.Value, id => AlcoId.GetCurrent(id))
                .HasColumnName("id");

            builder.OwnsOne(a => a.Name, nb =>
            {
                nb.Property(n => n.Value)
                    .IsRequired()
                    .HasMaxLength(LengthConsts.LENGTH_100)
                    .HasColumnName("name");

                nb.HasIndex(a => new { a.Value })
                    .IsUnique();
            });

            builder.OwnsOne(a => a.ABV, ab =>
            {
                ab.Property(n => n.Value)
                    .IsRequired()
                    .HasColumnName("abv");
            });

            builder.OwnsOne(a => a.Info, ib =>
            {
                ib.ToJson("info");

                ib.Property(i => i.Brand)
                    .IsRequired()
                    .HasMaxLength(LengthConsts.LENGTH_50)
                    .HasJsonPropertyName("brand");

                ib.Property(i => i.Country_Origin)
                    .IsRequired(false)
                    .HasMaxLength(LengthConsts.LENGTH_50)
                    .HasJsonPropertyName("country_origin");

                ib.Property(i => i.Country_Spill)
                    .IsRequired(false)
                    .HasMaxLength(LengthConsts.LENGTH_50)
                    .HasJsonPropertyName("country_spill");

                ib.Property(i => i.Price)
                    .IsRequired(false)
                    .HasJsonPropertyName("price");
            });

            builder.Navigation(a => a.Parent).IsRequired(false);
            builder.HasIndex(a => a.ParentId);

            builder.Property(a => a.ParentId)
                .IsRequired(false)
                .HasColumnName("parent_id");

            builder
                .HasOne(a => a.Parent)
                .WithMany(a => a.Childrens)
                .HasForeignKey(a => a.ParentId)
                .OnDelete(DeleteBehavior.Restrict); // родителя с детьми не удалить

            builder.Property(a => a.IsActive)
                .IsRequired()
                .HasColumnName("is_active");

            builder.Property(a => a.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.Property(a => a.UpdatedAt)
                .IsRequired()
                .HasColumnName("updated_at");

            builder.HasMany(a => a.Groups)
                .WithOne()
                .HasForeignKey(a => a.AlcoId);
        }
    }
}