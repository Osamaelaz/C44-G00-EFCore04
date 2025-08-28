using ITI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Configurations
{
    internal class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(D=>D.ID);
            builder.Property(D => D.Name).HasMaxLength(100);
            builder.HasIndex(D => D.Name).IsUnique();
            builder.Property(D => D.HiringDate).HasDefaultValueSql("GetDate()");
            builder.Property(D => D.HiringDate).HasDefaultValueSql("GetDate()").IsRequired();

        }
    }
}
