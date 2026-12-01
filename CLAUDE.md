# Instrucciones para Claude Code

Este repositorio es mi copia personal de PhoneBox. Respóndeme siempre en español.

- Antes de cualquier cosa, lee [MI-PHONEBOX.md](MI-PHONEBOX.md): explica mis cambios, mi formato del panel y cómo
  dejar cada computadora (Linux, Windows 10, Windows 11) igual que las demás.
- Si te pido «deja PhoneBox con mi formato» (o algo parecido), sigue la sección de mi sistema operativo en
  MI-PHONEBOX.md de principio a fin y dime al final qué hiciste y qué no se pudo.
- **Cada cambio que te pida se sube a GitHub**: al terminarlo, si cambié páginas o apariencia ejecuta
  `mi-config/formato.py exportar` (o `formato.ps1 exportar` en Windows), luego haz commit en `main` con un
  mensaje claro y `git push`. Si el push falla por falta de sesión, dímelo para que lo suba con GitHub Desktop.
- No instales la APK oficial de PhoneBox ni reinstales la app del teléfono salvo que haga falta: usa
  `mi-config/PhoneBox-mio.apk` (ver MI-PHONEBOX.md).
- No subas nunca claves, tokens, contraseñas, el PIN del panel ni `config.json` completos: solo `mi-config/formato.json`.
- El remoto `upstream` es el PhoneBox original (ersinkoc/phonebox); no se sube nada ahí.
