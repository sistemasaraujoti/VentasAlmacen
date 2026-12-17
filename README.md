# VentasAlmacen

Sistema de **ventas, compras e inventario** desarrollado en **ASP.NET WebForms (.NET Framework 4.8)** con arquitectura **en capas** y base de datos **SQL Server**. Incluye emisión de comprobantes, control de stock por almacén, reportes (RDLC) y gestión de usuarios con perfiles y permisos por menú.

## Funcionalidades

| Área | Contenido |
|---|---|
| Ventas y compras | Registro de ventas y compras, consulta por periodo y comprobante imprimible con código de barras/QR. |
| Inventario | Almacenes, detalle por almacén, apertura y restauración de inventario, control de stock. |
| Catálogos | Productos, categorías, marcas, unidades de medida, clientes y proveedores. |
| Comprobantes | Tipos de documento, tipos de pago y series/correlativos. |
| Seguridad | Usuarios, perfiles y permisos por menú; inicio de sesión por usuario, perfil y sede. |
| Reportes | Compras por proveedor, productos más vendidos, ingresos y egresos (gráficos de barras y líneas, mensual y anual). |

## Arquitectura

```
CapaWeb  ──►  CapaReglas  ──►  CapaLogica  ──►  CapaDatos  ──►  SQL Server
 (UI)        (reglas de        (acceso a       (Helper con      (procedimientos
              negocio)          datos)        Enterprise Lib.)   almacenados usp_*)
                 ▲                  ▲
                 └──── CapaEntidades (modelos compartidos) ────┘
```

| Proyecto | Responsabilidad |
|---|---|
| `CapaEntidades` | Clases de entidad (`*_E`), compartidas por todas las capas. |
| `CapaDatos` | `Helper`: ejecución de procedimientos almacenados con Enterprise Library. |
| `CapaLogica` | Clases `*_L`: llaman a los procedimientos almacenados y mapean los resultados. |
| `CapaReglas` | Clases `*_R`: reglas de negocio y validaciones. |
| `CapaWeb` | Formularios web (.aspx), reportes RDLC y recursos de interfaz. |

## Requisitos

- Visual Studio 2022 con la carga de trabajo **ASP.NET y desarrollo web**
- .NET Framework 4.8
- SQL Server 2017 o superior (probado con SQL Server 2022)
- NuGet (para restaurar paquetes)

## Puesta en marcha

### 1. Base de datos

Los scripts están en [`database/`](database). Ejecútelos en este orden:

```bash
sqlcmd -S (local) -E -f 65001 -i database/00-crear-base-de-datos.sql
sqlcmd -S (local) -E -d VentasAlmacen -f 65001 -i database/01-esquema.sql
sqlcmd -S (local) -E -d VentasAlmacen -f 65001 -i database/02-datos-base.sql
```

- `01-esquema.sql`: 26 tablas, 4 triggers y 116 procedimientos almacenados (solo estructura).
- `02-datos-base.sql`: menús, perfiles, tipos de documento y permisos, más un **usuario demo ficticio**.
- `database/schema/`: los mismos objetos en un archivo por tabla y por procedimiento.

> Los datos de empresa, clientes, proveedores y productos **no** se incluyen.

### 2. Cadena de conexión

En `CapaWeb/Web.config` la cadena `cn` usa seguridad integrada de Windows:

```xml
<add name="cn" connectionString="server=(local); database=VentasAlmacen; integrated security=true" .../>
```

Ajuste `server` si usa una instancia con nombre.

### 3. Dependencias

```bash
nuget restore ventas.sln
```

- Las librerías que no vienen de NuGet están en [`lib/`](lib) (ver su README).
- La interfaz usa [AdminLTE](https://github.com/ColorlibHQ/AdminLTE/releases) 3.0.x (el proyecto se desarrolló con 3.0.6-pre). **No se incluye** en el repositorio: descárguela y extráigala en `CapaWeb/AdminLTE-master/`.

### 4. Ejecutar

Abra `ventas.sln`, establezca `CapaWeb` como proyecto de inicio y ejecute con IIS Express (F5).

Credenciales de la demo: usuario `12345678`, clave `admin123`, perfil `01` (Administrador) y sede `01`.

## Notas de seguridad

Es un proyecto de aprendizaje: las claves de la tabla `usuarios` se guardan **en texto plano**. No debe usarse en producción sin antes aplicar *hash* de contraseñas y revisar la validación de entradas.

Los documentos de identidad que aparecen en scripts y pruebas (`12345678`) son ficticios.

## Licencia

[MIT](LICENSE)
