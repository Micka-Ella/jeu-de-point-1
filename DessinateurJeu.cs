using System.Drawing.Drawing2D;

namespace jeu_de_point
{
    public class DessinateurJeu
    {
        private readonly Font baseFont;
        private ITheme Theme => ThemeManager.Theme;

        public DessinateurJeu(Font baseFont)
        {
            this.baseFont = baseFont;
        }

        public void DessinerTerrain(Graphics g, GrilleJeu grille, GeometrieGrille geo)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var cardRect = new RectangleF(geo.StartX - 14, geo.StartY - 14, geo.GridSize + 28, geo.GridSize + 28);
            var gridRect = new RectangleF(geo.StartX, geo.StartY, geo.GridSize, geo.GridSize);

            using (var shadowPath = CreerRectangleArrondi(new RectangleF(cardRect.X + 6, cardRect.Y + 8, cardRect.Width, cardRect.Height), 24f))
            using (var shadowBrush = new SolidBrush(Color.FromArgb(28, 0, 0, 0)))
            {
                g.FillPath(shadowBrush, shadowPath);
            }

            using (var cardPath = CreerRectangleArrondi(cardRect, 24f))
            using (var cardBrush = new SolidBrush(Color.White))
            using (var cardPen = new Pen(Color.FromArgb(224, 233, 244), 1.4f))
            {
                g.FillPath(cardBrush, cardPath);
                g.DrawPath(cardPen, cardPath);
            }

            using (var fond = new SolidBrush(Theme.CouleurFondMenuPrincipal))
            using (var gridPath = CreerRectangleArrondi(gridRect, 10f))
            {
                g.FillPath(fond, gridPath);
            }

            DessinerLignesGrille(g, grille.NombreLignes, geo);
            DessinerPoints(g, grille.PointsPoses, geo);
            DessinerLignesAlignement(g, grille.LignesAlignements, geo);
        }

        private void DessinerLignesGrille(Graphics g, int gridLines, GeometrieGrille geo)
        {
            using var pen = new Pen(Color.FromArgb(210, Theme.CouleurLignesGrille), 1f) { DashStyle = DashStyle.Solid };

            for (int i = 0; i < gridLines; i++)
            {
                float y = geo.StartY + (i * geo.Step);
                g.DrawLine(pen, geo.StartX, y, geo.StartX + geo.GridSize, y);

                float x = geo.StartX + (i * geo.Step);
                g.DrawLine(pen, x, geo.StartY, x, geo.StartY + geo.GridSize);
            }
        }

        private void DessinerPoints(Graphics g, Dictionary<(int Col, int Row), Joueur> pointsPoses, GeometrieGrille geo)
        {
            float rayonPoint = Math.Max(4f, geo.Step * 0.15f);

            foreach (var pointPose in pointsPoses)
            {
                var (col, row) = pointPose.Key;
                var joueur = pointPose.Value;

                float x = geo.StartX + (col * geo.Step);
                float y = geo.StartY + (row * geo.Step);

                using var brush = new SolidBrush(joueur.Couleur);
                g.FillEllipse(brush, x - rayonPoint, y - rayonPoint, rayonPoint * 2, rayonPoint * 2);
            }
        }

        private void DessinerLignesAlignement(Graphics g, List<LigneAlignement> lignes, GeometrieGrille geo)
        {
            foreach (var ligne in lignes)
            {
                float x1 = geo.StartX + (ligne.Debut.Col * geo.Step);
                float y1 = geo.StartY + (ligne.Debut.Row * geo.Step);
                float x2 = geo.StartX + (ligne.Fin.Col * geo.Step);
                float y2 = geo.StartY + (ligne.Fin.Row * geo.Step);

                using var pen = new Pen(ligne.Couleur, 4.5f);
                g.DrawLine(pen, x1, y1, x2, y2);
            }
        }

        public void DessinerCanons(Graphics g, Canon[] canons, GeometrieGrille geo)
        {
            using var fontCanon = new Font(baseFont.FontFamily, Theme.CanonTaillePoliceY, FontStyle.Bold);

            foreach (var canon in canons)
            {
                var rect = canon.ObtenirRectangle(geo.StartX, geo.StartY, geo.GridSize, Theme.CanonLargeur, Theme.CanonEspacement);
                DessinerCanon(g, rect, canon.Couleur, canon.PositionY, geo.Step, canon.EstGauche, fontCanon);
            }
        }

