FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["src/BoilerplateBanHang.Web.Host/BoilerplateBanHang.Web.Host.csproj", "src/BoilerplateBanHang.Web.Host/"]
COPY ["src/BoilerplateBanHang.Web.Core/BoilerplateBanHang.Web.Core.csproj", "src/BoilerplateBanHang.Web.Core/"]
COPY ["src/BoilerplateBanHang.Application/BoilerplateBanHang.Application.csproj", "src/BoilerplateBanHang.Application/"]
COPY ["src/BoilerplateBanHang.Core/BoilerplateBanHang.Core.csproj", "src/BoilerplateBanHang.Core/"]
COPY ["src/BoilerplateBanHang.EntityFrameworkCore/BoilerplateBanHang.EntityFrameworkCore.csproj", "src/BoilerplateBanHang.EntityFrameworkCore/"]
WORKDIR "/src/src/BoilerplateBanHang.Web.Host"
RUN dotnet restore 

WORKDIR /src
COPY ["src/BoilerplateBanHang.Web.Host", "src/BoilerplateBanHang.Web.Host"]
COPY ["src/BoilerplateBanHang.Web.Core", "src/BoilerplateBanHang.Web.Core"]
COPY ["src/BoilerplateBanHang.Application", "src/BoilerplateBanHang.Application"]
COPY ["src/BoilerplateBanHang.Core", "src/BoilerplateBanHang.Core"]
COPY ["src/BoilerplateBanHang.EntityFrameworkCore", "src/BoilerplateBanHang.EntityFrameworkCore"]
WORKDIR "/src/src/BoilerplateBanHang.Web.Host"
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "BoilerplateBanHang.Web.Host.dll"]
