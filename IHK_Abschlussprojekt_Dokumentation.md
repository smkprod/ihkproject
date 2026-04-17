# IHK Abschlussprojekt Dokumentation

## Entwicklung einer webbasierten Anwendung zur digitalen Auslagenerstattung

**Ausbildungsberuf:** Fachinformatiker fuer Anwendungsentwicklung  
**Unternehmen:** Remira Supply Chain GmbH  
**Projektart:** Betriebliche Projektarbeit  
**Technologiestack:** ASP.NET Core Web API, React, TypeScript, relationale Datenbank, ASP.NET Core Identity  

---

## Inhaltsverzeichnis

1. Einleitung  
1.1 Unternehmen  
1.2 Projektumfeld  
1.3 Problemstellung  
1.4 Ziel der Arbeit  

2. Projektbeschreibung  
2.1 IST-Zustand  
2.2 SOLL-Zustand  
2.3 Projektziel  
2.4 Abgrenzung  

3. Projektplanung  
3.1 Projektphasen  
3.2 Zeitplanung (Soll/Ist)  
3.3 Ressourcenplanung  
3.4 Risiken und Gegenmassnahmen  

4. Analysephase  
4.1 Anforderungsanalyse  
4.2 Funktionale Anforderungen  
4.3 Nicht-funktionale Anforderungen  
4.4 Use Cases / User Stories  
4.5 Wirtschaftlichkeitsanalyse (Make-or-Buy)  

5. Entwurfsphase  
5.1 Systemarchitektur  
5.2 Technologieauswahl  
5.3 Datenbankdesign  
5.4 ER-Diagramm (textuell beschreiben)  
5.5 Schnittstellen (REST API)  
5.6 Berechtigungskonzept (RBAC)  
5.7 UI/UX-Konzept  

6. Implementierung  
6.1 Projektstruktur  
6.2 Backend-Implementierung  
6.3 Frontend-Implementierung  
6.4 Authentifizierung und Autorisierung  
6.5 Datei-Upload  
6.6 Workflow-Logik  

7. Testphase  
7.1 Teststrategie  
7.2 Testfaelle  
7.3 Testergebnisse  
7.4 Fehleranalyse  

8. Deployment  
8.1 Systemumgebung  
8.2 Installation  
8.3 Start der Anwendung  

9. Fazit  
9.1 Projektergebnis  
9.2 Zielerreichung  
9.3 Probleme und Loesungen  
9.4 Ausblick  

10. Anhang  
10.1 Screenshots (Beschreibung)  
10.2 API-Dokumentation (Swagger)  
10.3 ER-Diagramm  
10.4 Zeitnachweis  

---

# 1. Einleitung

## 1.1 Unternehmen

Die Remira Supply Chain GmbH entwickelt Softwareloesungen fuer die Planung, Steuerung und Optimierung von Lieferketten. Im betrieblichen Alltag fallen in verschiedenen Abteilungen regelmaessig Auslagen an. Dazu gehoeren zum Beispiel Reisekosten, Parkgebuehren, Verpflegung oder kleinere Besorgungen im Projektumfeld. Diese Kosten muessen intern erfasst, geprueft und anschliessend erstattet werden.

Fuer das Unternehmen ist ein nachvollziehbarer und effizienter Prozess wichtig, weil mehrere Rollen beteiligt sind. Neben den Mitarbeitenden, die einen Antrag stellen, muessen pruefende Stellen und die Buchhaltung eingebunden werden. Gleichzeitig ist aus organisatorischer Sicht wichtig, dass Unterlagen vollstaendig vorliegen und spaeter nachvollzogen werden kann, wann welcher Antrag bearbeitet wurde.

Im Rahmen des vorliegenden Projekts wird dieser fachliche Bedarf mit einer webbasierten Fachanwendung abgedeckt. Die Anwendung ist als interne Loesung konzipiert und richtet sich an definierte Benutzergruppen innerhalb des Unternehmens.

## 1.2 Projektumfeld

Im aktuellen Unternehmensumfeld erfolgte die Bearbeitung von Auslagenerstattungen nicht ueber ein zentrales Softwaresystem. Die Einreichung fand ueber verschiedene Kommunikationskanaele statt. In der Praxis wurden Informationen per E-Mail, Microsoft Teams oder teilweise auch ueber andere Nachrichtenkanaele uebermittelt. Belege wurden als Foto, Scan oder PDF versendet. Eine einheitliche Struktur bestand dabei nicht.

Diese Ausgangssituation fuehrte dazu, dass fachliche Informationen, Nachfragen und Dateianhaenge auf mehrere Systeme verteilt waren. Die Bearbeitung hing stark von einzelnen Personen und deren Verfuegbarkeit ab. Ein direkter Ueberblick ueber offene, genehmigte oder bereits ausgezahlte Antraege war nicht moeglich.

Technisch wurde fuer die neue Loesung eine moderne Webarchitektur vorgesehen. Das Backend basiert auf ASP.NET Core Web API mit C#. Das Frontend wurde mit React und TypeScript umgesetzt. Als Datenbasis wird eine relationale Datenbank verwendet. Fuer Anmeldung, Benutzerverwaltung und rollenbasierte Berechtigungen kommt ASP.NET Core Identity zum Einsatz. Der Anwendungsaufbau folgt dem Prinzip der Clean Architecture, damit Fachlogik, Infrastruktur und Praesentationsschicht voneinander getrennt bleiben.

## 1.3 Problemstellung

Im aktuellen Zustand erfolgt die Auslagenerstattung manuell und medienbruchbehaftet. Mitarbeitende uebermitteln ihre Informationen nicht in einer einheitlichen Form, sondern ueber unterschiedliche Kanaele. Dadurch entstehen mehrere Probleme.

Ein wesentliches Problem ist die fehlende Transparenz. Mitarbeitende koennen haeufig nicht direkt erkennen, ob ein Antrag bereits eingegangen, geprueft oder ausgezahlt wurde. Gleichzeitig fehlt pruefenden Rollen und der Buchhaltung eine gemeinsame Uebersicht ueber den Bearbeitungsstand.

Ein weiteres Problem besteht in der verteilten Ablage von Informationen. Belege liegen in E-Mails, Chatrichtlinien oder lokalen Ordnern. Dies erhoeht das Risiko von Datenverlust, Doppelbearbeitung oder unvollstaendigen Antraegen. Rueckfragen muessen manuell geklaert werden, was zu Verzoegerungen fuehrt.

Darueber hinaus fehlt eine systemseitige Absicherung von Verantwortlichkeiten. Wer einen Antrag sehen, bearbeiten oder freigeben darf, wird organisatorisch geregelt, jedoch nicht technisch durchgesetzt. Aus Unternehmenssicht ist dieser Prozess langfristig fehleranfaellig, zeitaufwendig und nur eingeschraenkt nachvollziehbar.

## 1.4 Ziel der Arbeit

Ziel der Arbeit ist die Entwicklung einer webbasierten Anwendung zur digitalen Auslagenerstattung. Im Rahmen des Projekts soll der bisherige manuelle Prozess durch eine zentrale und strukturierte Loesung ersetzt werden. Die Anwendung soll den gesamten Kernprozess von der Antragserstellung bis zur Kennzeichnung der Auszahlung digital unterstuetzen.

Die Loesung soll Mitarbeitenden die Moeglichkeit geben, einen Auslagenerstattungsantrag anzulegen, einen Beleg hochzuladen und den Bearbeitungsstatus einzusehen. Pruefer sollen eingereichte Antraege fachlich pruefen und diese genehmigen oder ablehnen koennen. Die Buchhaltung soll genehmigte Antraege sehen und nach erfolgter Erstattung als ausgezahlt markieren. Administratoren sollen Benutzer verwalten und Rollen zuweisen koennen.

