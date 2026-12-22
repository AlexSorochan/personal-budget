FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY src/Transactions.Api/Transactions.Api.csproj src/Transactions.Api/
RUN dotnet restore src/Transactions.Api/Transactions.Api.csproj
COPY src/Transactions.Api/ src/Transactions.Api/
RUN dotnet publish src/Transactions.Api/Transactions.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Transactions.Api.dll"]