using MVC.Entities;

namespace MVC.Configrations
{
    public class MembershipConfigration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(E => E.Id);

            builder.Property(X => X.CreatedDate)
                .HasDefaultValueSql("GETDATE()");


        }
    }
}
