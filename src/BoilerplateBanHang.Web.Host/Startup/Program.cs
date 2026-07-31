using Abp.AspNetCore.Dependency;
using Abp.Dependency;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using System;

namespace BoilerplateBanHang.Web.Host.Startup
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // 1. BẮT BUỘC ĐỂ Ở DÒNG ĐẦU TIÊN: Bật chế độ tương thích thời gian cho PostgreSQL trước khi app khởi chạy
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            // 2. CHỈ GỌI 1 LẦN: Chạy ứng dụng sau khi đã cấu hình xong
            CreateHostBuilder(args).Build().Run();
        }

        internal static IHostBuilder CreateHostBuilder(string[] args) =>
            Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                })
                .UseCastleWindsor(IocManager.Instance.IocContainer);
    }
}