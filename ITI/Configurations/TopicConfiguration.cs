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
    internal class TopicConfiguration : IEntityTypeConfiguration<Topic>
    {
        public void Configure(EntityTypeBuilder<Topic> builder)
        {
            builder.HasKey(T=>T.ID);
            builder.Property(T => T.Name).HasMaxLength(100);
            builder.Property(T => T.Name).HasMaxLength(100).IsRequired();
            builder.HasIndex(T => T.Name).IsUnique();
        }
    }
}
