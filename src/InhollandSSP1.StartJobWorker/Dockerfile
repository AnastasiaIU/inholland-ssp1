FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/InhollandSSP1.Application/InhollandSSP1.Application.csproj src/InhollandSSP1.Application/
COPY src/InhollandSSP1.Infrastructure/InhollandSSP1.Infrastructure.csproj src/InhollandSSP1.Infrastructure/
COPY src/InhollandSSP1.StartJobWorker/InhollandSSP1.StartJobWorker.csproj src/InhollandSSP1.StartJobWorker/

RUN dotnet restore src/InhollandSSP1.StartJobWorker/InhollandSSP1.StartJobWorker.csproj

COPY src/ src/

RUN dotnet publish src/InhollandSSP1.StartJobWorker/InhollandSSP1.StartJobWorker.csproj --configuration Release --output /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "InhollandSSP1.StartJobWorker.dll"]
