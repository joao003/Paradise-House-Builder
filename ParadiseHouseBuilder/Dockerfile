FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["ParadiseHouseBuilder/ParadiseHouseBuilder.csproj", "ParadiseHouseBuilder/"]
RUN dotnet restore "./ParadiseHouseBuilder/ParadiseHouseBuilder.csproj"

COPY . .
WORKDIR "/src/ParadiseHouseBuilder"
RUN dotnet publish "./ParadiseHouseBuilder.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ParadiseHouseBuilder.dll"]