        private void DessinerCanon(Graphics g, Rectangle rectCanon, Color couleur, int yGrille, float step, bool estGauche, Font fontCanon)
        {
            using var canonPath = CreerRectangleArrondi(rectCanon, 10f);
            using var fondCanon = new LinearGradientBrush(
                rectCanon,
                Color.FromArgb(58, 62, 70),
                Color.FromArgb(34, 36, 42),
                LinearGradientMode.Horizontal);
            using var penCanon = new Pen(Color.FromArgb(20, 22, 27), Theme.CanonEpaisseurBordure);
            g.FillPath(fondCanon, canonPath);
            g.DrawPath(penCanon, canonPath);

            // Reflet central leger pour simuler la courbure d'un tuyau.
            using (var reflet = new SolidBrush(Color.FromArgb(54, 255, 255, 255)))
            {
                int refletX = rectCanon.Left + (rectCanon.Width / 2) - 2;
                g.FillRectangle(reflet, refletX, rectCanon.Top + 4, 4, rectCanon.Height - 8);
            }

            // Bagues metalliques en haut et en bas du tuyau.
            using (var bagueFond = new SolidBrush(Color.FromArgb(70, 74, 84)))
            using (var bagueBordure = new Pen(Color.FromArgb(28, 30, 36), 1f))
            {
                var bagueHaut = new Rectangle(rectCanon.Left + 2, rectCanon.Top + 7, rectCanon.Width - 4, 7);
                var bagueBas = new Rectangle(rectCanon.Left + 2, rectCanon.Bottom - 14, rectCanon.Width - 4, 7);
                g.FillRectangle(bagueFond, bagueHaut);
                g.FillRectangle(bagueFond, bagueBas);
                g.DrawRectangle(bagueBordure, bagueHaut);
                g.DrawRectangle(bagueBordure, bagueBas);
            }

            float y = rectCanon.Top + (yGrille * step);
            y = Math.Clamp(y, rectCanon.Top, rectCanon.Bottom);

            using var penIndicateur = new Pen(Color.FromArgb(220, couleur), Theme.CanonEpaisseurIndicateur);
            g.DrawLine(penIndicateur, rectCanon.Left, y, rectCanon.Right, y);

            // Embout du canon oriente vers la grille pour accentuer l'effet "tuyau".
            int emboutLongueur = 16;
            int emboutHauteur = 12;
            int emboutY = (int)(y - (emboutHauteur / 2f));
            int emboutX = estGauche ? rectCanon.Right - 1 : rectCanon.Left - emboutLongueur + 1;
            var rectEmbout = new Rectangle(emboutX, emboutY, emboutLongueur, emboutHauteur);

            using (var emboutPath = CreerRectangleArrondi(rectEmbout, 5f))
            using (var emboutBrush = new LinearGradientBrush(rectEmbout, Color.FromArgb(66, 70, 78), Color.FromArgb(34, 36, 42), LinearGradientMode.Vertical))
            using (var emboutPen = new Pen(Color.FromArgb(20, 22, 27), 1.2f))
            {
                g.FillPath(emboutBrush, emboutPath);
                g.DrawPath(emboutPen, emboutPath);
            }

            float boucheX = estGauche ? rectEmbout.Right - 2f : rectEmbout.Left + 2f;
            using (var boucheFond = new SolidBrush(Color.FromArgb(20, 22, 27)))
            using (var boucheLumiere = new Pen(Color.FromArgb(80, 140, 150, 165), 1f))
            {
                g.FillEllipse(boucheFond, boucheX - 4f, y - 4f, 8f, 8f);
                g.DrawEllipse(boucheLumiere, boucheX - 4f, y - 4f, 8f, 8f);
            }

            float xPoint = estGauche ? rectCanon.Left - 10 : rectCanon.Right + 10;
            using var brushPoint = new SolidBrush(couleur);
            g.FillEllipse(brushPoint, xPoint - 6, y - 6, 12, 12);

            string texte = $"J: {yGrille}";
            SizeF tailleTexte = g.MeasureString(texte, fontCanon);
            float xTexte = estGauche ? rectCanon.Left - tailleTexte.Width - 18 : rectCanon.Right + 18;
            float yTexte = y - (tailleTexte.Height / 2f);
            g.DrawString(texte, fontCanon, brushPoint, xTexte, yTexte);
        }

