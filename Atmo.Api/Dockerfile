FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# копируем всё
COPY . .

# переходим в папку проекта
WORKDIR /src/Atmo.Api

# проверка (чтобы убедиться что файл есть)
RUN grep -n "MigrateAsync\|MIGRATION" Program.cs || echo "MigrateAsync NOT FOUND in Program.cs"

# restore + publish
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish


# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0

WORKDIR /app

RUN apt-get update \
    && apt-get install -y libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

EXPOSE 5233

ENV ASPNETCORE_URLS=http://0.0.0.0:5233

ENTRYPOINT ["dotnet", "Atmo.Api.dll"]