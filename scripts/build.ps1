Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

dotnet restore GrowthOS.sln
dotnet build GrowthOS.sln --no-restore
dotnet test GrowthOS.sln --no-build

Push-Location src/Web/growthos-web
try {
  npm install
  npm run build
}
finally {
  Pop-Location
}
