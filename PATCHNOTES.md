# Clutch Division — Notes de version

## V5.2.0 · Organisations multi-jeux, réseaux LR complets, mutations entre VL et RL

VL Manager reçoit seulement des ajouts : l'onglet Scène RL, le bloc Rocket League et les mutations dans Organisation, et le bouton Carrières archivées sur l'écran titre. Rien d'existant n'est modifié.

**Organisations multi-jeux**
- **Organisation → Vue d'ensemble** : dans VL, les sections de l'organisation (VCT, VCL, Game Changers, Académie) puis la section Rocket League en dessous ; dans LR, l'équipe Rocket League puis les sections Valorant en dessous.
- Les données viennent de ta vraie partie dans l'autre jeu si elle existe, sinon d'une section simulée.
- **Lier mes équipes** : choisis toi-même quel club de l'autre jeu appartient à ton organisation. Le lien est gardé dans les deux jeux. Les noms proches (par exemple « Gentlemate » et « Gentle Mates ») sont reconnus automatiquement, et une Game Changers ou une académie classée à part est rattachée à son organisation.
- Sans partie dans l'autre jeu, tu composes toi-même les sections simulées (VCT, VCL, Game Changers, Académie).
- **Mutations (Organisation → Direction)** : après 2 saisons au même poste, demande à être muté vers une autre section de l'organisation, y compris dans l'autre jeu. La direction répond en 2 à 6 jours et peut accepter ou refuser selon sa confiance et ta réputation. Après un refus, 120 jours d'attente ; une mutation acceptée se confirme sous 30 jours.
- Quand une mutation change de jeu, l'ancienne carrière est archivée (consultable via **Carrières archivées** sur l'écran titre). Si une partie existe déjà dans l'autre jeu, ton manager la rejoint et son ancien manager est archivé.
- **Scène RL dans VL** : résultats, actualités et clubs présents dans les deux jeux, depuis ta partie LR ou une scène simulée sur le calendrier RLCS.

**LR Manager · réseaux**
- **Insultes et sanctions** : avertissements de la direction, perte possible du sponsor principal, licenciement au 3e avertissement (ou au 2e si la polémique atteint 90), historique disciplinaire, excuses publiques.
- **Soutien des fans** : jauge qui bouge avec tes messages et tes résultats, campagnes « #Out » quand les fans sont en colère.
- **Leaks** : saison (voiture, objectif, budget, roster, rivaux), mercato (négociations, offres, pré-contrats, joueur malheureux), fin de saison, scrims ; filtre « Leaks » dans le fil.
- **Tryouts** : 4 à 6 jours d'essais notés, stats et potentiel révélés, salaire demandé réduit après un bon essai, risque de leak ; onglet Transferts → Tryouts.
- **Tweets de titre** à publier avec 3 propositions (Open, Major, Worlds, Kick-Off, EWC, LCQ, Club Championship, 1v1 et 2v2), **annonces** d'arrivées et de départs, **3 Opens sur 3, Perfect Split, Perfect Year**, posts de fin de carrière et nouvel écran de retraite.

**LR Manager · jeu**
- EWC Club Championship (classement des clubs tous jeux confondus), matchs 1v1 et 2v2 regardables en 3D, bouton **+1 mois**.
- Réputation des joueurs et des clubs, valeur marchande dynamique, prêts, négociations entre clubs IA, difficultés financières des clubs IA, rivalités, comparaison de joueurs, historique des compétitions et des saisons.
- Nouveaux trophées 3D (`trophies/lr_*.js`).


## V5.1.6 · LR Manager — logos, God Mode complet, programme partenaire

Le mode VL Manager n'est pas modifié.

- **Logo par défaut** pour tous les clubs LR sans logo (remplaçable dans Paramètres), et bouton « Changer le logo » sur la fiche de chaque club. Le logo par défaut n'alourdit pas la sauvegarde.
- **God Mode complet** comme dans VL : club (logo, nom, sigle, couleur, statut, région, budget, notoriété, cohésion, infrastructures, coach, titres, plan de jeu), joueurs et contrats (toutes les stats, âge, moral, fatigue, forme, contrat, salaire, clause, rôle promis, déplacement, création, retraite), staff, monde et réseau (réputation, confiance, abonnés, polémique, mercato forcé…).
- **Programme partenaire tous les 2 ans** : candidatures ouvertes à tous les clubs, classement par région sur les points RLCS, les titres, la stabilité financière et la notoriété des deux dernières saisons. Les partenaires peuvent perdre leur place, les clubs pro ou semi-pro peuvent la prendre. La notoriété évolue maintenant chaque saison avec les résultats.

