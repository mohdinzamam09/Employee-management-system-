FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY EmsApi/EmsApi.csproj EmsApi/
RUN dotnet restore EmsApi/EmsApi.csproj
COPY EmsApi/ EmsApi/
RUN dotnet publish EmsApi/EmsApi.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENV Kestrel__Endpoints__Http__Url=http://0.0.0.0:8080 \
    ConnectionStrings__Default="Data Source=/data/ems.db"
EXPOSE 8080
ENTRYPOINT ["dotnet", "EmsApi.dll"]
