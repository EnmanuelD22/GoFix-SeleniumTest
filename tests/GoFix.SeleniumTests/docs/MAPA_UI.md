# Mapa de interfaz (revisión inicial)

- `/registro`: radio `name=rol`, `nombre`, `telefono`, `correo`, `contrasena`; botón Crear cuenta.
- `/acceso`: `correo` email, `contrasena` password, botón Iniciar sesión. El error 401 muestra «No se pudo iniciar sesión con esas credenciales».
- `/cuenta`: formulario con `nombre`, `telefono` y Guardar cambios.
- `/tecnico/perfil`: `descripcion`, selecciones de especialidades y sectores; Guardar perfil.
- `/tecnicos` y `/tecnicos/{id}`: filtros por especialidad y sector, ficha y Solicitar servicio.
- `/cliente/solicitudes` y `/tecnico/solicitudes`: listados con filtro de estado y paginación.
- Formulario de solicitud: `especialidadId`, `sectorId`, `titulo`, `descripcion`, `direccion`, `fechaPreferida`; Enviar solicitud o Guardar cambios.
- Eliminar abre diálogo «¿Eliminar esta solicitud?» con Conservar solicitud y Confirmar eliminación. Cancelar solicitud abre diálogo con `motivo` y Confirmar. Los estados son Pendiente, Aceptada, Rechazada, Cancelada, En proceso y Completada.

Los identificadores HTML generados por React son dinámicos; se prioriza `name`, etiquetas y roles.

## Acceso y registro: selectores y mensajes comprobados

Los identificadores de `Campo` se generan con `useId`; los controles usan `name` estable y etiquetas asociadas mediante `htmlFor`.

| Pantalla | Control | Selector / atributo |
|---|---|---|
| Registro | Tipo de cuenta | `input[name=rol]`, radio con valores `cliente` y `tecnico` |
| Registro | Nombre completo | `name=nombre`, requerido, longitud 2–100 |
| Registro | Teléfono | `name=telefono`, `type=tel`, patrón de 10–15 dígitos y prefijo opcional |
| Ambas | Correo electrónico | `name=correo`, `type=email`, requerido, máximo 254 |
| Ambas | Contraseña | `name=contrasena`, `type=password` inicialmente, máximo 128; en registro mínimo 12 |
| Ambas | Enviar | `form button[type=submit]`: Crear cuenta o Iniciar sesión |
| Ambas | Mostrar contraseña | botón con nombre accesible «Mostrar contraseña» |
| Ambas | Error | contenedor `[role=alert]` con foco y errores asociados con `aria-describedby` |

El registro exitoso lleva a `/acceso?registro=ok` y muestra «Tu cuenta está lista». El error 401 de acceso dice «No se pudo iniciar sesión con esas credenciales» y menciona el bloqueo de 15 minutos. Esa misma respuesta genérica se muestra para credenciales incorrectas y bloqueo; el ensayo comprueba que la contraseña correcta también es rechazada después de cinco fallos. Para 429 se muestra «Hay demasiados intentos. Espera un minuto y vuelve a intentarlo». Las rutas protegidas envían a `/acceso` cuando falta la sesión.

## HU-02: ficha y nueva solicitud

La ficha `/tecnicos/{id}` muestra el enlace «Solicitar servicio» a clientes y visitantes; al visitante lo lleva a acceso conservando el retorno. Para el técnico dueño muestra «Editar mi perfil» y para otro técnico indica que las solicitudes se envían desde una cuenta de cliente.

La ruta `/cliente/solicitudes/nueva?tecnico=<id>` muestra el formulario `form.requests-form`. Los `id` de `Campo` son dinámicos y los `name` son estables.

| Etiqueta | `name` | Control y restricciones |
|---|---|---|
| Especialidad | `especialidadId` | `select` obligatorio; solo cobertura del técnico |
| Sector | `sectorId` | `select` obligatorio; solo sectores atendidos |
| Título | `titulo` | `input` requerido, 10–120 caracteres |
| Descripción | `descripcion` | `textarea` requerido, 20–2000 caracteres |
| Dirección | `direccion` | `input` requerido, 10–300 caracteres |
| Fecha y hora preferidas | `fechaPreferida` | `datetime-local` obligatorio, con mínimo actual para altas |