Neben den fachlichen Zielen werden auch technische Ziele verfolgt. Die Anwendung soll wartbar, erweiterbar und nachvollziehbar aufgebaut sein. Durch die Trennung in klar definierte Schichten und Komponenten soll eine saubere Basis fuer spaetere Erweiterungen geschaffen werden. Das Projekt wird als MVP umgesetzt, damit der Kernprozess innerhalb des vorgegebenen Projektzeitraums vollstaendig und realistisch abgebildet werden kann.

# 2. Projektbeschreibung

## 2.1 IST-Zustand

Im IST-Zustand wird die Auslagenerstattung nicht durch eine zentrale Fachanwendung unterstuetzt. Mitarbeitende uebermitteln Belege und Erstattungsinformationen ueber E-Mail, Teams oder weitere Kommunikationswege. Inhalt und Umfang der Informationen sind dabei nicht einheitlich. In manchen Faellen wird nur ein Bild des Belegs gesendet, in anderen Faellen werden Betrag, Anlass und Datum in einer separaten Nachricht mitgeteilt.

Die weitere Bearbeitung erfolgt ebenfalls manuell. Eine pruefende Person kontrolliert den Eingang und trifft eine Entscheidung. Danach wird die Buchhaltung informiert, damit eine Erstattung im Rahmen der bestehenden Prozesse erfolgen kann. Rueckfragen werden ausserhalb eines zentralen Systems geklaert.

Diese Vorgehensweise fuehrt zu mehreren Nachteilen:

- fehlende Standardisierung bei der Erfassung von Antragsdaten
- keine zentrale Ablage aller relevanten Informationen
- eingeschraenkte Nachvollziehbarkeit des Bearbeitungsstands
- erhhoehter Kommunikationsaufwand zwischen den Beteiligten
- Gefahr von Datenverlust oder Doppelbearbeitung
- keine technische Trennung nach Rollen und Rechten

Der IST-Prozess ist damit funktional nutzbar, aber organisatorisch und technisch nicht optimal. Eine digitale Fachanwendung mit klarer Prozessabbildung bietet hier deutliche Verbesserungsmoeglichkeiten.

## 2.2 SOLL-Zustand

Im SOLL-Zustand erfolgt die Bearbeitung von Auslagenerstattungen ueber eine zentrale webbasierte Anwendung. Alle relevanten Informationen werden strukturiert erfasst und in einer gemeinsamen Datenbasis gespeichert. Die Beteiligten arbeiten nicht mehr ueber verschiedene Kommunikationskanaele, sondern innerhalb eines definierten Workflows.

Mitarbeitende legen einen Antrag mit Titel, Beschreibung, Ausgabendatum, Betrag, Waehrung und optionaler Kategorie an. Anschliessend wird ein Beleg hochgeladen. Nach dem Absenden wechselt der Antrag in den Pruefstatus. Pruefer sehen offene Antraege in ihrer Uebersicht und koennen diese genehmigen oder ablehnen. Bei einer Ablehnung kann optional ein Grund hinterlegt werden. Genehmigte Antraege werden der Buchhaltung angezeigt. Nach erfolgter Auszahlung kann der Status auf bezahlt gesetzt werden.

Durch diese Loesung ergeben sich mehrere Verbesserungen:

- zentrale und strukturierte Datenerfassung
- eindeutige Bearbeitungszustaende
- bessere Transparenz fuer alle Beteiligten
- Nachvollziehbarkeit von Entscheidungen und Auszahlungen
- rollenbasierte Zugriffssteuerung
- reduzierte Fehleranfaelligkeit im Vergleich zum manuellen Prozess

Die Anwendung bildet damit den operativen Kernprozess in digitaler Form ab und schafft eine belastbare Grundlage fuer spaetere Erweiterungen.

## 2.3 Projektziel

Das Projektziel besteht in der Entwicklung eines produktionsnahen MVP fuer die digitale Auslagenerstattung. Die Loesung soll fachlich den bestehenden Prozess sinnvoll ersetzen und technisch so aufgebaut sein, dass sie spaeter erweitert werden kann.

Folgende Hauptziele werden verfolgt:

- digitale Erfassung von Auslagenerstattungsantraegen
- Upload und Verwaltung von Belegen
- rollenbasierte Bearbeitung durch Mitarbeiter, Pruefer, Buchhaltung und Administrator
- Abbildung eines definierten Freigabe- und Auszahlungsprozesses
- Anzeige des aktuellen Status fuer Mitarbeitende
- einfache Auswertung von Auszahlungen im definierten Zeitraum
- dokumentierte REST-Schnittstellen ueber Swagger

Das Projekt ist erfolgreich, wenn die Kernfunktionen stabil genutzt werden koennen und der bisherige manuelle Prozess im vorgesehenen Umfang digital ersetzt wird.

## 2.4 Abgrenzung

Damit das Vorhaben realistisch im Rahmen eines IHK-Abschlussprojekts mit 70 Stunden umgesetzt werden kann, wird der Funktionsumfang bewusst begrenzt. Der Fokus liegt auf dem Kernprozess der Auslagenerstattung.

Bestandteil des Projekts sind:

- Benutzeranmeldung und Rollensteuerung
- Antragserstellung und Bearbeitung im Entwurfsstatus
- Beleg-Upload mit Validierung
- Pruefung und Genehmigung oder Ablehnung
- Kennzeichnung der Auszahlung
- Benutzerverwaltung fuer Administratoren
- einfache Berichtsfunktion fuer Auszahlungen

Nicht Bestandteil des Projekts sind:

- Anbindung an Bank- oder Bezahlsysteme
- automatische Steuer- oder Spesenberechnung
- E-Mail-Benachrichtigungen
- Schnittstellen zu externen Systemen
- mehrstufige Genehmigungsprozesse
- mobile App als eigener Client
- revisionssichere Archivierung nach Spezialvorgaben

Diese Abgrenzung ermoeglicht eine vollstaendige und nachvollziehbare MVP-Umsetzung. Gleichzeitig bleiben Erweiterungsmoeglichkeiten fuer spaetere Projektphasen erhalten.

# 3. Projektplanung

## 3.1 Projektphasen

Das Projekt wurde in mehrere klar voneinander abgegrenzte Phasen unterteilt. Ziel dieser Einteilung war eine planbare Vorgehensweise mit fachlicher und technischer Nachvollziehbarkeit.

In der ersten Phase erfolgte die Anforderungsaufnahme. Dabei wurden der bestehende Prozess, die beteiligten Rollen sowie die fachlichen Erwartungen an die neue Loesung erfasst. Auf dieser Grundlage konnten Muss- und Kann-Anforderungen abgegrenzt werden.

Anschliessend wurde in der Entwurfsphase die technische Zielarchitektur festgelegt. Dazu gehoerten die Struktur der Anwendung, die Auswahl des Technologie-Stacks, das Datenmodell sowie die Definition der Rollen und Statuswerte.

In der Umsetzungsphase wurden Backend und Frontend entwickelt. Das Backend uebernimmt die Fachlogik, Authentifizierung, Datenhaltung und Dateiverwaltung. Das Frontend stellt die Benutzeroberflaechen fuer die einzelnen Rollen bereit. In dieser Phase wurden ebenfalls Seed-Daten, Swagger-Dokumentation und die Workflow-Funktionen umgesetzt.

