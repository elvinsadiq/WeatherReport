FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Directory.Build.props WeatherReport.sln ./
COPY Domain/Domain.csproj Domain/packages.lock.json Domain/
COPY Core/Core.csproj Core/packages.lock.json Core/
COPY Application/Application.csproj Application/packages.lock.json Application/
COPY Infrastructure/Infrastructure.csproj Infrastructure/packages.lock.json Infrastructure/
COPY WeatherReport/WeatherReport.csproj WeatherReport/packages.lock.json WeatherReport/
COPY WeatherReport.IntegrationTests/WeatherReport.IntegrationTests.csproj WeatherReport.IntegrationTests/packages.lock.json WeatherReport.IntegrationTests/
RUN dotnet restore WeatherReport.sln --locked-mode
COPY . .
RUN dotnet publish WeatherReport/WeatherReport.csproj -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "WeatherReport.dll"]
