# Ollama Desktop

---

> **Sprachen:** [English](README.md) | [Deutsch](README.de.md)

---

> [!WARNING]
> **Entwicklung eingestellt:** Die aktive Weiterentwicklung für **Ollama Desktop** wird eingestellt. Für diese Anwendung werden künftig nur noch Bug Fixes geliefert.
> Die Weiterentwicklung findet nun im neuen Projekt **[Ollama Web Client](https://github.com/barni007-pro/ollama-web-client)** statt.

**Ollama Desktop** ist eine grafische Benutzeroberfläche (GUI) für **Ollama** unter Windows (entwickelt mit .NET 8 / Windows Forms). Sie ermöglicht es dir, lokal und remote gehostete KI-Modelle komfortabel zu steuern, Parameter fein abzustimmen, Antworten in Echtzeit zu streamen, VRAM und laufende Modelle zu überwachen sowie autonome Workflows auszuführen.

---

![Ollama Desktop Screenshot](./screenshots/response_html.png)

---

### ✨ Highlights
* **🤖 SSH Bot (Autonomer KI-Agent):** Exklusives Feature! Verwandelt die App in einen autonomen Systemadministrator, der Server über SSH (mit integriertem xterm.js-Terminal) verwaltet, Befehle ausführt und selbstständig auf Terminal-Ausgaben reagiert.
* **⚡ Echtzeit-Streaming & Live-Statusmeldungen:** Streame Modellantworten Token für Token mit detaillierten Statusmeldungen (Ladeprüfung via `/api/ps`, Prompt-Prefill, Thinking-Phase, Antwortgenerierung sowie abschließende Zusammenfassung mit Tokens/s-Metriken).
* **📊 Universeller VRAM-Rechner (Dual-GPU & KV-Cache-Quantisierung):** Architekturabhängige VRAM-Berechnung auf Basis von GGUF-Tensor-Metadaten (`/api/show`) mit Unterstützung für hybride Architekturen (z. B. Gemma 3/4 Sliding Windows, Qwen 3.5 SSM-Layer), **Dual-GPU**-Verteilung, konfigurierbarem System-Basis-Overhead und **KV-Cache-Quantisierung** (`f16`, `q8_0`, `q4_0`).
* **🌐 Ollama Server Manager & Cloud-/Remote-Unterstützung:** Verbinde dich sowohl mit lokalen Ollama-Servern (`http://`) als auch mit Ollama Cloud, Remote-Instanzen und Reverse-Proxies (`https://`) inklusive Bearer-API-Key-Authentifizierung. Verwalte, wechsle, importiere und exportiere (`*.server.json`) mehrere Server-Profile.
* **🖥️ Live-Prozessmonitor (`/api/ps`):** Nicht-modales Fenster zur Echtzeit-Überwachung aktuell im Speicher geladener Modelle – inklusive aktiver Kontextlänge, echter Modelldateigröße (`/api/tags`), Speicherbelegung, GPU/VRAM- vs. CPU/RAM-Offload-Anteil und lokaler Ablaufzeit.
* **🔊 Native Sprachausgabe / Text-to-Speech (TTS):** Volle Unterstützung für sprachfähige Modelle (z. B. `lfm3-audio`, `lfm3-omni`, `phonon`) über `/v1/audio/speech` mit eigenem Speech-API-Schalter, dynamischer Stimmenauswahl und eingebettetem HTML5-Audioplayer.
* **🎙️ Live-Sprachtranskription (Whisper AI):** Lokale Offline-Sprachdiktate in Echtzeit direkt in dein Prompt-Feld. Unterstützt durch Whisper AI mit intelligenter Sprachpausen-Erkennung (VAD), die Hintergrundrauschen filtert und stumme Phasen automatisch wegschneidet, um Halluzinationen zu verhindern.
* **🎧 Permanente Audiogeräte-Konfiguration:** Dynamisches Umschalten zwischen mehreren Mikrofonen oder Eingabegeräten über ein schnelles Rechtsklick-Kontextmenü, das für beide Audio-Buttons synchronisiert ist. Deine Auswahl wird automatisch gespeichert.
* **👁️ Multimodale Vision- & Audio-Unterstützung:** Binde Bilder (`.jpg`, `.png`), Screenshots, Audiodateien (`.wav`, `.mp3`) oder direkte Mikrofonaufnahmen nahtlos in deine Unterhaltungen ein (z. B. mit `llava` oder `gemma4`).
* **🔍 Automatische Fähigkeits-Erkennung & Validierung:** Erkennt Modellfähigkeiten (`completion`, `vision`, `audio`, `speech`, `diffusion`, `tools`, `thinking`, `embedding`, `rerank`, `decision`, `insert`) sowie die native `context_length` dynamisch aus den Ollama-Metadaten und warnt, wenn aktivierte Schalter oder Anhänge nicht unterstützt werden.
* **💾 Chats & Kontexte speichern/laden + Verzweigung (Branching):** Springe im Verlauf vor und zurück (`<-` / `->`), verzweige Unterhaltungen ab jedem beliebigen Schritt mit modellgebundener Kontexterhaltung, exportiere/lade komplette Sitzungen (`*.chat.json`) oder rohe Kontextdateien (`*.cnt`) und exportiere Antworten als **PDF**, **HTML** oder **Markdown**.
* **📄 Dateien einlesen & 📚 RAG-Tool:** Importiere Textdateien (`.pdf`, `.txt`, `.json`) direkt in deinen Prompt-Kontext oder chatte über lokale Schlüsselwort-/Synonym-Extraktion mit großen Dokumenten (`.pdf`/`.txt`).
* **🎯 Decision Tool (`/v1/systemone`):** Unterstützung für spezialisierte Klassifikations- und Entscheidungsmodelle (z. B. `tev1`, `clef`, `clef-flash`, `nimble`, `laya`) mit strukturierten `questions`-JSON-Schemas (`noul`, `choice`, `score`) inklusive optionaler Vision-Eingaben.
* **🧠 Thinking-Modus & ⏱️ Performance-Analyse:** Steuere Reasoning-/Thinking-Modelle mit eigenem Thinking-Viewer, prüfe detaillierte Laufzeitstatistiken (Ladezeit, Prompt- & Antwort-Tokens/s) und verfolge die verstrichene Anfragezeit über einen Live-Timeout-Fortschrittsbalken.
* **🛠️ Tools & Function Calling:** Lokale Ausführung von Python-Code, automatisch ausgelöst durch das Modell.
* **📦 JSON-Modus:** Erzwinge strukturierte Antworten anhand eines eigenen JSON-Schemas.
* **💻 Code-Ausführung:** Automatische Extraktion und direkte Ausführung von Python-, PowerShell-, Batch- oder HTML/JavaScript-Codeblöcken (synchronisiert mit dem gewählten Chat-Schritt).
* **🧮 Formel-Ausgabe:** Saubere Darstellung mathematischer Formeln (LaTeX-Unterstützung).
* **🎨 Bildgenerierung:** Unterstützung für Diffusions-/Bildgenerierungsmodelle wie `x/z-image-turbo` und `x/flux2-klein`.

---

### 📥 [Aktuelle Version herunterladen](https://github.com/barni007-pro/ollama_desktop_client/releases/latest)

Du hast die Wahl zwischen der **Portable**-Version (keine Installation erforderlich) und der **Setup**-Version (Standard-Installation).

## 📦 Installation & Setup

### 🚀 Option 1: Portable-Version
1. **Download:** Lade die `Ollama_Desktop_Portable_x.x.x.x.zip` von der [Releases](https://github.com/barni007-pro/ollama_desktop_client/releases)-Seite herunter.
2. **Entpacken:** Entpacke das Archiv in einen Ordner deiner Wahl.
3. **Starten:** Führe die `Ollama_Desktop.exe` direkt aus dem entpackten Ordner aus.

### 💻 Option 2: Setup-Version (Installer)
1. **Download:** Lade die `Ollama_Desktop_Setup_x.x.x.x.zip` von der [Releases](https://github.com/barni007-pro/ollama_desktop_client/releases)-Seite herunter.
2. **Entpacken:** Entpacke die Installationsdatei aus dem ZIP-Archiv.
3. **Installieren:** Führe die Setup-Datei aus und folge den Anweisungen auf dem Bildschirm.
4. **Starten:** Öffne die Anwendung nach der Installation über das Startmenü oder die Desktop-Verknüpfung.

---

> [!IMPORTANT]
> **Ollama-Server:** Stelle sicher, dass dein lokaler Ollama-Server im Hintergrund läuft (Terminal: `ollama serve`), oder konfiguriere einen Remote-/Cloud-Server über den **Server Manager**.
> **Whisper-Modell:** Für die Live-Sprachtranskription lädt die Anwendung standardmäßig die Datei `ggml-base.bin` aus dem Startordner der Anwendung. Wenn du ein anderes mehrsprachiges GGML-Whisper-Modell (z. B. `ggml-tiny.bin`) verwenden möchtest, lege es im Startordner ab und benenne es in `ggml-base.bin` um.

---

## 🖼️ UI-Übersicht

<details>
  <summary><b>Hier klicken: Screenshots aller Registerkarten anzeigen (Bilder zum Vergrößern anklicken)</b></summary>

| Tab: Model Info | Tab: Model Parameter |
| :---: | :---: |
| [![Model Info](./screenshots/model_info.png)](./screenshots/model_info.png) | [![Model Parameter](./screenshots/model_parameter.png)](./screenshots/model_parameter.png) |
| **Tab: Tools** | **Tab: RAG Tool** |
| [![Tools](./screenshots/tools.png)](./screenshots/tools.png) | [![RAG Tool](./screenshots/rag_tool.png)](./screenshots/rag_tool.png) |
| **Tab: Decision Tool** | **Tab: Request JSON** |
| [![Decision Tool](./screenshots/decision_tool.png)](./screenshots/decision_tool.png) | [![Request JSON](./screenshots/request_json.png)](./screenshots/request_json.png) |
| **Tab: Response JSON** | **Tab: Response MarkDown** |
| [![Response JSON](./screenshots/response_json.png)](./screenshots/response_json.png) | [![Response MarkDown](./screenshots/response_markdown.png)](./screenshots/response_markdown.png) |
| **Tab: Response HTML** | **Tab: Code Parameter** |
| [![Response HTML](./screenshots/response_html.png)](./screenshots/response_html.png) | [![Code Parameter](./screenshots/code_parameter.png)](./screenshots/code_parameter.png) |
| **Tab: Code Block** | **Tab: SSH Bot** |
| [![Code Block](./screenshots/code_block.png)](./screenshots/code_block.png) | [![SSH Bot](./screenshots/ssh_bot.png)](./screenshots/ssh_bot.png) |

</details>

---

## 🚀 Schnellstart

1. **Ollama-Server starten:** Starte den Ollama-Server im Hintergrund (Terminal: `ollama serve`) oder wähle im **Server Manager** einen Remote-Server aus.
2. **LLM-Liste laden:** Klicke oben links in der App auf **Get LLM List**, um deine verfügbaren Modelle zu laden.
3. **Modell auswählen:** Wähle ein Modell aus dem Dropdown-Menü im Prompt-Bereich (z. B. `llama3`, `gemma4` oder `qwen3.5`).
4. **Prompt ausführen:** Gib deine Frage ein und drücke **Enter** (oder den **Play-Button ▶**). Mit **Shift + Enter** fügst du einen Zeilenumbruch ein.

*Tipp: Stelle sicher, dass die Serveradresse oben links korrekt ist (Standard: `localhost:11434`). Remote-HTTPS-Server und API-Keys lassen sich bequem im Server Manager speichern. Mit `Shift + F12` kannst du einen Live-PowerShell-Debug-Log-Monitor öffnen.*

---

## 💬 Konversationsmodus, Multimodale Unterstützung & Verlaufs-Verzweigung

Die gesamte Chat- und Konversationsfunktionalität ist vollständig in den **Generate-Modus** integriert. Dadurch stehen dir multimodale Eingaben (Bilder, Screenshots, Audiodateien und Sprachaufnahmen) auch direkt während laufender Mehrrunden-Gespräche zur Verfügung.

* **Integrierter Konversationsverlauf:** Aktiviere **Use Last Context**, damit der Gesprächskontext bei jedem neuen Prompt fortgeführt wird. Der Tab **Response HTML** zeigt den gesamten Gesprächsverlauf an und stellt Benutzereingaben übersichtlich als Sprechblasen dar.
* **Multimodale Eingaben (Vision & Audio):** Hänge Bilder (`.jpg`, `.png`), Screenshots, Audiodateien (`.wav`, `.mp3`) oder Mikrofonaufnahmen über die Buttons im Prompt-Bereich direkt an jede Anfrage an.
* **Verlaufs-Navigation & Verzweigung (Branching):** Mit den Navigations-Buttons (`<-` / `->`) blätterst du durch frühere Schritte. Metriken, Token-Zahlen und extrahierte Codeblöcke aktualisieren sich dabei dynamisch. Sendest du von einem früheren Schritt aus einen neuen Prompt ab, verzweigt die Unterhaltung automatisch ab genau diesem Punkt.
* **Modellgebundene Kontexterhaltung:** Kontext-Tokens sind fest an das jeweilige Modell gebunden. Ein temporärer Modellwechsel verwirft den Kontext des vorherigen Modells nicht; eine visuelle Statusanzeige zeigt an, ob der aktive Kontext zum aktuell gewählten Modell passt.
* **Sitzungen speichern & laden:** Exportiere vollständige Unterhaltungen als `*.chat.json`-Datei oder speichere/lade rohe Modell-Kontextdateien (`*.cnt`), um Gespräche später exakt fortzusetzen.

---

## 📊 VRAM-Rechner & Live-Prozessmonitor

### VRAM-Rechner (Tab: Model Info)
Der integrierte **VRAM-Rechner** wertet GGUF-Tensor-Metadaten über `/api/show` aus, um den tatsächlichen Speicherbedarf bereits vor dem Start präzise zu berechnen:
* **Architekturabhängiger KV-Cache:** Berücksichtigt hybride Architekturen (z. B. Gemma 3/4 Sliding-Window-Attention und Qwen 3.5 SSM-/Recurrent-Layer) sowie den Compute-Graph-Overhead.
* **Dual-GPU-Simulation:** Konfiguriere VRAM-Kapazität und System-Basis-Overhead getrennt für **GPU 1** (`VRAM` / `VRAM Base`) und **GPU 2** (`VRAM1` / `VRAM1 Base`). Simuliert die Multi-GPU-Logik von Ollama (Einzel-GPU, wenn das Modell passt, ansonsten proportionale Aufteilung) inklusive separater Balken pro GPU und RAM-Offload-Warnungen.
* **KV-Cache-Quantisierung:** Wähle deinen `OLLAMA_KV_CACHE_TYPE` (`f16`, `q8_0` oder `q4_0`) für exakte GGML-Blockgrößenberechnungen.
* **Kontextgrößen-Synchronisation (`num_ctx`):** Aktiviere **Use num_ctx** direkt per Schalter und wähle Kontextgrößen bis zu 2 Mio. Tokens – bidirektional synchronisiert mit der Options-Tabelle im Tab *Model Parameter*.

### Live-Prozessmonitor (`/api/ps`)
Öffne das nicht-modale Fenster **Ollama Running Models**, um laufende Modelle in Echtzeit zu überwachen – inklusive aktiver Kontextlänge, tatsächlicher Dateigröße (`/api/tags`), belegtem Speicher, GPU/VRAM-Offload-Anteil und lokaler Ablaufzeit.

---

## 🤖 SSH Bot (Autonomer KI-Agent) — 🌟 Alleinstellungsmerkmal

Der integrierte SSH Bot verwandelt Ollama Desktop in einen **vollautomatisierten Linux-Systemadministrator**. Im Gegensatz zu anderen Clients, die nur Code generieren, kann sich diese App direkt per SSH mit deinem Server verbinden (inklusive eingebettetem **xterm.js**-Terminal), Probleme analysieren und autonom beheben!

* **Autonome Ausführung:** Gib ein Ziel vor (z. B. "Analysiere den Webserver und behebe den Fehler"). Die KI verbindet sich über SSH, führt Befehle aus, liest die Terminal-Antwort (inklusive intelligenter RegEx-Erkennung für den Shell-Prompt) und plant selbstständig den nächsten logischen Schritt.
* **Sudo-Unterstützung:** Die App fängt Passwortabfragen (`sudo`) nahtlos ab und übermittelt automatisch das hinterlegte Passwort, ohne den Fluss des Agenten zu unterbrechen.
* **Sicherheitsleitplanken:** Du behältst die volle Kontrolle. Begrenze die maximalen Schritte des Agenten (Schutz vor Endlosschleifen) und wähle, ob der Bot **vollständig autonom agieren darf (Auto-Execute)** oder ob er jeden Befehl zuerst zur manuellen Freigabe vorschlagen soll.
* **Eigene Rollen:** Passe die Response- und System-Prompts an, um dem Bot spezifische Profile zuzuweisen (z. B. Security Auditor, Netzwerk-Admin), und speichere/lade Server-Profile als `*.ssh.json`.

---

## 🛠 Modell-Parameter & Betriebs-Schalter

### 1. Streaming, Thinking & Speech API
* **Streaming-Modus:** Aktiviert die Echtzeit-Ausgabe während der Generierung inklusive Live-Statuszeilen und Performance-Metriken.
* **Thinking-Modus:** Aktiviert die Gedankenausgabe für Reasoning-Modelle, erlaubt die Wahl des Thinking-Levels und zeigt den Denkprozess über den **Thinking**-Button an.
* **Speech API (`/v1/audio/speech`):** Schalter für native Text-to-Speech-Generierung. Wird bei Modellen mit `speech`-Fähigkeit automatisch vorausgewählt und bietet eine dynamische Stimmenauswahl sowie einen eingebetteten HTML5-Audioplayer.

### 2. System Prompt
Definiere die "Persönlichkeit" der KI (z. B. "Du bist ein erfahrener Entwickler"). Aktiviere **Use System Prompt**, um diese Anweisung bei deinen Anfragen mitzusenden.

### 3. Ausgabeformat (JSON Mode)
Zwinge das Modell, exakt in einem definierten **JSON-Schema** zu antworten – ideal für Entwickler, die strukturierte Daten benötigen.

### 4. Content Prompt
Erweitert deine Eingabe um angehängte textbasierte Dateien wie `.txt`, `.json` oder `.pdf`.

### 5. Options-Parameter
| Parameter | Beschreibung |
| :--- | :--- |
| `temperature` | **Kreativität.** `0.0` ist deterministisch; `0.7-0.8` ist natürlich (Standard); `1.2+` ist experimentell. |
| `top_p` | **Nucleus Sampling.** Berücksichtigt Wörter, die eine kumulative Wahrscheinlichkeit `P` erreichen. |
| `num_ctx` | **Kontextfenster.** Bestimmt, wie viele Tokens das Modell gleichzeitig verarbeiten kann. `2048` ist Standard; `4096-8192+` für Dokumente. |
| `repeat_penalty` | Verhindert, dass das Modell Wörter wiederholt (empfohlen: `1.1-1.2`). |
| `seed` | Ein fester Wert (z. B. `42`) stellt sicher, dass derselbe Prompt mit denselben Parametern immer dieselbe Antwort liefert. |

*Du kannst manuell eigene Parameter hinzufügen (auch Diffusions-Parameter wie `width`, `height`, `num_steps`, `cfg_scale`), indem du auf die leere Zeile (mit `*` markiert) in der Tabelle klickst. Alle Parameter-Profile lassen sich als `*.model.json` speichern und laden.*

---

## 🛠 Tools & Function Calling
Die Registerkarte **Tools** macht das LLM zu einem Agenten, der automatisch Aufgaben wie Wetterabfragen oder Berechnungen durchführen kann.
* **Tool JSON:** Definiere hier deine API-Schnittstelle im JSON-Format als Schema-Referenz für das Modell.
* **Python-Code:** Hinterlege die Logik, die lokal ausgeführt werden soll. Die App führt diesen Code automatisch aus, sobald das Modell das Tool anfordert, und bindet das Ergebnis in die endgültige Antwort ein.

---

## 📄 RAG-Tool (Chat mit Dokumenten)
Lade `.txt`- oder `.pdf`-Dateien hoch, um sie als lokale Wissensbasis zu nutzen.
* **Workflow:** Die App teilt die Datei in Sätze auf, extrahiert Schlüsselwörter/Synonyme aus deiner Anfrage und stellt dem LLM die passenden Textpassagen als Hintergrundwissen zur Verfügung.
* **Delta-Parameter:** Steuert, wie viel Kontext (`0–9` Sätze vor und nach einem Treffer) an das Modell gesendet wird.

---

## 🎯 Decision Tool (`/v1/systemone`)
Integriere spezialisierte Klassifikations- und Entscheidungsmodelle (z. B. `tev1`, `clef`, `clef-flash`, `nimble`, `laya`) über den `/v1/systemone`-Endpunkt von Ollama.
* **Status- & Vision-Eingabe:** Dein regulärer Haupt-Prompt dient als auszuwertender Zustand (`state`); angehängte Bilder werden bei Vision-fähigen Entscheidungsmodellen automatisch mitgesendet.
* **Questions JSON:** Definiere strukturierte Entscheidungsfragen mit Unterstützung für `noul` (Ja/Nein- bzw. Wahrscheinlichkeits-Klassifikation), `choice` (Kategorisierung aus mehreren Optionen) und `score` (numerische Bewertung/Skalierung).

---

## 💻 Code-Generierung & Ausführung
Extrahiere und führe Code in Python, PowerShell, Batch oder HTML/JavaScript direkt in der App aus.
* **Execute List:** Definiere deine Interpreter-Pfade (z. B. `python.exe`) im Tab **Code Parameter**.
* **Tab Code Block:** Nummeriertes Dropdown aller extrahierten Codeblöcke (automatisch synchronisiert mit dem aktuell angezeigten Chat-Schritt), Syntax-Highlighting, Speichern als Datei sowie **UseShellExecute**-Schalter zur Wahl zwischen erfasster Konsolenausgabe im Hintergrund oder einem externen Fenster.

---

## ⚖️ Lizenzen & Drittanbieter-Komponenten

Ollama Desktop nutzt verschiedene Open-Source-Bibliotheken und Komponenten von Drittanbietern:

* **Ollama_Desktop:** [MIT-Lizenz](https://opensource.org/licenses/MIT)
* **Newtonsoft.Json:** [MIT-Lizenz](https://opensource.org/licenses/MIT)
* **Scintilla5.NET:** [MIT-Lizenz](https://opensource.org/licenses/MIT)
* **SSH.NET:** [MIT-Lizenz](https://opensource.org/licenses/MIT)
* **xterm.js:** [MIT-Lizenz](https://github.com/xtermjs/xterm.js/blob/master/LICENSE) (Integrierter Terminal-Emulator für den SSH Bot).
* **Whisper.net & Whisper.net.Runtime:** [MIT-Lizenz](https://github.com/sandrohanea/whisper.net/blob/main/LICENSE) (Wrapper für ggerganovs whisper.cpp).
* **NAudio:** [MIT-Lizenz](https://github.com/naudio/NAudio/blob/master/license.txt) (Funktionen für Audio-Wiedergabe und -Aufnahme).
* **WebView2:** Microsoft Corporation Desktop Extension Utilities.
* **Markdig:** [BSD 2-Clause "Simplified" License](https://github.com/xoofx/markdig/blob/master/license.txt).
* **PdfPig:** [Apache-Lizenz 2.0](http://www.apache.org/licenses/LICENSE-2.0).
* **Siticone.NetCore.UI:** Proprietäre Lizenz für UI-Komponenten.

---

## ☕ Unterstützung
Ollama Desktop ist kostenlos und Open-Source. Wenn du die Entwicklung unterstützen möchtest, kannst du über PayPal spenden:

**[Über PayPal spenden](https://www.paypal.com/cgi-bin/webscr?cmd=_donations&business=r.barnstorf@online.de&currency_code=EUR&source=url)**

Empfänger: `r.barnstorf@online.de`