        public void DessinerAnimationTir(Graphics g, AnimationTir animation, Canon[] canons, GeometrieGrille geo)
        {
            if (!animation.Active || canons.Length == 0)
            {
                return;
            }

            int tireurIndex = Math.Clamp(animation.TireurIndex, 0, canons.Length - 1);
            var canon = canons[tireurIndex];

            float y = geo.StartY + (animation.CibleRow * geo.Step);
            float xOrigine = canon.EstGauche
                ? geo.StartX - Theme.CanonEspacement
                : geo.StartX + geo.GridSize + Theme.CanonEspacement;
            float xCible = geo.StartX + (animation.CibleCol * geo.Step);
            float xProjectile = xOrigine + ((xCible - xOrigine) * animation.Progression);

            using var pen = new Pen(canon.Couleur, 1.8f);
            pen.DashStyle = DashStyle.Dot;
            g.DrawLine(pen, xOrigine, y, xProjectile, y);

            using var brush = new SolidBrush(canon.Couleur);
            g.FillEllipse(brush, xProjectile - 5, y - 5, 10, 10);
        }

        public void DessinerHeaderIdentifiant(Graphics g, string identifiant, Joueur[] joueurs, GeometrieGrille geo)
        {
            if (string.IsNullOrWhiteSpace(identifiant))
            {
                return;
            }

            using var fontHeader = new Font(baseFont.FontFamily, 14f, FontStyle.Bold);
            using var fontTag = new Font(baseFont.FontFamily, 7.8f, FontStyle.Bold);
            using var fontScore = new Font(baseFont.FontFamily, 13f, FontStyle.Bold);
            using var fontVs = new Font(baseFont.FontFamily, 10f, FontStyle.Bold);

            SizeF tailleTexte = g.MeasureString(identifiant, fontHeader);
            float chipW = Math.Max(260f, tailleTexte.Width + 56f);
            float chipH = 102f;

            RectangleF zoneVisible = g.VisibleClipBounds;
            float margeDroite = 18f;
            float margeHaut = 10f;
            float chipX = zoneVisible.Right - chipW - margeDroite;
            float chipY = margeHaut;
            chipX = Math.Max(8f, chipX);

            using (var shadowPath = CreerRectangleArrondi(new RectangleF(chipX + 2f, chipY + 4f, chipW, chipH), 14f))
            using (var shadowBrush = new SolidBrush(Color.FromArgb(24, 0, 0, 0)))
            using (var cardPath = CreerRectangleArrondi(new RectangleF(chipX, chipY, chipW, chipH), 14f))
            using (var cardBrush = new SolidBrush(Color.FromArgb(246, 250, 255)))
            using (var cardPen = new Pen(Color.FromArgb(220, 230, 242), 1f))
            {
                g.FillPath(shadowBrush, shadowPath);
                g.FillPath(cardBrush, cardPath);
                g.DrawPath(cardPen, cardPath);
            }

            float texteX = chipX + ((chipW - tailleTexte.Width) / 2f);
            float texteY = chipY + 9f;
            using var brushTexte = new SolidBrush(Color.FromArgb(58, 66, 82));
            g.DrawString(identifiant, fontHeader, brushTexte, texteX, texteY);

            int scoreJ1 = joueurs.Length > 0 ? joueurs[0].Score : 0;
            int scoreJ2 = joueurs.Length > 1 ? joueurs[1].Score : 0;

            float blocY = texteY + tailleTexte.Height + 6f;
            float blocH = 48f;
            float colonneW = (chipW - 26f) / 3f;
            float colonneX = chipX + 13f;

            using (var grilleBloc = new Pen(Color.FromArgb(225, 233, 245), 1f))
            using (var fondBloc = new SolidBrush(Color.White))
            {
                for (int i = 0; i < 3; i++)
                {
                    var cellule = new RectangleF(colonneX + (i * colonneW), blocY, colonneW, blocH);
                    g.FillRectangle(fondBloc, cellule);
                    g.DrawRectangle(grilleBloc, cellule.X, cellule.Y, cellule.Width, cellule.Height);
                }
            }

            using var brushTag = new SolidBrush(Color.FromArgb(135, 146, 165));
            using var brushVs = new SolidBrush(Color.FromArgb(92, 101, 118));
            using var brushJ1 = new SolidBrush(joueurs.Length > 0 ? joueurs[0].Couleur : Color.FromArgb(224, 108, 117));
            using var brushJ2 = new SolidBrush(joueurs.Length > 1 ? joueurs[1].Couleur : Color.FromArgb(74, 144, 226));

            string tagJ1 = "J1";
            string tagJ2 = "J2";
            string texteVs = "VS";
            string texteJ1 = scoreJ1.ToString();
            string texteJ2 = scoreJ2.ToString();

            DessinerCelluleScore(g, colonneX + (0 * colonneW), blocY, colonneW, blocH, tagJ1, texteJ1, fontTag, fontScore, brushTag, brushJ1);
            DessinerCelluleScore(g, colonneX + (2 * colonneW), blocY, colonneW, blocH, tagJ2, texteJ2, fontTag, fontScore, brushTag, brushJ2);

            SizeF tailleVs = g.MeasureString(texteVs, fontVs);
            float vsX = colonneX + colonneW + ((colonneW - tailleVs.Width) / 2f);
            float vsY = blocY + ((blocH - tailleVs.Height) / 2f);
            g.DrawString(texteVs, fontVs, brushVs, vsX, vsY);
        }

