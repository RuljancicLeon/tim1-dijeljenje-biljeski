FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY backend/Notes.Api/Notes.Api.csproj backend/Notes.Api/
RUN dotnet restore backend/Notes.Api/Notes.Api.csproj

COPY backend/Notes.Api/ backend/Notes.Api/
RUN dotnet publish backend/Notes.Api/Notes.Api.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Notes.Api.dll"]
