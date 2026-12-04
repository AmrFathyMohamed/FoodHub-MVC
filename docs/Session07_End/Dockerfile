# ===== Stage 1: Build (فيه الـ SDK كامل — تقيل) =====
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# نسخ الـ csproj الأول → Docker يعمل cache للـ restore لو الـ packages متغيرتش
COPY FoodHub/FoodHub.csproj FoodHub/
RUN dotnet restore FoodHub/FoodHub.csproj

COPY FoodHub/ FoodHub/
RUN dotnet publish FoodHub/FoodHub.csproj -c Release -o /app/publish /p:UseAppHost=false

# ===== Stage 2: Runtime (ASP.NET runtime بس — خفيف) =====
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "FoodHub.dll"]
