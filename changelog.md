# devCli v1.0.0

**Veröffentlichungsdatum:** 17. Dezember 2026

Mit Version 1.0.0 erhält `devCli` eine umfassende Neugestaltung und dient nun als vollwertiges Entwicklungswerkzeug für Entwickler. Das Release umfasst eine moderne Benutzeroberfläche, automatische Verwaltung von Changelogs und Patchnotes sowie neue Funktionen zur Interaktion mit Git-Repositorys (Commit, Push).

## Highlights

### Neue Entwicklungsbefehle: Commit und Push

`devCli` erweitert sein Kommandozeilen-Interface um Befehle zur direkten Verwaltung von Git-Repositorys. Entwickler können nun Änderungen committen und zum Remote-Server drücken, indem sie die CLI verwenden. Diese Funktionen vereinfachen den Workflow und automatisieren Routineaufgaben.

### Automatische Changelog-Erstellung

Die Anwendung kann jetzt automatisch Changelogs für neue Versionen generieren. Dazu wird ein spezieller Dienst genutzt, der die Unterschiede zwischen Releases analysiert und strukturierte Dokumentation erstellt. Dies reduziert den manuellen Aufwand bei der Freigabe von Updates erheblich.

### Verbesserte Prompt-Engine

Das interne System zur Verarbeitung von KI-Prompts wurde überarbeitet. Die Anwendung unterstützt nun deutlich längere Kontextfenster für künstliche Intelligenz, was komplexere Anfragen ermöglicht und die Qualität der generierten Texte verbessert.

## Neue Funktionen

### CLI-Befehle für Git-Operationen

Die Kommandozeile erhielt neue Befehle `gitcommit` und `gitpush`.
Diese ermöglichen:
-   **Commit:** Committen aller oder spezifizierter Änderungen mit einer automatisch generierten Nachricht (basierend auf dem Diff).
-   **Push:** Drücken der Commits zum Remote-Repository, optional nach dem Staging aller Änderungen.
-   Die Befehle arbeiten sowohl lokal als auch durch Angabe eines Repository-Pfads (`--repo`).

### Generierung von Changelogs via CLI

Über den neuen Unterbefehl `create changelog` kann eine Dokumentation des aktuellen Releases erstellt werden. Der Dienst nutzt das bereitgestellte Git-Diff und Metadaten (YAML), um ein professionelles Changelog im Markdown-Format zu generieren.

## Verbesserungen

### Benutzeroberfläche der CLI

Die Standard-Hilfenachrichtigung wurde überarbeitet und bietet eine übersichtliche Übersicht aller verfügbaren Befehle (`create`, `gitcommit`, `gitpush`, `help`).
-   Die Hilfe wird farbig hervorgehoben für bessere Lesbarkeit.
-   Eine klare Struktur zeigt Syntax und Optionen (z.B. `--repo`, `-v`).
-   Falsche oder fehlende Argumente werden nun verständlich gemeldet.

### Fehlerbehandlung und Stabilität

Die Behandlung von Prompt-Vorlagen wurde verbessert. Der Pfad zur Abrufung dieser Dateien (`patchnotes-prompt.md` bzw. `changelog-prompt.md`) wurde angepasst, um sicherzustellen, dass sie korrekt gefunden werden, unabhängig davon, wo die Anwendung ausgeführt wird (z.B. im Arbeitsverzeichnis vs. als installierter Dienst).
-   Durch den Wechsel zu `AppContext.BaseDirectory` wird sicheres Laden von Assets garantiert.

### KI-Processing Grenzen

Die Kapazität zur Verarbeitung von AI-Prompts wurde erweitert. Das Limit für Eingabetokens wurde erhöht, um komplexere Kontexte und längere Analysen ohne Abbruch der Anfrage zu ermöglichen.
-   Erhöhung der Token-Grenze auf 65.536 (von zuvor ca. 32.768).

