using System.Drawing.Drawing2D;

namespace jeu_de_point
{
    public enum EtatEcran
    {
        MenuPrincipal,
        ConfigurationNouvellePartie,
        ChargementPartie,
        Partie
    }

    public class MenuUI
    {
        private readonly Form parent;
        private readonly Font baseFont;
        private ITheme Theme => ThemeManager.Theme;

        private Label titreMenu = null!;
        private Label sousTitreMenu = null!;
        private Label titreConfiguration = null!;
        private Label titreChargement = null!;

        public Panel PanelMenu { get; private set; } = null!;
        public Panel PanelConfiguration { get; private set; } = null!;
        public Panel PanelChargement { get; private set; } = null!;
        public Panel CarteMenu { get; private set; } = null!;
        public Panel CarteConfiguration { get; private set; } = null!;
        public Panel CarteChargement { get; private set; } = null!;
        public FlowLayoutPanel PanelActionsPartie { get; private set; } = null!;
        public FlowLayoutPanel PanelBoutonsConfiguration { get; private set; } = null!;

        public Button BoutonNouvellePartie { get; private set; } = null!;
        public Button BoutonChargerPartie { get; private set; } = null!;
        public Button BoutonRetourMenuConfiguration { get; private set; } = null!;
        public Button BoutonChargerPartieConfiguration { get; private set; } = null!;
        public Button BoutonRetourMenuChargement { get; private set; } = null!;
        public NumericUpDown InputGridLines { get; private set; } = null!;
        public Button BoutonDemarrerPartie { get; private set; } = null!;
        public Button BoutonMenuPrincipalPartie { get; private set; } = null!;
        public Button BoutonNouvellePartiePartie { get; private set; } = null!;
        public Button BoutonChargerPartiePartie { get; private set; } = null!;
        public ListBox ListeParties { get; private set; } = null!;
        public Button BoutonOuvrirPartie { get; private set; } = null!;
        public Button BoutonSupprimerPartie { get; private set; } = null!;

        public event Action? OnNouvellePartieClick;
        public event Action? OnChargerPartieClick;
        public event Action? OnMenuPrincipalClick;
        public event Action<int>? OnDemarrerPartieClick;
        public event Action? OnOuvrirPartieClick;
        public event Action? OnSupprimerPartieClick;

        public MenuUI(Form parent, Font baseFont)
        {
            this.parent = parent;
            this.baseFont = baseFont;
        }

        public void Initialiser()
        {
            CreerPanelMenu();
            CreerPanelConfiguration();
            CreerPanelChargement();
            CreerPanelActionsPartie();

            parent.Controls.Add(PanelMenu);
            parent.Controls.Add(PanelConfiguration);
            parent.Controls.Add(PanelChargement);
            parent.Controls.Add(PanelActionsPartie);

            parent.Resize += (_, _) =>
            {
                RecentrerLayout();
                PositionnerBoutonsHautDroite();
            };
        }

        private void CreerPanelMenu()
        {
            PanelMenu = CreerFondEcran(Theme.CouleurFondMenuPrincipal);

            titreMenu = new Label
            {
                AutoSize = true,
                Text = "JEU DE POINT",
                Font = new Font(baseFont.FontFamily, Theme.TaillePoliceTitrePrincipal + 3f, FontStyle.Bold),
                ForeColor = Theme.CouleurTitrePrincipal,
                Margin = new Padding(0, 0, 0, 6),
                TextAlign = ContentAlignment.MiddleCenter
            };

            sousTitreMenu = new Label
            {
                AutoSize = true,
                Text = "Edition competitive",
                Font = new Font(baseFont.FontFamily, Theme.TaillePoliceLabel - 1f, FontStyle.Regular),
                ForeColor = Color.FromArgb(120, Theme.CouleurTextePrincipal),
                Margin = new Padding(0, 0, 0, Theme.MargeEntreBoutons + 16),
                TextAlign = ContentAlignment.MiddleCenter
            };

            BoutonNouvellePartie = CreerBouton("NOUVELLE PARTIE", Theme.TaillePoliceBoutonGrand + 1f, Theme.CouleurBoutonPrimaire);
            BoutonNouvellePartie.Size = new Size(340, 56);
            BoutonNouvellePartie.Margin = new Padding(0, 0, 0, 14);
            BoutonNouvellePartie.Click += (_, _) => OnNouvellePartieClick?.Invoke();

            BoutonChargerPartie = CreerBouton("CHARGER UNE PARTIE", Theme.TaillePoliceBoutonGrand, Theme.CouleurBoutonSecondaire);
            BoutonChargerPartie.Size = new Size(340, 48);
            BoutonChargerPartie.Margin = new Padding(0, 0, 0, 0);
            BoutonChargerPartie.Click += (_, _) => OnChargerPartieClick?.Invoke();

            CarteMenu = CreerCarte(42);
            CarteMenu.MinimumSize = new Size(470, 360);

            var layout = CreerLayout(4);
            AjouterControleCentre(layout, titreMenu, 0);
            AjouterControleCentre(layout, sousTitreMenu, 1);
            AjouterControleCentre(layout, BoutonNouvellePartie, 2);
            AjouterControleCentre(layout, BoutonChargerPartie, 3);

            CarteMenu.Controls.Add(layout);
            PanelMenu.Controls.Add(CarteMenu);
        }

