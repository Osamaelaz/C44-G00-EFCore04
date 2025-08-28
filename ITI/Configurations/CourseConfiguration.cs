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
    internal class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(C => C.ID);
            builder.Property(C => C.Name).HasMaxLength(100);
            builder.HasIndex(C => C.Name).IsUnique();
            builder.Property(C => C.Description).HasMaxLength(255);

            builder.HasOne(C => C.CourseTopic).WithMany(T => T.Courses).HasForeignKey(C => C.Top_ID).OnDelete(DeleteBehavior.NoAction);

        }
    }
}
