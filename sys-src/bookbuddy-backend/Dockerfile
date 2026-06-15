FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY BookBuddy.Api/BookBuddy.Api.csproj BookBuddy.Api/
RUN dotnet restore BookBuddy.Api/BookBuddy.Api.csproj
COPY BookBuddy.Api/ BookBuddy.Api/
RUN dotnet publish BookBuddy.Api/BookBuddy.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "BookBuddy.Api.dll"]
