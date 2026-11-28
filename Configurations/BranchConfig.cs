using EFCoreAssignment04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment04.Configurations
{
    public class BranchConfig : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder .HasKey(b => b.Code);

            builder.Property(b => b.Code)
                .HasMaxLength(10);

            builder.Property(b => b.Name)
                 .IsRequired()
                 .HasMaxLength(100);


            builder.HasData(
                new Branch
                {
                    Code = "CAI-01",
                    Name = "Cairo Main Branch",
                    Address = "Cairo, Egypt",
                    PhoneNumber = "0223456789"
                });

        }
    }
}
