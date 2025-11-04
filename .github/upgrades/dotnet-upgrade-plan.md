# .NET 10.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 10.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 10.0 upgrade.
3. Upgrade MvcMusicStore\MvcMusicStore.csproj

## Settings

This section contains settings and data used by execution steps.

### Aggregate NuGet packages modifications across all projects

NuGet packages used across all selected projects or their dependencies that need version update in projects that reference them.

| Package Name                                | Current Version | New Version | Description                                                        |
|:--------------------------------------------|:---------------:|:-----------:|:-------------------------------------------------------------------|
| Antlr                                       | 3.4.1.9004      |             | Replace with Antlr4 with version 4.6.6                             |
| Antlr4                                      |                 | 4.6.6       | Replacement for Antlr                                              |
| bootstrap                                   | 3.0.0           | 5.3.8       | Security vulnerability                                             |
| EntityFramework                             | 6.0.0           | 6.5.1       | Deprecated package, upgrade recommended                            |
| jQuery                                      | 1.10.2          | 3.7.1       | Security vulnerability                                             |
| jQuery.Validation                           | 1.11.1          | 1.21.0      | Security vulnerability                                             |
| Microsoft.AspNet.Identity.Core              | 1.0.0           |             | Incompatible with .NET 10.0, migrate to ASP.NET Core Identity      |
| Microsoft.AspNet.Identity.EntityFramework   | 1.0.0           |             | Incompatible with .NET 10.0, migrate to ASP.NET Core Identity      |
| Microsoft.AspNet.Identity.Owin              | 1.0.0           |             | Incompatible with .NET 10.0, migrate to ASP.NET Core Identity      |
| Microsoft.AspNet.Mvc                        | 5.0.0           |             | Functionality included with framework reference                    |
| Microsoft.AspNet.Razor                      | 3.0.0           |             | Functionality included with framework reference                    |
| Microsoft.AspNet.Web.Optimization           | 1.1.1           |             | Not supported in .NET Core, use direct HTML tags                   |
| Microsoft.AspNet.WebPages                   | 3.0.0           |             | Functionality included with framework reference                    |
| Microsoft.Owin                              | 2.0.0           |             | Deprecated, convert to native ASP.NET Core middleware              |
| Microsoft.Owin.Host.SystemWeb               | 2.0.0           |             | Deprecated, convert to native ASP.NET Core middleware              |
| Microsoft.Owin.Security                     | 2.0.0           |             | Deprecated, convert to native ASP.NET Core middleware              |
| Microsoft.Owin.Security.Cookies             | 2.0.0           |             | Deprecated, convert to native ASP.NET Core middleware              |
| Microsoft.Owin.Security.Facebook            | 2.0.0           |             | Deprecated, convert to native ASP.NET Core middleware              |
| Microsoft.Owin.Security.Google              | 2.0.0           |             | Deprecated, convert to native ASP.NET Core middleware              |
| Microsoft.Owin.Security.MicrosoftAccount    | 2.0.0           |             | Deprecated, convert to native ASP.NET Core middleware              |
| Microsoft.Owin.Security.OAuth               | 2.0.0           |             | Deprecated, convert to native ASP.NET Core middleware              |
| Microsoft.Owin.Security.Twitter             | 2.0.0           |             | Deprecated, convert to native ASP.NET Core middleware              |
| Microsoft.Web.Infrastructure                | 1.0.0.0         |             | Functionality included with framework reference                    |
| Newtonsoft.Json                             | 5.0.6           | 13.0.4      | Security vulnerability and upgrade recommended                     |
| Owin                                        | 1.0             |             | Incompatible with .NET 10.0, convert to native ASP.NET Core        |

### Project upgrade details

This section contains details about each project upgrade and modifications that need to be done in the project.

#### MvcMusicStore\MvcMusicStore.csproj modifications

Project properties changes:
  - Target framework should be changed from `net48` to `net10.0`
  - Project file needs to be converted to SDK-style

NuGet packages changes:
  - Antlr should be removed and replaced with Antlr4 version 4.6.6
  - bootstrap should be updated from `3.0.0` to `5.3.8` (*security vulnerability*)
  - EntityFramework should be updated from `6.0.0` to `6.5.1` (*deprecated package*)
  - jQuery should be updated from `1.10.2` to `3.7.1` (*security vulnerability*)
  - jQuery.Validation should be updated from `1.11.1` to `1.21.0` (*security vulnerability*)
  - Microsoft.AspNet.Identity.Core should be removed (*incompatible with .NET 10.0*)
  - Microsoft.AspNet.Identity.EntityFramework should be removed (*incompatible with .NET 10.0*)
  - Microsoft.AspNet.Identity.Owin should be removed (*incompatible with .NET 10.0*)
  - Microsoft.AspNet.Mvc should be removed (*functionality included with framework reference*)
  - Microsoft.AspNet.Razor should be removed (*functionality included with framework reference*)
  - Microsoft.AspNet.Web.Optimization should be removed (*not supported in .NET Core*)
  - Microsoft.AspNet.WebPages should be removed (*functionality included with framework reference*)
  - Microsoft.Owin should be removed (*deprecated, convert to native ASP.NET Core*)
  - Microsoft.Owin.Host.SystemWeb should be removed (*deprecated, convert to native ASP.NET Core*)
  - Microsoft.Owin.Security should be removed (*deprecated, convert to native ASP.NET Core*)
  - Microsoft.Owin.Security.Cookies should be removed (*deprecated, convert to native ASP.NET Core*)
  - Microsoft.Owin.Security.Facebook should be removed (*deprecated, convert to native ASP.NET Core*)
  - Microsoft.Owin.Security.Google should be removed (*deprecated, convert to native ASP.NET Core*)
  - Microsoft.Owin.Security.MicrosoftAccount should be removed (*deprecated, convert to native ASP.NET Core*)
  - Microsoft.Owin.Security.OAuth should be removed (*deprecated, convert to native ASP.NET Core*)
  - Microsoft.Owin.Security.Twitter should be removed (*deprecated, convert to native ASP.NET Core*)
  - Microsoft.Web.Infrastructure should be removed (*functionality included with framework reference*)
  - Newtonsoft.Json should be updated from `5.0.6` to `13.0.4` (*security vulnerability*)
  - Owin should be removed (*incompatible with .NET 10.0*)

Feature upgrades:
  - System.Web.Optimization bundling and minification is not supported in .NET Core and should be replaced with actual html tags pointing to content files
  - Routes registration via RouteCollection is not supported in .NET Core and needs to be converted to the route mappings on the application object
  - GlobalFilterCollection is not supported in .NET Core and needs to be converted to the corresponding middleware registrations on the application object
  - Classic EntityFramework initialization needs to be adjusted in .NET Core
  - Default ASP.NET identity should be converted to AspNetCore identity
  - Convert from Owin to native ASP.NET Core middleware
  - Convert application initialization code from Global.asax.cs to .NET Core and clean up Global.asax.cs
