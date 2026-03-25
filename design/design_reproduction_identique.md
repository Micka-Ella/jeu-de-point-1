# Specification Design Complete - Reproduction 1:1

## 1) Objectif
Ce document decrit exactement le design visuel actuel du jeu pour qu une autre personne puisse le reproduire a l identique.
Portee: UI uniquement (couleurs, typographie, layout, dessin, espacements, ombres, coins arrondis, etats visuels).
Hors portee: logique de jeu, regles, sauvegarde, base de donnees.

## 2) Fichiers de reference (source of truth)
- Theme et tokens visuels: ThemeDefaut.cs
- Ecrans menu/config/chargement + boutons de partie: MenuUI.cs
- Dessin en jeu (grille, canons, score, HUD): DessinateurJeu.cs
- Geometrie de grille responsive: GrilleJeu.cs
- Couleurs Joueur 1 / Joueur 2: Form1.cs
- Chargement du theme: ThemeManager.cs

Important: pour un rendu strictement identique, conserver les memes valeurs et les memes formules.

## 3) Palette et tokens visuels exacts

### 3.1 Couleurs principales
- Fond global ecrans: RGB(249, 249, 251), hex #F9F9FB
- Carte/fond blanc: RGB(255, 255, 255), hex #FFFFFF
- Texte principal: RGB(51, 51, 51), hex #333333
- Lignes de grille: RGB(226, 232, 240), hex #E2E8F0

### 3.2 Couleurs boutons
- Primaire: RGB(74, 144, 226), hex #4A90E2
- Secondaire: RGB(208, 225, 249), hex #D0E1F9
- Danger: RGB(200, 60, 60), hex #C83C3C
- Neutre: RGB(160, 174, 192), hex #A0AEC0
- Texte bouton sur fond fonce: #FFFFFF

### 3.3 Couleurs joueurs (points/canons/nom score)
- Joueur 1: RGB(224, 108, 117), hex #E06C75
- Joueur 2: RGB(74, 144, 226), hex #4A90E2

### 3.4 Couleurs overlays, bordures, ombres
- Bordure carte menu: RGB(228, 235, 244), hex #E4EBF4, epaisseur 1.2
- Bordure panel actions partie: RGB(216, 228, 242), hex #D8E4F2, epaisseur 1
- Ombre carte ecran (menu/config/chargement): alpha 32 noir
- Ombre carte grille: alpha 28 noir
- Ombre HUD: alpha 22 noir
- Ombre score card: alpha 24 noir
- Fond HUD: RGB(244, 249, 255), hex #F4F9FF
- Bordure HUD: RGB(220, 231, 243), hex #DCE7F3
- Fond score card: RGB(246, 250, 255), hex #F6FAFF
- Bordure score card: RGB(220, 230, 242), hex #DCE6F2

## 4) Typographie
Police: police par defaut WinForms de la fenetre (baseFont), declinaisons en Bold/Regular.

### 4.1 Tailles theme
- Titre principal: 22f (menu utilise +3f => 25f en Bold)
- Titre secondaire: 18f (config/chargement utilisent +2f => 20f en Bold)
- Bouton grand: 12f
- Bouton moyen: 11f
- Bouton petit: 10f
- Label: 12f
- ListBox: 10f
- Score: 19f Bold
- HUD info: 11f Bold
- HUD titre: 11.8f Bold (HudTaillePolice + 0.8f)
- Canon Y: 9f Bold

### 4.2 Texte exact affiche
- Menu: "JEU DE POINT"
- Sous titre menu: "Edition competitive"
- Configuration: "NOUVELLE PARTIE"
- Chargement: "CHARGER UNE PARTIE"
- HUD titre: "Guide express"
- HUD ligne active: "Actif: <nom joueur>"
- HUD ligne 1: "Fleches Haut/Bas: deplace le canon"
- HUD ligne 2: "CTRL + 1 a 9: declenche un tir module"

## 5) Rendu des boutons (style + etats)
Tous les boutons sont crees avec FlatStyle.Flat.

### 5.1 Regles communes
- BorderSize: 1
- BorderColor: RGB(214, 224, 236)
- Radius applique via Region: Theme.RayonBordureBouton + 2 => 8 px
- Curseur: main (hand)
- Texte centre

### 5.2 Couleur texte auto selon luminance
- Si fond clair (luminance >= 165): texte #333333
- Sinon: texte #FFFFFF

### 5.3 Interaction hover/press
- MouseEnter: eclaircir fond de +10 sur R,G,B (clamp 255)
- MouseLeave: revenir a la couleur base
- MouseDown: assombrir fond de -8 sur R,G,B (clamp 0)
- MouseUp: eclaircir de +10

## 6) Ecrans hors partie

### 6.1 Fond de chaque ecran (Menu, Config, Chargement)
Chaque panel ecran est Dock.Fill et dessine:
1. Un gradient lineaire angle 120 degres, de Color.FromArgb(248, fondBase) vers blanc
2. Halo 1: ellipse couleur primaire alpha 28, rect (right-260, -120, 340, 240)
3. Halo 2: ellipse couleur secondaire alpha 22, rect (-120, bottom-220, 320, 230)

