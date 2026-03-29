FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . ./
RUN dotnet restore "KRT.AccountService.API/KRT.AccountService.API.csproj"
RUN dotnet publish "KRT.AccountService.API/KRT.AccountService.API.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish ./
EXPOSE 80
ENTRYPOINT ["dotnet", "KRT.AccountService.API.dll"]
