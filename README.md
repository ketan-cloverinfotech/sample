
# HelloWorldIIS (ASP.NET Core on IIS via Jenkins)

A minimal .NET 8 web app that says **Hello** and a Jenkinsfile that:
1) Builds with `dotnet publish`
2) Zips the published output
3) Deploys to IIS using **Web Deploy (msdeploy)**

## Prereqs (AWS Windows IIS box)

- Windows Server 2019/2022 EC2
- IIS + Remote Management + Web Deploy + ASP.NET Core Hosting Bundle

Quick PowerShell (run as Admin):
```powershell
Install-WindowsFeature Web-Server, Web-Mgmt-Service, Web-Mgmt-Tools
Set-Service WMSVC -StartupType Automatic; Start-Service WMSVC

# Chocolatey (optional)
Set-ExecutionPolicy Bypass -Scope Process -Force
iwr https://community.chocolatey.org/install.ps1 -UseBasicParsing | iex
choco install webdeploy -y
choco install dotnet-aspnetcorehosting -y

# Create IIS site
$site="HelloWorldSite"; $pool="$site-Pool"; $path="C:\inetpub\HelloWorldSite"
New-Item -ItemType Directory -Force -Path $path | Out-Null
Import-Module WebAdministration
New-WebAppPool $pool
Set-ItemProperty "IIS:\AppPools\$pool" -Name managedRuntimeVersion -Value ""  # No Managed Code for ASP.NET Core
New-Website -Name $site -PhysicalPath $path -Port 80 -ApplicationPool $pool -Force
```

- Create a local user (e.g. `deployuser`) and give **Modify** NTFS permission to `C:\inetpub\HelloWorldSite`.
- In IIS Manager → server → **Management Service**: Enable remote connections.
- Security Group: open 80 (HTTP), 8172 (Web Deploy) **restricted to Jenkins egress IP**, 3389 (RDP) to your admin IPs.

## Jenkins setup

- Add credentials: Kind **Username with password** (ID: `iis-creds`) for the IIS deploy user.
- Create a Pipeline job pointing to this repo. Ensure it runs on a **Windows** agent.
- Parameters:
  - `IIS_SERVER`: your EC2 DNS/IP
  - `IIS_SITE`: `HelloWorldSite` (or your site)
- Optionally set a GitHub webhook to auto-trigger on push.

## Try it

1. Push a change to `Program.cs`
2. Run the Jenkins job
3. Browse to `http://<your-ec2-dns-or-ip>/` → you should see: **Hello from ASP.NET Core on IIS!**

## Notes

- The Jenkinsfile uses **msdeploy** with `-allowUntrusted` for quick start. Add a proper cert to WMSVC and remove that flag for production.
- If you prefer file copy: replace the Deploy stage with `robocopy publish C:\inetpub\HelloWorldSite /MIR` and recycle the app pool.
```powershell
iisreset /restart
```
