FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Backend/src/InternetMarket.Gateway/InternetMarket.Gateway.csproj", "Backend/src/InternetMarket.Gateway/"]

RUN dotnet restore "Backend/src/InternetMarket.Gateway/InternetMarket.Gateway.csproj"

COPY . .
RUN dotnet publish "Backend/src/InternetMarket.Gateway/InternetMarket.Gateway.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5146
EXPOSE 5146
ENTRYPOINT ["dotnet", "InternetMarket.Gateway.dll"]
