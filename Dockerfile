FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# .NET 10 discovers the Blazor framework assets when it sees the Razor files at restore time.
COPY . .
RUN dotnet publish SocialStreakReminder.csproj --configuration Release --output /app/publish /p:UseAppHost=false \
    && test -s /app/publish/wwwroot/_framework/blazor.web.js

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000
USER $APP_UID
ENTRYPOINT ["dotnet", "SocialStreakReminder.dll"]