        private void CreerPanelConfiguration()
        {
            PanelConfiguration = CreerFondEcran(Theme.CouleurFondConfiguration);
            PanelConfiguration.Visible = false;

            PanelBoutonsConfiguration = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            BoutonChargerPartieConfiguration = CreerBouton("CHARGER", Theme.TaillePoliceBoutonPetit, Theme.CouleurBoutonSecondaire);
            BoutonChargerPartieConfiguration.Size = Theme.TailleBoutonChargerPartie;
            BoutonChargerPartieConfiguration.Margin = new Padding(0, 0, Theme.EspacementBoutonsPartie, 0);
            BoutonChargerPartieConfiguration.Click += (_, _) => OnChargerPartieClick?.Invoke();

            BoutonRetourMenuConfiguration = CreerBouton("MENU PRINCIPAL", Theme.TaillePoliceBoutonPetit, Theme.CouleurBoutonNeutre);
            BoutonRetourMenuConfiguration.Size = Theme.TailleBoutonRetour;
            BoutonRetourMenuConfiguration.Click += (_, _) => OnMenuPrincipalClick?.Invoke();

            PanelBoutonsConfiguration.Controls.Add(BoutonChargerPartieConfiguration);
            PanelBoutonsConfiguration.Controls.Add(BoutonRetourMenuConfiguration);

            titreConfiguration = new Label
            {
                AutoSize = true,
                Text = "NOUVELLE PARTIE",
                Font = new Font(baseFont.FontFamily, Theme.TaillePoliceTitreSecondaire + 2f, FontStyle.Bold),
                ForeColor = Theme.CouleurTitreSecondaire,
                Margin = new Padding(0, 0, 0, 8),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var texteConfiguration = new Label
            {
                AutoSize = true,
                Text = "Choisis la taille de grille pour lancer une partie equilibree.",
                Font = new Font(baseFont.FontFamily, Theme.TaillePoliceLabel - 1f, FontStyle.Regular),
                ForeColor = Color.FromArgb(140, Theme.CouleurTextePrincipal),
                Margin = new Padding(0, 0, 0, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var labelGridLines = new Label
            {
                AutoSize = true,
                Text = "Nombre de lignes",
                Font = new Font(baseFont.FontFamily, Theme.TaillePoliceLabel, FontStyle.Bold),
                ForeColor = Theme.CouleurTexteLabel,
                Margin = new Padding(0, 0, 0, 8),
                TextAlign = ContentAlignment.MiddleCenter
            };

            InputGridLines = new NumericUpDown
            {
                Minimum = 5,
                Maximum = 30,
                Value = 10,
                Width = 220,
                Font = new Font(baseFont.FontFamily, Theme.TaillePoliceLabel + 2f, FontStyle.Bold),
                Margin = new Padding(0, 0, 0, 22),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Center,
                BackColor = Color.White,
                ForeColor = Theme.CouleurTextePrincipal,
                Height = 38
            };
            InputGridLines.Controls[0].BackColor = Color.White;

            BoutonDemarrerPartie = CreerBouton("DEMARRER", Theme.TaillePoliceBoutonGrand + 1f, Theme.CouleurBoutonPrimaire);
            BoutonDemarrerPartie.Size = new Size(220, 52);
            BoutonDemarrerPartie.Click += (_, _) => OnDemarrerPartieClick?.Invoke((int)InputGridLines.Value);

            CarteConfiguration = CreerCarte(44);
            CarteConfiguration.MinimumSize = new Size(600, 390);

            var layout = CreerLayout(5);
            AjouterControleCentre(layout, titreConfiguration, 0);
            AjouterControleCentre(layout, texteConfiguration, 1);
            AjouterControleCentre(layout, labelGridLines, 2);
            AjouterControleCentre(layout, InputGridLines, 3);
            AjouterControleCentre(layout, BoutonDemarrerPartie, 4);

            CarteConfiguration.Controls.Add(layout);
            PanelConfiguration.Controls.Add(PanelBoutonsConfiguration);
            PanelConfiguration.Controls.Add(CarteConfiguration);
        }

        private void CreerPanelChargement()
        {
            PanelChargement = CreerFondEcran(Theme.CouleurFondChargement);
            PanelChargement.Visible = false;

            BoutonRetourMenuChargement = CreerBouton("MENU PRINCIPAL", Theme.TaillePoliceBoutonPetit, Theme.CouleurBoutonNeutre);
            BoutonRetourMenuChargement.Size = Theme.TailleBoutonRetour;
            BoutonRetourMenuChargement.Click += (_, _) => OnMenuPrincipalClick?.Invoke();

            titreChargement = new Label
            {
                AutoSize = true,
                Text = "CHARGER UNE PARTIE",
                Font = new Font(baseFont.FontFamily, Theme.TaillePoliceTitreSecondaire + 2f, FontStyle.Bold),
                ForeColor = Theme.CouleurTitreSecondaire,
                Margin = new Padding(0, 0, 0, 6),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var sousTitreChargement = new Label
            {
                AutoSize = true,
                Text = "Double-clique sur une partie pour l'ouvrir rapidement.",
                Font = new Font(baseFont.FontFamily, Theme.TaillePoliceLabel - 1f, FontStyle.Regular),
                ForeColor = Color.FromArgb(140, Theme.CouleurTextePrincipal),
                Margin = new Padding(0, 0, 0, 16),
                TextAlign = ContentAlignment.MiddleCenter
            };

            ListeParties = new ListBox
            {
                Width = 600,
                Height = 260,
                Font = new Font(baseFont.FontFamily, Theme.TaillePoliceListBox + 1f, FontStyle.Regular),
                Margin = new Padding(0, 0, 0, 18),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                ForeColor = Theme.CouleurTextePrincipal,
                IntegralHeight = false
            };
            ListeParties.DoubleClick += (_, _) => OnOuvrirPartieClick?.Invoke();

            var panelBoutonsActions = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                Margin = new Padding(0),
                BackColor = Color.Transparent
            };

            BoutonOuvrirPartie = CreerBouton("OUVRIR", Theme.TaillePoliceBoutonMoyen, Theme.CouleurBoutonPrimaire);
            BoutonOuvrirPartie.Size = new Size(200, 44);
            BoutonOuvrirPartie.Margin = new Padding(0, 0, 12, 0);
            BoutonOuvrirPartie.Click += (_, _) => OnOuvrirPartieClick?.Invoke();

            BoutonSupprimerPartie = CreerBouton("SUPPRIMER", Theme.TaillePoliceBoutonPetit, Theme.CouleurBoutonDanger);
            BoutonSupprimerPartie.Size = new Size(170, 44);
            BoutonSupprimerPartie.Margin = new Padding(0);
            BoutonSupprimerPartie.Click += (_, _) => OnSupprimerPartieClick?.Invoke();

            panelBoutonsActions.Controls.Add(BoutonOuvrirPartie);
            panelBoutonsActions.Controls.Add(BoutonSupprimerPartie);

            CarteChargement = CreerCarte(36);
            CarteChargement.MinimumSize = new Size(700, 470);

            var layout = CreerLayout(4);
            AjouterControleCentre(layout, titreChargement, 0);
            AjouterControleCentre(layout, sousTitreChargement, 1);
            AjouterControleCentre(layout, ListeParties, 2);
            AjouterControleCentre(layout, panelBoutonsActions, 3);
            CarteChargement.Controls.Add(layout);

            PanelChargement.Controls.Add(BoutonRetourMenuChargement);
            PanelChargement.Controls.Add(CarteChargement);
        }

        private void CreerPanelActionsPartie()
        {
            PanelActionsPartie = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = Theme.DirectionBoutonsPartie,
                WrapContents = false,
                BackColor = Color.FromArgb(232, 248, 250, 255),
                Padding = new Padding(10),
                Visible = false
            };

            PanelActionsPartie.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, PanelActionsPartie.Width - 1, PanelActionsPartie.Height - 1);
                using var fond = new SolidBrush(Color.FromArgb(232, 248, 250, 255));
                using var bordure = new Pen(Color.FromArgb(216, 228, 242), 1f);
                using var chemin = CreerRectangleArrondi(rect, 14);
                e.Graphics.FillPath(fond, chemin);
                e.Graphics.DrawPath(bordure, chemin);
            };

            PanelActionsPartie.Resize += (_, _) => AppliquerCoinsArrondis(PanelActionsPartie, 14);
            AppliquerCoinsArrondis(PanelActionsPartie, 14);

            BoutonChargerPartiePartie = CreerBouton("CHARGER", Theme.TaillePoliceBoutonPetit, Theme.CouleurBoutonSecondaire);
            BoutonChargerPartiePartie.Size = Theme.TailleBoutonChargerPartie;
            BoutonChargerPartiePartie.Click += (_, _) => OnChargerPartieClick?.Invoke();

            BoutonMenuPrincipalPartie = CreerBouton("MENU PRINCIPAL", Theme.TaillePoliceBoutonPetit, Theme.CouleurBoutonNeutre);
            BoutonMenuPrincipalPartie.Size = Theme.TailleBoutonPartie;
            BoutonMenuPrincipalPartie.Click += (_, _) => OnMenuPrincipalClick?.Invoke();

            BoutonNouvellePartiePartie = CreerBouton("NOUVELLE PARTIE", Theme.TaillePoliceBoutonPetit, Theme.CouleurBoutonPrimaire);
            BoutonNouvellePartiePartie.Size = Theme.TailleBoutonPartie;
            BoutonNouvellePartiePartie.Click += (_, _) => OnNouvellePartieClick?.Invoke();

            bool estVertical = Theme.DirectionBoutonsPartie == FlowDirection.TopDown ||
                               Theme.DirectionBoutonsPartie == FlowDirection.BottomUp;

            if (estVertical)
            {
                if (Theme.DirectionBoutonsPartie == FlowDirection.TopDown)
                {
                    BoutonChargerPartiePartie.Margin = new Padding(0, 0, 0, Theme.EspacementBoutonsPartie);
                    BoutonMenuPrincipalPartie.Margin = new Padding(0, 0, 0, Theme.EspacementBoutonsPartie);
                    BoutonNouvellePartiePartie.Margin = new Padding(0, 0, 0, 0);
                }
                else
                {
                    BoutonChargerPartiePartie.Margin = new Padding(0, Theme.EspacementBoutonsPartie, 0, 0);
                    BoutonMenuPrincipalPartie.Margin = new Padding(0, Theme.EspacementBoutonsPartie, 0, 0);
                    BoutonNouvellePartiePartie.Margin = new Padding(0, 0, 0, 0);
                }
            }
            else
            {
                BoutonChargerPartiePartie.Margin = new Padding(0, 0, Theme.EspacementBoutonsPartie, 0);
                BoutonMenuPrincipalPartie.Margin = new Padding(0, 0, Theme.EspacementBoutonsPartie, 0);
                BoutonNouvellePartiePartie.Margin = new Padding(0, 0, 0, 0);
            }

            PanelActionsPartie.Controls.Add(BoutonChargerPartiePartie);
            PanelActionsPartie.Controls.Add(BoutonMenuPrincipalPartie);
            PanelActionsPartie.Controls.Add(BoutonNouvellePartiePartie);
        }

