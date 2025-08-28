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
    internal class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(S => S.ID);
            builder.Property(S => S.FName).HasMaxLength(50);
            builder.Property(S => S.LName).HasMaxLength(50);
            builder.Property(S => S.Address).HasMaxLength(150);

            builder.HasOne(E => E.DepartmentStudent).WithMany(D => D.Students).HasForeignKey(E => E.Dept_Id).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
