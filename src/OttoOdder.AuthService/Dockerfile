FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/OttoOdder.AuthService/OttoOdder.AuthService.csproj src/OttoOdder.AuthService/
RUN dotnet restore src/OttoOdder.AuthService/OttoOdder.AuthService.csproj

COPY src/OttoOdder.AuthService/ src/OttoOdder.AuthService/

RUN dotnet publish src/OttoOdder.AuthService/OttoOdder.AuthService.csproj \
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

ENTRYPOINT ["dotnet", "OttoOdder.AuthService.dll"]