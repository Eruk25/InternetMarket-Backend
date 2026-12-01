FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Backend/src/InternetMarket.PaymentService/InternetMarket.PaymentService.API/InternetMarket.PaymentService.API.csproj", "Backend/src/InternetMarket.PaymentService/InternetMarket.PaymentService.API/"]
COPY ["Backend/src/InternetMarket.PaymentService/InternetMarket.PaymentService.Infrastructure/InternetMarket.PaymentService.Infrastructure.csproj", "Backend/src/InternetMarket.PaymentService/InternetMarket.PaymentService.Infrastructure/"]
COPY ["Backend/src/InternetMarket.PaymentService/InternetMarket.PaymentService.Application/InternetMarket.PaymentService.Application.csproj", "Backend/src/InternetMarket.PaymentService/InternetMarket.PaymentService.Application/"]
COPY ["Backend/src/InternetMarket.PaymentService/InternetMarket.PaymentService.Domain/InternetMarket.PaymentService.Domain.csproj", "Backend/src/InternetMarket.PaymentService/InternetMarket.PaymentService.Domain/"]
COPY ["Backend/src/InternetMarket.Contracts/InternetMarket.Contracts.csproj", "Backend/src/InternetMarket.Contracts/"]

RUN dotnet restore "Backend/src/InternetMarket.PaymentService/InternetMarket.PaymentService.API/InternetMarket.PaymentService.API.csproj"

COPY . .
RUN dotnet publish "Backend/src/InternetMarket.PaymentService/InternetMarket.PaymentService.API/InternetMarket.PaymentService.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5235
EXPOSE 5235
ENTRYPOINT ["dotnet", "InternetMarket.PaymentService.API.dll"]
