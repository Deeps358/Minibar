FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["nuget.config", "."]
COPY [".editorconfig", "."]
COPY ["Directory.Packages.props", "."]

RUN dotnet nuget update source github \
    --store-password-in-clear-text \
    --configfile nuget.config


COPY ["Shared/", "Shared/"]
COPY ["AlcoholService/", "AlcoholService/"]

RUN dotnet restore "AlcoholService/src/AlcoholService.Web/AlcoholService.Web.csproj"

WORKDIR "/src/AlcoholService/src/AlcoholService.Web"

RUN dotnet publish "./AlcoholService.Web.csproj" \ 
    -c Release \ 
    -o /app/publish \ 
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 5185
ENTRYPOINT ["dotnet", "AlcoholService.Web.dll"]