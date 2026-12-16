FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["SmartBudget.Api/SmartBudget.Api.csproj", "SmartBudget.Api/"]
RUN dotnet restore "SmartBudget.Api/SmartBudget.Api.csproj"
COPY . .
WORKDIR "/src/SmartBudget.Api"
RUN dotnet publish "SmartBudget.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SmartBudget.Api.dll"]