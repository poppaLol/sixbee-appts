FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY SixBee.Appointments.sln ./
COPY src/SixBee.Appointments/ ./src/SixBee.Appointments/

RUN dotnet restore ./src/SixBee.Appointments/SixBee.Appointments.csproj
RUN dotnet publish ./src/SixBee.Appointments/SixBee.Appointments.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "SixBee.Appointments.dll"]