### 6.2 Cartes centrales
- AutoSize true, GrowAndShrink
- Padding interne:
  - Menu: 42
  - Configuration: 44
  - Chargement: 36
- Radius: 18
- Ombre: rectangle decale (5,5) avec alpha 32 noir
- Bordure: #E4EBF4 epaisseur 1.2
- Min size:
  - Menu: 470 x 360
  - Configuration: 600 x 390
  - Chargement: 700 x 470

### 6.3 Positionnement cartes centrales
Au resize:
- Menu: centre avec offsetY = -8
- Configuration: centre avec offsetY = +8
- Chargement: centre avec offsetY = +8
Formule:
- Left = (panelWidth - carteWidth) / 2
- Top = ((panelHeight - carteHeight) / 2) + offsetY

### 6.4 Menu principal
- Bouton "NOUVELLE PARTIE": 340 x 56, marge basse 14
- Bouton "CHARGER UNE PARTIE": 340 x 48

### 6.5 Configuration
- NumericUpDown:
  - Min 5, Max 30, Defaut 10
  - Width 220, Height 38
  - Texte centre
  - Border FixedSingle
  - Fond blanc, texte #333333
- Bouton "DEMARRER": 220 x 52

### 6.6 Chargement
- ListBox: 600 x 260, BorderStyle.None, fond blanc
- Boutons:
  - "OUVRIR": 200 x 44 (marge droite 12)
  - "SUPPRIMER": 170 x 44

## 7) Ecran partie - geometrie globale
Geometrie calculee par GrilleJeu.TryGetGeometrie:
- usableWidth = clientWidth - 2 * padding
- usableHeight = clientHeight - 2 * padding
- gridSize = max(100, min(usableWidth, usableHeight))
- startX = (clientWidth - gridSize) / 2
- startY = (clientHeight - gridSize) / 2
- step = gridSize / (NombreLignes - 1)
- padding utilise: Theme.PaddingAutourGrille = 82

## 8) Ecran partie - ordre de rendu (obligatoire)
Dans OnPaint, ordre exact:
1. Terrain
2. Canons
3. Animation tir
4. Scores
5. HUD

Toute inversion peut changer l apparence finale (superposition differente).

## 9) Terrain et grille

### 9.1 Carte de la grille
- cardRect = (startX-14, startY-14, gridSize+28, gridSize+28)
- Radius 24
- Ombre: meme rect avec decalage (+6, +8), alpha 28 noir
- Fond carte: blanc
- Bordure carte: RGB(224,233,244), epaisseur 1.4

### 9.2 Fond interne grille
- gridRect = (startX, startY, gridSize, gridSize)
- Radius 10
- Fond: #F9F9FB

### 9.3 Lignes grille
- Couleur: alpha 210 de #E2E8F0
- Epaisseur: 1
- Style: DashStyle.Solid
- Tracage horizontal + vertical pour i de 0 a NombreLignes-1

### 9.4 Points poses
- Rayon = max(4, step * 0.15)
- Centre point: (startX + col*step, startY + row*step)
- Couleur: couleur du joueur

### 9.5 Lignes d alignement
- Epaisseur: 4.5
- Couleur: couleur de la ligne

## 10) Canons

### 10.1 Forme
- Rectangle canon recupere via Canon.ObtenirRectangle(...)
- Radius: 9
- Fond canon: couleur joueur avec alpha Theme.CanonOpaciteFond (55)
- Bordure canon: epaisseur Theme.CanonEpaisseurBordure (2)

### 10.2 Indicateur Y
- Ligne horizontale epaisseur Theme.CanonEpaisseurIndicateur (3)
- Cercle indicateur: diametre 12, centre decale a -10 (gauche) ou +10 (droite) du canon
- Label "Y: <valeur>":
  - A gauche du canon gauche avec decalage 18
  - A droite du canon droit avec decalage 18

### 10.3 Dimensions theme canon
- Largeur canon: 22
- Espacement canon par rapport grille: 14

## 11) Animation de tir
- Actif seulement si animation.Active = true
- Ligne pointillee epaisseur 1.8, DashStyle.Dot
- Projectile: cercle 10x10
- Origine X:
  - canon gauche: startX - CanonEspacement
  - canon droit: startX + gridSize + CanonEspacement
- Cible X: startX + cibleCol * step
- Position projectile:
  - x = xOrigine + (xCible - xOrigine) * progression
  - y = startY + cibleRow * step

## 12) Bloc score (a droite)

### 12.1 Contenu
Affichage vertical par joueur, une ligne par joueur:
- "Joueur N" en couleur du joueur
- ": score" en #333333

### 12.2 Mesures et dimensions
- Font: 19f Bold
- ligneH = MeasureString("Ag").Height
- largeurTexteMax = max(MeasureString("Nom : Score") de chaque joueur)
- chipW = largeurTexteMax + 34
- chipH = joueurs*ligneH + (joueurs-1)*8 + 24

