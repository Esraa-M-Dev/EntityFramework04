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
    internal class AccountConfig : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder
               .HasKey(a => a.AccountNumber);

            builder
                .Property(a => a.AccountNumber)
                .HasMaxLength(20);

            builder
                .Property(a => a.CurrentBalance)
                .HasPrecision(18, 2);

            builder
                .Property(a => a.AccountType)
                .HasConversion<string>();

            builder
                .HasOne(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a => a.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
