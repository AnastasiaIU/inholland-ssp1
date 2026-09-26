FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/InhollandSSP1.Application/InhollandSSP1.Application.csproj src/InhollandSSP1.Application/
COPY src/InhollandSSP1.Infrastructure/InhollandSSP1.Infrastructure.csproj src/InhollandSSP1.Infrastructure/
COPY src/InhollandSSP1.Api/InhollandSSP1.Api.csproj src/InhollandSSP1.Api/

RUN dotnet restore src/InhollandSSP1.Api/InhollandSSP1.Api.csproj

COPY src/ src/

RUN dotnet publish src/InhollandSSP1.Api/InhollandSSP1.Api.csproj --configuration Release --output /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "InhollandSSP1.Api.dll"]
