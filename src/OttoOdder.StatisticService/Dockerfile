FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/OttoOdder.StatisticService/OttoOdder.StatisticService.csproj src/OttoOdder.StatisticService/
RUN dotnet restore src/OttoOdder.StatisticService/OttoOdder.StatisticService.csproj

COPY src/OttoOdder.StatisticService/ src/OttoOdder.StatisticService/

RUN dotnet publish src/OttoOdder.StatisticService/OttoOdder.StatisticService.csproj \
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

ENTRYPOINT ["dotnet", "OttoOdder.StatisticService.dll"]