FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Backend/src/InternetMarket.ProductService/InternetMarket.ProductService.API/InternetMarket.ProductService.API.csproj", "Backend/src/InternetMarket.ProductService/InternetMarket.ProductService.API/"]
COPY ["Backend/src/InternetMarket.ProductService/InternetMarket.ProductService.Infrastructure/InternetMarket.ProductService.Infrastructure.csproj", "Backend/src/InternetMarket.ProductService/InternetMarket.ProductService.Infrastructure/"]
COPY ["Backend/src/InternetMarket.ProductService/InternetMarket.ProductService.Domain/InternetMarket.ProductService.Domain.csproj", "Backend/src/InternetMarket.ProductService/InternetMarket.ProductService.Domain/"]
COPY ["Backend/src/InternetMarket.ProductService/InternetMarket.ProductService.Application/InternetMarket.ProductService.Application.csproj", "Backend/src/InternetMarket.ProductService/InternetMarket.ProductService.Application/"]

RUN dotnet restore "Backend/src/InternetMarket.ProductService/InternetMarket.ProductService.API/InternetMarket.ProductService.API.csproj"

COPY . .
RUN dotnet publish "Backend/src/InternetMarket.ProductService/InternetMarket.ProductService.API/InternetMarket.ProductService.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5206
EXPOSE 5206
ENTRYPOINT ["dotnet", "InternetMarket.ProductService.API.dll"]
