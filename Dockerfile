FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore Semestrovka_DD/Semestrovka_DD.csproj
RUN dotnet publish Semestrovka_DD/Semestrovka_DD.csproj -c Release --no-restore -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
RUN printf '{"Server":{"Port":"9999","Host":"0.0.0.0","Path":""},"ConnectionString":""}' > settings.json
EXPOSE 9999
ENTRYPOINT ["dotnet", "Semestrovka_DD.dll"]
