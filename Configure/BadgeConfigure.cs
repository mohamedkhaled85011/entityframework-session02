using EFCore02.Modles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore02.Configure
{
    internal class BadgeConfigure : IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> b)
        {
            b.HasOne(b => b.Attendee)
                .WithOne(a => a.Badge)
                .HasForeignKey<Badge>(b => b.AttId);
        }
    }
}