### 12.3 Position exacte
- chipY = HudMargeHaut (20)
- chipX nominal = startX + gridSize + CanonEspacement + CanonLargeur + 48
- Clamp horizontal (anti sortie ecran):
  - chipX = min(chipX_nominal, visibleWidth - chipW - 8)

### 12.4 Style visuel
- Radius: 16
- Ombre: decalage (+2,+4), alpha 24 noir
- Fond: #F6FAFF
- Bordure: #DCE6F2, epaisseur 1
- Padding texte interne:
  - X = chipX + 16
  - Y = chipY + 12
- Espacement vertical entre lignes: +8

## 13) Bloc HUD (a gauche haut)

### 13.1 Position
- x = HudMargeGauche = 20
- y = HudMargeHaut = 20

### 13.2 Calcul dimensions
- titreH = MeasureString("Ag", fontTitre).Height
- ligneH = MeasureString("Ag", fontInfo).Height
- largeurTexteMax = max(
  largeur("Guide express"),
  largeur("Actif: <joueur>"),
  largeur(ligne info 1),
  largeur(ligne info 2)
)
- panelW = largeurTexteMax + 2*HudPaddingHorizontal (16)
- panelH = 2*HudPaddingVertical (10) + titreH + 6 + 3*ligneH + 2*HudEspacementBlocs (10)

### 13.3 Style
- Radius: 14
- Ombre: decalage (+3,+6), alpha 22 noir
- Fond: #F4F9FF
- Bordure: #DCE7F3, epaisseur 1
- Titre couleur: RGB(80,95,118)
- Bullet joueur actif: cercle 8x8, y offset +4

## 14) Bloc boutons en partie (bas gauche)

### 14.1 Container
- Type: FlowLayoutPanel
- AutoSize true
- FlowDirection: TopDown
- WrapContents false
- Padding interne: 10
- Fond: Color.FromArgb(232, 248, 250, 255)
- Radius: 14
- Bordure: #D8E4F2, epaisseur 1

### 14.2 Boutons dans l ordre
1. CHARGER (190x40, secondaire)
2. MENU PRINCIPAL (190x40, neutre)
3. NOUVELLE PARTIE (190x40, primaire)

Marge verticale entre bouton 1 et 2, puis 2 et 3: Theme.EspacementBoutonsPartie = 10.

### 14.3 Position exacte sur fenetre
Au resize et changement ecran:
- Left = Theme.HudMargeGauche (20)
- Top = parent.ClientSize.Height - panelActions.Height - Theme.MargeBoutonHautDroite (18)

Resultat: bloc fixe en bas a gauche avec marge inferieure 18.

## 15) Boutons top-right hors partie

### 15.1 Ecran configuration
Panel horizontal en haut a droite:
- Left = panelConfig.Width - panelBoutons.Width - 18
- Top = 18
- Boutons:
  - CHARGER (190x40)
  - MENU PRINCIPAL (150x38)

### 15.2 Ecran chargement
- Bouton MENU PRINCIPAL (150x38)
- Position top-right avec la meme formule (marge 18)

## 16) Responsive et contraintes
- Les cartes centrales restent centrees.
- La grille reste carree (taille = min(largeur utile, hauteur utile)).
- Le score est pousse a droite puis clamp pour rester visible.
- Le panel boutons partie reste ancre en bas gauche.
- Le HUD reste ancre en haut gauche.

## 17) Checklist de reproduction stricte
1. Creer les tokens de ThemeDefaut avec les memes valeurs.
2. Reproduire le style des boutons (flat, radius 8, hover +10, press -8).
3. Reproduire les cartes centrales (padding, ombre, radius, border).
4. Reproduire le fond gradient + 2 halos de chaque ecran hors partie.
5. Reproduire la geometrie de grille (padding 82, step formule exacte).
6. Reproduire le dessin terrain/carte grille et style des lignes.
7. Reproduire canons (forme, opacite, indicateur Y, label Y).
8. Reproduire HUD avec textes exacts et formule panelW/panelH.
9. Reproduire score card a droite avec formule chipX + clamp.
10. Reproduire panel actions partie en bas gauche avec ancrage exact.
11. Verifier l ordre de rendu OnPaint (Terrain, Canons, Animation, Scores, HUD).

## 18) Critere d acceptation visuelle
Le design est considere identique si:
- Toutes les couleurs (RGB/alpha) correspondent.
- Toutes les tailles (px/f) correspondent.
- Les memes rayons et ombres sont visibles.
- Les blocs HUD, score et boutons sont places aux memes ancrages.
- Le rendu reste coherent au resize, sans chevauchement majeur.

## 19) Notes d implementation
- ThemeManager charge ThemeLocal si present; sinon ThemeDefaut.
- Pour une reproduction stable dans un autre projet, copier ce systeme de theme et conserver les memes valeurs numeriques.
- Ne pas modifier la logique de jeu pour reproduire seulement le design.