## V5.1.5 · LR Manager — gestion complète (réseau, contrats, entraînement, God Mode)

Le mode VL Manager n'est pas modifié.

- **Réseau complet repris de VL** : posts automatiques pour chaque victoire et défaite, chaque arrivée et départ (cartes « Bienvenue » et « Merci »), chaque qualification (Kick-Off, Majors, Worlds, avec la mention du Kick-Off si c'est grâce à lui) et chaque titre (« Champions d'Europe », Major, Worlds…, avec carte trophée). Questions des médias à répondre (hype et moral), publications rapides du club, republier, vues, onglets Abonnements et Tendances cliquables, joueurs qui postent, leaks du mercato.
- **Contrats réalistes** : clause libératoire (basse, normale, élevée) que tu peux payer pour forcer un départ, rôle promis (titulaire ou remplaçant, avec mécontentement si la promesse n'est pas tenue), prime à la signature, commission de l'agent, pré-contrats pour les joueurs en fin de contrat (arrivée libre à l'intersaison), clause visible sur les fiches.
- **Entraînement repensé** : planning de la semaine jour par jour (mécanique, aérien, rotation, collectif, défense, boost, analyse vidéo, mental, repos, scrim), jauge de progression par joueur vers le prochain point, priorité individuelle, intensité, fatigue qui freine la progression.
- **Scrims** : demande à un club de ta région pour un jour libre, réponse le lendemain, scrim en BO5 jouable en 3D ou simulé, cohésion et connaissance des adversaires en hausse. Ne compte pas dans les statistiques officielles.
- **Arènes** : 7 arènes au look différent en 3D (Néon City, Forêt Boréale, Dunes d'Ocre, Port Orbital, Pic Glacier, Cratère Ardent, Grand Stade), purement visuelles.
- **Match en direct** : 2 appels du coach par game (Calmez le jeu, Pressing haut, Verrou défensif, On y croit, On change tout) avec effet sur la suite.
- **Personnel réaliste** : head coach, analystes, recruteurs et préparateur mental avec attributs, âge, contrat et prolongation. Les candidats sont dans Scouting > Staff disponible, comme dans VL.
- **God Mode** (Paramètres) : modifier chaque joueur (stats, âge, contrat, club…) et chaque club (nom, sigle, couleur, statut, budget, coach) depuis leur fiche, plus budget, confiance, réputation, abonnés et cohésion.
- **Retraite** : prends ta retraite quand tu veux (Paramètres), avec un écran de fin de carrière.
- **Logos des compétitions** : importe un logo par compétition (Open par région, Kick-Off, Majors, LCQ, Worlds) ; affichés dans Tournois, sur les cartes de titre et dans le palmarès.
- **Classements** : ligne « qualifiés aux points », puis ligne « qualifié grâce aux points et à la place bonus du Kick-Off » ; avant le Kick-Off, rappel que la région gagnante aura une place de plus ; le vainqueur du Kick-Off est marqué qualifié d'office pour le Major 1.
- **Palmarès refait** : bandeau du manager, vitrine des trophées, bilan en match, gains officiels, parcours saison par saison avec médailles, champions du circuit, journal.
- **Statistiques des joueurs** : tirs, % de tirs, score par game, MVP, % de victoires ; onglets Joueurs (tri par colonne), Leaders, Équipes, Mon équipe ; saison ou carrière.

## V5.1.5 · LR Manager — réseau social, marques et Top 8

Le mode VL Manager n'est pas modifié.

- **Réseau** : vrai réseau social sur la base de VL. Le club, les joueurs, les médias, les leakers du mercato, les fans, les haters et les créateurs publient automatiquement (résultats, titres, recrues, départs, classement, contrats qui se terminent). Abonnés qui évoluent avec les résultats, polémique, tendances, likes et réponses. Tu peux publier : le ton est analysé (humble, ambitieux, humour, insultant) avec des effets sur les abonnés, la polémique et la confiance de la direction. Onglets Pour vous, Mercato, Compétitions, Profil du club, Classement.
- **Sponsors** : 20 marques fictives classées S, A, B, C. Section « Toutes les marques · personnaliser » pour changer le nom et le logo de chaque marque (gardés dans le navigateur pour toutes tes carrières LR) ; ils s'affichent dans les offres, les contrats et sur la voiture. Bouton Refuser sur les offres.
- **Top 8 (Hybrid)** : après une défaite en Upper Group, tu n'affrontes plus le même adversaire juste après quand un autre croisement est possible. Titres de sections plus clairs (« les 2 vainqueurs vont directement en demi-finale », « une défaite = éliminé »).

## V5.1.5 · LR Manager — menus repris de VL Manager

Le mode VL Manager n'est pas modifié.

- **Tournois** : même page que VL, avec le calendrier du mois (navigation, aujourd'hui, mercato, tes résultats du jour) et les cartes de compétition (code, dates, format, statut, Détails/Résultats). Détail d'un tournoi avec les onglets Aperçu, Qualifiés, Double élimination, Swiss (colonnes par bilan), GSL, Phase de groupes, Play-off et Classement final, et le choix de la région.
- **Vrais brackets** : Upper et Lower Bracket avec flèches, cartes de match, colonne Champion ; GSL en colonnes comme dans VL. Le menu Calendrier séparé est retiré (il est dans Tournois, comme dans VL).
- **Transferts** : même page que VL (Négociations, Offres reçues, Agents libres, Contrats, Mondiaux, Mes transferts, état du mercato). Le recrutement passe par le Scouting et la fiche du joueur.
- **Scouting** : même page que VL (filtres Tous, Libres, Moins de 23 ans, Contrat expirant, Marqués, Recommandés…, région, recherche, prix, avis du recruteur) et onglet Recruteurs (missions et rapports).
- **Sponsors** : même page que VL, avec la livrée de la voiture, le sponsor principal, les offres classées S/A/B/C et les catégories.
- **Organisation** : même page que VL avec un CEO. Onglets Vue d'ensemble, Direction (ton contrat, confiance, demandes à la direction : rallonge de budget, infrastructure, prolongation, meilleur coach), Finances & infrastructures (le CEO décide et finance les bâtiments) et Carrière (réputation, marché de l'emploi, bilans). Le menu Infrastructures séparé est retiré.

## V5.1.5 · LR Manager — match en 3D et interface VL Manager

Le mode VL Manager n'est pas modifié.

- **Matchs en direct en 3D** : arène avec murs, buts et tribunes, 6 voitures aux couleurs des clubs avec le pseudo de chaque joueur, ballon, boost, sauts et reprises aériennes. Bannière « BUT ! », fil du match, horloge de 5 minutes et prolongation en but en or.
- **HUD identique à VL Manager** : score et logos en haut, cartes des 3 joueurs de chaque équipe (boost, rôle du moment, buts, passes, arrêts), commandes en bas.
- **Pendant la game** : changer le plan de jeu et le tempo (ça agit sur la suite de la game), vitesse ×1 à ×8, caméra TV, « Mon joueur » ou vue de dessus, pause, finir la game d'un clic. Écran de préparation avant chaque game avec les titulaires des deux équipes.
- Simulation rapide d'une game ou de la série toujours disponible. Repli en vue 2D si la 3D ne peut pas se charger.
- **Interface au style VL Manager** : même barre latérale à icônes (Général, Équipe, Club, Compétition), même en-tête avec recherche globale de joueurs et de clubs, date et bouton d'avancement, même accueil (prochain match, mon club, effectif avec avatars, classement, à faire, événements clés, résultats, tournois à venir).
- Avatars des joueurs dans l'effectif, les fiches et le match.

## V5.1.5 · LR Manager — gestion du club et interface

Le mode VL Manager n'est pas modifié. Le circuit RLCS officiel est conservé tel quel.

- **Nouvelle interface** : menu en 5 catégories (Général, Équipe, Club, Compétitions, Paramètres), cloche « À traiter », fiches de joueurs et de clubs cliquables partout.
- **Accueil** : situation du club, tâches à traiter, prochains rendez-vous avec ton statut de qualification, derniers résultats, objectifs de la direction, finances.
- **Scouting** : recherche par région, âge, club, niveau, potentiel, valeur et contrat ; notes estimées tant qu'un joueur est mal connu ; missions des recruteurs avec rapports et recommandation (Recruter, À suivre, Pas prioritaire) ; shortlist.
- **Transferts et contrats** : offres aux clubs avec refus et contre-offres, négociation du salaire et de la durée avec le joueur, agents libres, recrutement international, prolongations, libérations, offres reçues des autres clubs, liste des transferts, historique. Fenêtre officielle du 23 février au 8 mars (règle 3.8.6) et intersaison. Effectif de 4 joueurs maximum et règle de résidence (3.8.3).
- **IA des clubs** : prolongations ou départs en fin de contrat, recrutement d'agents libres, montée des meilleurs joueurs vers les gros clubs, offres pour tes joueurs.
- **Organisation** : budget, revenus et dépenses par catégorie, projection annuelle, opérations, historique des saisons. Confiance de la direction selon les résultats (comparés au seeding) et les finances ; objectifs selon le statut du club ; licenciement possible et offres d'emploi.
- **Personnel** : head coach, analystes et recruteurs à engager ou libérer.
- **Sponsors** fictifs avec primes d'objectif, **infrastructures** à 4 bâtiments (gaming house, salle d'analyse, cellule de recrutement, studio de contenu).
- **Entraînement** : mécanique, travail collectif, rotation, jeu aérien, défense, gestion du boost, préparation des adversaires, cohésion ; intensité et spécialisation individuelle. Progression mesurée selon l'âge, le potentiel, le coach et la gaming house ; déclin après 27 ans, retraites et jeunes talents chaque saison.
- **Stratégie** : choix des titulaires, plan de jeu, tempo et préparation du prochain adversaire. Rien ne garantit la victoire.
- **Deux nouvelles caractéristiques** : jeu aérien et gestion du boost (créées automatiquement pour les joueurs existants ou importés sans ces valeurs).
- **Statistiques** (buts, passes, arrêts, victoires par joueur et par club), **Palmarès**, **Calendrier** par mois avec fenêtres de transferts, **Classements** avec ligne de qualification, **Réseau** (actualités, réputation, opportunités), **Paramètres** (sauvegarde, rechargement, copie de secours, simulation automatique de tes matchs, import/export existant).

## V5.1.5 · LR Manager — étape 4 : règlement officiel RLCS 2026

Source : *RLCS 2026 Official Rules* (Psyonix / BLAST, mise à jour du 5 mai 2026), sections 2.2, 2.3, 2.6 et Attachments A, B, D, E. Le mode VL Manager n'est pas modifié.

**Règles officielles appliquées**
- **7 régions, toutes jouables** : Europe, Amérique du Nord, Amérique du Sud (nouvelle), MENA, Asie-Pacifique, Océanie, Afrique subsaharienne. Tu peux commencer ta carrière dans n'importe laquelle ; l'écran de choix montre pour chaque région le nombre d'équipes, les places aux Majors et aux Worlds, le prix du vainqueur d'un Open et l'accès au Kick-Off.
- **Saison** : Split 1 (Opens 1 à 3, Kick-Off, Major 1), Split 2 (Opens 4 à 6, Major 2), 4 Last Chance Qualifiers, World Championship. Calendrier recalé sur les dates de l'Attachment B (Open 1 en novembre).
- **Opens** : double élimination (BO3 avant le Top 192, BO5 ensuite), Swiss 32 en 2 groupes, GSL 16 en 2 groupes, **Hybrid Elimination Top 8** officiel (Upper Group 1-4 / 2-3, Lower Group 5-8 / 6-7, puis élimination directe, BO7). Seeding GSL et Hybrid selon 2.3 (Buchholz compris). Opens 2, 3, 5 et 6 : 8 qualifiés directs au seeding.
- **Points RLCS** (Attachment A) : Opens 1-3, Opens 4-6, Major 1, Major 2. Points du Split 1, du Split 2 et de la saison suivis séparément.
- **Prix officiels en dollars** (Attachment D) par région et par Open, Majors, Worlds. Gardés à part du budget du club.
- **Kick-Off** : 4 premiers de l'Open 1 Europe et Amérique du Nord, tableau officiel. La région gagnante reçoit une place de plus aux deux Majors et aux Worlds ; le vainqueur est qualifié pour le Major 1.
- **Majors** : 16 équipes selon les quotas officiels, 4 groupes en round robin (composition officielle et règles anti-région), départage officiel, Hybrid Top 8 (Major 1) et Top 12 (Major 2). Seeds de région (Region Slots) calculés selon 2.3.5, 2.3.6 et 2.3.8.
- **Égalité pour une place qualificative** : bracket de qualification en BO7 (Attachment E).
- **LCQ** : les 4 régions les plus fortes aux Majors (critères 2.2.8.5), format Open complet, 1 qualifié, pas de points.
- **World Championship** : 16 qualifiés aux points + 4 vainqueurs de LCQ, play-in GSL de 8, 4 groupes, Hybrid Top 12.
- **Nouvel onglet Règlement** : barèmes, quotas et formats, avec un bloc séparé pour les règles propres au jeu.

**Règles propres à Clutch Division** (listées dans l'onglet Règlement) : nombre d'équipes par région, dates européennes pour toutes les régions, MMR remplacé par le niveau de l'équipe, points suivis par équipe, ordre des appariements non précisé par le règlement, partage des prix en cas d'égalité de places, nouvelle saison automatique après les Worlds.

**Sauvegardes LR existantes** : migrées automatiquement (ajout de l'Amérique du Sud, nouveau calendrier, résultats d'Opens déjà joués conservés avec le barème officiel, compétitions passées simulées).

**Tests** : 10 saisons simulées sans erreur (16 équipes par Major, 20 aux Worlds, 4 LCQ, aucun doublon, quotas respectés, total des prix exact au dollar près, aucun double paiement), persistance après rechargement, saison complète jouée avec les boutons du jeu, mode VL Manager inchangé.


## V5.0 · LR Manager — étapes 2 et 3

- **Moteur de match 3v3** : games de 5 minutes avec prolongation en but en or, séries en BO3, BO5 et BO7. Le résultat dépend des statistiques des titulaires, de la forme, de la fatigue, de la cohésion, du coach et d'une part d'aléa : les exploits restent rares mais possibles.
- **Matchs jouables** : choisis ton plan de jeu avant chaque game (équilibré, offensif, défensif, contre-attaque), suis les buts et les passes décisives, ou simule la série.
- **Open Qualifiers d'Europe au format complet** : double élimination (Top 256, BO3 puis BO5 à partir du Top 192), Swiss Top 32 (2 groupes de 16, BO5, 3 victoires ou 3 défaites), GSL Top 16 (2 groupes de 8, upper/lower, BO5), Top 8 en double élimination (BO7).
- **Opens 2, 3, 5 et 6** : 8 équipes directement qualifiées pour le Top 32 grâce au classement, 24 places en double élimination.
- **Points et titres** : barème provisoire (en attente du barème officiel), le vainqueur d'un Open devient champion d'Europe.
- **Onglet Compétitions** avec les quatre phases de chaque Open.

Kick-Off LAN, Majors, LCQ et Worlds arrivent à l'étape 4.


## V5.0 · Multi-jeux — étape 1 (socle LR Manager)

- **Nouvelle partie** : choisis entre **VL Manager** (FPS tactique 5v5, le jeu actuel) et **LR Manager** (football automobile 3v3).
- **Deux jeux totalement séparés** : effectifs, budgets, compétitions et sauvegardes ne se mélangent jamais. Ta carrière VL Manager reste intacte.
- **LR Manager, monde 2026** : 6 régions (Europe, Amérique du Nord, MENA, Asie, Pacifique, Afrique subsaharienne). L'Europe est jouable en premier avec 256 équipes (partenaires, pros, semi-pros, amateurs) ; les autres régions sont déjà créées.
- **Joueurs 3v3** : mécanique, vitesse, lecture du jeu, rotation, défense, finition, jeu collectif, mental, potentiel.
- **Partenaires** : plus de budget, d'infrastructures, de notoriété et de meilleurs joueurs au départ, sans aucun bonus caché en match.
- **Calendrier 2026** : Kick-Off LAN, Open Qualifiers 1 à 6 (double élimination Top 256, Swiss Top 32, GSL Top 16, Top 8), Majors 1 et 2, Last Chance Qualifier, World Championship.
- **Import JSON** des clubs et des joueurs LR (noms, sigles, régions, partenaires, logos, statistiques), avec modèles intégrés.
- **Export de données** : le fichier « Mes données » contient les deux jeux.

À venir : moteur de match (étape 2), Opens et points (étape 3), Majors, LCQ et Worlds (étape 4), gestion complète (étape 5).


## V4.9 · Final Polish

Dernière mise à jour de finition avant la V5.

**Rachat d'équipe**
- Après un rachat, tu peux changer l'identité de l'équipe : nom complet, sigle (ex. M8.A), logo (garder l'actuel, prendre celui de ton organisation, importer une image ou un logo généré), couleur principale et secondaire, statut d'académie.
- La nouvelle identité s'affiche partout : classements, calendrier, matchs, transferts, organisation, académie.
- Rien n'est effacé : anciens résultats, titres, palmarès et anciens noms restent consultables dans l'historique du club. L'équipe garde le même identifiant, il n'y a jamais de doublon.
- Noms et sigles déjà pris, trop courts ou invalides sont refusés.

**Académies**
- Une académie ne monte jamais en VCT, quels que soient ses résultats. La règle est appliquée par le moteur de compétition.
- Une académie championne du monde garde son titre, reste en VCL, et aucune équipe VCT n'est reléguée.
- Un club VCL indépendant champion du monde monte toujours en VCT, et le dernier VCT de sa région descend (règle propre à Clutch Division, inchangée).

**Compatibilité**
- Les sauvegardes V4.5 sont migrées automatiquement : liens entre organisations et académies vérifiés et réparés, rien n'est perdu.
- Le nom d'une organisation suit désormais celui de son équipe principale.
