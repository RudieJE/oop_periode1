<# 
    Script: Add-ProjectsToSolution.ps1

    Purpose:
        - Locate all Visual Studio project files under a directory.
        - Create a new solution (.sln) if one does not exist.
        - Add all located projects into the solution using their current paths.

    Usage:
        Save this script as Add-ProjectsToSolution.ps1
        Run in PowerShell:
            ./Add-ProjectsToSolution.ps1 -RootPath "C:\MyProjects" -SolutionName "MyRecoveredSolution"
#>

param(
    [Parameter(Mandatory = $true)]
    [string]$RootPath,

    [Parameter(Mandatory = $true)]
    [string]$SolutionName
)

# -------------------------
# 1. Ensure the root path exists
# -------------------------
if (-not (Test-Path $RootPath)) {
    Write-Error "The directory '$RootPath' does not exist."
    exit
}

# Normalize the path
$RootPath = (Resolve-Path $RootPath).Path

# Solution file path
$SolutionFile = Join-Path $RootPath "$SolutionName.sln"

# -------------------------
# 2. Create solution if needed
# -------------------------
if (-not (Test-Path $SolutionFile)) {
    Write-Host "Creating solution '$SolutionName.sln' in $RootPath"
    dotnet new sln -n $SolutionName -o $RootPath
}
else {
    Write-Host "Solution file already exists. Adding projects to existing solution..."
}

# -------------------------
# 3. Locate all project files
# -------------------------
# Valid Visual Studio project extensions
$projectExtensions = @("*.csproj", "*.vbproj", "*.fsproj", "*.vcxproj")

# Recursively search for all matching project files
$projects = foreach ($ext in $projectExtensions) {
    Get-ChildItem -Path $RootPath -Recurse -Filter $ext -ErrorAction SilentlyContinue
}

if ($projects.Count -eq 0) {
    Write-Warning "No Visual Studio project files found under '$RootPath'"
    exit
}

Write-Host "Found $($projects.Count) projects..."

# -------------------------
# 4. Add each project to the solution
# -------------------------
foreach ($project in $projects) {
    Write-Host "Adding project: $($project.FullName)"

    # The dotnet CLI requires the solution file and project path as arguments
    dotnet sln $SolutionFile add $project.FullName
}

Write-Host "All projects added successfully!"
