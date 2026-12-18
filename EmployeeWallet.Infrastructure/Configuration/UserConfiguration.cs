using EmployeeWallet.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeWallet.Infrastructure.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
	public void Configure(EntityTypeBuilder<User> builder)
	{
		builder.ToTable("Users");

		builder.HasKey(user => user.UserId);

		builder.Property(user => user.UserId)
			.ValueGeneratedOnAdd();

		builder.Property(user => user.FullName)
			.IsRequired()
			.HasMaxLength(200);

		builder.Property(user => user.Email)
			.IsRequired()
			.HasMaxLength(256);

		builder.HasIndex(user => user.Email)
			.IsUnique();

		builder.Property(user => user.PasswordHash)
			.IsRequired()
			.HasMaxLength(500);

		builder.Property(user => user.Role)
			.IsRequired();

		builder.Property(user => user.IsActive)
			.IsRequired();
	}
}
