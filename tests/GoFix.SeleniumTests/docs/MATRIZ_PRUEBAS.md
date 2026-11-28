# Matriz de pruebas

| Historia | Caso | Método |
|---|---|---|
| HU-01 | CP-01 acceso y cierre | `HU01_CP01_AccesoYSalida` |
| HU-01 | CP-02 errores y protección | `HU01_CP02_CredencialesInvalidasYProteccion` |
| HU-01 | CP-03 límites y bloqueo | `HU01_CP03_LongitudesYBloqueo` |

| HU-02 | CP-01 creación | `HU02_CP01_CrearSolicitudPendiente` |
| HU-02 | CP-02 validación y permisos | `HU02_CP02_ValidacionYPermisos` |
| HU-02 | CP-03 límites y doble envío | `HU02_CP03_LimitesYEnvioDuplicado` |

| HU-03 | CP-01 listado y detalle | `HU03_CP01_ListadoYDetalle` |
| HU-03 | CP-02 privacidad y eliminada | `HU03_CP02_PrivacidadYEliminada` |
| HU-03 | CP-03 límites y paginación | `HU03_CP03_LimitesYPaginacion` |

| HU-04 | CP-01 edición pendiente | `HU04_CP01_EditarSolicitudPendiente` |
| HU-04 | CP-02 validación y cancelación | `HU04_CP02_ValidacionesYCancelacion` |
| HU-04 | CP-03 límites y guardado sin cambios | `HU04_CP03_LimitesYSinCambios` |

| HU-05 | CP-01 eliminación pendiente | `HU05_CP01_EliminarPendiente` |
| HU-05 | CP-02 conservación y permisos | `HU05_CP02_ConservarYProteger` |
| HU-05 | CP-03 doble confirmación, última y fecha vencida | `HU05_CP03_DobleConfirmacionYUltima` — omitida parcialmente: fecha vencida no preparable inmediatamente desde UI |