El botón se llama «Enviar solicitud», seguido del enlace «Cancelar». Los errores de validación del servidor aparecen en `[role=alert]` con «Revisa los datos marcados e inténtalo de nuevo» y los de campo junto al control. Un título de espacios pasa la longitud nativa y el servidor lo rechaza tras eliminar espacios. En el detalle exitoso aparece el estado «Pendiente»; el listado de cliente contiene el título. Los máximos se aplican con `maxlength`, que impide introducir el carácter excedente desde el teclado.

## HU-03: listado y detalle

`/cliente/solicitudes` contiene navegación `aria-label="Filtrar por estado"` con pestañas Todas, Pendiente, Aceptada, Rechazada, Cancelada, En proceso y Completada. El resultado está en `section[aria-labelledby=lista-title]`, con contador `role=status`, tarjetas `.request-card`, enlaces al detalle y paginación «Anterior» / «Siguiente». Sin solicitudes se muestra «Todavía no tienes solicitudes»; sin coincidencias de filtro, «No hay solicitudes con este estado».

El detalle muestra título, estado, sección «Datos de la visita» con especialidad, sector, fecha preferida en `time[datetime]`, dirección y descripción; también muestra historial y, mientras esté pendiente, «Editar solicitud» y «Eliminar solicitud». Si el detalle es ajeno o se eliminó aparece un error `role=alert` con «La información solicitada ya no está disponible». El diálogo de eliminación contiene «Conservar solicitud» y «Confirmar eliminación».

## HU-04: edición y cancelación

En el detalle de una solicitud pendiente propia aparece el enlace «Editar solicitud», que abre `/solicitudes/{id}/editar`. La especialidad se presenta como texto y el técnico como resumen; no existen controles para cambiarlos. El selector `name=sectorId` muestra únicamente la cobertura activa del técnico.

El formulario `form.requests-form` precarga `titulo` (10–120), `descripcion` (20–2000), `direccion` (10–300), `sectorId` y `fechaPreferida` (`datetime-local`). El botón es «Guardar cambios». Los campos requeridos y longitudes usan validación nativa; el servidor devuelve un aviso `role=alert` con errores de campo si se guarda una fecha pasada o un título que queda vacío al recortarlo. En edición la fecha no lleva atributo `min`, así que el rechazo de fecha pasada ocurre en el servidor.

«Cancelar solicitud» abre un diálogo con `textarea[name=motivo]`, obligatorio y de 10–500 caracteres, y botones «Volver» y «Confirmar». Después el estado muestra «Cancelada» y el enlace de edición desaparece. Al intentar abrir la ruta de edición directamente, aparece «Solo puedes editar solicitudes pendientes».

El listado muestra el título, el estado, la especialidad, el sector y la fecha preferida; la descripción y la dirección se consultan en el detalle.

## HU-05: eliminación y listado del técnico

En el detalle pendiente del cliente, «Eliminar solicitud» abre un `dialog[open]` titulado «¿Eliminar esta solicitud?». El mensaje indica que dejará de aparecer en las listas del cliente y del técnico; «Conservar solicitud» cierra el diálogo y «Confirmar eliminación» confirma el borrado lógico. Tras confirmar, la interfaz navega a `/cliente/solicitudes`.

`/tecnico/solicitudes` presenta las solicitudes asignadas con el mismo listado y filtros. Una solicitud cancelada permanece en el listado, sin acción de eliminación. Para un detalle ajeno el aviso dice «La información solicitada ya no está disponible» y no muestra los datos. Sin sesión se redirige a acceso. Para una lista vacía el mensaje es «Todavía no tienes solicitudes».

La fecha preferida debe ser futura para crear o modificar una solicitud; desde la UI no se puede preparar inmediatamente una pendiente vencida. Puede existir después de que pase el tiempo.
