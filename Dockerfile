FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the SDK
COPY zirve-sdk/dotnet/Zirve.Sdk ./zirve-sdk/dotnet/Zirve.Sdk
# Copy the pilot
COPY zirve-pilot-dotnet ./zirve-pilot-dotnet

WORKDIR /src/zirve-pilot-dotnet
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "zirve-pilot-dotnet.dll"]
