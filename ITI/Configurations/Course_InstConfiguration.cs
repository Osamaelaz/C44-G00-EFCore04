using ITI.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Configurations
{
    internal class Course_InstConfiguration : IEntityTypeConfiguration<Course_Inst>
    {
        public void Configure(EntityTypeBuilder<Course_Inst> builder)
        {
           

            builder.HasOne(CI => CI.Instructors).WithMany(I => I.Course_Insts).HasForeignKey(CI => CI.Ins_ID).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(CI => CI.Courses).WithMany(I => I.Course_Insts).HasForeignKey(CI => CI.Crs_ID).OnDelete(DeleteBehavior.NoAction);

            builder.HasKey(CI => new { CI.Ins_ID, CI.Crs_ID });

        }
    }
}
