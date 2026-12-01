FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Backend/src/InternetMarket.UserService/InternetMarket.UserService.API/InternetMarket.UserService.API.csproj", "Backend/src/InternetMarket.UserService/InternetMarket.UserService.API/"]
COPY ["Backend/src/InternetMarket.UserService/InternetMarket.UserService.Infrastructure/InternetMarket.UserService.Infrastructure.csproj", "Backend/src/InternetMarket.UserService/InternetMarket.UserService.Infrastructure/"]
COPY ["Backend/src/InternetMarket.UserService/InternetMarket.UserService.Application/InternetMarket.UserService.Application.csproj", "Backend/src/InternetMarket.UserService/InternetMarket.UserService.Application/"]
COPY ["Backend/src/InternetMarket.UserService/InternetMarket.UserService.Domain/InternetMarket.UserService.Domain.csproj", "Backend/src/InternetMarket.UserService/InternetMarket.UserService.Domain/"]
COPY ["Backend/src/InternetMarket.Contracts/InternetMarket.Contracts.csproj", "Backend/src/InternetMarket.Contracts/"]

RUN dotnet restore "Backend/src/InternetMarket.UserService/InternetMarket.UserService.API/InternetMarket.UserService.API.csproj"

COPY . .
RUN dotnet publish "Backend/src/InternetMarket.UserService/InternetMarket.UserService.API/InternetMarket.UserService.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5287
EXPOSE 5287
ENTRYPOINT ["dotnet", "InternetMarket.UserService.API.dll"]
