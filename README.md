# Clutch Division

Jeu de management esport sur un FPS tactique 5v5, entièrement dans le navigateur (HTML, CSS et JavaScript, sans serveur ni installation).

## Télécharger

**[⬇ Télécharger le lanceur PC (Windows)](https://github.com/Stuzuki/Clutch-division/raw/main/telechargement/Clutch-Division-Lanceur.zip)** : décompresse le zip, puis double-clique sur `ClutchDivision.exe`. Le lanceur télécharge le jeu au premier démarrage et le garde à jour tout seul.

Si Windows affiche « Windows a protégé votre ordinateur », clique sur « Informations complémentaires » puis « Exécuter quand même » (le programme n'est pas signé numériquement).

Tu peux aussi jouer directement dans le navigateur, sans rien installer (voir « Jouer » plus bas).

**Version 5.2.0** : organisations multi-jeux entre VL et LR (sections des deux jeux dans Organisation, liens entre tes clubs, mutations acceptées ou refusées par la direction, carrières archivées), réseaux LR complets (sanctions, fans, leaks, tryouts, tweets de titre). LR Manager complet (programme partenaire tous les 2 ans, God Mode complet, logos des clubs, circuit RLCS 2026 officiel dans 7 régions, matchs en 3D, gestion du club, réseau social, contrats, entraînement, scrims, God Mode ; voir `PATCHNOTES.md`). Base VL Manager : finitions du rachat d'équipe et des académies (voir `PATCHNOTES.md`), sur la base de la V4.5 : Massive Update 4.0 (organisations multi-sections, carrière du manager, direction et CEO, réunions de crise, bilans de saison, délégation, infrastructures, ambitions des joueurs, mobilité Game Changers, scrims jouables), plus l'audit qualité de 100 tests et ses 24 corrections.

## Jouer

- **En ligne** : ouvre `index.html` via GitHub Pages (Settings → Pages → branche `main`, dossier racine).
- **En local** : télécharge le dépôt et ouvre `index.html` dans un navigateur récent. Garde le dossier `trophies/` à côté : il contient les trophées et le maillot en 3D.

La partie est enregistrée dans le stockage du navigateur. Une copie de secours est gardée automatiquement.

## Client PC (Windows)

Le dossier `client/` contient le lanceur Windows : il installe le jeu depuis ce dépôt et le met à jour tout seul au démarrage (barre de progression), le lance dans sa propre fenêtre (Microsoft Edge, taille ou plein écran au choix), installe les patchs JSON (clubs et joueurs pour VL ou LR), les portraits et les logos (image nommée comme le joueur ou le club), importe une sauvegarde exportée depuis le navigateur et propose le Discord de la communauté. L'import depuis le jeu reste possible.

- **Compiler** : lance `client/build.ps1` dans PowerShell (utilise le compilateur C# fourni avec Windows, rien à installer). Le dossier `Clutch Division Client/` et `Clutch-Division-Client.zip` sont créés à la racine.
- **Fichiers** : `ClutchDivision.cs` (le client), `cd-boot.js` (le pont avec le jeu), `LISEZMOI.txt` (mode d'emploi fourni avec le client).
- Les données du client sont dans `%LOCALAPPDATA%ClutchDivision`.

## Contenu

| Fichier | Rôle |
|---|---|
| `index.html` | Le jeu complet, prêt à ouvrir |
| `clutch-division.html` | Source du jeu (même contenu, sans l'enveloppe HTML) |
| `trophies/*.js` | Modèles 3D des trophées et du maillot, chargés à la demande |
| `audit-v4.md` | Rapport d'audit V4 : 100 tests, bugs corrigés, risques restants |
| `tests/harness.js` | Harnais utilisé pour l'audit (à charger dans la console du jeu) |

## Fonctionnalités principales

- Quatre régions, Division 1, Division 2 et Game Changers, Masters, Worlds, Coupe du monde esport, Project Blender.
- Moteur de match manche par manche, vetos, stratégies, appels du coach en direct.
- Mercato réaliste : clauses, pré-contrats, prêts, agents, tryouts, académies.
- Réseau social : comptes officiels, journalistes, rivalités, tendances.
- V4 : organisations à plusieurs sections, promotions, licenciements, marché de l'emploi, CEO aux personnalités différentes, infrastructures, ambitions et promesses des joueurs, scrims entre circuits.
- Import de tes propres clubs et joueurs (JSON) depuis « Mods & données ».

Les noms d'équipes, de joueurs, d'agents et de cartes fournis par défaut sont fictifs.
