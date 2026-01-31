FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

ARG BUILD_CONFIGURATION=Release
ARG APP_PROJECT=NetNotes.Api.csproj
ARG APP_DLL=NetNotes.Api.dll

COPY . .

RUN dotnet restore "$APP_PROJECT"
RUN dotnet publish "$APP_PROJECT" -c "$BUILD_CONFIGURATION" -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

ARG APP_DLL=Server.dll
ENV APP_DLL=$APP_DLL
ENV ASPNETCORE_URLS=http://0.0.0.0:8080

RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["sh", "-c", "dotnet \"$APP_DLL\""]
