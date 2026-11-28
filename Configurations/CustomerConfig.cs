using EFCoreAssignment04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace EntityFramework04.Configurations
{
    public class CustomerConfig : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
           builder
              .HasKey(c => c.Id);

           builder
                .Property(c => c.FullName)
                .IsRequired()
                .HasMaxLength(100);

           builder
                .Property(c => c.NationalId)
                .IsRequired()
                .HasMaxLength(14);

           builder
                .HasIndex(c => c.NationalId)
                .IsUnique();

           builder
                .Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(100);

           builder
                .Property(c => c.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

           builder
                .Property(c => c.CustomerType)
                .HasConversion<string>();
        }
    }
}