Abschliessend erfolgten Tests, Fehlerkorrekturen und die Erstellung der Projektdokumentation. Dadurch wurde sichergestellt, dass die Loesung technisch lauffaehig und fachlich nachvollziehbar ist.

## 3.2 Zeitplanung (Soll/Ist)

Die Projektplanung wurde auf Grundlage eines 70-Stunden-Projekts erstellt. Die folgende Tabelle zeigt die geplanten und tatsaechlichen Aufwaende.

| Projektphase | Soll in Stunden | Ist in Stunden |
| --- | ---: | ---: |
| Analyse und Anforderungsaufnahme | 8 | 9 |
| Fachliches und technisches Konzept | 10 | 9 |
| Datenbank- und API-Entwurf | 8 | 8 |
| Backend-Implementierung | 16 | 17 |
| Frontend-Implementierung | 14 | 15 |
| Test und Fehlerbehebung | 6 | 6 |
| Deployment und Dokumentation | 8 | 6 |
| **Gesamt** | **70** | **70** |

Gegenueber der urspruenglichen Planung ergaben sich leichte Verschiebungen. Vor allem die Backend- und Frontend-Implementierung nahmen etwas mehr Zeit in Anspruch. Diese Mehrzeit konnte durch einen geringeren Aufwand in der Dokumentationsvorbereitung ausgeglichen werden.

## 3.3 Ressourcenplanung

Fuer die Umsetzung wurden ueberschaubare, aber klar definierte Ressourcen benoetigt. Die Entwicklungsumgebung bestand aus einem Arbeitsplatzrechner mit den erforderlichen Entwicklungswerkzeugen. Dazu gehoerten Visual Studio Code bzw. eine .NET-geeignete Entwicklungsumgebung, die .NET-SDK-Installation, Node.js fuer das Frontend sowie Git zur Versionsverwaltung.

Als technische Laufzeitumgebung wurden lokale Entwicklungsserver fuer Backend und Frontend verwendet. Die Datenhaltung erfolgte in einer relationalen Datenbank im MVP-Umfang. Fuer Dateiuploads wurde ein lokaler Speicherpfad genutzt. Externe Cloud-Dienste waren fuer den Projektumfang nicht erforderlich.

Personell waren folgende Rollen relevant:

- Auszubildender in der Rolle des Projektumsetzers
- fachlicher Ansprechpartner im Unternehmen
- spaetere Benutzergruppen aus Fachbereich, Pruefung und Buchhaltung

Die Ressourcenplanung war bewusst schlank gehalten, da das Projekt als interner MVP konzipiert wurde.

## 3.4 Risiken und Gegenmassnahmen

Bereits in der Planungsphase wurden wesentliche Projektrisiken betrachtet.

Ein Risiko bestand in einer zu grossen fachlichen Ausdehnung. Da der bestehende Prozess viele Sonderfaelle enthalten kann, bestand die Gefahr, den Umfang fuer ein 70-Stunden-Projekt zu ueberladen. Als Gegenmassnahme wurde der Fokus bewusst auf den Kernprozess gelegt.

Ein weiteres Risiko lag in der technischen Komplexitaet bei Authentifizierung, Rollensteuerung und Dateiupload. Um dieses Risiko zu reduzieren, wurden bewährte Framework-Bestandteile wie ASP.NET Core Identity und eine klare Schichtenarchitektur genutzt.

Auch die Abstimmung fachlicher Anforderungen stellte ein Risiko dar. Unterschiedliche Erwartungen zwischen den beteiligten Rollen koennen zu Unklarheiten fuehren. Als Gegenmassnahme wurden Anforderungen frueh strukturiert und in fachliche Kernfunktionen ueberfuehrt.

Schliesslich bestand das Risiko, dass die Frontend- und Backend-Integration mehr Zeit beansprucht als geplant. Dieses Risiko wurde durch eine fruehe Definition der REST-Schnittstellen und durch schrittweise Entwicklung reduziert.

# 4. Analysephase

## 4.1 Anforderungsanalyse

Die Anforderungsanalyse bildet die Grundlage fuer die gesamte Projektrealisierung. Im Mittelpunkt stand die Frage, welche Funktionen fuer die digitale Abbildung des bestehenden Prozesses zwingend erforderlich sind und welche Funktionen bewusst nicht umgesetzt werden.

Ausgehend vom IST-Zustand wurden die beteiligten Rollen, ihre Aufgaben und die benoetigten Informationen betrachtet. Dabei zeigte sich, dass nicht nur die eigentliche Antragserstellung wichtig ist, sondern vor allem die transparente Weiterverarbeitung des Antrags. Die Anwendung musste daher nicht nur Daten erfassen, sondern auch einen nachvollziehbaren Statusverlauf unterstuetzen.

Die wichtigsten fachlichen Anforderungen ergaben sich aus folgenden Punkten:

- strukturierte Erfassung eines Auslagenerstattungsantrags
- Upload eines zugehoerigen Belegs
- transparente Statusanzeige
- pruefbare und nachvollziehbare Freigabe
- Kennzeichnung der Auszahlung durch die Buchhaltung
- Verwaltung von Benutzern und Rollen

Neben den fachlichen Anforderungen wurden technische Anforderungen definiert. Dazu gehoerten eine klare Trennung von Verantwortlichkeiten im Quellcode, die Absicherung von Zugriffen durch rollenbasierte Authentifizierung sowie eine API-basierte Kommunikation zwischen Backend und Frontend.

## 4.2 Funktionale Anforderungen

Die funktionalen Anforderungen beschreiben, welche konkreten Funktionen die Anwendung bereitstellen muss.

### Antragserstellung

Mitarbeitende muessen einen Antrag anlegen koennen. Dabei werden mindestens folgende Daten erfasst:

- Titel beziehungsweise kurzer Zweck
- Beschreibung oder Begruendung
- Datum der Ausgabe
- Betrag
- Waehrung
- optionale Kategorie

Ein Antrag soll zunaechst als Entwurf gespeichert werden koennen. Dadurch ist es moeglich, unvollstaendige Eingaben spaeter zu vervollstaendigen.

### Beleg-Upload

Zu jedem Antrag soll ein Beleg hochgeladen werden koennen. Der Upload muss Dateityp und Dateigroesse pruefen. Fuer den MVP wird ein einzelner Beleg pro Antrag betrachtet. Die Datei wird im lokalen Dateisystem gespeichert, waehrend die zugehoerigen Metadaten in der Datenbank abgelegt werden.

### Statusverfolgung

Ein Antrag muss definierte Status durchlaufen koennen. Die wesentlichen Status sind:

- Draft
- WaitingForReview
- Approved
- Rejected
- Paid

Der Status muss fuer die beteiligten Rollen sichtbar und fachlich nachvollziehbar sein.

### Pruefung und Freigabe

Pruefer muessen alle wartenden Antraege sehen und diese entweder genehmigen oder ablehnen koennen. Bei einer Ablehnung soll optional ein Grund hinterlegt werden.

### Auszahlung

Die Buchhaltung muss genehmigte Antraege einsehen und nach erfolgter Bearbeitung als bezahlt markieren koennen. Die Auszahlung soll in der Historie des jeweiligen Antrags sichtbar bleiben.

### Benutzerverwaltung

Administratoren muessen Benutzer auflisten, anlegen und Rollen zuweisen koennen. Damit wird sichergestellt, dass Zugriffe fachlich korrekt gesteuert werden.

### Auswertung

Fuer einen definierten Zeitraum soll eine einfache Auswertung verfuegbar sein. Diese soll mindestens die Anzahl der ausgezahlten Antraege und den Gesamtbetrag der Auszahlungen liefern.

## 4.3 Nicht-funktionale Anforderungen

