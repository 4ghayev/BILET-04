using BILET_04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BILET_04.Configuration
{
    public class DesignationEmployee : IEntityTypeConfiguration<Designation>
    {
        public void Configure(EntityTypeBuilder<Designation> builder)
        {

            

            builder.HasKey(d => d.Id);

            builder.Property(d => d.Name).IsRequired().HasMaxLength(50);

            builder.HasIndex(d => d.Name).IsUnique();

            builder.HasMany(d => d.Employees).WithOne(e => e.Designation).HasForeignKey(e => e.DesignationId).HasPrincipalKey(x=>x.Id).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