        private void DessinerCelluleScore(
            Graphics g,
            float x,
            float y,
            float largeur,
            float hauteur,
            string tag,
            string score,
            Font fontTag,
            Font fontScore,
            Brush brushTag,
            Brush brushScore)
        {
            SizeF tailleTag = g.MeasureString(tag, fontTag);
            SizeF tailleScore = g.MeasureString(score, fontScore);

            float tagX = x + ((largeur - tailleTag.Width) / 2f);
            float tagY = y + 7f;
            float scoreX = x + ((largeur - tailleScore.Width) / 2f);
            float scoreY = tagY + tailleTag.Height + 3f;

            g.DrawString(tag, fontTag, brushTag, tagX, tagY);
            g.DrawString(score, fontScore, brushScore, scoreX, scoreY);
        }

        public void DessinerScores(Graphics g, Joueur[] joueurs, GeometrieGrille geo, Color foreColor)
        {
            if (joueurs.Length == 0)
            {
                return;
            }

            using var fontScore = new Font(baseFont.FontFamily, Theme.ScoreTaillePolice, FontStyle.Bold);
            float ligneH = g.MeasureString("Ag", fontScore).Height;
            float largeurTexteMax = 0f;

            foreach (var joueur in joueurs)
            {
                string ligne = $"{joueur.Nom} : {joueur.Score}";
                largeurTexteMax = Math.Max(largeurTexteMax, g.MeasureString(ligne, fontScore).Width);
            }

            float chipW = largeurTexteMax + 34f;
            float chipH = (joueurs.Length * ligneH) + ((joueurs.Length - 1) * 8f) + 24f;
            float chipX = geo.StartX + geo.GridSize + Theme.CanonEspacement + Theme.CanonLargeur + 48f;
            float chipY = Theme.HudMargeHaut;

            RectangleF zoneVisible = g.VisibleClipBounds;
            chipX = Math.Min(chipX, zoneVisible.Width - chipW - 8f);

            using (var chipPath = CreerRectangleArrondi(new RectangleF(chipX, chipY, chipW, chipH), 16f))
            using (var chipShadowPath = CreerRectangleArrondi(new RectangleF(chipX + 2, chipY + 4, chipW, chipH), 16f))
            using (var chipShadow = new SolidBrush(Color.FromArgb(24, 0, 0, 0)))
            using (var chipBrush = new SolidBrush(Color.FromArgb(246, 250, 255)))
            using (var chipPen = new Pen(Color.FromArgb(220, 230, 242), 1f))
            {
                g.FillPath(chipShadow, chipShadowPath);
                g.FillPath(chipBrush, chipPath);
                g.DrawPath(chipPen, chipPath);
            }

            float texteX = chipX + 16f;
            float texteY = chipY + 12f;
            using var brushValeur = new SolidBrush(Theme.CouleurTextePrincipal);
            foreach (var joueur in joueurs)
            {
                string nom = joueur.Nom;
                string valeur = $": {joueur.Score}";

                using var brushNom = new SolidBrush(joueur.Couleur);
                g.DrawString(nom, fontScore, brushNom, texteX, texteY);
                float largeurNom = g.MeasureString(nom, fontScore).Width;
                g.DrawString(valeur, fontScore, brushValeur, texteX + largeurNom, texteY);

                texteY += ligneH + 8f;
            }
        }