Neben den fachlichen Funktionen wurden auch qualitative Anforderungen definiert.

### Wartbarkeit

Die Anwendung soll klar strukturiert und spaeter erweiterbar sein. Dazu wurde eine Architektur mit getrennter Fachlogik, Infrastruktur und Praesentationsschicht vorgesehen.

### Sicherheit

Nicht alle Benutzer duerfen alle Daten sehen oder bearbeiten. Deshalb ist eine rollenbasierte Zugriffskontrolle erforderlich. Zusaetzlich muessen Eingaben validiert und Dateiuploads kontrolliert werden.

### Usability

Die Oberflaeche soll einfach, klar und fuer interne Benutzer ohne laengere Einarbeitung bedienbar sein. Wichtig sind eindeutige Statusanzeigen, uebersichtliche Tabellen und klare Navigation.

### Nachvollziehbarkeit

Fachliche Entscheidungen wie Genehmigung, Ablehnung und Auszahlung sollen im System sichtbar bleiben. Dadurch verbessert sich die Transparenz gegenueber dem bisherigen Prozess.

### Testbarkeit

Die Anwendung soll so aufgebaut sein, dass fachliche Komponenten nachvollziehbar getestet werden koennen. Die Trennung in Schichten und Services unterstuetzt dieses Ziel.

### Performance im MVP-Rahmen

Da es sich um eine interne Anwendung mit ueberschaubarer Benutzerzahl handelt, stehen keine hochskalierenden Lastszenarien im Vordergrund. Trotzdem soll die Anwendung fuer den vorgesehenen Einsatzzweck fluessig reagieren.

## 4.4 Use Cases / User Stories

Zur fachlichen Beschreibung wurden typische Anwendungsfaelle betrachtet.

### Use Case 1: Antrag erstellen

Ein Mitarbeiter moechte eine berufliche Ausgabe erfassen. Er legt einen neuen Antrag an, gibt die relevanten Informationen ein und speichert den Antrag zunaechst als Entwurf oder reicht ihn direkt nach dem Beleg-Upload ein.

### Use Case 2: Beleg hochladen

Ein Mitarbeiter moechte den Nachweis einer Ausgabe zum Antrag hinterlegen. Er waehlt eine Datei aus und laedt diese hoch. Das System prueft Dateiformat und Dateigroesse.

### Use Case 3: Antrag pruefen

Ein Pruefer ruft die Liste wartender Antraege auf. Nach Sichtung der Daten und des Belegs wird der Antrag genehmigt oder mit Begruendung abgelehnt.

### Use Case 4: Auszahlung markieren

Ein Benutzer aus der Buchhaltung oeffnet die Liste genehmigter Antraege. Nach erfolgter Bearbeitung wird der Antrag als bezahlt markiert. Das System speichert den Zeitpunkt der Auszahlung.

### Use Case 5: Benutzer verwalten

Ein Administrator legt einen neuen Benutzer an oder aendert die Rollen eines vorhandenen Benutzers. Dadurch kann die Anwendung organisatorische Aenderungen im Unternehmen abbilden.

### Beispielhafte User Stories

- Als Mitarbeiter moechte ich einen Antrag digital anlegen, damit meine Auslagen zentral bearbeitet werden koennen.
- Als Mitarbeiter moechte ich den Status meines Antrags sehen, damit ich weiss, ob noch eine Pruefung oder Auszahlung aussteht.
- Als Pruefer moechte ich offene Antraege gebuendelt sehen, damit ich sie strukturiert bearbeiten kann.
- Als Buchhaltung moechte ich genehmigte Antraege markieren, damit nachvollziehbar ist, welche Erstattungen abgeschlossen sind.
- Als Administrator moechte ich Benutzer und Rollen verwalten, damit nur berechtigte Personen Zugriff auf bestimmte Funktionen erhalten.

## 4.5 Wirtschaftlichkeitsanalyse (Make-or-Buy)

Im Rahmen der Analyse wurde betrachtet, ob eine bestehende Standardloesung eingesetzt oder eine eigene Anwendung entwickelt werden sollte.

### Kauf einer Standardloesung

Der Kauf einer bestehenden Loesung haette den Vorteil, dass grundlegende Funktionen bereits vorhanden sind. Dadurch koennte die Einfuehrungszeit sinken. Gleichzeitig waeren jedoch mehrere Nachteile zu erwarten:

- Lizenz- und Betriebskosten
- moeglicherweise unpassender Funktionsumfang
- eingeschraenkte Anpassbarkeit an interne Prozesse
- notwendige Einarbeitung in ein Fremdsystem
- unklarer Aufwand fuer Rollen- und Prozessanpassungen

Fuer den hier betrachteten Prozess handelt es sich um einen relativ klar abgegrenzten internen Anwendungsfall. Eine Standardloesung wuerde voraussichtlich mehr Funktionen mitbringen als benoetigt und trotzdem Anpassungen erfordern.

### Eigenentwicklung

Die Eigenentwicklung bietet die Moeglichkeit, den Prozess gezielt auf die Anforderungen des Unternehmens auszurichten. Nur die benoetigten Kernfunktionen werden umgesetzt. Durch die gewaehlte Architektur kann die Loesung spaeter erweitert werden.

Nachteile der Eigenentwicklung sind der initiale Entwicklungsaufwand und die Verantwortung fuer Wartung und Weiterentwicklung. Fuer ein klar abgegrenztes internes Szenario ueberwiegen jedoch die Vorteile.

### Entscheidung

Im Rahmen des Projekts wurde die Eigenentwicklung als sinnvoll bewertet. Die Loesung kann passgenau auf die Rollen, Prozesse und fachlichen Anforderungen im Unternehmen abgestimmt werden. Gleichzeitig bleibt die technische Kontrolle im eigenen Umfeld. Fuer ein IHK-Abschlussprojekt ist die Eigenentwicklung zudem geeignet, da Analyse, Entwurf, Implementierung und Test der Kernfunktionen nachvollziehbar dargestellt werden koennen.

# 5. Entwurfsphase

## 5.1 Systemarchitektur

Fuer die Anwendung wurde eine mehrschichtige Architektur auf Basis der Clean Architecture gewaehlt. Ziel dieser Architektur ist die klare Trennung fachlicher und technischer Verantwortlichkeiten.

Die Anwendung besteht aus vier zentralen Bereichen:

- Domain-Schicht
- Application-Schicht
- Infrastructure-Schicht
- API-Schicht

Im Frontend wird die Weboberflaeche ueber eine eigenstaendige React-Anwendung bereitgestellt.

Die Domain-Schicht enthaelt die zentralen Entitaeten und fachlichen Grundregeln. Dazu gehoeren beispielsweise die Entitaeten fuer Benutzer, Antrag, Beleg und Auszahlung.

Die Application-Schicht enthaelt die Anwendungslogik. Dort werden Services, Datenuebergabeobjekte und Schnittstellen definiert. Diese Schicht beschreibt, welche fachlichen Operationen durchgefuehrt werden koennen.

Die Infrastructure-Schicht stellt technische Implementierungen bereit. Dazu gehoeren Datenbankzugriff, Identity, JWT-Token-Erstellung und die lokale Dateispeicherung.

Die API-Schicht enthaelt Controller, Middleware und Konfigurationen, um die Anwendung ueber HTTP erreichbar zu machen. Das Frontend greift ueber definierte REST-Endpunkte auf diese Funktionen zu.

Diese Struktur bringt mehrere Vorteile:

- klare Verantwortlichkeiten
- bessere Wartbarkeit
- leichtere Erweiterbarkeit
- bessere Testbarkeit der Fachlogik
- reduzierte Abhaengigkeiten zwischen Komponenten

