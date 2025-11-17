# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy csproj and restore
COPY ["TopicName/TopicName.csproj", "TopicName/"]
RUN dotnet restore "TopicName/TopicName.csproj"

# Copy full project and build
COPY . .
WORKDIR "/src/TopicName"
RUN dotnet build "TopicName.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "TopicName.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Expose (same as your original)
EXPOSE 8080
EXPOSE 8081

ENTRYPOINT ["dotnet", "TopicName.dll"]
