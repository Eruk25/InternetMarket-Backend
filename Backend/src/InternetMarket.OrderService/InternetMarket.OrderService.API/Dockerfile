FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Backend/src/InternetMarket.OrderService/InternetMarket.OrderService.API/InternetMarket.OrderService.API.csproj", "Backend/src/InternetMarket.OrderService/InternetMarket.OrderService.API/"]
COPY ["Backend/src/InternetMarket.OrderService/InternetMarket.OrderService.Infrastructure/InternetMarket.OrderService.Infrastructure.csproj", "Backend/src/InternetMarket.OrderService/InternetMarket.OrderService.Infrastructure/"]
COPY ["Backend/src/InternetMarket.OrderService/InternetMarket.OrderService.Application/InternetMarket.OrderService.Application.csproj", "Backend/src/InternetMarket.OrderService/InternetMarket.OrderService.Application/"]
COPY ["Backend/src/InternetMarket.OrderService/InternetMarket.OrderService.Domain/InternetMarket.OrderService.Domain.csproj", "Backend/src/InternetMarket.OrderService/InternetMarket.OrderService.Domain/"]
COPY ["Backend/src/InternetMarket.Contracts/InternetMarket.Contracts.csproj", "Backend/src/InternetMarket.Contracts/"]

RUN dotnet restore "Backend/src/InternetMarket.OrderService/InternetMarket.OrderService.API/InternetMarket.OrderService.API.csproj"

COPY . .
RUN dotnet publish "Backend/src/InternetMarket.OrderService/InternetMarket.OrderService.API/InternetMarket.OrderService.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5207
EXPOSE 5207
ENTRYPOINT ["dotnet", "InternetMarket.OrderService.API.dll"]