        private Panel CreerFondEcran(Color fondBase)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = fondBase
            };

            panel.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
                var rect = panel.ClientRectangle;
                if (rect.Width <= 0 || rect.Height <= 0)
                {
                    return;
                }

                using var brush = new LinearGradientBrush(rect,
                    Color.FromArgb(248, fondBase),
                    Color.White,
                    120f);
                e.Graphics.FillRectangle(brush, rect);

                using var halo1 = new SolidBrush(Color.FromArgb(28, Theme.CouleurBoutonPrimaire));
                using var halo2 = new SolidBrush(Color.FromArgb(22, Theme.CouleurBoutonSecondaire));
                e.Graphics.FillEllipse(halo1, rect.Right - 260, -120, 340, 240);
                e.Graphics.FillEllipse(halo2, -120, rect.Bottom - 220, 320, 230);
            };

            return panel;
        }

        private Button CreerBouton(string texte, float fontSize, Color couleurFond)
        {
            bool fondClair = EstCouleurClaire(couleurFond);
            var bouton = new Button
            {
                Text = texte,
                Font = new Font(baseFont.FontFamily, fontSize, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = couleurFond,
                ForeColor = fondClair ? Theme.CouleurTextePrincipal : Theme.CouleurTexteBouton,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                TextAlign = ContentAlignment.MiddleCenter
            };

            bouton.FlatAppearance.BorderSize = 1;
            bouton.FlatAppearance.BorderColor = Color.FromArgb(214, 224, 236);

            bouton.MouseEnter += (_, _) => bouton.BackColor = Eclaircir(couleurFond, 10);
            bouton.MouseLeave += (_, _) => bouton.BackColor = couleurFond;
            bouton.MouseDown += (_, _) => bouton.BackColor = Assombrir(couleurFond, 8);
            bouton.MouseUp += (_, _) => bouton.BackColor = Eclaircir(couleurFond, 10);

            bouton.Resize += (_, _) => AppliquerCoinsArrondis(bouton, Theme.RayonBordureBouton + 2);
            AppliquerCoinsArrondis(bouton, Theme.RayonBordureBouton + 2);
            return bouton;
        }

        private Panel CreerCarte(int padding)
        {
            var carte = new Panel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Theme.CouleurFondCarte,
                Padding = new Padding(padding),
                BorderStyle = Theme.StyleBordureCarte
            };

            carte.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var zone = new Rectangle(0, 0, carte.Width - 2, carte.Height - 2);
                var ombreRect = new Rectangle(5, 5, carte.Width - 12, carte.Height - 12);

                using var ombre = new SolidBrush(Color.FromArgb(32, 0, 0, 0));
                using var fond = new SolidBrush(Theme.CouleurFondCarte);
                using var bordure = new Pen(Color.FromArgb(228, 235, 244), 1.2f);
                using var cheminOmbre = CreerRectangleArrondi(ombreRect, 18);
                using var cheminFond = CreerRectangleArrondi(zone, 18);

                e.Graphics.FillPath(ombre, cheminOmbre);
                e.Graphics.FillPath(fond, cheminFond);
                e.Graphics.DrawPath(bordure, cheminFond);
            };

            carte.Resize += (_, _) => AppliquerCoinsArrondis(carte, 18);
            AppliquerCoinsArrondis(carte, 18);

            return carte;
        }

        private TableLayoutPanel CreerLayout(int rowCount)
        {
            var layout = new TableLayoutPanel
            {
                AutoSize = false,
                ColumnCount = 1,
                RowCount = rowCount,
                BackColor = Color.Transparent,
                Padding = new Padding(0),
                Margin = new Padding(0),
                Dock = DockStyle.Fill,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < rowCount; i++)
            {
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            return layout;
        }

        private void AjouterControleCentre(TableLayoutPanel layout, Control control, int row)
        {
            control.Anchor = AnchorStyles.None;
            layout.Controls.Add(control, 0, row);
        }

        private Color Eclaircir(Color couleur, int delta)
        {
            return Color.FromArgb(
                couleur.A,
                Math.Min(255, couleur.R + delta),
                Math.Min(255, couleur.G + delta),
                Math.Min(255, couleur.B + delta));
        }

        private Color Assombrir(Color couleur, int delta)
        {
            return Color.FromArgb(
                couleur.A,
                Math.Max(0, couleur.R - delta),
                Math.Max(0, couleur.G - delta),
                Math.Max(0, couleur.B - delta));
        }

        private bool EstCouleurClaire(Color couleur)
        {
            int luminance = (int)((0.299 * couleur.R) + (0.587 * couleur.G) + (0.114 * couleur.B));
            return luminance >= 165;
        }

        private void AppliquerCoinsArrondis(Control control, int rayon)
        {
            if (control.Width <= 0 || control.Height <= 0)
            {
                return;
            }

            using var chemin = CreerRectangleArrondi(new Rectangle(0, 0, control.Width, control.Height), rayon);
            control.Region?.Dispose();
            control.Region = new Region(chemin);
        }

        private GraphicsPath CreerRectangleArrondi(Rectangle rect, int rayon)
        {
            int r = Math.Max(1, rayon);
            int d = r * 2;
            var chemin = new GraphicsPath();

            chemin.AddArc(rect.Left, rect.Top, d, d, 180, 90);
            chemin.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
            chemin.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            chemin.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
            chemin.CloseFigure();

            return chemin;
        }

        public void AfficherEcran(EtatEcran ecran)
        {
            PanelMenu.Visible = ecran == EtatEcran.MenuPrincipal;
            PanelConfiguration.Visible = ecran == EtatEcran.ConfigurationNouvellePartie;
            PanelChargement.Visible = ecran == EtatEcran.ChargementPartie;
            PanelActionsPartie.Visible = ecran == EtatEcran.Partie;

            switch (ecran)
            {
                case EtatEcran.MenuPrincipal:
                    PanelMenu.BringToFront();
                    break;
                case EtatEcran.ConfigurationNouvellePartie:
                    PanelConfiguration.BringToFront();
                    break;
                case EtatEcran.ChargementPartie:
                    PanelChargement.BringToFront();
                    break;
                case EtatEcran.Partie:
                    PanelActionsPartie.BringToFront();
                    break;
            }

            RecentrerLayout();
            PositionnerBoutonsHautDroite();
        }

        public void RecentrerLayout()
        {
            CentrerDansPannel(CarteMenu, PanelMenu, -8);
            CentrerDansPannel(CarteConfiguration, PanelConfiguration, 8);
            CentrerDansPannel(CarteChargement, PanelChargement, 8);
        }

        private void CentrerDansPannel(Panel carte, Panel panel, int offsetY)
        {
            if (carte == null || panel == null)
            {
                return;
            }

            carte.Left = (panel.ClientSize.Width - carte.Width) / 2;
            carte.Top = ((panel.ClientSize.Height - carte.Height) / 2) + offsetY;
        }

        public void PositionnerBoutonsHautDroite()
        {
            int marge = Theme.MargeBoutonHautDroite;
            int margeHaut = Theme.MargeBoutonHaut;

            if (PanelBoutonsConfiguration != null && PanelConfiguration != null)
            {
                PanelBoutonsConfiguration.Left = PanelConfiguration.ClientSize.Width - PanelBoutonsConfiguration.Width - marge;
                PanelBoutonsConfiguration.Top = margeHaut;
            }

            PositionnerBoutonHautDroite(BoutonRetourMenuChargement, PanelChargement, marge, margeHaut);

            if (PanelActionsPartie != null)
            {
                PanelActionsPartie.Left = Theme.HudMargeGauche;
                PanelActionsPartie.Top = parent.ClientSize.Height - PanelActionsPartie.Height - marge;
            }
        }

        private void PositionnerBoutonHautDroite(Button bouton, Panel panel, int marge, int margeHaut)
        {
            if (bouton != null && panel != null)
            {
                bouton.Left = panel.ClientSize.Width - bouton.Width - marge;
                bouton.Top = margeHaut;
            }
        }

        public void MettreAJourListeParties(List<PartieResume> parties)
        {
            ListeParties.DataSource = null;
            ListeParties.DataSource = parties;
        }

        public PartieResume? ObtenirPartieSelectionnee()
        {
            return ListeParties.SelectedItem as PartieResume;
        }
    }
}
