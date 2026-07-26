FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PRN232.Lab1.IdentityService/PRN232.Lab1.IdentityService.csproj", "PRN232.Lab1.IdentityService/"]
RUN dotnet restore "PRN232.Lab1.IdentityService/PRN232.Lab1.IdentityService.csproj"
COPY . .
WORKDIR "/src/PRN232.Lab1.IdentityService"
RUN dotnet build "PRN232.Lab1.IdentityService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PRN232.Lab1.IdentityService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PRN232.Lab1.IdentityService.dll"]
