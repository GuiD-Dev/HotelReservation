FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

ENV ASPNETCORE_ENVIRONMENT=Development
ENV ASPNETCORE_URLS=http://+:5000
ENV DOTNET_USE_POLLING_FILE_WATCHER=1
ENV ConnectionStrings__PgSQL=Host=hotel-reservation-db;Port=5432;Database=hotel_reservation_db;Username=postgres;Password=1234

WORKDIR /home/app

EXPOSE 5000

ENTRYPOINT ["/bin/bash"]