        public void DessinerHUD(Graphics g, Joueur joueurCourant)
        {
            using var fontInfo = new Font(baseFont.FontFamily, Theme.HudTaillePolice, FontStyle.Bold);
            using var fontTitre = new Font(baseFont.FontFamily, Theme.HudTaillePolice + 0.8f, FontStyle.Bold);

            string texteTourPrefixe = "Actif: ";
            string texteTourJoueur = joueurCourant.Nom;
            string[] informations =
            [
                "Fleches Haut/Bas: deplace le canon",
                "CTRL + 1 a 9: declenche un tir module"
            ];

            float x = Theme.HudMargeGauche;
            float y = Theme.HudMargeHaut;
            float titreH = g.MeasureString("Ag", fontTitre).Height;
            float ligneH = g.MeasureString("Ag", fontInfo).Height;
            using var brushTourPrefixe = new SolidBrush(Theme.CouleurTextePrincipal);
            using var brushTourJoueur = new SolidBrush(joueurCourant.Couleur);

            float largeurTexteMax = Math.Max(
                g.MeasureString("Guide express", fontTitre).Width,
                Math.Max(g.MeasureString($"{texteTourPrefixe}{texteTourJoueur}", fontInfo).Width,
                informations.Max(t => g.MeasureString(t, fontInfo).Width)));

            float panelW = largeurTexteMax + (Theme.HudPaddingHorizontal * 2);
            float panelH = (Theme.HudPaddingVertical * 2) + titreH + 6f + (ligneH * 3f) + (Theme.HudEspacementBlocs * 2f);

            using (var panelShadowPath = CreerRectangleArrondi(new RectangleF(x + 3f, y + 6f, panelW, panelH), 14f))
            using (var panelShadow = new SolidBrush(Color.FromArgb(22, 0, 0, 0)))
            using (var panelPath = CreerRectangleArrondi(new RectangleF(x, y, panelW, panelH), 14f))
            using (var panelBrush = new SolidBrush(Color.FromArgb(244, 249, 255)))
            using (var panelPen = new Pen(Color.FromArgb(220, 231, 243), 1f))
            {
                g.FillPath(panelShadow, panelShadowPath);
                g.FillPath(panelBrush, panelPath);
                g.DrawPath(panelPen, panelPath);
            }

            float textX = x + Theme.HudPaddingHorizontal;
            float textY = y + Theme.HudPaddingVertical;
            using var brushTitre = new SolidBrush(Color.FromArgb(80, 95, 118));
            g.DrawString("Guide express", fontTitre, brushTitre, textX, textY);

            textY += titreH + 6f;

            using var tourBullet = new SolidBrush(joueurCourant.Couleur);
            g.FillEllipse(tourBullet, textX, textY + 4f, 8f, 8f);

            float textTourX = textX + 14f;
            g.DrawString(texteTourPrefixe, fontInfo, brushTourPrefixe, textTourX, textY);
            float largeurPrefixe = g.MeasureString(texteTourPrefixe, fontInfo).Width;
            g.DrawString(texteTourJoueur, fontInfo, brushTourJoueur, textTourX + largeurPrefixe, textY);

            textY += ligneH + Theme.HudEspacementBlocs;
            g.DrawString(informations[0], fontInfo, brushTourPrefixe, textX, textY);

            textY += ligneH + Theme.HudEspacementBlocs;
            g.DrawString(informations[1], fontInfo, brushTourPrefixe, textX, textY);
        }

        private GraphicsPath CreerRectangleArrondi(Rectangle rect, float rayon)
        {
            return CreerRectangleArrondi(new RectangleF(rect.X, rect.Y, rect.Width, rect.Height), rayon);
        }

        private GraphicsPath CreerRectangleArrondi(RectangleF rect, float rayon)
        {
            float r = Math.Max(1f, rayon);
            float d = r * 2f;
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void DessinerBlocInfo(Graphics g, RectangleF rect, string texte, Color fond, Color bordure, Font font)
        {
            using var brushFond = new SolidBrush(fond);
            using var brushTexte = new SolidBrush(Theme.CouleurTextePrincipal);

            g.FillRectangle(brushFond, rect);

            if (Theme.HudEpaisseurBordure > 0)
            {
                using var penBordure = new Pen(bordure, Theme.HudEpaisseurBordure);
                g.DrawRectangle(penBordure, rect.X, rect.Y, rect.Width, rect.Height);
            }

            g.DrawString(texte, font, brushTexte, rect.X + Theme.HudPaddingHorizontal, rect.Y + Theme.HudPaddingVertical);
        }
    }
}
