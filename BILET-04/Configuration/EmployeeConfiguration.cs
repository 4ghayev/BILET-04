using BILET_04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BILET_04.Configuration
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(e => e.FullName).IsRequired().HasMaxLength(100);

            builder.Property(e => e.ImageUrl).IsRequired().HasMaxLength(255);
            //DesugnationId foreign ket References Desd(Id)
            builder.HasOne(e => e.Designation).WithMany(d => d.Employees).HasForeignKey(e => e.DesignationId).HasPrincipalKey(x=>x.Id).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