## 5.2 Technologieauswahl

Die Wahl der Technologien orientierte sich an den Projektanforderungen und am Ziel einer wartbaren internen Webanwendung.

### Backend: ASP.NET Core Web API

ASP.NET Core Web API eignet sich gut fuer REST-basierte Anwendungen. Das Framework bietet eine solide Basis fuer Routing, Validierung, Abhaengigkeitsverwaltung und Authentifizierung. Die Entwicklung in C# ermoeglicht eine klare Modellierung fachlicher Komponenten.

### Frontend: React mit TypeScript

React wurde gewaehlt, weil sich damit modulare und klar strukturierte Benutzeroberflaechen entwickeln lassen. TypeScript ergaenzt dies um statische Typisierung und verbessert dadurch die Stabilitaet und Wartbarkeit des Frontends.

### Datenbank: relationale Datenbank

Fuer den MVP wurde eine relationale Datenbank verwendet. Die Daten sind stark strukturiert und besitzen klare Beziehungen, zum Beispiel zwischen Antrag, Beleg und Auszahlung. Deshalb ist ein relationales Modell fuer diesen Anwendungsfall sinnvoll.

### Identity und Rollensteuerung

ASP.NET Core Identity wurde fuer die Verwaltung von Benutzern, Passwoertern und Rollen eingesetzt. Dadurch konnten Sicherheitsfunktionen auf Basis vorhandener Framework-Bestandteile umgesetzt werden.

### Swagger

Swagger wurde integriert, damit die REST-Schnittstellen nachvollziehbar dokumentiert und einfach getestet werden koennen. Dies erleichtert sowohl die Entwicklung als auch die spaetere Nachvollziehbarkeit.

## 5.3 Datenbankdesign

Das Datenbankdesign orientiert sich am fachlichen Kernprozess. Im Mittelpunkt steht der Antrag auf Auslagenerstattung. Ein Antrag gehoert zu genau einem Mitarbeiter. Optional kann ein Pruefer mit der Bearbeitung verbunden sein. Zu einem Antrag kann ein Beleg und koennen mehrere Auszahlungsinformationen gehoeren.

Wichtige Tabellen beziehungsweise Entitaeten sind:

- ApplicationUser
- ExpenseRequest
- Receipt
- PayoutRecord
- Rollen und Zuordnungen aus Identity

Die Tabelle `ExpenseRequest` enthaelt die zentralen Fachdaten des Antrags. Dazu gehoeren Titel, Beschreibung, Betrag, Waehrung, Datum und Status.

Die Tabelle `Receipt` speichert Metadaten zum hochgeladenen Beleg, zum Beispiel Dateiname, Dateityp und Speicherpfad.

Die Tabelle `PayoutRecord` dokumentiert ausgezahlte Antraege und enthaelt unter anderem den Zeitpunkt der Auszahlung sowie den ausfuehrenden Benutzer.

## 5.4 ER-Diagramm (textuell beschreiben)

Das ER-Diagramm kann textuell wie folgt beschrieben werden:

Ein `ApplicationUser` kann mehrere `ExpenseRequest`-Eintraege als Antragsteller besitzen. Diese Beziehung ist vom Typ eins zu viele.

Ein `ApplicationUser` kann ausserdem mehrere `ExpenseRequest`-Eintraege als Pruefer bearbeiten. Auch hier liegt eine eins-zu-viele-Beziehung vor, da ein Pruefer mehrere Antraege pruefen kann, ein Antrag aber hoechstens einen Pruefer enthaelt.

Ein `ExpenseRequest` kann genau einen `Receipt` besitzen. Diese Beziehung ist vom Typ eins zu eins.

Ein `ExpenseRequest` kann mehrere `PayoutRecord`-Eintraege besitzen. Diese Beziehung ist vom Typ eins zu viele. Fuer den aktuellen MVP ist in der Praxis meist nur ein Auszahlungseintrag relevant, die Struktur erlaubt jedoch eine nachvollziehbare Historie.

Ein `PayoutRecord` verweist auf genau einen `ApplicationUser`, der die Auszahlung markiert hat.

## 5.5 Schnittstellen (REST API)

Die Kommunikation zwischen Frontend und Backend erfolgt ueber REST-Endpunkte. Die API ist rollenbasiert abgesichert und ueber Swagger dokumentiert.

Wesentliche Endpunkte sind:

- `POST /api/auth/login`
- `GET /api/dashboard/overview`
- `GET /api/expenserequests`
- `GET /api/expenserequests/{id}`
- `POST /api/expenserequests`
- `PUT /api/expenserequests/{id}`
- `POST /api/expenserequests/{id}/submit`
- `POST /api/expenserequests/{id}/approve`
- `POST /api/expenserequests/{id}/reject`
- `POST /api/expenserequests/{id}/mark-paid`
- `POST /api/expenserequests/{id}/receipt`
- `GET /api/receipts/{id}/download`
- `GET /api/users`
- `POST /api/users`
- `PUT /api/users/{id}/roles`
- `GET /api/reports/payout-summary`

Die API folgt damit einem klaren Ressourcenmodell. Fachliche Aktionen wie `submit`, `approve` oder `mark-paid` werden ueber eigene Endpunkte abgebildet, da sie konkrete Statusaenderungen im Workflow darstellen.

## 5.6 Berechtigungskonzept (RBAC)

Das Berechtigungskonzept basiert auf rollenbasierter Zugriffskontrolle. Jeder Benutzer besitzt eine oder mehrere Rollen. Auf Basis dieser Rollen werden sichtbare Funktionen und erlaubte Aktionen gesteuert.

### Mitarbeiter

Mitarbeitende duerfen eigene Antraege anlegen, bearbeiten, Belege hochladen und den Status verfolgen. Der Zugriff ist auf eigene Daten begrenzt.

### Pruefer

Pruefer sehen wartende Antraege und koennen diese fachlich bewerten. Sie duerfen Antraege genehmigen oder ablehnen.

### Buchhaltung

Die Buchhaltung sieht genehmigte Antraege und kann diese nach Bearbeitung als ausgezahlt markieren. Zusaetzlich kann sie Berichte zu Auszahlungen einsehen.

### Administrator

Administratoren verwalten Benutzer und Rollen. Darueber hinaus koennen sie auf Uebersichten zugreifen, um den Systemzustand zu betrachten.

Das RBAC-Konzept wurde nicht nur im Frontend, sondern auch im Backend umgesetzt. Dadurch werden Zugriffe nicht allein ueber die Benutzeroberflaeche, sondern auch serverseitig abgesichert.

## 5.7 UI/UX-Konzept

Die Benutzeroberflaeche wurde als interne Business-Anwendung konzipiert. Im Vordergrund stehen Klarheit, Nachvollziehbarkeit und einfache Bedienung.

Wichtige Gestaltungsprinzipien waren:

- klare Navigation nach Rollen
- uebersichtliche Listen und Tabellen
- reduzierte Eingabemasken mit den noetigen Pflichtfeldern
- sichtbare Statuskennzeichnung
- eindeutige Aktionsflaechen fuer Genehmigung, Ablehnung und Auszahlung
- verständliche Fehlermeldungen und Ladezustaende

Das Frontend verwendet eine rollenbewusste Navigation. Dadurch werden Benutzern nur die Menuepunkte angezeigt, die fuer ihre Aufgaben relevant sind. Dies reduziert Komplexitaet und verhindert Fehlbedienung.

