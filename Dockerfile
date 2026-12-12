FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY BPCalculator/BPCalculator.csproj BPCalculator/

RUN dotnet restore BPCalculator/BPCalculator.csproj

COPY . .

RUN dotnet publish BPCalculator/BPCalculator.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:8080

EXPOSE 8080

USER app

ENTRYPOINT ["dotnet", "BPCalculator.dll"]