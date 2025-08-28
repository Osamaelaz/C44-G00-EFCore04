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
    internal class Stud_CourseConfiguration : IEntityTypeConfiguration<Stud_Course>
    {
        public void Configure(EntityTypeBuilder<Stud_Course> builder)
        {
            builder.HasKey(SC => new { SC.Stud_ID, SC.Course_ID });

            builder.HasOne(SC => SC.Students).WithMany(S => S.Stud_Courses).HasForeignKey(SC => SC.Stud_ID).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(SC => SC.Courses).WithMany(S => S.Stud_Courses).HasForeignKey(SC => SC.Course_ID).OnDelete(DeleteBehavior.NoAction);
            builder.HasKey(SC => new { SC.Stud_ID, SC.Course_ID });
        }
    }
}