Fuer Statuswerte werden deutlich erkennbare Kennzeichnungen genutzt. Damit ist auf einen Blick sichtbar, ob sich ein Antrag noch im Entwurf befindet, auf Pruefung wartet, genehmigt, abgelehnt oder bereits bezahlt wurde.

# 6. Implementierung

## 6.1 Projektstruktur

Die Projektstruktur wurde entsprechend der fachlichen und technischen Trennung aufgebaut. Im Backend wurden mehrere Projekte innerhalb einer Solution angelegt. Dadurch konnten die jeweiligen Verantwortlichkeiten sauber voneinander getrennt werden.

Die Struktur besteht aus folgenden Projekten:

- `ExpenseClaims.Domain`
- `ExpenseClaims.Application`
- `ExpenseClaims.Infrastructure`
- `ExpenseClaims.Api`
- `frontend`

Im Projekt `Domain` befinden sich die Entitaeten und Enums, zum Beispiel fuer Antragsstatus und Systemrollen. Die Fachobjekte werden dort ohne Abhaengigkeit zur Oberflaeche oder Datenbank beschrieben.

Im Projekt `Application` liegen Services, DTOs und Schnittstellen. Dort wird beschrieben, welche Anwendungsfaelle es gibt und wie diese fachlich zusammenwirken.

Im Projekt `Infrastructure` befinden sich der Datenbankkontext, Identity-Konfigurationen, JWT-Erzeugung, Dateispeicherung und Seed-Daten.

Im Projekt `Api` werden Controller, Middleware, Konfigurationen und Swagger bereitgestellt.

Die React-Anwendung befindet sich in einem eigenen Frontend-Ordner. Dadurch bleiben Backend und Frontend technisch sauber voneinander getrennt.

## 6.2 Backend-Implementierung

Das Backend wurde als REST-API mit ASP.NET Core umgesetzt. Die API stellt alle benoetigten Funktionen fuer Anmeldung, Antragsbearbeitung, Dateiverwaltung, Benutzerverwaltung und Auswertungen bereit.

Die zentrale Fachlogik liegt in Services der Application-Schicht. Dadurch bleiben Controller vergleichsweise schlank. Die Controller uebernehmen die Aufgabe, HTTP-Anfragen entgegenzunehmen, Eingaben weiterzugeben und die Antworten zu liefern.

Die wichtigsten Controller sind:

- AuthController
- DashboardController
- ExpenseRequestsController
- ReceiptsController
- UsersController
- ReportsController

Fuer Fehlerbehandlung wurde eine zentrale Middleware eingesetzt. Diese wandelt Anwendungsfehler in passende HTTP-Antworten um. Dadurch entsteht ein einheitliches Verhalten gegenueber dem Frontend.

Die Datenhaltung erfolgt ueber Entity Framework Core. Der Datenbankkontext verwaltet die Entitaeten und deren Beziehungen. Die Konfiguration der Beziehungen wurde im Datenbankkontext abgebildet, damit die fachlichen Zusammenhaenge korrekt gespeichert werden.

## 6.3 Frontend-Implementierung

Das Frontend wurde mit React und TypeScript entwickelt. Ziel war eine klare und leicht wartbare Struktur mit rollenabhaengiger Navigation.

Die React-Anwendung ist in mehrere Bereiche gegliedert:

- API-Zugriff
- Authentifizierungskontext
- Layout und wiederverwendbare UI-Komponenten
- Seiten je Rolle und Fachfunktion
- Typdefinitionen fuer Datenobjekte

Die Kommunikation mit dem Backend erfolgt ueber eine zentrale API-Schicht. Dort werden die REST-Aufrufe gekapselt. Auf diese Weise bleibt der eigentliche Seitenaufbau frei von wiederholter Netzwerklogik.

Fuer den angemeldeten Benutzer wurde ein Authentifizierungskontext umgesetzt. Dieser speichert die Login-Informationen und stellt Funktionen fuer Login, Logout und Rollenpruefung bereit. Auf Basis dieser Informationen werden Navigation und Seitenzugriffe gesteuert.

Die wichtigsten Seiten im Frontend sind:

- Login-Seite
- Dashboard
- Antragsanlage
- Antragsdetails
- Review-Queue
- Uebersicht fuer genehmigte Antraege
- Benutzerverwaltung
- Berichtseite

Durch diese Aufteilung konnte die Anwendung fuer die verschiedenen Rollen zielgerichtet aufgebaut werden.

## 6.4 Authentifizierung und Autorisierung

Die Authentifizierung wurde ueber ASP.NET Core Identity und JWT umgesetzt. Beim Login werden E-Mail-Adresse und Passwort geprueft. Bei erfolgreicher Anmeldung erstellt das Backend ein JWT, das anschliessend vom Frontend fuer weitere API-Aufrufe verwendet wird.

Die Autorisierung erfolgt ueber Rollen. Im Backend sind bestimmte Controller-Aktionen nur fuer definierte Rollen freigegeben. Dadurch wird sichergestellt, dass Mitarbeitende nicht auf Administratorfunktionen oder Buchhaltungsfunktionen zugreifen koennen.

Zusätzlich wird die Rolleninformation im Frontend genutzt, um Menuepunkte und Funktionen sichtbar oder unsichtbar zu machen. Die eigentliche Sicherheitspruefung erfolgt jedoch serverseitig im Backend.

Fuer den MVP wurden Demo-Benutzer fuer alle vier Rollen angelegt. Diese Seed-Daten erleichtern die Demonstration und den Test der Anwendung.

## 6.5 Datei-Upload

Der Datei-Upload ist ein zentraler Bestandteil der Anwendung, da Auslagenerstattungen ohne Beleg fachlich nicht sinnvoll bearbeitet werden koennen.

Beim Hochladen eines Belegs werden folgende Punkte geprueft:

- Vorhandensein einer Datei
- Dateigroesse innerhalb des erlaubten Limits
- erlaubte Dateiendung

Fuer den MVP werden gaengige Formate wie PDF, JPG, JPEG und PNG akzeptiert. Die Datei selbst wird im lokalen Dateisystem gespeichert. In der Datenbank werden die Metadaten gespeichert, etwa Dateiname, Dateityp, Groesse und Speicherpfad.

Beim erneuten Upload eines Belegs fuer denselben Antrag wird die alte Datei ersetzt. Dadurch bleibt der Datenbestand konsistent.

Der Download eines Belegs ist ebenfalls abgesichert. Nicht jeder Benutzer darf jeden Beleg herunterladen. Auch hier greifen die Rollenregeln des Systems.

## 6.6 Workflow-Logik

Die Workflow-Logik bildet den fachlichen Kern des Projekts ab. Jeder Antrag durchlaeuft definierte Status und darf nur unter bestimmten Bedingungen in einen neuen Status wechseln.

Die grundlegenden Schritte sind:

1. Antrag anlegen
2. Beleg hochladen
3. Antrag einreichen
4. Pruefung durch einen Pruefer
5. Genehmigung oder Ablehnung
6. Kennzeichnung der Auszahlung durch die Buchhaltung

Ein Antrag wird zunaechst als Entwurf angelegt. In diesem Status kann er vom Mitarbeiter bearbeitet werden. Nach dem Upload eines Belegs kann der Antrag eingereicht werden. Dann wechselt er in den Status `WaitingForReview`.

Ein Pruefer kann den Antrag dann genehmigen oder ablehnen. Bei Genehmigung wird der Status `Approved` gesetzt. Bei Ablehnung wird `Rejected` gesetzt. Optional wird ein Ablehnungsgrund gespeichert.

Die Buchhaltung sieht genehmigte Antraege und kann diese nach Bearbeitung auf `Paid` setzen. Gleichzeitig wird ein Auszahlungseintrag erzeugt.

