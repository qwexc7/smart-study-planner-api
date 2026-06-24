FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY SmartStudyPlannerApi.csproj .
RUN dotnet restore SmartStudyPlannerApi.csproj

COPY . .

RUN dotnet publish SmartStudyPlannerApi.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "SmartStudyPlannerApi.dll"]