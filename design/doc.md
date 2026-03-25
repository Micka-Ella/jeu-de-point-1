# Documentation Technique - Nouvelle fonctionnalite: resurrection de point apres tir

## 1. Objectif de la fonctionnalite

Jusqu a present, un tir de canon ne faisait qu une chose:
- supprimer un point adverse non protege (si touche).

La nouvelle fonctionnalite ajoutee permet maintenant:
- de ramener a la vie un point de son propre joueur qui avait ete supprime auparavant,
- en tirant exactement sur la meme case.

Comportement attendu:
- si la case cible est vide et que le joueur possede un point recuperable sur cette case, le point revient,
- si un point adverse non protege est sur cette case, il est retire puis remplace par le point ressuscite,
- les points proteges par une ligne ne sont pas supprimables, donc non recuperables,
- la logique de tour et de tir reste intacte.

## 2. Fichier principal modifie

- Form1.cs

La logique a ete implementee uniquement dans ce fichier pour eviter d impacter les autres couches.

## 3. Changement 1 - Nouveau stockage des points recuperables

### Avant (Form1.cs)

```csharp
private AnimationTir animationTir = null!;
```

### Apres (Form1.cs)

```csharp
private AnimationTir animationTir = null!;
private readonly Dictionary<int, Dictionary<(int Col, int Row), int>> pointsRecuperablesParJoueur = new();
```

### Pourquoi ce changement

Il fallait memoriser, pour chaque joueur, les cases de ses points qui ont ete supprimes par tir.

Structure choisie:
- cle niveau 1: index joueur (0 pour J1, 1 pour J2),
- cle niveau 2: position (col,row),
- valeur: compteur (combien de points recuperables existent sur cette case).

Le compteur permet de gerer proprement les cas repetes sur une meme case.

## 4. Changement 2 - Initialisation de la structure au demarrage/restart

### Avant (fonction InitialiserJoueurs, Form1.cs)

```csharp
private void InitialiserJoueurs()
{
	joueurs =
	[
		new Joueur("Joueur 1", Color.FromArgb(224, 108, 117)),
		new Joueur("Joueur 2", Color.FromArgb(74, 144, 226))
	];

	canons =
	[
		new Canon(Color.FromArgb(224, 108, 117), estGauche: true),
		new Canon(Color.FromArgb(74, 144, 226), estGauche: false)
	];

	indexJoueurCourant = 0;
}
```

### Apres (fonction InitialiserJoueurs, Form1.cs)

```csharp
private void InitialiserJoueurs()
{
	joueurs =
	[
		new Joueur("Joueur 1", Color.FromArgb(224, 108, 117)),
		new Joueur("Joueur 2", Color.FromArgb(74, 144, 226))
	];

	canons =
	[
		new Canon(Color.FromArgb(224, 108, 117), estGauche: true),
		new Canon(Color.FromArgb(74, 144, 226), estGauche: false)
	];

	pointsRecuperablesParJoueur.Clear();
	for (int i = 0; i < joueurs.Length; i++)
	{
		pointsRecuperablesParJoueur[i] = new Dictionary<(int Col, int Row), int>();
	}

	indexJoueurCourant = 0;
}
```

### Pourquoi ce changement

Lors d une nouvelle partie (ou reinitialisation via chargement), il faut repartir d un etat propre pour les points recuperables.

Sans cette etape, des donnees d une ancienne partie pourraient polluer la nouvelle.

## 5. Changement 3 - Factorisation de la pose de point

### Avant (dans OnMouseClick, Form1.cs)

```csharp
var joueur = JoueurCourant;
grille.PoserPoint(intersection.Col, intersection.Row, joueur);

if (grille.TryTrouverAlignementCinq(intersection, joueur, out var ligne))
{
	if (grille.AjouterLigneAlignementSiNouvelle(ligne))
	{
		joueur.AjouterPoint();
	}
}
```

### Apres (dans OnMouseClick, Form1.cs)

```csharp
var joueur = JoueurCourant;
PoserPointEtEvaluerAlignement(intersection, joueur);
```

### Nouvelle fonction ajoutee (Form1.cs)

```csharp
private void PoserPointEtEvaluerAlignement((int Col, int Row) position, Joueur joueur)
{
	grille.PoserPoint(position.Col, position.Row, joueur);

	if (grille.TryTrouverAlignementCinq(position, joueur, out var ligne))
	{
		if (grille.AjouterLigneAlignementSiNouvelle(ligne))
		{
			joueur.AjouterPoint();
		}
	}
}
```

### Pourquoi ce changement

Cette logique etait deja correcte, mais dupliquee implicitement:
- pose manuelle (clic),
- future resurrection (tir).

La factoriser evite les divergences et garantit que:
- clic et resurrection appliquent exactement la meme regle d alignement et de score.

## 6. Changement 4 - Evolution majeure de ExecuterTir

### Avant (fonction ExecuterTir, Form1.cs)

```csharp
private void ExecuterTir(int puissance)
{
	var canon = CanonCourant;
	int cibleCol = canon.CalculerColonneImpact(puissance, grille.NombreLignes);
	int cibleRow = canon.PositionY;
	var cible = (Col: cibleCol, Row: cibleRow);

	animationTir.Demarrer(indexJoueurCourant, cibleCol, cibleRow);

	if (grille.PointsPoses.TryGetValue(cible, out var joueurTouche))
	{
		var tireur = JoueurCourant;
		bool pointAdverse = !ReferenceEquals(joueurTouche, tireur);

		if (pointAdverse && !grille.PointEstProtege(cible, joueurTouche))
		{
			grille.RetirerPoint(cible.Col, cible.Row);
		}
	}

	SauvegarderAction("Tir", new Dictionary<string, object?>
	{
		["Puissance"] = puissance,
		["ColonneImpact"] = cibleCol,
		["LigneImpact"] = cibleRow
	});

	PasserAuJoueurSuivant();
	Invalidate();
}
```

