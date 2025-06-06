# IPT6.1 Projekt Dokumentation

## Beschreibung
Bei diesem Projekt handelt es sich um ein Zeiterfassungssystem, das Mitarbeitenden ermöglicht, ihre Arbeitszeiten und Tätigkeiten zu erfassen.
Das System unterstützt Funktionen zur Anmeldung und Abmeldung sowie zur Erstellung, Bearbeitung und Verwaltung von Einträgen. 
## Funktionen
<p>Login: Man kann sich mit Vorname, Nachname und Passwort anmelden. Es wurde kein Registerfunktion erstellt, da nach unserem Beispiel die Logindaten vom Unternehmen gegeben werden.
<p>Logout: Man kann sich abmelden nachdem man sich angemeldet hat.
<p>Bearbeiten: Man kann die Einträge nachdem Anmelden editieren. 
<p>Neuer Eintrag: Wenn man eine Aufgabe erledigt hat, kann man diese eintragen.

## Planung


| Datum | Auftrag | 
| -------- | -------- | 
| 27.01.25 | Gruppen, Thema und Plan Festlegen|
| 03.02.25 | UML und ER Diagramm | 
| 10.02.25 | Datenbank erstellen | 
| 17.02.25 | Mockup zeichnen,  Datentypen auflisten | 
|10.03.25  | Hilfeeinstellungen und Feedbackmöglichkeiten | 
|17.03.25  | Programmablaufplan | 
| 24.03.25 | Softwareanwendung erstellen | 
|31.03.25  | Features definieren | 
|07.04.25  | Klassen und Objekte erstellen | 
| 14.04.25 | Vererbungen, Polymorphismus und Abstraktionen | 
| 05.05.25 | Verbesserung des Designs, Benutzerfreundlichkeit| 
|12.05.25  | CRUD Interaktionen und Tests | 
|19.05.25  | Dokumentation und Markdowns verbessern und beenden  | 
| 26.05.25 | Allgemeine Verbesserungen | 
| 06.06.25 | Projektabgabe | 

## Probleme
<p> Login: Wir hatten Schwierigkeiten bei der Umsetzung der Login-Funktion, da wir beide wenig Erfahrung 
im Umgang mit SQLite hatten und uns die Verbindung zwischen der Datenbank und C# anfangs Probleme bereitet hat.
<p> SQLite: Wir hatten Probleme mit SQLite, weil wir noch keine Erfahrung damit hatten. Obwohl wir viel in der Dokumentation gelesen 
haben, war die Syntax oft schwierig zu verstehen. 
<p> Singleton: Mit dem Singleton hatten wir Schwierigkeiten, da wir vorher nie damit gearbeitet hatten und nicht genau wussten, was das ist. 
Die Umsetzung fiel uns daher schwer. Trotzdessen haben wir ein funktionerenden Singleton für die Datenbankverbindung erstellen können (Siehe DBConnection.cs).

## Fehlende Elemente
<p>SQLite: Die Speicherung des User Inputs in die Datenbank fehlt. Obwohl eine Verbindung zur SQLite-Datenbank erfolgreich aufgebaut wurde, funktioniert die Speicherfunktion 
für Benutzereingaben aktuell nicht. Benutzer können zwar Einträge im UI hinzufügen oder bearbeiten, jedoch werden diese Änderungen nicht dauerhaft in der Datenbank 
gesichert. Sobald das Programm geschlossen wird, gehen alle neuen oder bearbeiteten Einträge verloren. Der Grund dafür ist, dass wir Probleme mit den Tabellen haben, welche wir nicht genau identifizieren können.
Wir hatten Schwierigkeiten mit den Insert Intos mit den User Inputs.
<p>Login: Die Loginfunktion fehlt teilweise. Der Grund dafür ist die Datenbankverbindung, da wir Probleme mit der Implementierung der Loginfunktion zur Datenbank hatten. Somit werden vorgegebene Logindaten benutzt.


## Aufgabenverteilung
<p> Yusuf: Zuständig für Kreatives, Dokumentation, Diagramme und WPF vom Projekt und dessen oberflächlichen Funktionen
<p> Erion: Zuständig für Datenbank, dessen Verbindung zum Projekt, Erstellung von dem CRUD Funktionen und Verbesserungen beim WPF


## Modelle & Diagramme

### Relationales Modell
![IPT_6.1_Relationales_Modell.drawio](/uploads/d992e7090b28324a1ad8b4a4b8e0f84e/IPT_6.1_UML_Diagramm.drawio.png)

### ER Modell
![IPT6.1_ER_Modell.drawio](/uploads/a3b3e84911e762f262dfc2d6ff9e28f4/IPT6.1_ER_Modell.drawio.png)

### UML Diagramm
![IPT6.1_UML_Diagramm.drawio](/uploads/332b2db40a09ea7c5d708ec3d4e1e31e/IPT6.1_UML_Diagramm.drawio.png)

### Flowchart
![IPT_6.1_FlowChart](/uploads/87dca29f7afb5c6ad06ad4803860185d/IPT_6.1_FlowChart.png){width=157 height=548}

### Mockup
![IPT6.1_Mockup](/uploads/ea5af7d2453b82218b850eb8f50707ef/IPT6.1_Mockup.png)


![IPT6.1_BalkyTime_Präsentation](/uploads/f56804a2fbe67aa71bf4bead19fed203/IPT6.1_BalkyTime_Präsentation.mp4)