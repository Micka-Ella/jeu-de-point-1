namespace jeu_de_point
{
    /// <summary>
    /// Theme par defaut de l'application.
    /// Ce fichier est versionne dans git et contient les valeurs par defaut.
    /// </summary>
    public class ThemeDefaut : ITheme
    {
        // Couleurs de fond
        public virtual Color CouleurFondMenuPrincipal => Color.FromArgb(249, 249, 251);
        public virtual Color CouleurFondConfiguration => Color.FromArgb(249, 249, 251);
        public virtual Color CouleurFondChargement => Color.FromArgb(249, 249, 251);
        public virtual Color CouleurFondCarte => Color.White;
        public virtual Color CouleurTextePrincipal => Color.FromArgb(51, 51, 51);
        public virtual Color CouleurLignesGrille => Color.FromArgb(226, 232, 240);

        // Couleurs des boutons
        public virtual Color CouleurBoutonPrimaire => Color.FromArgb(74, 144, 226);
        public virtual Color CouleurBoutonSecondaire => Color.FromArgb(208, 225, 249);
        public virtual Color CouleurBoutonSucces => Color.FromArgb(74, 144, 226);
        public virtual Color CouleurBoutonDanger => Color.FromArgb(200, 60, 60);
        public virtual Color CouleurBoutonNeutre => Color.FromArgb(160, 174, 192);
        public virtual Color CouleurTexteBouton => Color.White;

        // Couleurs des textes
        public virtual Color CouleurTitrePrincipal => Color.FromArgb(51, 51, 51);
        public virtual Color CouleurTitreSecondaire => Color.FromArgb(51, 51, 51);
        public virtual Color CouleurTexteLabel => Color.FromArgb(51, 51, 51);

        // Tailles de police
        public virtual float TaillePoliceTitrePrincipal => 22f;
        public virtual float TaillePoliceTitreSecondaire => 18f;
        public virtual float TaillePoliceBoutonGrand => 12f;
        public virtual float TaillePoliceBoutonMoyen => 11f;
        public virtual float TaillePoliceBoutonPetit => 10f;
        public virtual float TaillePoliceLabel => 12f;
        public virtual float TaillePoliceListBox => 10f;

        // Padding et marges
        public virtual int PaddingCarte => 34;
        public virtual int PaddingCarteChargement => 30;
        public virtual int MargeEntreBoutons => 16;
        public virtual int MargeBoutonHautDroite => 18;
        public virtual int MargeBoutonHaut => 18;
        public virtual int EspacementBoutonsPartie => 10;

        // Tailles des boutons
        public virtual Size TailleBoutonMenu => new(0, 54);
        public virtual Size TailleBoutonRetour => new(150, 38);
        public virtual Size TailleBoutonValider => new(170, 48);
        public virtual Size TailleBoutonOuvrir => new(280, 44);
        public virtual Size TailleBoutonSupprimer => new(200, 38);
        public virtual Size TailleBoutonPartie => new(190, 40);
        public virtual Size TailleBoutonChargerPartie => new(190, 40);

        // Tailles des composants
        public virtual int LargeurInputGridLines => 170;
        public virtual Size TailleListeParties => new(560, 260);

        // Bordures
        public virtual int EpaisseurBordureBouton => 1;
        public virtual BorderStyle StyleBordureCarte => BorderStyle.None;
        public virtual int RayonBordureBouton => 6;

        // Disposition
        public virtual bool CentrerBoutonsMenu => true;
        public virtual int LargeurSupplementaireBoutonMenu => 90;

        // Position des boutons en jeu (en bas a droite par defaut)
        public virtual bool BoutonsPartieEnBas => false;
        public virtual FlowDirection DirectionBoutonsPartie => FlowDirection.TopDown;

        // HUD (informations en jeu)
        public virtual int HudMargeGauche => 20;
        public virtual int HudMargeHaut => 20;
        public virtual int HudEspacementBlocs => 10;
        public virtual float HudTaillePolice => 11f;
        public virtual int HudPaddingHorizontal => 16;
        public virtual int HudPaddingVertical => 10;
        public virtual float HudEpaisseurBordure => 1.6f;
        public virtual Color[] HudCouleursFond => [Color.White, Color.White, Color.White];
        public virtual Color[] HudCouleursBordure => [
            Color.FromArgb(226, 232, 240),
            Color.FromArgb(226, 232, 240),
            Color.FromArgb(226, 232, 240)
        ];

        // Scores
        public virtual float ScoreTaillePolice => 19f;
        public virtual int ScoreEspacementJoueurs => 30;

        // Canon
        public virtual float CanonTaillePoliceY => 9f;
        public virtual int CanonLargeur => 22;
        public virtual int CanonEspacement => 14;
        public virtual float CanonEpaisseurIndicateur => 3f;
        public virtual float CanonEpaisseurBordure => 2f;
        public virtual int CanonOpaciteFond => 55;

        // Grille de jeu
        public virtual int PaddingAutourGrille => 82;
    }

    public interface ITheme
    {
        // Couleurs de fond
        Color CouleurFondMenuPrincipal { get; }
        Color CouleurFondConfiguration { get; }
        Color CouleurFondChargement { get; }
        Color CouleurFondCarte { get; }
        Color CouleurTextePrincipal { get; }
        Color CouleurLignesGrille { get; }

        // Couleurs des boutons
        Color CouleurBoutonPrimaire { get; }
        Color CouleurBoutonSecondaire { get; }
        Color CouleurBoutonSucces { get; }
        Color CouleurBoutonDanger { get; }
        Color CouleurBoutonNeutre { get; }
        Color CouleurTexteBouton { get; }

        // Couleurs des textes
        Color CouleurTitrePrincipal { get; }
        Color CouleurTitreSecondaire { get; }
        Color CouleurTexteLabel { get; }

        // Tailles de police
        float TaillePoliceTitrePrincipal { get; }
        float TaillePoliceTitreSecondaire { get; }
        float TaillePoliceBoutonGrand { get; }
        float TaillePoliceBoutonMoyen { get; }
        float TaillePoliceBoutonPetit { get; }
        float TaillePoliceLabel { get; }
        float TaillePoliceListBox { get; }

        // Padding et marges
        int PaddingCarte { get; }
        int PaddingCarteChargement { get; }
        int MargeEntreBoutons { get; }
        int MargeBoutonHautDroite { get; }
        int MargeBoutonHaut { get; }
        int EspacementBoutonsPartie { get; }

        // Tailles des boutons
        Size TailleBoutonMenu { get; }
        Size TailleBoutonRetour { get; }
        Size TailleBoutonValider { get; }
        Size TailleBoutonOuvrir { get; }
        Size TailleBoutonSupprimer { get; }
        Size TailleBoutonPartie { get; }
        Size TailleBoutonChargerPartie { get; }

        // Tailles des composants
        int LargeurInputGridLines { get; }
        Size TailleListeParties { get; }

        // Bordures
        int EpaisseurBordureBouton { get; }
        BorderStyle StyleBordureCarte { get; }
        int RayonBordureBouton { get; }

        // Disposition
        bool CentrerBoutonsMenu { get; }
        int LargeurSupplementaireBoutonMenu { get; }

        // Position des boutons en jeu
        bool BoutonsPartieEnBas { get; }
        FlowDirection DirectionBoutonsPartie { get; }

        // HUD
        int HudMargeGauche { get; }
        int HudMargeHaut { get; }
        int HudEspacementBlocs { get; }
        float HudTaillePolice { get; }
        int HudPaddingHorizontal { get; }
        int HudPaddingVertical { get; }
        float HudEpaisseurBordure { get; }
        Color[] HudCouleursFond { get; }
        Color[] HudCouleursBordure { get; }

        // Scores
        float ScoreTaillePolice { get; }
        int ScoreEspacementJoueurs { get; }

        // Canon
        float CanonTaillePoliceY { get; }
        int CanonLargeur { get; }
        int CanonEspacement { get; }
        float CanonEpaisseurIndicateur { get; }
        float CanonEpaisseurBordure { get; }
        int CanonOpaciteFond { get; }

        // Grille de jeu
        int PaddingAutourGrille { get; }
    }
}
