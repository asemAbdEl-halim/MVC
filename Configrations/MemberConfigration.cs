using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC.Entities;

namespace MVC.Configrations
{
    public class MemberConfigration : GymUserConfigrations<Member>, IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(X => X.CreatedDate)
                  .HasColumnName("JoinDate")
                  .HasDefaultValueSql("GETDATE()");

            base.Configure(builder);
        }
    }
}
