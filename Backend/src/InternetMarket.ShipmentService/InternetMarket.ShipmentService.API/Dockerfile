FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Backend/src/InternetMarket.ShipmentService/InternetMarket.ShipmentService.API/InternetMarket.ShipmentService.API.csproj", "Backend/src/InternetMarket.ShipmentService/InternetMarket.ShipmentService.API/"]
COPY ["Backend/src/InternetMarket.ShipmentService/InternetMarket.ShipmentService.Infrastructure/InternetMarket.ShipmentService.Infrastructure.csproj", "Backend/src/InternetMarket.ShipmentService/InternetMarket.ShipmentService.Infrastructure/"]
COPY ["Backend/src/InternetMarket.ShipmentService/InternetMarket.ShipmentService.Application/InternetMarket.ShipmentService.Application.csproj", "Backend/src/InternetMarket.ShipmentService/InternetMarket.ShipmentService.Application/"]
COPY ["Backend/src/InternetMarket.ShipmentService/InternetMarket.ShipmentService.Domain/InternetMarket.ShipmentService.Domain.csproj", "Backend/src/InternetMarket.ShipmentService/InternetMarket.ShipmentService.Domain/"]
COPY ["Backend/src/InternetMarket.Contracts/InternetMarket.Contracts.csproj", "Backend/src/InternetMarket.Contracts/"]

RUN dotnet restore "Backend/src/InternetMarket.ShipmentService/InternetMarket.ShipmentService.API/InternetMarket.ShipmentService.API.csproj"

COPY . .
RUN dotnet publish "Backend/src/InternetMarket.ShipmentService/InternetMarket.ShipmentService.API/InternetMarket.ShipmentService.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5260
EXPOSE 5260
ENTRYPOINT ["dotnet", "InternetMarket.ShipmentService.API.dll"]
