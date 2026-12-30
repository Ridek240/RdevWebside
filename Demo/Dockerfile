FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Demo/ Demo/
COPY Main/Services/Ui.cs Main/Services/
COPY Main/Pages/Shared/_Header.cshtml Main/Pages/Shared/
RUN dotnet publish Demo/Demo.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Demo.dll"]