### Apres (fonction ExecuterTir, Form1.cs)

```csharp
private void ExecuterTir(int puissance)
{
	var canon = CanonCourant;
	var tireur = JoueurCourant;
	int cibleCol = canon.CalculerColonneImpact(puissance, grille.NombreLignes);
	int cibleRow = canon.PositionY;
	var cible = (Col: cibleCol, Row: cibleRow);

	animationTir.Demarrer(indexJoueurCourant, cibleCol, cibleRow);

	bool pointAdverseRetire = false;
	bool pointRestaure = false;

	if (grille.PointsPoses.TryGetValue(cible, out var joueurTouche))
	{
		bool pointAdverse = !ReferenceEquals(joueurTouche, tireur);

		if (pointAdverse && !grille.PointEstProtege(cible, joueurTouche))
		{
			grille.RetirerPoint(cible.Col, cible.Row);
			pointAdverseRetire = true;

			int indexJoueurTouche = Array.FindIndex(joueurs, j => ReferenceEquals(j, joueurTouche));
			if (indexJoueurTouche >= 0)
			{
				EnregistrerPointSupprime(indexJoueurTouche, cible);
			}
		}
	}

	// Un point supprime precedemment peut etre ramene a la vie en tirant sa case.
	if (!grille.PointsPoses.ContainsKey(cible) && ConsommerPointRecuperable(indexJoueurCourant, cible))
	{
		PoserPointEtEvaluerAlignement(cible, tireur);
		pointRestaure = true;
	}

	SauvegarderAction("Tir", new Dictionary<string, object?>
	{
		["Puissance"] = puissance,
		["ColonneImpact"] = cibleCol,
		["LigneImpact"] = cibleRow,
		["PointAdverseRetire"] = pointAdverseRetire,
		["PointRestaure"] = pointRestaure
	});

	PasserAuJoueurSuivant();
	Invalidate();
}
```

### Pourquoi ces changements

1) Memoriser les suppressions
- quand un point adverse est retire, on enregistre la case pour le joueur touche,
- c est la base necessaire pour autoriser sa resurrection future.

2) Resurrection conditionnelle
- apres gestion du tir, si la case est vide ET qu un point recuperable existe pour le tireur,
- alors on restaure ce point sur la meme case.

3) Remplacement d un point adverse
- si le tir touche un point adverse non protege sur cette case,
- il est retire d abord, puis la resurrection peut poser le point du tireur,
- cela realise exactement le comportement "remplacer l adverse par mon point".

4) Respect de la contrainte des lignes
- un point protege n est pas retire (regle deja existante),
- donc jamais enregistre comme recuperable,
- donc jamais ressuscitable.

5) Tracabilite
- deux indicateurs ont ete ajoutes dans la sauvegarde d action:
  - PointAdverseRetire
  - PointRestaure
- utile pour debug / audit des actions.

## 7. Changement 5 - Nouvelles fonctions utilitaires ajoutees

### 7.1 EnregistrerPointSupprime

```csharp
private void EnregistrerPointSupprime(int joueurIndex, (int Col, int Row) position)
{
	if (!pointsRecuperablesParJoueur.TryGetValue(joueurIndex, out var pointsJoueur))
	{
		pointsJoueur = new Dictionary<(int Col, int Row), int>();
		pointsRecuperablesParJoueur[joueurIndex] = pointsJoueur;
	}

	if (!pointsJoueur.TryGetValue(position, out int compteur))
	{
		pointsJoueur[position] = 1;
		return;
	}

	pointsJoueur[position] = compteur + 1;
}
```

Pourquoi:
- centraliser l ecriture dans le stock de points recuperables,
- gerer proprement l increment du compteur.

### 7.2 ConsommerPointRecuperable

```csharp
private bool ConsommerPointRecuperable(int joueurIndex, (int Col, int Row) position)
{
	if (!pointsRecuperablesParJoueur.TryGetValue(joueurIndex, out var pointsJoueur))
	{
		return false;
	}

	if (!pointsJoueur.TryGetValue(position, out int compteur) || compteur <= 0)
	{
		return false;
	}

	if (compteur == 1)
	{
		pointsJoueur.Remove(position);
	}
	else
	{
		pointsJoueur[position] = compteur - 1;
	}

	return true;
}
```

Pourquoi:
- consommer un "droit a resurrection" une seule fois,
- eviter les resurrections infinies sur la meme suppression.

## 8. Logique finale pas a pas d un tir

1. Calcul de la case cible selon puissance et hauteur du canon.
2. Si la case contient un point adverse non protege:
   - suppression du point,
   - enregistrement de cette case comme recuperable pour le joueur touche.
3. Si la case est libre apres tir et que le tireur a un point recuperable sur cette case:
   - resurrection du point du tireur,
   - verification d alignement (score possible).
4. Sauvegarde de l action et passage du tour.

## 9. Ce qui n a pas ete touche

- Regles de deplacement canon.
- Regles de clic pour poser un point.
- Regles de protection de points par lignes.
- Logique de tour (PasserAuJoueurSuivant).
- Rendering/UI.

## 10. Limitation actuelle (connue)

Le stock pointsRecuperablesParJoueur est en memoire uniquement:
- il est valide pendant la partie courante,
- il n est pas encore serialize dans la base.

Donc apres fermeture/rechargement, l historique des points recuperables n est pas restaure.

Si besoin, prochaine etape possible:
- ajouter ce stock dans l etat sauvegarde JSON pour rendre la fonctionnalite persistante.






