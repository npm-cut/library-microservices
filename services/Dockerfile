FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG SERVICE
ARG PROJECT
WORKDIR /src
COPY services/${SERVICE}/${PROJECT}/ ./
RUN dotnet publish ${PROJECT}.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
ARG PROJECT
ENV PROJECT=${PROJECT}
WORKDIR /app
COPY --from=build /app ./
ENTRYPOINT ["sh", "-c", "exec dotnet ${PROJECT}.dll"]
