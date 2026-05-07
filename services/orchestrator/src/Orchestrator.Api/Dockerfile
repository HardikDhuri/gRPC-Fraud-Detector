FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

COPY services/orchestrator/src/Orchestrator.Api ./Orchestrator.Api
COPY proto ./proto

WORKDIR /src/Orchestrator.Api

RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 5000

ENV ASPNETCORE_URLS=http://+:5000

CMD ["dotnet", "Orchestrator.Api.dll"]