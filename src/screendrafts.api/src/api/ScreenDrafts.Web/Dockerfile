ARG DOTNET_VERSION=10.0
FROM mcr.microsoft.com/dotnet/aspnet:$DOTNET_VERSION AS base

RUN apt-get update \
  && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
  && rm -rf /var/lib/apt/lists/*

USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# The SDK stage always runs on the build machine's own CPU ($BUILDPLATFORM).
# dotnet cross-compiles for the target CPU, so the arm64 image needs no emulation here.
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:$DOTNET_VERSION AS build
ARG BUILD_CONFIGURATION=Release
ARG TARGETARCH
ARG APP_TFM=net10.0
WORKDIR /src
COPY . .
RUN case "$TARGETARCH" in \
      amd64) RID_ARCH=x64 ;; \
      arm64) RID_ARCH=arm64 ;; \
      *) echo "Unsupported TARGETARCH: $TARGETARCH" >&2; exit 1 ;; \
    esac \
  && dotnet restore "./src/api/ScreenDrafts.Web/ScreenDrafts.Web.csproj" -a "$RID_ARCH" -p:AppTfm=$APP_TFM \
  && dotnet publish "./src/api/ScreenDrafts.Web/ScreenDrafts.Web.csproj" \
       -c "$BUILD_CONFIGURATION" \
       -a "$RID_ARCH" \
       --no-restore \
       --no-self-contained \
       -o /app/publish \
       -p:AppTfm=$APP_TFM \
       /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ScreenDrafts.Web.dll"]
