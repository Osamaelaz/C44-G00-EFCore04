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
    internal class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(I => I.ID);
            builder.Property(I => I.Name).HasMaxLength(100);
            builder.Property(I => I.Salary).HasColumnType("decimal(10,2)");
            builder.Property(I => I.Address).HasMaxLength(150);
            builder.Property(I => I.HoursRateBouns).HasColumnType("decimal(10,2)").HasDefaultValue(0);
            builder.Property(I => I.Dept_Id);

            builder.HasOne(E => E.DepartmentInstructor).WithMany(D => D.Instructors).HasForeignKey(E => E.Dept_Id).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(E => E.DepartmentManager).WithOne(I => I.Manager).HasForeignKey<Department>(D => D.Ins_Id).OnDelete(DeleteBehavior.NoAction).IsRequired(false);
        }
    }
}
