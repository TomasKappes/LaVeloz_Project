FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/LaVeloz.Domain/LaVeloz.Domain.csproj src/LaVeloz.Domain/
COPY src/LaVeloz.Application/LaVeloz.Application.csproj src/LaVeloz.Application/
COPY src/LaVeloz.Infrastructure/LaVeloz.Infrastructure.csproj src/LaVeloz.Infrastructure/
COPY src/LaVeloz.Web/LaVeloz.Web.csproj src/LaVeloz.Web/
RUN dotnet restore src/LaVeloz.Web/LaVeloz.Web.csproj

COPY src/ src/
RUN dotnet publish src/LaVeloz.Web/LaVeloz.Web.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# curl: healthcheck; fontconfig + DejaVu: fuentes para el PDF de QuestPDF/SkiaSharp.
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl libfontconfig1 fonts-dejavu-core \
    && rm -rf /var/lib/apt/lists/*

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "LaVeloz.Web.dll"]
