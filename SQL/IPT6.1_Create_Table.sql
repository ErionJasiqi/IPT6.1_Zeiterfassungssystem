CREATE TABLE Standort (
StandortId int primary key,
Bez text,
PLZ int,
Kanton text);
CREATE TABLE Mitarbeiter (
MitarbeiterId int primary key,
Nachname text,
Vorname text,
fk_StandortId int,
foreign key (fk_StandortId) references Standort(StandortId) );
CREATE TABLE Eintrag (
EintragId int primary key,
Datum date,
StartZeit time,
EndZeit time,
Inhalt text,
fk_MitarbeiterId int,
foreign key (fk_MitarbeiterId) references Mitarbeiter(MitarbeiterId) );