Fuer jede dieser Statusaenderungen wurden serverseitige Regeln implementiert. Dadurch wird verhindert, dass ein Antrag ungueltige Statuswechsel durchfuehrt.

# 7. Testphase

## 7.1 Teststrategie

Die Testphase hatte das Ziel, die fachliche Korrektheit und technische Stabilitaet des MVP zu pruefen. Da es sich um eine Webanwendung mit mehreren Rollen handelt, wurden sowohl einzelne Funktionen als auch komplette Prozessablaeufe betrachtet.

Die Tests wurden schwerpunktmaessig manuell als funktionsorientierte Systemtests durchgefuehrt. Dabei wurden typische Anwenderszenarien fuer alle Rollen nachvollzogen. Ergaenzend wurden die REST-Endpunkte ueber Swagger und die Benutzeroberflaeche im Browser geprueft.

Die Teststrategie umfasste folgende Bereiche:

- Login und Rollenpruefung
- Antragserstellung
- Dateiupload
- Statuswechsel im Workflow
- Benutzerverwaltung
- Berichtsfunktion
- Fehlerfaelle und Eingabevalidierung

Die zentrale Fragestellung war, ob die Anwendung den vorgesehenen Prozess korrekt und nachvollziehbar abbildet.

## 7.2 Testfaelle

| Testfall-ID | Beschreibung | Erwartetes Ergebnis | Ergebnis |
| --- | --- | --- | --- |
| T01 | Login mit gueltigen Zugangsdaten | Benutzer wird angemeldet, JWT wird erzeugt | erfolgreich |
| T02 | Login mit falschem Passwort | Fehlermeldung, kein Login | erfolgreich |
| T03 | Mitarbeiter legt Antrag an | Antrag wird als Entwurf gespeichert | erfolgreich |
| T04 | Mitarbeiter laedt erlaubte PDF-Datei hoch | Datei wird gespeichert, Metadaten werden angelegt | erfolgreich |
| T05 | Mitarbeiter laedt ungueltige Dateiendung hoch | Upload wird abgelehnt | erfolgreich |
| T06 | Mitarbeiter reicht Antrag ohne Beleg ein | Aktion wird fachlich abgelehnt | erfolgreich |
| T07 | Pruefer sieht wartende Antraege | Liste enthaelt nur relevante Antraege | erfolgreich |
| T08 | Pruefer genehmigt Antrag | Status wechselt auf Approved | erfolgreich |
| T09 | Pruefer lehnt Antrag mit Grund ab | Status wechselt auf Rejected, Grund wird gespeichert | erfolgreich |
| T10 | Buchhaltung markiert genehmigten Antrag als bezahlt | Status wechselt auf Paid, Auszahlungseintrag entsteht | erfolgreich |
| T11 | Administrator legt Benutzer an | Neuer Benutzer wird gespeichert | erfolgreich |
| T12 | Administrator weist Rollen zu | Rollen werden aktualisiert | erfolgreich |
| T13 | Bericht fuer Zeitraum laden | Gesamtbetrag und Anzahl werden ausgegeben | erfolgreich |
| T14 | Unberechtigter Rollenaufruf auf Admin-Endpunkt | Zugriff wird verweigert | erfolgreich |
| T15 | Download eines Belegs mit Berechtigung | Datei wird bereitgestellt | erfolgreich |

## 7.3 Testergebnisse

Die durchgefuehrten Tests zeigten, dass die Kernfunktionen des MVP im vorgesehenen Umfang korrekt arbeiten. Besonders wichtig war die pruefbare Umsetzung des Workflows. Hier konnte bestaetigt werden, dass die vorgesehenen Statuswechsel nur in gueltigen fachlichen Situationen moeglich sind.

Der Login funktionierte mit den Seed-Benutzern wie erwartet. Die Rollensteuerung wurde sowohl im Frontend als auch im Backend korrekt umgesetzt. Nicht erlaubte Zugriffe wurden serverseitig unterbunden.

Der Datei-Upload funktionierte fuer die zugelassenen Formate. Nicht erlaubte Dateitypen und ungueltige Groessen wurden durch Validierungen abgefangen. Auch die Berichtsfunktion lieferte die erwarteten Daten fuer den definierten Zeitraum.

Zusammenfassend wurde festgestellt, dass die Anwendung die fachlichen Muss-Anforderungen des MVP erfuellt.

## 7.4 Fehleranalyse

Im Verlauf der Entwicklung und Testphase traten mehrere kleinere Probleme auf, die schrittweise behoben wurden.

Ein Problem betraf die Abstimmung zwischen Backend und Frontend bei Enumerationswerten fuer Statusangaben. Zunaechst wurden Werte nicht in der erwarteten Form uebertragen. Dieses Problem wurde durch eine eindeutige JSON-Serialisierung geloest.

Ein weiteres Thema betraf die sichere Bereitstellung des Belegdownloads. Da der Download ebenfalls geschuetzt sein musste, wurde eine Loesung implementiert, bei der das Frontend den Download mit gueltigem JWT ausloest.

Zusaetzlich mussten CORS-Einstellungen fuer die lokale Entwicklungsumgebung sauber konfiguriert werden, damit Frontend und Backend im Entwicklungsbetrieb miteinander kommunizieren koennen.

Die Fehler konnten innerhalb des Projektumfangs behoben werden. Kritische, projektgefaehrdende Probleme traten nicht auf.

# 8. Deployment

## 8.1 Systemumgebung

Die Anwendung wurde fuer eine interne Webumgebung konzipiert. Im Entwicklungs- und Demonstrationsbetrieb werden Backend und Frontend lokal gestartet.

Die technische Umgebung besteht aus:

- .NET 9 fuer das Backend
- Node.js und npm fuer das Frontend
- relationaler Datenbank im MVP-Umfang
- lokalem Dateisystem fuer Belege

Das Backend stellt die REST-API sowie die Swagger-Dokumentation bereit. Das Frontend greift ueber HTTP auf diese API zu.

## 8.2 Installation

Zur Installation des Backends wird zunaechst das Projekt aus dem Repository geladen. Anschliessend werden die .NET-Abhaengigkeiten ueber den normalen Buildprozess verarbeitet. Beim ersten Start wird die Datenbank erzeugt und mit Demo-Daten befuellt.

Fuer das Frontend werden die npm-Abhaengigkeiten installiert. Danach kann der Entwicklungsserver gestartet werden.

Die Installationsschritte lauten in Kurzform:

### Backend

