FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN grep -n "MigrateAsync\|MIGRATION" Program.cs || echo "MigrateAsync NOT FOUND in Program.cs"
RUN dotnet restore Atmo.Api.csproj
RUN dotnet publish Atmo.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
RUN apt-get update \
    && apt-get install -y libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish .


RUN useradd -r -s /bin/false appuser \
    && chown -R appuser:appuser /app


RUN chmod 644 /app/appsettings.json

EXPOSE 5233
ENV ASPNETCORE_URLS=http://0.0.0.0:5233

USER appuser
ENTRYPOINT ["dotnet", "Atmo.Api.dll"]