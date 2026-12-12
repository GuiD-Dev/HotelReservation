FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /App

COPY ./Server/Server.slnx .
COPY ./Server/Server.Domain/ ./Server.Domain/
COPY ./Server/Server.Application/ ./Server.Application/
COPY ./Server/Presentation/ ./Presentation/
COPY ./Server/Server.Infrastructure/ ./Server.Infrastructure/
COPY ./Server/Server.CrossCutting/ ./Server.CrossCutting/

RUN dotnet restore
RUN dotnet publish -o out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /App
COPY --from=build /App/out .

ENTRYPOINT ["dotnet", "Presentation.dll"]