- Projektverzeichnis oeffnen
- `dotnet run --project .\src\ExpenseClaims.Api\` ausfuehren

### Frontend

- Frontend-Verzeichnis oeffnen
- `npm install` ausfuehren
- `npm run dev` starten

## 8.3 Start der Anwendung

Nach dem Start des Backends ist die API unter der lokalen Entwicklungsadresse erreichbar. Die Swagger-Oberflaeche steht ebenfalls zur Verfuegung und kann fuer Schnittstellentests genutzt werden.

Das Frontend wird ueber den Vite-Entwicklungsserver bereitgestellt. Nach dem Aufruf im Browser erscheint zunaechst die Login-Seite. Dort kann eine der vorbereiteten Demo-Kombinationen verwendet werden.

Fuer Demonstrationszwecke stehen unter anderem folgende Benutzer bereit:

- admin@remira.local / Admin123!
- employee@remira.local / Employee123!
- reviewer@remira.local / Reviewer123!
- accounting@remira.local / Accounting123!

Damit kann der gesamte Workflow vom Antrag bis zur Auszahlung nachvollzogen werden.

# 9. Fazit

## 9.1 Projektergebnis

Im Rahmen des Projekts wurde eine funktionsfaehige webbasierte MVP-Anwendung zur digitalen Auslagenerstattung entwickelt. Die Loesung ersetzt den bisherigen manuellen Kernprozess durch eine zentrale und strukturierte Anwendung.

Die Anwendung ermoeglicht die digitale Antragserstellung, den Upload von Belegen, die Statusverfolgung, die fachliche Pruefung, die Kennzeichnung der Auszahlung sowie die Verwaltung von Benutzern und Rollen. Darueber hinaus wurde eine einfache Berichtsfunktion fuer Auszahlungen umgesetzt.

Aus technischer Sicht wurde eine wartbare und nachvollziehbare Struktur auf Basis von Clean Architecture realisiert. Backend und Frontend sind klar voneinander getrennt und koennen auf dieser Grundlage weiterentwickelt werden.

## 9.2 Zielerreichung

Die in der Projektdefinition formulierten Ziele wurden im vorgesehenen Umfang erreicht. Der manuelle Prozess wurde im Kern digitalisiert. Alle relevanten Rollen koennen ihre Aufgaben im System ausfuehren.

Besonders wesentlich fuer die Zielerreichung waren:

- zentrale Erfassung von Auslagendaten
- nachvollziehbarer Workflow
- rollenbasierte Zugriffssteuerung
- technische Dokumentation der Schnittstellen
- produktionsnahe MVP-Struktur

Nicht umgesetzt wurden bewusst solche Themen, die den Projektumfang sprengen oder fuer den Kernprozess nicht zwingend erforderlich sind. Dadurch blieb das Projekt realistisch und fachlich fokussiert.

## 9.3 Probleme und Loesungen

Im Projektverlauf zeigte sich, dass besonders die Kombination aus Rollensteuerung, Workflow und Dateiverwaltung sauber abgestimmt werden musste. Einzelne technische Probleme, etwa bei der JSON-Darstellung von Statuswerten, beim Download geschuetzter Dateien oder bei CORS-Einstellungen, konnten durch gezielte Anpassungen geloest werden.

Auch die fachliche Abgrenzung war ein wichtiger Punkt. Ohne klare Begrenzung waere die Gefahr gross gewesen, weitere Funktionen wie E-Mail-Benachrichtigungen, Bankintegration oder komplexe Spesenregeln mit aufzunehmen. Durch die bewusste Konzentration auf den MVP blieb das Projekt umsetzbar.

## 9.4 Ausblick

Die entwickelte Anwendung bildet den Kernprozess bereits sinnvoll ab, bietet aber weiteres Ausbaupotenzial. Fuer eine spaetere Erweiterung kommen unter anderem folgende Punkte in Betracht:

- E-Mail-Benachrichtigungen bei Statusaenderungen
- mehrstufige Freigabeprozesse
- Anbindung an ERP- oder Buchhaltungssysteme
- erweiterte Berichtsfunktionen
- mehrere Belege pro Antrag
- revisionssichere Archivierung
- automatisierte Tests und CI/CD-Pipelines

Aufgrund der gewaehlten Architektur kann die Loesung vergleichsweise gut erweitert werden. Das Projekt stellt damit eine tragfaehige Grundlage fuer die weitere Digitalisierung des Fachprozesses dar.

# 10. Anhang

## 10.1 Screenshots (describe them)

### Screenshot 1: Login-Seite

Der Screenshot zeigt die Login-Maske der Anwendung. Sichtbar sind Eingabefelder fuer E-Mail-Adresse und Passwort sowie ein Anmeldebutton. Zusaetzlich werden die Demo-Benutzer fuer Test- und Praesentationszwecke angezeigt.

### Screenshot 2: Dashboard eines Mitarbeiters

Der Screenshot zeigt das Dashboard nach erfolgreicher Anmeldung als Mitarbeiter. Sichtbar sind eine Uebersicht ueber vorhandene Antraege, Kennzahlen sowie die Navigation zu Antragsanlage und Antragsdetails.

### Screenshot 3: Formular zur Antragserstellung

Der Screenshot zeigt die Eingabemaske fuer einen neuen Auslagenerstattungsantrag. Sichtbar sind Felder fuer Titel, Beschreibung, Ausgabendatum, Betrag, Waehrung und Kategorie.

### Screenshot 4: Antragsdetails mit Beleg-Upload

Der Screenshot zeigt die Detailansicht eines Antrags. Sichtbar sind die Fachinformationen, der aktuelle Status sowie die Moeglichkeit zum Upload oder Download eines Belegs.

### Screenshot 5: Review-Ansicht fuer Pruefer

Der Screenshot zeigt die Uebersicht eines Pruefers mit wartenden Antraegen. In der Detailansicht sind die Schaltflaechen fuer Genehmigung und Ablehnung sichtbar.

### Screenshot 6: Ansicht der Buchhaltung

Der Screenshot zeigt die Liste genehmigter Antraege. In der Detailansicht ist die Aktion zum Markieren der Auszahlung sichtbar.

### Screenshot 7: Benutzerverwaltung

Der Screenshot zeigt die Administrationsansicht mit einer Liste vorhandener Benutzer sowie einem Formular zum Anlegen eines neuen Benutzers.

### Screenshot 8: Berichtsfunktion

Der Screenshot zeigt die Auswahl eines Zeitraums und die Ausgabe von Anzahl und Gesamtbetrag der Auszahlungen.

## 10.2 API-Dokumentation (Swagger)

Die API-Dokumentation wurde mit Swagger umgesetzt. Dadurch koennen alle Endpunkte uebersichtlich dargestellt und direkt getestet werden. Besonders fuer die Entwicklung und spaetere Wartung ist dies hilfreich, da Anfragen, Parameter und Antwortmodelle schnell nachvollzogen werden koennen.

In der Swagger-Oberflaeche sind unter anderem die Endpunkte fuer Anmeldung, Dashboard, Expense Requests, Belege, Benutzer und Berichte sichtbar. Gesicherte Endpunkte koennen nach erfolgreicher Authorisierung mit JWT getestet werden.

## 10.3 ER-Diagramm

Das ER-Diagramm umfasst die Entitaeten `ApplicationUser`, `ExpenseRequest`, `Receipt` und `PayoutRecord` sowie die zugehoerigen Beziehungen. Die textuelle Beschreibung befindet sich in Kapitel 5.4.

Fuer die grafische Darstellung im Anhang koennen folgende Beziehungen visualisiert werden:

- ApplicationUser 1:n ExpenseRequest als Antragsteller
- ApplicationUser 1:n ExpenseRequest als Pruefer
- ExpenseRequest 1:1 Receipt
- ExpenseRequest 1:n PayoutRecord
- ApplicationUser 1:n PayoutRecord als ausfuehrender Benutzer

## 10.4 Zeitnachweis

| Datum / Phase | Taetigkeit | Aufwand |
| --- | --- | ---: |
| Analysephase | Aufnahme des IST-Prozesses und fachlicher Anforderungen | 9 h |
| Entwurfsphase | Architektur, Datenmodell, API-Konzept, Rollenmodell | 17 h |
| Implementierung Backend | Fachlogik, Authentifizierung, Datenhaltung, Schnittstellen | 17 h |
| Implementierung Frontend | Seiten, Routing, API-Anbindung, Rollen-Navigation | 15 h |
| Testphase | Funktionspruefung, Fehlerkorrektur, Nachtests | 6 h |
| Dokumentation und Abschluss | Dokumentation, Aufbereitung, Abschlusskontrolle | 6 h |
| **Gesamt** |  | **70 h** |
