<div align="center">

# ⚔️ Ritterturnier 🛡️

### *Ritter, Knappen und ordentlich Eisen* 🏰

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![WPF](https://img.shields.io/badge/WPF-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![JSON](https://img.shields.io/badge/JSON_Save-000000?style=for-the-badge&logo=json&logoColor=white)

*Verwalte dein eigenes mittelalterliches Turnier.* 🐎

</div>

---

## 🏰 Worum geht's?

Eine C#-Anwendung zum Verwalten eines Ritterturniers. Du modellierst **Ritter**, ihre **Knappen** und ihre **Waffen** (Schwerter ⚔️, Lanzen 🏹, Keulen 🔨) und managst die Teilnehmerliste. Mit Core-Bibliothek, WPF-GUI und JSON-Speicherung. 💾

## ✨ Features

- 🐎 Ritter mit Knappen und Waffen modellieren
- ⚔️ Mehrere Waffentypen (Schwert, Lanze, Keule) über eine gemeinsame Basisklasse
- 📜 Teilnehmerliste verwalten
- 🚫 Duplikat-Schutz per Custom Exception (`NameSchonVorhandenException`)
- 💾 JSON-Speichern & -Laden
- 🖼️ WPF-Oberfläche

## 🏗️ Architektur

Zwei Projekte, saubere Trennung:

- 📚 **`Ritterturnier`** — Core-Library
  - `Ritter`, `Knappe`, `Teilnehmer`, `Teilnehmerliste`
  - `Waffe`, `Schwert`, `Lanze`, `Keule`
  - `Filehandling` — JSON Save/Load
- 🖼️ **`Ritterturnier_GUI`** — WPF-Frontend

## 🛠️ Tech Stack

![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
![WPF](https://img.shields.io/badge/WPF-0078D6?style=flat&logo=windows&logoColor=white)
![System.Text.Json](https://img.shields.io/badge/System.Text.Json-000000?style=flat&logo=json&logoColor=white)

## 🚀 Los geht's

> 🪟 Windows + Visual Studio empfohlen

```bash
git clone https://github.com/binmarkoo/Ritterturnier.git
```
1. `Ritterturnier.sln` öffnen
2. `Ritterturnier_GUI` als Startup-Projekt setzen 🎯
3. **F5** drücken ▶️⚔️

## 🌳 Domänen-Modell

```
🧑 Teilnehmer (Basis)
├── 🐎 Ritter  ── hat einen Knappen & eine Waffe
└── 🧒 Knappe

⚔️ Waffe (Basis)
├── 🗡️ Schwert
├── 🏹 Lanze
└── 🔨 Keule
