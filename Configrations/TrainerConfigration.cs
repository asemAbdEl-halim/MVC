using Microsoft.EntityFrameworkCore;
using MVC.Entities;

namespace MVC.Configrations
{
    public class TrainerConfigration : GymUserConfigrations<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(X => X.CreatedDate)
                  .HasColumnName("JoinDate")
                  .HasDefaultValueSql("GETDATE()");

            base.Configure(builder);
        }
    }
}
