FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app --self-contained true -r linux-x64

FROM mcr.microsoft.com/playwright/dotnet:v1.65.2-noble
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS="http://+:8080"
EXPOSE 8080
ENTRYPOINT ["./AutomationService"]