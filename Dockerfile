FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish Eshop.Api -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# The SQLite database lives in /data (mount a volume there to keep it)
ENV ConnectionStrings__Sqlite="Data Source=/data/eshop.db"
RUN mkdir /data && chown app /data
USER app
EXPOSE 8000
ENTRYPOINT ["dotnet", "Eshop.Api.dll", "--urls", "http://0.0.0.0:8000"]
