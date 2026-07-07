# SmartOrderWeb

Aplicación web para consultar reportes operativos de SmartOrder en red local.

## Estructura

- `SmartOrderWeb.Data`: clientes HTTP, configuración y DTOs para consumir la API principal.
- `SmartOrderWeb.Business`: reglas de armado de reportes y modelos de presentación.
- `SmartOrderWeb.Front`: interfaz Blazor Server.

## Configuración

La URL de la API principal se define en:

`SmartOrderWeb.Front/appsettings.json`

```json
{
  "Api": {
    "BaseUrl": "http://192.168.68.200:8080/"
  }
}
```

## Ejecutar

```powershell
dotnet run --project .\SmartOrderWeb.Front\SmartOrderWeb.Front.csproj
```
