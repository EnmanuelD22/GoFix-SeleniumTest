# Matriz de pruebas

| Historia | Caso | Método | Qué verifica |
|---|---|---|---|
| HU-01 | CP-01 | `HU01_CP01_AccesoYSalida` | Acceso de cliente, ruta protegida y cierre de sesión. |
| HU-01 | CP-02 | `HU01_CP02_CredencialesInvalidasYProteccion` | Credenciales inválidas, formulario vacío y protección sin sesión. |
| HU-01 | CP-03 | `HU01_CP03_LongitudesYBloqueo` | Longitudes máximas y bloqueo tras cinco fallos. |
| HU-02 | CP-01 | `HU02_CP01_CrearSolicitudPendiente` | Alta desde la ficha y presencia en detalle y listado. |
| HU-02 | CP-02 | `HU02_CP02_ValidacionYPermisos` | Campos obligatorios, fecha pasada, cobertura y permisos. |
| HU-02 | CP-03 | `HU02_CP03_LimitesYEnvioDuplicado` | Longitudes, espacios y una sola creación ante doble envío. |
| HU-03 | CP-01 | `HU03_CP01_ListadoYDetalle` | Listado propio, filtro pendiente y detalle. |
| HU-03 | CP-02 | `HU03_CP02_PrivacidadYEliminada` | Privacidad, filtro vacío y detalle eliminado. |
| HU-03 | CP-03 | `HU03_CP03_LimitesYPaginacion` | Listados de cero, una y 21 solicitudes. |
| HU-04 | CP-01 | `HU04_CP01_EditarSolicitudPendiente` | Datos precargados, cambios válidos e historial. |
| HU-04 | CP-02 | `HU04_CP02_ValidacionesYCancelacion` | Validación, cobertura y protección tras cancelación. |
| HU-04 | CP-03 | `HU04_CP03_LimitesYSinCambios` | Límites y guardado sin cambios. |
| HU-05 | CP-01 | `HU05_CP01_EliminarPendiente` | Confirmación y ausencia en listados de cliente y técnico. |
| HU-05 | CP-02 | `HU05_CP02_ConservarYProteger` | Conservación, cancelación, privacidad y sesión. |
| HU-05 | CP-03 | `HU05_CP03_DobleConfirmacionYUltima` | Doble confirmación y estado vacío tras eliminar la última. |
