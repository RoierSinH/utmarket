# Reporte de Arquitectura y Configuración .NET 10 - UTM Market

## 1. Resumen de Instalación de Dependencias
Se han instalado los siguientes paquetes NuGet siguiendo el manifiesto de componentes del proyecto:

| Paquete | Versión | Rol Arquitectónico | Native AOT |
| :--- | :---: | :--- | :---: |
| `Microsoft.Data.SqlClient` | 6.1.4 | Driver oficial para acceso a SQL Server. | ✅ |
| `Dapper` | 2.1.66 | Micro-ORM ligero para mapeo de datos. | ⚠️ (Limitado) |
| `Microsoft.Extensions.Hosting` | 10.0.3 | Gestión de DI y ciclo de vida de la aplicación. | ✅ |
| `Microsoft.Extensions.Configuration.UserSecrets` | 10.0.3 | Manejo seguro de credenciales en desarrollo. | ✅ |

## 2. Referencia de Implementación (`utmarket.csproj`)
El archivo de proyecto ha sido optimizado para el runtime moderno:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <LangVersion>latest</LangVersion>
    <PublishAot>true</PublishAot>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Dapper" Version="2.1.66" />
    <PackageReference Include="Microsoft.Data.SqlClient" Version="6.1.4" />
    <PackageReference Include="Microsoft.Extensions.Configuration.UserSecrets" Version="10.0.3" />
    <PackageReference Include="Microsoft.Extensions.Hosting" Version="10.0.3" />
  </ItemGroup>

</Project>
```

## 3. Notas de Modernización (.NET 10 + C# 14)

### Beneficios de `Native AOT`
*   **Startup Ultra-rápido:** Tiempo de inicio instantáneo al eliminar el JIT (Just-In-Time) compilation.
*   **Huella de Memoria Reducida:** Menor consumo de RAM ideal para microservicios y herramientas CLI.
*   **Binarios Autocontenidos:** Distribución simplificada sin necesidad de instalar el runtime en el servidor.

### Uso de la palabra clave `field` (C# 14)
En la clase `MarketService`, hemos implementado la nueva sintaxis para reducir el boilerplate en propiedades:

```csharp
public string ConnectionString 
{ 
    get => field ??= config.GetConnectionString("DefaultConnection") ?? string.Empty;
    set => field = value;
}
```
Esto elimina la necesidad de declarar manualmente un campo privado (`backing field`), mejorando la legibilidad del código.

## 4. Guía de Ejecución

### Compilación como Binario Nativo (AOT)
Para generar el ejecutable nativo optimizado:
```bash
dotnet publish -c Release -r win-x64 --self-contained
```

### Ejecución en Desarrollo
```bash
dotnet run
```
