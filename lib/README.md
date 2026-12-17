# Librerías de terceros (`lib/`)

Ensamblados que no se obtienen por NuGet y que los proyectos referencian con `HintPath`.
Todos se distribuyen bajo licencias que permiten su redistribución.

| Ensamblado | Versión | Uso | Licencia |
|---|---|---|---|
| `Microsoft.Practices.EnterpriseLibrary.Common.dll` | 5.0.414.0 | Enterprise Library: base común | MS-PL |
| `Microsoft.Practices.EnterpriseLibrary.Data.dll` | 5.0.414.0 | Enterprise Library: acceso a datos (`DatabaseFactory`) | MS-PL |
| `Microsoft.Practices.Unity.dll` | 2.0.414.0 | Contenedor de inyección de dependencias (requerido por Enterprise Library) | MS-PL |
| `Microsoft.Practices.Unity.Interception.dll` | 2.0.414.0 | Extensión de Unity (requerido por Enterprise Library) | MS-PL |
| `Microsoft.Practices.ServiceLocation.dll` | 1.0.0.0 | Common Service Locator | MS-PL |
| `zxing.dll` | 0.14.0.0 | [ZXing.Net](https://github.com/micjahn/ZXing.Net): generación de códigos de barras/QR | Apache-2.0 |

Los paquetes restaurables con NuGet (ReportViewer, Newtonsoft.Json, QRCoder, etc.) **no** se incluyen:
se obtienen con `nuget restore ventas.sln`.
