FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["VacancyManageService.csproj", "./"]
RUN dotnet restore "VacancyManageService.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "VacancyManageService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "VacancyManageService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "VacancyManageService.dll"]