## Fehlerbehebungen

### Konsistente Ordnerstruktur für Assets

Es wurde ein Verhalten behoben, bei dem Vorlage-Markdown-Dateien (`patchnotes-prompt.md`, `changelog-prompt.md`) nicht korrekt in die Ausgabesammlung kopiert oder geladen wurden.
-   **Behebung:** Die Projektdatei (`devCli.csproj`) wurde aktualisiert, um sicherzustellen, dass diese Dateien unter `<CopyToOutputDirectory>` stehen und zuverlässig verfügbar sind.

### Verzeichnisabhängigkeit beim Laden von Templates

Ein Problem wurde behoben, durch den das Tool bei falscher Konfiguration des Arbeitsverzeichnisses oder der Argumente keine korrekten Prompt-Dateien laden konnte.
-   **Behebung:** Die Logik zur Ermittlung der Pfade zu den Vorlage-Dateien wurde verbessert. Das System sucht nun zuverlässig basierend auf dem Anwendungsverzeichnis und übergebenen Pfad-Argumenten (`--repo`).

### Dateinamenschreibung

Es wurde ein Tippfehler in der Projektdefinition behoben, bei dem das Asset `patchnotes-promt.md` (falsche Schreibung) als `patchnotes-prompt.md` korrekt definiert wurde. Dies stellt die konsistente Funktion auf Linux/macOS (die case-sensitive sind) sicher.

## Technische Änderungen

### Neustrukturierung der Codebasis

Das Projekt wurde von einer flachen Struktur in einen modulare Ordner `functions` umorganisiert.
-   **Umzug:** Dienstklassen wie `CreateService`, `GitCommitService`, `GitPushService` und `OllamaService` wurden verschoben und neu organisiert (`DevCli.Service` Namespace).
-   **Neue Module:** Es wurde ein neues Modul für Changelog-Erstellung (`functions/changelog`) hinzugefügt.
-   **Git-Funktionen:** Dedizierte Services für Git-Operationen wurden implementiert, um den Code besser wartbar zu machen.

### Verknüpfung von `ollama_raw_response.json`

Die Datei `.gitignore` wurde aktualisiert, um die Antwortdatei der Ollama-Instanz korrekter zu ignorieren.
-   Die Ignorierung wird nun spezifisch auf den Unterordner `functions/ollama` angewendet.

## Breaking Changes und wichtige Hinweise

### Änderung des Projektlayouts

Mit Version 1.0.0 wurde die interne Projektstruktur grundlegend geändert. Die wichtigsten Dateien wurden in den Ordner `functions/` verschoben:
-   Verschiebung von `Patchnotes.cs` zu `functions/patchnotes/Patchnotes.cs`.
-   Verschiebung von `CreateService.cs` zu `functions/CreateService.cs`.
-   Verschiebung von `OllamaService.cs` zu `functions/ollama/OllamaService.cs`.

Für die Nutzung der Anwendung (als CLI-Tool) hat dies keine Auswirkung, sofern der `devCli.exe` (oder der Startpunkt) korrekt initialisiert ist. Entwickler sollten jedoch bei der Referenzierung interner Pfade auf das neue Layout achten.

### API-Erweiterung für Changelog-Generierung

Das System zur Erstellung von Changelogs wurde erstmals in einer separaten Funktion (`Changelog.cs`) bereitgestellt. Das vorherige Prompt-System war nicht so tief in die CLI-Befehle integriert.
-   Neue Befehlsstrukturen sind nötig, um spezifische Artefakte (wie Patchnotes oder Changelogs) zu erstellen.

## Bekannte Probleme

Keine weiteren bekannten Probleme wurden identifiziert.

---

## Geschlossene Tickets in Version 1.0.0

Dieses Release enthält keine geschlossenen Issues oder Pull Requests mit öffentlichem Ticket-Status. Alle Änderungen wurden direkt im Code entwickelt und integriert.