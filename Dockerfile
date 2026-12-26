FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["Student.csproj", "./"]
RUN dotnet restore "Student.csproj"
COPY . .
RUN dotnet publish "Student.csproj" -c Release -o /out /p:UseAppHost=false

FROM runtime AS final
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "Student.dll"]
