FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY packages/client-blazor/NetNotes.Blazor/ ./packages/client-blazor/NetNotes.Blazor/
WORKDIR /src/packages/client-blazor/NetNotes.Blazor
RUN dotnet restore
RUN dotnet publish -c Release -o /out

ARG API_BASE_URL=http://localhost:8080
RUN printf '{\n  "ApiBaseUrl": "%s"\n}\n' "$API_BASE_URL" > /out/wwwroot/appsettings.json

FROM nginx:alpine
COPY infra/nginx-blazor.conf /etc/nginx/conf.d/default.conf
COPY --from=build /out/wwwroot /usr/share/nginx/html
EXPOSE 80
