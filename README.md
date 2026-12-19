# GameBridge Xbox 0.1 experimental
Derivado del receptor OberonRemote 1.2.0 de SamsidParty: https://github.com/SamsidParty/OberonRemote . Licencia original incluida. Publica el código completo de las modificaciones en un repositorio público; no publicar en Microsoft Store.

## Compilar
Sube el contenido de esta carpeta a un repositorio público nuevo de GitHub. Conserva `.github/workflows/build.yml`. Actions > Build Xbox > Run workflow. Si finaliza correctamente, descarga el artefacto GameBridge-Xbox-x64. Alternativamente usa Visual Studio 2022 con herramientas UWP y SDK 26100. No se ha compilado aquí: el entorno es Linux. El workflow genera un certificado de prueba; puede requerir confianza en el dispositivo. No distribuyas claves privadas.

## Instalar y probar
En Xbox Device Portal instala el paquete x64 y sus dependencias, si se generan. No desinstales Oberon original: la identidad del paquete es diferente. Abre GameBridge Xbox como App. En el iPhone inicia GameBridge, misma red local. Añade la IP del iPhone y selecciona el remoto. Pulsa «2º plano» para consultar la solicitud de ejecución extendida. Allowed significa permiso concedido, no prueba de persistencia. Abre otra app y comprueba el contador de conexiones en iPhone a los 30 segundos y 5 minutos. Si se desconecta, regresa y comprueba el estado. Si no se desconecta, prueba entradas en la otra app. Si Xbox rechaza la instalación por la capacidad restringida, no se ha demostrado soporte para este método.

## Cambios y límites
Conserva el mecanismo original de audio de fondo e inyección de Oberon; añade ExtendedExecutionForegroundSession Unconstrained y diagnóstico visible. Cliente WebSocket con timeout, cancelación, ensamblado de fragmentos y cuatro ranuras de 25 bytes, puerto 26401, solicitud FA. No añade DSU ni controlador virtual del sistema. No incluye reconexión automática: selecciona el remoto de nuevo. No garantiza compatibilidad universal ni ejecución en segundo plano. No probado en Xbox ni compilado en Windows. Si falla la compilación, conserva el log de Actions.
