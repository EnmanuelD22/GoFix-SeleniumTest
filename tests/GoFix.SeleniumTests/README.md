# Pruebas Selenium de GoFix

Proyecto independiente con .NET 10, NUnit, Selenium WebDriver y ExtentReports. Requiere GoFix en ejecución, SQL Server con catálogos cargados y Chrome instalado; Selenium Manager gestiona el controlador. La suite crea cuatro cuentas nuevas y publica un perfil técnico mediante la interfaz en la base configurada por GoFix. Usa un entorno de pruebas.

`appsettings.json` define la URL, el navegador y modo headless. Se pueden sobrescribir con `GOFIX_SELENIUM_BASE_URL`, `GOFIX_SELENIUM_BROWSER` (Chrome o Edge) y `GOFIX_SELENIUM_HEADLESS` (true o false). Las contraseñas se generan aleatoriamente en memoria; no se almacenan en el repositorio.

```powershell
dotnet build tests/GoFix.SeleniumTests
dotnet test tests/GoFix.SeleniumTests --list-tests
dotnet test tests/GoFix.SeleniumTests --filter "TestCategory=HU-01"
dotnet test tests/GoFix.SeleniumTests --filter "TestCategory=CP-01"
```

El reporte se genera en `reports/<fecha-hora>/index.html` y las capturas en `reports/screenshots/<fecha-hora>/`. Cada paso se adjunta al reporte como imagen incrustada. Las ejecuciones temporales están ignoradas; `reports/ejemplo/` puede versionarse manualmente.

## Limitaciones

La suite incluye HU-01 a HU-05. HU-05 CP-03 comprueba doble confirmación y lista vacía, pero termina con `Assert.Ignore` porque la UI exige fecha futura al crear y modificar: preparar una pendiente con fecha vencida requiere esperar a su vencimiento. NUnit registra el caso completo como omitido. HU-04 añade un segundo sector al perfil técnico de prueba y crea cuatro solicitudes para sus escenarios. HU-03 crea tres clientes adicionales y 23 solicitudes de preparación, más una solicitud que elimina lógicamente. En HU-02 la UI solo ofrece sectores atendidos por el técnico; no permite seleccionar uno fuera de cobertura. Las solicitudes y cuentas creadas permanecen en la base configurada. Los controles con `maxlength` impiden introducir el carácter excedente desde el teclado; la prueba verifica la restricción del navegador. El mensaje 401 es genérico y menciona bloqueo tanto con credenciales incorrectas como con cuenta bloqueada; el caso de bloqueo comprueba además que la contraseña correcta sea rechazada después de cinco fallos. El limitador se coordina dentro del proceso de pruebas; otras aplicaciones que usen la misma IP pueden consumir cuota y activar el reintento ante 429.
