# Mi PhoneBox

Esta es mi copia de [PhoneBox](https://github.com/ersinkoc/phonebox) con mis cambios y **mi formato** del panel.
La idea: conecto el teléfono a cualquier computadora (Linux, Windows 10 o Windows 11), le pido a Claude Code
que lea este archivo, y el teléfono queda igual en todas.

## Qué hay aquí

| Qué | Dónde |
| --- | --- |
| Mi formato: 9 páginas, apariencia, modo noche, clima | [`mi-config/formato.json`](mi-config/formato.json) |
| Script para guardar o aplicar el formato (Linux/macOS, o Windows con Python) | [`mi-config/formato.py`](mi-config/formato.py) |
| El mismo script para Windows sin Python | [`mi-config/formato.ps1`](mi-config/formato.ps1) |
| La app del teléfono ya compilada (la que tengo instalada) | [`mi-config/PhoneBox-mio.apk`](mi-config/PhoneBox-mio.apk) |

### Mis cambios sobre el PhoneBox original

- **Batería del PC** y **Ventiladores**: dos recuadros nuevos (`pcbattery`, `fans`). Leen `/sys/class/power_supply`
  y `/sys/class/hwmon`, así que **por ahora solo tienen datos en Linux**. En Windows salen como «Sin batería» y
  «Sin sensores de ventilador».
- **Ubicación automática del clima**: Ajustes › Clima › «Detectar ubicación automáticamente». El agente busca la
  ciudad por la IP del PC al arrancar y cada 3 horas (ipapi.co, con ipwho.is de respaldo). Funciona en todos los sistemas.
- Código: `agent/PhoneBox.Agent/Unix/UnixSystem.cs` (`Battery`, `Fans`), `WeatherLocationMonitor.cs`,
  `android/app/src/main/assets/www/widgets/basic.js` (`W.pcbattery`, `W.fans`), pruebas en `LinuxSysfsTests.cs`.

### Lo que NO se copia entre computadoras

- Los **botones del Control Deck** (`shortcuts`): abren programas con rutas y comandos de cada sistema. En cada
  computadora se configuran en Ajustes › Control Deck.
- El fondo de pantalla, el PIN y las claves (Steam, MQTT, Slack…): son de cada equipo o privados.

## La app del teléfono: no la reinstales en cada computadora

La app del teléfono es la misma para todas las computadoras: el panel se dibuja en el teléfono y cada computadora
solo le manda datos. **No hace falta compilarla ni instalarla otra vez.** Solo si el teléfono no la tiene:

```
adb install -r mi-config/PhoneBox-mio.apk
```

Está firmada con la llave de depuración de mi laptop con Linux. Una APK compilada en otra computadora tendría otra
firma y Android no la instala encima: habría que desinstalar la que hay (`adb uninstall net.oxog.phonebox.deskpanel`)
y emparejar otra vez. Por eso los cambios de la app del teléfono se compilan en la laptop con Linux y se guarda
aquí la APK nueva.

**Nunca instales la APK oficial de PhoneBox** ni dejes que el agente la instale: tiene otra firma.

## Puesta en marcha en Windows 10 y Windows 11

Lo mismo para los dos. Le digo a Claude Code: *«lee MI-PHONEBOX.md y deja PhoneBox con mi formato»*.

1. **Clonar** este repositorio (o `git pull` si ya está).
2. **Apagar las actualizaciones automáticas** antes que nada, para que el agente no ponga la versión oficial ni
   intente cambiar la app del teléfono: en `%APPDATA%\PhoneBox\config.json`, dentro de `"updates"`, poner
   `"auto": false` (o en http://127.0.0.1:8765 › General › Actualizaciones). Si PhoneBox aún no está instalado,
   hacerlo después del paso 4.
3. **Compilar el agente** (hace falta el SDK de .NET 10: `winget install Microsoft.DotNet.SDK.10`):
   ```
   dotnet publish agent/PhoneBox.Agent -c Release -f net10.0-windows10.0.19041.0 -r win-x64 --self-contained true -p:PublishSingleFile=true -o dist\agente
   ```
   (En una PC con Windows en ARM: `-r win-arm64`.) No uses `scripts\build.ps1`: también compila la APK y pide el SDK de Android.
4. **Instalar el agente**: cerrar PhoneBox (`taskkill /IM PhoneBoxAgent.exe /F`), guardar una copia de
   `%LOCALAPPDATA%\PhoneBox\app` (por ejemplo como `app.respaldo`), copiar encima el contenido de `dist\agente` y
   volver a abrir `%LOCALAPPDATA%\PhoneBox\app\PhoneBoxAgent.exe`. Si PhoneBox nunca se instaló en esa computadora,
   crear la carpeta y copiar ahí; la primera vez el agente crea `%APPDATA%\PhoneBox\config.json`.
5. **Conectar el teléfono por USB** (con depuración USB permitida para esa computadora). Si el teléfono no tiene la
   app, instalar `mi-config/PhoneBox-mio.apk` como se explica arriba.
6. **Aplicar mi formato**, con el agente en marcha:
   ```
   powershell -ExecutionPolicy Bypass -File mi-config\formato.ps1 aplicar
   ```
   (o `python mi-config\formato.py aplicar` si hay Python). El teléfono cambia solo en unos segundos.
7. Comprobar en el teléfono que la primera página tiene reloj, clima, música y los seis recuadros.

## En la laptop con Linux

- Repositorio: `~/Escritorio/PhoneBox`. Agente instalado en `~/.local/share/PhoneBox/app` (servicio de usuario
  `phonebox`), ajustes en `~/.config/PhoneBox/config.json`, actualizaciones automáticas apagadas.
- Compilar e instalar el agente: `./scripts/build.sh linux-x64`, luego parar el servicio, extraer el `.tar.gz`
  de `dist/` en `~/.local/share/PhoneBox/app` y arrancarlo (`systemctl --user stop|start phonebox`).
- Compilar la app del teléfono: `cd android && JAVA_HOME=~/.local/opt/jdk17 ANDROID_HOME=~/Android/Sdk ./gradlew assembleRelease`,
  instalar con `adb install -r app/build/outputs/apk/release/app-release.apk` y copiarla a `mi-config/PhoneBox-mio.apk`.

## Guardar un cambio de formato

Después de cambiar páginas o apariencia en cualquier computadora:

```
python3 mi-config/formato.py exportar        # o: powershell -ExecutionPolicy Bypass -File mi-config\formato.ps1 exportar
git add -A && git commit -m "Formato: <qué cambió>" && git push
```

En las demás computadoras: `git pull` y aplicar el formato (paso 6).

## Traer novedades del PhoneBox original

```
git fetch upstream && git merge upstream/main
```

Luego compilar, probar (`dotnet test agent/PhoneBox.Agent.Tests`) e instalar otra vez.
