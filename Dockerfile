FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ot-simple/ot-simple.csproj ./weatherapi/
RUN dotnet restore ./weatherapi/ot-simple.csproj

COPY . .
WORKDIR /src/ot-simple
RUN dotnet publish ot-simple.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ot-simple.dll"]
