FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Backend/src/InternetMarket.EmailService/InternetMarket.EmailService.API/InternetMarket.EmailService.API.csproj", "Backend/src/InternetMarket.EmailService/InternetMarket.EmailService.API/"]
COPY ["Backend/src/InternetMarket.EmailService/InternetMarket.EmailService.Infrastructure/InternetMarket.EmailService.Infrastructure.csproj", "Backend/src/InternetMarket.EmailService/InternetMarket.EmailService.Infrastructure/"]
COPY ["Backend/src/InternetMarket.EmailService/InternetMarket.EmailService.Application/InternetMarket.EmailService.Application.csproj", "Backend/src/InternetMarket.EmailService/InternetMarket.EmailService.Application/"]
COPY ["Backend/src/InternetMarket.Contracts/InternetMarket.Contracts.csproj", "Backend/src/InternetMarket.Contracts/"]

RUN dotnet restore "Backend/src/InternetMarket.EmailService/InternetMarket.EmailService.API/InternetMarket.EmailService.API.csproj"

COPY . .
RUN dotnet publish "Backend/src/InternetMarket.EmailService/InternetMarket.EmailService.API/InternetMarket.EmailService.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5192
EXPOSE 5192
ENTRYPOINT ["dotnet", "InternetMarket.EmailService.API.dll"]
