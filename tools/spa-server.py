"""Statisk webserver med SPA-fallback.

Som `python3 -m http.server`, men ukendte stier (fx /magictouch)
får index.html, så Vue kan læse brugernavnet fra URL'en.

Brug:  python3 tools/spa-server.py 8080
"""
import http.server
import os
import sys

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 8080
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))


class SpaHandler(http.server.SimpleHTTPRequestHandler):
    def __init__(self, *args, **kwargs):
        super().__init__(*args, directory=ROOT, **kwargs)

    def send_head(self):
        if not os.path.exists(self.translate_path(self.path)):
            self.path = "/index.html"
        return super().send_head()


if __name__ == "__main__":
    print(f"Serverer {ROOT} på http://localhost:{PORT}")
    http.server.ThreadingHTTPServer(("", PORT), SpaHandler).serve_forever()
