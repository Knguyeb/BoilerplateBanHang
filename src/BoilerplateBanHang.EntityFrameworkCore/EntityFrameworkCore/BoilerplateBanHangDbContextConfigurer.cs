using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace BoilerplateBanHang.EntityFrameworkCore
{
    public static class BoilerplateBanHangDbContextConfigurer
    {
        public static void Configure(DbContextOptionsBuilder<BoilerplateBanHangDbContext> builder, string connectionString)
        {
            // Bắt buộc phải là UseNpgsql
            builder.UseNpgsql(connectionString);
        }

        public static void Configure(DbContextOptionsBuilder<BoilerplateBanHangDbContext> builder, DbConnection connection)
        {
            // Bắt buộc phải là UseNpgsql
            builder.UseNpgsql(connection);
        }
    }
}