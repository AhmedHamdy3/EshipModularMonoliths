using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ordering.Data.Configurations
{
    public class InboxMessageConfiguration : IEntityTypeConfiguration<InboxMessage>
    {
        public void Configure(EntityTypeBuilder<InboxMessage> builder)
        {
            builder.ToTable("InboxMessages");
            builder.HasKey(message => new { message.MessageId, message.Consumer });
            builder.Property(message => message.MessageId).ValueGeneratedNever();
            builder.Property(message => message.Consumer).HasMaxLength(200);
        }
    }
}
