
# Stage 1: BUILD — используем полный SDK образ
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Копируем .csproj и восстанавливаем зависимости отдельным слоем
COPY ["TaskTrackerAPI.csproj", "./"]
RUN dotnet restore

# Копируем весь исходный код и публикуем релизную сборку
COPY . .
RUN dotnet publish -c Release -o /app/publish


# Stage 2: RUNTIME — лёгкий образ только для запуска
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Копируем только скомпилированный результат из Stage 1
COPY --from=build /app/publish .

# Открываем порт
EXPOSE 8080

# Запускаем приложение
ENTRYPOINT ["dotnet", "TaskTrackerAPI.dll"]
