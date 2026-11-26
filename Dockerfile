# .NET 11.0.0 + C# 15 starter — see README "Stack & versions".
# Both images are pinned by digest (MCR manifest-list digests, verified
# 2026-11-26 against the live registry). A digest pin fails loudly if the
# tag ever moves; that is the intended behaviour.
# Watch: .NET ships monthly patches — bump the pin at each 11.0.x release.
# No ENV ASPNETCORE_URLS anywhere in this file: Program.cs reads Railway's
# PORT at runtime. Baking ASPNETCORE_URLS in would silently bake in 8080
# at build time and ignore the injected PORT (known trap).
FROM mcr.microsoft.com/dotnet/sdk:11.0.100@sha256:2794448a07118a6eaf00f29ab5d2bf44928517ce5ff86505a63a69230374f599 AS build
WORKDIR /src
COPY Dotnet11Starter.csproj ./
RUN dotnet restore
COPY . ./
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0.0@sha256:ca396ece3f2a2e62c7a03f1d7d710b8bc7e8c9dea5597d091178d9f5bfca13f0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "Dotnet11Starter.dll"]
