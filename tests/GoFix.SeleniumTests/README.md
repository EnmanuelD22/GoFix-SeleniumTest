# Pruebas Selenium de GoFix

Suite independiente de Selenium WebDriver en C#, NUnit y ExtentReports.

## Requisitos

- SDK .NET 10 compatible con `global.json` y Chrome instalado (Edge es opcional). Selenium Manager obtiene el controlador.
- GoFix ejecutándose por HTTPS, con la API y SQL Server accesibles; consulta el README principal.
- Catálogos de especialidades y sectores cargados en la base. HU-04 necesita al menos dos sectores activos.

La preparación crea cuentas, un perfil técnico publicado y solicitudes **mediante la interfaz**. Estos datos permanecen en la base configurada: usa un entorno de pruebas. Las contraseñas se generan en memoria y no se guardan en el repositorio.

## Configuración y ejecución

`appsettings.json` contiene `BaseUrl` (por defecto `https://localhost:3000`), `Browser` (`Chrome` o `Edge`) y `Headless` (`true` o `false`). Las variables `GOFIX_SELENIUM_BASE_URL`, `GOFIX_SELENIUM_BROWSER` y `GOFIX_SELENIUM_HEADLESS` prevalecen sobre ese archivo.

```powershell
dotnet build tests/GoFix.SeleniumTests
dotnet test tests/GoFix.SeleniumTests
dotnet test tests/GoFix.SeleniumTests --filter "TestCategory=HU-02"
dotnet test tests/GoFix.SeleniumTests --filter "TestCategory=CP-01"
dotnet test tests/GoFix.SeleniumTests --list-tests
```

GoFix limita registro e inicio de sesión a **10 peticiones por minuto por IP**. La suite reserva como máximo ocho operaciones por minuto dentro de su proceso y reintenta ante el mensaje 429. Otros procesos en la misma IP comparten la cuota.

El reporte se guarda en `reports/<fecha-hora>/index.html`; las capturas individuales están en `reports/screenshots/<fecha-hora>/` y también se incrustan en el HTML. La copia `reports/ejemplo/` contiene un ejemplo portable. Los reportes pueden incluir datos de prueba: revísalos antes de compartirlos.

## Limitaciones

- La eliminación de una solicitud pendiente cuya fecha ya venció no se automatiza: la UI exige una fecha futura y habría que esperar al vencimiento. HU-05 CP-03 verifica el doble clic y el estado vacío.
- El formulario solo ofrece sectores atendidos por el técnico; no permite elegir otro para una prueba negativa.
- Los campos con `maxlength` impiden escribir el carácter excedente; las pruebas verifican esa restricción del navegador.
- Una solicitud ajena o eliminada muestra «La información solicitada ya no está disponible» sin exponer datos.
- El bloqueo de cuenta usa el mensaje genérico de acceso; se comprueba que también rechaza la contraseña correcta después de cinco fallos.
- Las pruebas requieren red local, navegador, servicios y catálogos disponibles; usan esperas explícitas y datos únicos.

### Abrir el reporte de ejemplo

GitHub muestra el código de los archivos HTML, no ejecuta el informe en la vista del repositorio. Descarga [reporte-ejemplo.zip](reports/ejemplo/reporte-ejemplo.zip), descomprímelo y abre `index.html` desde la carpeta descomprimida. El ZIP incluye estilos, scripts y capturas para consultarlo sin conexión. También puedes clonar el repositorio y abrir `tests/GoFix.SeleniumTests/reports/ejemplo/index.html`.
