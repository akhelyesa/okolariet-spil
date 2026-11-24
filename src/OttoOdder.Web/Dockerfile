FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/OttoOdder.Web/OttoOdder.Web.csproj src/OttoOdder.Web/
RUN dotnet restore src/OttoOdder.Web/OttoOdder.Web.csproj

COPY src/OttoOdder.Web/ src/OttoOdder.Web/

RUN dotnet publish src/OttoOdder.Web/OttoOdder.Web.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

USER app

ENTRYPOINT ["dotnet", "OttoOdder.Web.dll"]