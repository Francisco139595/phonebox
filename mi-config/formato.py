#!/usr/bin/env python3
"""Guarda o aplica "mi formato" de PhoneBox: páginas, apariencia, modo noche y clima.

    python3 mi-config/formato.py exportar   # agente en marcha -> mi-config/formato.json
    python3 mi-config/formato.py aplicar    # mi-config/formato.json -> agente en marcha

Habla con el agente de PhoneBox de esta computadora (http://127.0.0.1:8765), así que funciona igual en
Linux, Windows y macOS y no toca el archivo de configuración a mano. Solo usa la biblioteca estándar.
"""
import json
import sys
import urllib.request
from pathlib import Path

AGENTE = "http://127.0.0.1:8765/api/settings"
ARCHIVO = Path(__file__).with_name("formato.json")
# lo que es "el formato": se copia entero
SECCIONES = ["pages", "night", "homePage"]
# de "display" todo menos lo que es propio de cada equipo o privado
DISPLAY_FUERA = {"pin", "wallpaper"}
# del clima, la ciudad y cómo se muestra
CLIMA = ["city", "lat", "lon", "unit", "model", "autoLocate"]


def leer_agente():
    with urllib.request.urlopen(AGENTE, timeout=10) as r:
        return json.load(r), r.headers.get("X-Config-Version")


def exportar():
    cfg, _ = leer_agente()
    formato = {k: cfg.get(k) for k in SECCIONES}
    formato["display"] = {k: v for k, v in (cfg.get("display") or {}).items() if k not in DISPLAY_FUERA}
    formato["weather"] = {k: (cfg.get("weather") or {}).get(k) for k in CLIMA}
    ARCHIVO.write_text(json.dumps(formato, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(f"Guardado {ARCHIVO} ({len(formato['pages'] or [])} páginas)")


def aplicar():
    formato = json.loads(ARCHIVO.read_text(encoding="utf-8"))
    cfg, version = leer_agente()
    for k in SECCIONES:
        if k in formato:
            cfg[k] = formato[k]
    cfg.setdefault("display", {}).update(formato.get("display") or {})
    cfg.setdefault("weather", {}).update(formato.get("weather") or {})
    headers = {"Content-Type": "application/json"}
    if version:
        headers["X-Config-Version"] = version
    req = urllib.request.Request(AGENTE, data=json.dumps(cfg).encode("utf-8"), headers=headers, method="PUT")
    with urllib.request.urlopen(req, timeout=15) as r:
        print(f"Aplicado ({r.status}): {len(formato.get('pages') or [])} páginas, el teléfono se actualiza solo")


if __name__ == "__main__":
    accion = sys.argv[1] if len(sys.argv) > 1 else ""
    if accion == "exportar":
        exportar()
    elif accion == "aplicar":
        aplicar()
    else:
        sys.exit("Uso: formato.py exportar | aplicar")
