----------------------------------------------------------------------
-- Datenbank erstellen
----------------------------------------------------------------------
use master
go
drop database if exists Zeiterfassungssystem
go
create database Zeiterfassungssystem
go
use Zeiterfassungssystem
go

----------------------------------------------------------------------
-- Tabellen erstellen (alphabetisch, ohne Beziehungen)
----------------------------------------------------------------------
create table Eintrag (
  EintragId integer identity,
  Datum date,
  EndZeit time,
  Inhalt varchar(255),
  StartZeit time ,
  fk_StandortId integer,
  primary key(EintragId)
);
