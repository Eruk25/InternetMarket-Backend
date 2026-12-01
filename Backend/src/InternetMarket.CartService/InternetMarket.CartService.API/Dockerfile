FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Backend/src/InternetMarket.CartService/InternetMarket.CartService.API/InternetMarket.CartService.API.csproj", "Backend/src/InternetMarket.CartService/InternetMarket.CartService.API/"]
COPY ["Backend/src/InternetMarket.CartService/InternetMarket.CartService.Infrastructure/InternetMarket.CartService.Infrastructure.csproj", "Backend/src/InternetMarket.CartService/InternetMarket.CartService.Infrastructure/"]
COPY ["Backend/src/InternetMarket.CartService/InternetMarket.CartService.Application/InternetMarket.CartService.Application.csproj", "Backend/src/InternetMarket.CartService/InternetMarket.CartService.Application/"]
COPY ["Backend/src/InternetMarket.CartService/InternetMarket.CartService.Domain/InternetMarket.CartService.Domain.csproj", "Backend/src/InternetMarket.CartService/InternetMarket.CartService.Domain/"]
COPY ["Backend/src/InternetMarket.Contracts/InternetMarket.Contracts.csproj", "Backend/src/InternetMarket.Contracts/"]

RUN dotnet restore "Backend/src/InternetMarket.CartService/InternetMarket.CartService.API/InternetMarket.CartService.API.csproj"

COPY . .
RUN dotnet publish "Backend/src/InternetMarket.CartService/InternetMarket.CartService.API/InternetMarket.CartService.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5203
EXPOSE 5203

ENTRYPOINT ["dotnet", "InternetMarket.CartService.API.dll"]
