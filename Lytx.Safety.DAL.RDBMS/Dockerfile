FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
ARG API_KEY=""
ARG PROJECT=""
ARG JFROG_USER=""
ARG NUGET_SOURCE="https://cloud-lytx-artifactory.aws.drivecaminc.xyz/artifactory/api/nuget/Lytx-Release-NuGet-Repo"
COPY ["nuget.config", ""]
COPY ["./Lytx.Safety.DAL.RDBMS/Lytx.Safety.DAL.RDBMS.csproj", "./Lytx.Safety.DAL.RDBMS/"]
RUN dotnet restore ./Lytx.Safety.DAL.RDBMS/Lytx.Safety.DAL.RDBMS.csproj
COPY [".", "."]
RUN dotnet build -c RELEASE -o ./out

# publish nuget package
RUN echo "Checking access to NuGet source URL: ${NUGET_SOURCE}" && \
    curl -u "${JFROG_USER}:${API_KEY}" -I "${NUGET_SOURCE}" && \
    echo "URL check completed. Waiting for 10 seconds..." && \
    sleep 10 && \
    echo "Starting to push .nupkg files..." && \
    dotnet nuget push /src/out/*.nupkg --api-key "${JFROG_USER}:${API_KEY}" --source "${NUGET_SOURCE}/${PROJECT}" --skip-duplicate