FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/InhollandSSP1.Application/InhollandSSP1.Application.csproj src/InhollandSSP1.Application/
COPY src/InhollandSSP1.Infrastructure/InhollandSSP1.Infrastructure.csproj src/InhollandSSP1.Infrastructure/
COPY src/InhollandSSP1.ImageWorker/InhollandSSP1.ImageWorker.csproj src/InhollandSSP1.ImageWorker/

RUN dotnet restore src/InhollandSSP1.ImageWorker/InhollandSSP1.ImageWorker.csproj

COPY src/ src/

RUN dotnet publish src/InhollandSSP1.ImageWorker/InhollandSSP1.ImageWorker.csproj --configuration Release --output /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final

RUN apt-get update \
    && apt-get install -y --no-install-recommends fonts-dejavu-core \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "InhollandSSP1.ImageWorker.dll"]
