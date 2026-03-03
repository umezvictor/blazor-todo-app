using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared;

namespace MainWebApp;

internal sealed class TodoItemConfiguration : IEntityTypeConfiguration<TodoItem>
{
    public void Configure(EntityTypeBuilder<TodoItem> builder)
    {
        builder.HasKey(x => x.TodoItemId);

        //builder.HasOne(x => x.User).WithMany(u => u.Todos).HasForeignKey(x => x.UserId);
    }
}

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        //define the key

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Token).HasMaxLength(200);

        //index
        builder.HasIndex(x => x.Token).IsUnique();

        //user
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
    }
}