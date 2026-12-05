// Clutch Division — lanceur PC (Windows, .NET Framework 4.5+)
// Télécharge et met à jour le jeu depuis GitHub, installe les patchs, portraits et logos, importe une sauvegarde
// et lance le jeu dans sa propre fenêtre (Microsoft Edge ou Chrome en mode application).
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Clutch Division")]
[assembly: AssemblyProduct("Clutch Division — lanceur PC")]
[assembly: AssemblyVersion("2.0.0.0")]

namespace ClutchDivision
{
    static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length >= 2 && args[0] == "--selftest") return new Launcher().SelfTest(args[1]);
            if (args.Length >= 2 && args[0] == "--shot")
            {
                var f = new Launcher { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000), ShowInTaskbar = false, NoNetwork = true };
                f.Shown += delegate
                {
                    if (args.Length >= 3) f.ShowTab(int.Parse(args[2]));
                    f.Refresh();
                    Application.DoEvents();
                    using (var bmp = new Bitmap(f.Width, f.Height)) { f.DrawToBitmap(bmp, new Rectangle(0, 0, f.Width, f.Height)); bmp.Save(args[1]); }
                    f.Close();
                };
                Application.Run(f);
                return 0;
            }
            Application.Run(new Launcher());
            return 0;
        }
    }

    // ------------------------------------------------------------------ thème
    static class Ui
    {
        public static readonly Color Ink = Color.FromArgb(10, 12, 22);
        public static readonly Color Text = Color.FromArgb(238, 240, 246);
        public static readonly Color Dim = Color.FromArgb(152, 160, 182);
        public static readonly Color Red = Color.FromArgb(255, 70, 85);
        public static readonly Color Blue = Color.FromArgb(47, 139, 255);
        public static readonly Color Chip = Color.FromArgb(38, 43, 64);
        public static readonly Color Discord = Color.FromArgb(88, 101, 242);
        public static readonly Color Good = Color.FromArgb(52, 211, 153);
        public static readonly Color Warn = Color.FromArgb(245, 180, 60);

        public static Font Cond(float size) { return new Font("Bahnschrift SemiBold Condensed", size, FontStyle.Regular, GraphicsUnit.Point); }
        public static Font Body(float size) { return new Font("Segoe UI", size); }
        public static Font BodyB(float size) { return new Font("Segoe UI Semibold", size); }

        public static GraphicsPath Round(RectangleF r, float rad)
        {
            var p = new GraphicsPath();
            float d = rad * 2;
            if (d <= 0) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static Label Lbl(string text, Font f, Color c, int x, int y, int w, int h)
        {
            var l = new Label { Text = text, Font = f, ForeColor = c, BackColor = Color.Transparent, UseMnemonic = false, AutoSize = w <= 0 };
            l.Location = new Point(x, y);
            if (w > 0) l.Size = new Size(w, h);
            return l;
        }
    }

    // Bouton arrondi dessiné à la main (fond transparent sur l'illustration)
    class UiButton : Control
    {
        public Color Fill = Ui.Chip;
        public Color Fore = Color.White;
        public bool Big, Selected, Glow;
        bool hover, down;

        public UiButton(string text, Color fill)
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Text = text;
            Fill = fill;
            Font = Ui.BodyB(10f);
            Cursor = Cursors.Hand;
            Size = new Size(200, 42);
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            var c = Selected ? Ui.Red : Fill;
            if (!Enabled) c = Color.FromArgb(150, Ui.Chip);
            else if (down) c = ControlPaint.Dark(c, .08f);
            else if (hover) c = ControlPaint.Light(c, .18f);
            int pad = Glow ? 8 : 0;
            var r = new RectangleF(pad, pad, Width - 1 - pad * 2, Height - 1 - pad * 2);
            if (Glow && Enabled)
                for (int i = pad; i > 0; i -= 2)
                    using (var gp = Ui.Round(new RectangleF(pad - i, pad - i, r.Width + i * 2, r.Height + i * 2), 10 + i))
                    using (var b = new SolidBrush(Color.FromArgb(14, Ui.Red))) g.FillPath(b, gp);
            using (var p = Ui.Round(r, Big ? 10 : 7))
            {
                if (Big && Enabled)
                    using (var lg = new LinearGradientBrush(r, ControlPaint.Light(c, .12f), ControlPaint.Dark(c, .06f), LinearGradientMode.Vertical)) g.FillPath(lg, p);
                else using (var b = new SolidBrush(c)) g.FillPath(b, p);
                if (!Big && Fill == Ui.Chip && !Selected) using (var pen = new Pen(Color.FromArgb(40, 255, 255, 255))) g.DrawPath(pen, p);
            }
            TextRenderer.DrawText(g, Text, Font, Rectangle.Round(r), Enabled ? Fore : Ui.Dim, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }
    }

    // Barre de progression fine (déterminée ou animée)
    class Progress : Control
    {
        public float Value = 1f;
        public bool Busy;
        float phase;
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 30 };

        public Progress()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.Transparent;
            timer.Tick += delegate { phase = (phase + .012f) % 1.4f; Invalidate(); };
            timer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(0, 0, Width - 1, Height - 1);
            using (var p = Ui.Round(r, Height / 2f)) using (var b = new SolidBrush(Color.FromArgb(60, 255, 255, 255))) g.FillPath(b, p);
            RectangleF f;
            if (Busy && Value <= 0) { float w = r.Width * .3f; f = new RectangleF(r.Width * (phase - .3f), 0, w, r.Height); }
            else f = new RectangleF(0, 0, Math.Max(r.Height, r.Width * Math.Min(1, Value)), r.Height);
            f.Intersect(r);
            if (f.Width <= 0) return;
            using (var lg = new LinearGradientBrush(new RectangleF(0, 0, Width, Height), Ui.Red, Color.FromArgb(255, 150, 90), LinearGradientMode.Horizontal))
            using (var p = Ui.Round(f, Height / 2f)) g.FillPath(lg, p);
        }
    }

    // Logo « CLUTCH / DIVISION »
    class Logo : Control
    {
        public Logo()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.Transparent;
            Size = new Size(330, 104);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            using (var f = new Font("Bahnschrift SemiBold Condensed", 62f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var path = new GraphicsPath(FillMode.Winding))
            {
                path.AddString("CLUTCH", f.FontFamily, (int)FontStyle.Regular, 70f, new PointF(-4, -8), StringFormat.GenericTypographic);
                var b = path.GetBounds();
                using (var lg = new LinearGradientBrush(new RectangleF(b.X, b.Y, b.Width, b.Height), Color.White, Color.FromArgb(255, 205, 210), LinearGradientMode.Vertical)) g.FillPath(lg, path);
                // barre oblique rouge/bleue entre les deux jeux
                var slash = new PointF[] { new PointF(b.Right + 10, b.Bottom), new PointF(b.Right + 22, b.Y + 4), new PointF(b.Right + 31, b.Y + 4), new PointF(b.Right + 19, b.Bottom) };
                using (var sb = new LinearGradientBrush(new RectangleF(b.Right + 10, b.Y, 22, b.Height), Ui.Red, Ui.Blue, LinearGradientMode.Vertical)) g.FillPolygon(sb, slash);
            }
            using (var f2 = new Font("Bahnschrift SemiBold", 17f, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                string s = "DIVISION";
                float x = 1;
                for (int i = 0; i < s.Length; i++)
                {
                    string ch = s[i].ToString();
                    g.DrawString(ch, f2, Brushes.White, x, 74, StringFormat.GenericTypographic);
                    x += g.MeasureString(ch, f2, PointF.Empty, StringFormat.GenericTypographic).Width + 9.5f;
                }
            }
        }
    }

    // ------------------------------------------------------------------ fenêtre principale
    class Launcher : Form
    {
        const string Repo = "Stuzuki/Clutch-division";
        const string LauncherVersion = "2.0.0";
        public bool NoNetwork;

        readonly string Root, GameDir, ModsDir, ImgDir, ProfileDir, SavesDir, ModsManifest, ImgManifest, RestoreFile, SettingsFile;
        readonly JavaScriptSerializer Json = new JavaScriptSerializer();
        Dictionary<string, object> settings;

        Panel[] pages;
        Label[] tabs;
        Label lblStatus, lblNews, lblVersions, lblMods, lblRestore, lblDiscordNote;
        UiButton btnPlay, btnDiscord;
        Progress bar;
        readonly List<UiButton> sizeChips = new List<UiButton>();
        UiButton tglAuto, tglClose;
        string latestVersion, discordUrl;
        volatile bool busy;

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);
        [DllImport("user32.dll")] static extern bool ReleaseCapture();
        [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, IntPtr l);

        public Launcher()
        {
            Json.MaxJsonLength = int.MaxValue;
            Root = Environment.GetEnvironmentVariable("CD_CLIENT_ROOT");
            if (string.IsNullOrEmpty(Root)) Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ClutchDivision");
            GameDir = Path.Combine(Root, "game");
            ModsDir = Path.Combine(Root, "mods");
            ImgDir = Path.Combine(ModsDir, "images");
            ProfileDir = Path.Combine(Root, "profile");
            SavesDir = Path.Combine(Root, "saves");
            ModsManifest = Path.Combine(ModsDir, "mods.json");
            ImgManifest = Path.Combine(ImgDir, "images.json");
            RestoreFile = Path.Combine(SavesDir, "import.json");
            SettingsFile = Path.Combine(Root, "settings.json");
            Directory.CreateDirectory(ImgDir);
            Directory.CreateDirectory(SavesDir);
            LoadSettings();

            Text = "Clutch Division";
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            FormBorderStyle = FormBorderStyle.None;
            ClientSize = new Size(1120, 720);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            BackColor = Ui.Ink;
            BackgroundImage = Art.Render(ClientSize.Width, ClientSize.Height);
            BackgroundImageLayout = ImageLayout.None;
            Font = Ui.Body(10f);
            BuildUi();
            MouseDown += Drag;
            Shown += delegate { Startup(); };
        }

        protected override CreateParams CreateParams
        {
            get { var cp = base.CreateParams; cp.ClassStyle |= 0x20000; return cp; } // ombre portée
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try { int round = 2; DwmSetWindowAttribute(Handle, 33, ref round, 4); } catch { } // coins arrondis (Windows 11)
        }

        void Drag(object s, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero);
        }

        // ------------------------------------------------------------ construction
        void BuildUi()
        {
            const int X = 58, W = 470;
            var logo = new Logo { Location = new Point(X - 2, 40) };
            logo.MouseDown += Drag;
            Controls.Add(logo);

            var min = WindowBtn("—", 1030);
            min.Click += delegate { WindowState = FormWindowState.Minimized; };
            var close = WindowBtn("✕", 1074);
            close.Click += delegate { Close(); };

            string[] names = { "ACCUEIL", "PARAMÈTRES", "SAUVEGARDES", "COMMUNAUTÉ" };
            tabs = new Label[names.Length];
            int tx = X;
            for (int i = 0; i < names.Length; i++)
            {
                int k = i;
                var t = Ui.Lbl(names[i], Ui.Cond(17f), Ui.Dim, tx, 160, 0, 0);
                t.Cursor = Cursors.Hand;
                t.Click += delegate { ShowTab(k); };
                Controls.Add(t);
                tabs[i] = t;
                tx += TextRenderer.MeasureText(names[i], t.Font).Width + 18;
            }

            pages = new[] { HomePage(), SettingsPage(), SavesPage(), CommunityPage() };
            foreach (var p in pages) { p.SetBounds(X, 206, W + 10, 340); Controls.Add(p); }

            lblStatus = Ui.Lbl("Préparation…", Ui.Body(10f), Ui.Dim, X, 560, W, 22);
            bar = new Progress { Location = new Point(X, 586), Size = new Size(W, 5) };
            btnPlay = new UiButton("JOUER", Ui.Red) { Big = true, Glow = true, Font = Ui.Cond(26f), Location = new Point(X - 8, 598), Size = new Size(W + 16, 80) };
            btnPlay.Click += delegate { Play(); };
            Controls.Add(lblStatus);
            Controls.Add(bar);
            Controls.Add(btnPlay);
            ShowTab(0);
        }

        Label WindowBtn(string s, int x)
        {
            var l = Ui.Lbl(s, Ui.Body(13f), Ui.Dim, x, 10, 36, 32);
            l.TextAlign = ContentAlignment.MiddleCenter;
            l.Cursor = Cursors.Hand;
            l.MouseEnter += delegate { l.ForeColor = Color.White; };
            l.MouseLeave += delegate { l.ForeColor = Ui.Dim; };
            Controls.Add(l);
            return l;
        }

        public void ShowTab(int k)
        {
            for (int i = 0; i < pages.Length; i++)
            {
                pages[i].Visible = i == k;
                tabs[i].ForeColor = i == k ? Ui.Red : Ui.Dim;
            }
        }

        Panel NewPage()
        {
            var p = new Panel { BackColor = Color.Transparent };
            p.MouseDown += Drag;
            return p;
        }

        static Label Section(string t, int y) { return Ui.Lbl(t, Ui.Cond(14f), Ui.Red, 0, y, 0, 0); }

        Panel HomePage()
        {
            var p = NewPage();
            p.Controls.Add(Ui.Lbl("LA SAISON T'ATTEND.", Ui.Cond(40f), Color.White, -2, 0, 470, 62));
            p.Controls.Add(Ui.Lbl("Dirige ton organisation en VL Manager (5v5) ou en LR Manager (3v3) : recrute, gère ton club et vise les Mondiaux. Le lanceur garde le jeu à jour tout seul : tu cliques, tu joues.", Ui.Body(10.5f), Ui.Dim, 0, 66, 465, 64));
            string[] pts = { "Deux jeux : VL Manager et LR Manager", "Mises à jour automatiques depuis GitHub", "Patchs, portraits et logos en un clic" };
            for (int i = 0; i < pts.Length; i++)
            {
                var dot = new Panel { BackColor = Ui.Red, Location = new Point(2, 150 + i * 30), Size = new Size(6, 6) };
                p.Controls.Add(dot);
                p.Controls.Add(Ui.Lbl(pts[i], Ui.BodyB(10.5f), Ui.Text, 16, 141 + i * 30, 440, 24));
            }
            lblNews = Ui.Lbl("", Ui.Body(9.5f), Ui.Dim, 0, 246, 465, 80);
            p.Controls.Add(lblNews);
            return p;
        }

        Panel SettingsPage()
        {
            var p = NewPage();
            p.Controls.Add(Section("FENÊTRE DE JEU", 0));
            string[][] sizes = { new[] { "1280x720", "1280 × 720" }, new[] { "1600x900", "1600 × 900" }, new[] { "1920x1080", "1920 × 1080" }, new[] { "full", "Plein écran" } };
            for (int i = 0; i < sizes.Length; i++)
            {
                string v = sizes[i][0];
                var b = new UiButton(sizes[i][1], Ui.Chip) { Location = new Point(i * 117, 28), Size = new Size(110, 36), Tag = v };
                b.Click += delegate { settings["window"] = v; SaveSettings(); RefreshSettings(); };
                sizeChips.Add(b);
                p.Controls.Add(b);
            }
            tglClose = new UiButton("", Ui.Chip) { Location = new Point(0, 72), Size = new Size(464, 36) };
            tglClose.Click += delegate { settings["closeOnPlay"] = !Flag("closeOnPlay"); SaveSettings(); RefreshSettings(); };
            p.Controls.Add(tglClose);

            p.Controls.Add(Section("MISES À JOUR", 124));
            tglAuto = new UiButton("", Ui.Chip) { Location = new Point(0, 152), Size = new Size(464, 36) };
            tglAuto.Click += delegate { settings["autoUpdate"] = !Flag("autoUpdate"); SaveSettings(); RefreshSettings(); };
            p.Controls.Add(tglAuto);
            var chk = new UiButton("Rechercher une mise à jour", Ui.Chip) { Location = new Point(0, 196), Size = new Size(228, 36) };
            chk.Click += delegate { CheckLatest(true); };
            var re = new UiButton("Réinstaller le jeu", Ui.Chip) { Location = new Point(236, 196), Size = new Size(228, 36) };
            re.Click += delegate { InstallOnline(); };
            p.Controls.Add(chk);
            p.Controls.Add(re);

            p.Controls.Add(Section("INSTALLATION", 248));
            var inst = new UiButton("Installer sur ce PC (raccourcis)", Ui.Chip) { Location = new Point(0, 276), Size = new Size(228, 36) };
            inst.Click += delegate { InstallLauncher(); };
            var open = new UiButton("Ouvrir le dossier du jeu", Ui.Chip) { Location = new Point(236, 276), Size = new Size(228, 36) };
            open.Click += delegate { OpenFolder(Root); };
            p.Controls.Add(inst);
            p.Controls.Add(open);
            lblVersions = Ui.Lbl("", Ui.Body(8.5f), Ui.Dim, 0, 318, 465, 20);
            p.Controls.Add(lblVersions);
            return p;
        }

        Panel SavesPage()
        {
            var p = NewPage();
            p.Controls.Add(Section("TES PARTIES", 0));
            p.Controls.Add(Ui.Lbl("Le lanceur a ses propres sauvegardes, séparées de ton navigateur. Pour reprendre une partie :\n1. Navigateur ou claude.ai : Mods & données → « Exporter mes données ».\n2. Ici : « Importer une sauvegarde », puis choisis ce fichier.\n3. JOUER : ta partie est chargée (l'ancienne reste en copie de secours).", Ui.Body(10f), Ui.Dim, 0, 28, 465, 150));
            var imp = new UiButton("Importer une sauvegarde", Ui.Red) { Location = new Point(0, 186), Size = new Size(228, 40) };
            imp.Click += delegate { ImportSave(); };
            var cancel = new UiButton("Annuler l'import", Ui.Chip) { Location = new Point(236, 186), Size = new Size(228, 40) };
            cancel.Click += delegate { CancelImport(); };
            var dl = new UiButton("Ouvrir les Téléchargements", Ui.Chip) { Location = new Point(0, 234), Size = new Size(228, 36) };
            dl.Click += delegate { OpenFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads")); };
            p.Controls.Add(imp);
            p.Controls.Add(cancel);
            p.Controls.Add(dl);
            lblRestore = Ui.Lbl("", Ui.Body(9.5f), Ui.Dim, 0, 280, 465, 50);
            p.Controls.Add(lblRestore);
            return p;
        }

        Panel CommunityPage()
        {
            var p = NewPage();
            p.Controls.Add(Section("COMMUNAUTÉ", 0));
            btnDiscord = new UiButton("Rejoindre le Discord : patch notes, bugs, idées", Ui.Discord) { Location = new Point(0, 28), Size = new Size(464, 44) };
            btnDiscord.Click += delegate { if (!string.IsNullOrEmpty(discordUrl)) Open(discordUrl); };
            p.Controls.Add(btnDiscord);
            lblDiscordNote = Ui.Lbl("", Ui.Body(8.5f), Ui.Dim, 0, 76, 465, 18);
            p.Controls.Add(lblDiscordNote);

            p.Controls.Add(Section("MODS", 104));
            var bPatch = new UiButton("Importer un patch (.json)", Ui.Chip) { Location = new Point(0, 132), Size = new Size(228, 40) };
            bPatch.Click += delegate { AddPatch(); };
            var bPort = new UiButton("Importer des portraits", Ui.Chip) { Location = new Point(236, 132), Size = new Size(228, 40) };
            bPort.Click += delegate { AddImages("portrait"); };
            var bLogo = new UiButton("Importer des logos de clubs", Ui.Chip) { Location = new Point(0, 180), Size = new Size(228, 40) };
            bLogo.Click += delegate { AddImages("logo"); };
            var bOpen = new UiButton("Ouvrir le dossier des patchs", Ui.Chip) { Location = new Point(236, 180), Size = new Size(228, 40) };
            bOpen.Click += delegate { OpenFolder(ModsDir); };
            p.Controls.AddRange(new Control[] { bPatch, bPort, bLogo, bOpen });
            p.Controls.Add(Ui.Lbl("Portraits et logos : nomme l'image comme le joueur ou le club (ex. Calyste.png, M8.png). Ils sont installés au prochain lancement ; l'import depuis le jeu reste possible.", Ui.Body(9f), Ui.Dim, 0, 228, 465, 40));
            lblMods = Ui.Lbl("", Ui.Body(9.5f), Ui.Text, 0, 276, 330, 22);
            var manage = new UiButton("Gérer", Ui.Chip) { Location = new Point(344, 270), Size = new Size(120, 32) };
            manage.Click += delegate { ManageMods(); };
            p.Controls.Add(lblMods);
            p.Controls.Add(manage);
            return p;
        }

        // ------------------------------------------------------------ réglages
        void LoadSettings()
        {
            try { settings = File.Exists(SettingsFile) ? Json.DeserializeObject(File.ReadAllText(SettingsFile, Encoding.UTF8)) as Dictionary<string, object> : null; } catch { settings = null; }
            if (settings == null) settings = new Dictionary<string, object>();
            if (!settings.ContainsKey("window")) settings["window"] = "1600x900";
            if (!settings.ContainsKey("autoUpdate")) settings["autoUpdate"] = true;
            if (!settings.ContainsKey("closeOnPlay")) settings["closeOnPlay"] = false;
        }

        void SaveSettings() { try { File.WriteAllText(SettingsFile, Json.Serialize(settings), new UTF8Encoding(false)); } catch { } }
        bool Flag(string k) { return settings.ContainsKey(k) && settings[k] is bool && (bool)settings[k]; }

        void RefreshSettings()
        {
            foreach (var b in sizeChips) { b.Selected = (string)b.Tag == (string)settings["window"]; b.Invalidate(); }
            tglAuto.Text = "Mises à jour automatiques : " + (Flag("autoUpdate") ? "activées" : "désactivées");
            tglAuto.Fill = Flag("autoUpdate") ? Color.FromArgb(34, 96, 74) : Ui.Chip;
            tglAuto.Invalidate();
            tglClose.Text = "Fermer le lanceur quand le jeu démarre : " + (Flag("closeOnPlay") ? "oui" : "non");
            tglClose.Fill = Flag("closeOnPlay") ? Color.FromArgb(34, 96, 74) : Ui.Chip;
            tglClose.Invalidate();
            lblVersions.Text = "Lanceur " + LauncherVersion + " · jeu " + (InstalledVersion() ?? "non installé") + (latestVersion != null ? " · dernière version " + latestVersion : "");
        }

        // ------------------------------------------------------------ démarrage et mises à jour
        void Startup()
        {
            RefreshSettings();
            RefreshMods();
            RefreshRestore();
            lblNews.Text = "";
            btnDiscord.Enabled = false;
            lblDiscordNote.Text = "Lien Discord en cours de chargement…";
            if (!IsInstalled())
            {
                string bundled = BundledGameDir();
                if (bundled != null) { try { InstallFromFolder(bundled); } catch (Exception ex) { Status("Installation locale impossible : " + ex.Message, Ui.Warn); } }
            }
            RefreshPlay();
            if (NoNetwork) { Status(IsInstalled() ? "Jeu à jour (v" + InstalledVersion() + ")." : "Jeu non installé.", Ui.Dim); lblDiscordNote.Text = "Le lien du Discord n'est pas encore configuré."; return; }
            CheckLatest(false);
            LoadCommunity();
        }

        void Status(string text, Color c)
        {
            if (InvokeRequired) { BeginInvoke(new Action(delegate { Status(text, c); })); return; }
            lblStatus.Text = text;
            lblStatus.ForeColor = c;
        }

        void RefreshPlay()
        {
            if (InvokeRequired) { BeginInvoke(new Action(RefreshPlay)); return; }
            bool inst = IsInstalled();
            btnPlay.Text = busy ? "MISE À JOUR…" : inst ? "JOUER" : "INSTALLER";
            btnPlay.Enabled = !busy;
            if (!busy) { bar.Busy = false; bar.Value = 1f; }
            RefreshSettings();
        }

        string BundledGameDir()
        {
            string d = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "jeu");
            return File.Exists(Path.Combine(d, "index.html")) ? d : null;
        }

        bool IsInstalled() { return File.Exists(Path.Combine(GameDir, "index.html")); }

        string InstalledVersion()
        {
            try
            {
                if (!IsInstalled()) return null;
                var m = Regex.Match(File.ReadAllText(Path.Combine(GameDir, "index.html"), Encoding.UTF8), "CD_VERSION=\"([0-9.]+)\"");
                return m.Success ? m.Groups[1].Value : "?";
            }
            catch { return "?"; }
        }

        static int CompareVersions(string a, string b)
        {
            var x = a.Split('.'); var y = b.Split('.');
            for (int i = 0; i < Math.Max(x.Length, y.Length); i++)
            {
                int p = 0, q = 0;
                if (i < x.Length) int.TryParse(x[i], out p);
                if (i < y.Length) int.TryParse(y[i], out q);
                if (p != q) return p.CompareTo(q);
            }
            return 0;
        }

        static WebClient Web()
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; // TLS 1.2
            var wc = new WebClient { Encoding = Encoding.UTF8 };
            wc.Headers.Add("User-Agent", "ClutchDivisionLauncher");
            return wc;
        }

        static string Raw(string file) { return "https://raw.githubusercontent.com/" + Repo + "/main/" + file; }

        void CheckLatest(bool manual)
        {
            if (busy) return;
            if (manual) Status("Recherche d'une mise à jour…", Ui.Dim);
            new Thread(delegate ()
            {
                try
                {
                    string readme, notes = null;
                    using (var wc = Web()) readme = wc.DownloadString(Raw("README.md"));
                    try { using (var wc = Web()) notes = wc.DownloadString(Raw("PATCHNOTES.md")); } catch { }
                    var m = Regex.Match(readme, @"\*\*Version ([0-9.]+)\*\*");
                    latestVersion = m.Success ? m.Groups[1].Value : null;
                    string news = NewsFrom(notes);
                    BeginInvoke(new Action(delegate
                    {
                        if (news != null) lblNews.Text = news;
                        string v = InstalledVersion();
                        bool newer = latestVersion != null && (v == null || CompareVersions(latestVersion, v) > 0);
                        RefreshSettings();
                        if (newer && (Flag("autoUpdate") || manual || v == null)) InstallOnline();
                        else if (newer) Status("Mise à jour disponible : version " + latestVersion + " (Paramètres → Rechercher une mise à jour).", Ui.Warn);
                        else Status("Jeu à jour (v" + v + ").", Ui.Dim);
                    }));
                }
                catch
                {
                    string v = InstalledVersion();
                    Status(v != null ? "Hors ligne : version " + v + " installée." : "Hors ligne : connecte-toi à Internet pour installer le jeu.", Ui.Warn);
                }
            }) { IsBackground = true }.Start();
        }

        static string NewsFrom(string md)
        {
            if (string.IsNullOrEmpty(md)) return null;
            var h = Regex.Match(md, @"^## (V[0-9.]+)[^\n]*·\s*([^\n]+)", RegexOptions.Multiline);
            if (!h.Success) return null;
            return "NOUVEAUTÉS " + h.Groups[1].Value + " · " + h.Groups[2].Value.Trim();
        }

        void LoadCommunity()
        {
            new Thread(delegate ()
            {
                string url = null;
                try
                {
                    string js;
                    using (var wc = Web()) js = wc.DownloadString(Raw("community.json"));
                    var o = Json.DeserializeObject(js) as Dictionary<string, object>;
                    if (o != null && o.ContainsKey("discord")) url = o["discord"] as string;
                }
                catch { }
                if (url != null && !Regex.IsMatch(url, @"^https://(discord\.gg|discord\.com)/")) url = null;
                discordUrl = url;
                BeginInvoke(new Action(delegate
                {
                    btnDiscord.Enabled = discordUrl != null;
                    lblDiscordNote.Text = discordUrl != null ? "Ouvre le serveur dans ton navigateur ou l'appli Discord." : "Le lien du Discord n'est pas encore configuré.";
                }));
            }) { IsBackground = true }.Start();
        }

        void InstallOnline()
        {
            if (busy) return;
            busy = true;
            bar.Busy = true; bar.Value = 0;
            RefreshPlay();
            Status("Téléchargement du jeu…", Ui.Dim);
            new Thread(delegate ()
            {
                string zip = Path.Combine(Root, "telechargement.zip");
                try
                {
                    using (var wc = Web())
                    {
                        var done = new ManualResetEvent(false);
                        Exception err = null;
                        wc.DownloadProgressChanged += delegate (object s, DownloadProgressChangedEventArgs e)
                        {
                            float pct = e.TotalBytesToReceive > 0 ? (float)e.BytesReceived / e.TotalBytesToReceive : 0f;
                            bar.Value = pct;
                            Status(e.TotalBytesToReceive > 0 ? "Téléchargement de la mise à jour : " + (int)(pct * 100) + " %" : "Téléchargement de la mise à jour : " + (e.BytesReceived / 1048576) + " Mo", Ui.Dim);
                        };
                        wc.DownloadFileCompleted += delegate (object s, AsyncCompletedEventArgs e) { err = e.Error; done.Set(); };
                        wc.DownloadFileAsync(new Uri("https://codeload.github.com/" + Repo + "/zip/refs/heads/main"), zip);
                        done.WaitOne();
                        if (err != null) throw err;
                    }
                    Status("Installation…", Ui.Dim);
                    InstallFromZip(zip);
                    Status("Jeu à jour (v" + InstalledVersion() + ").", Ui.Good);
                }
                catch (Exception ex) { Status("Échec de la mise à jour : " + ex.Message, Ui.Warn); }
                finally
                {
                    try { if (File.Exists(zip)) File.Delete(zip); } catch { }
                    busy = false;
                    RefreshPlay();
                }
            }) { IsBackground = true }.Start();
        }

        void InstallFromZip(string zip)
        {
            string stage = GameDir + ".new";
            if (Directory.Exists(stage)) Directory.Delete(stage, true);
            Directory.CreateDirectory(Path.Combine(stage, "trophies"));
            using (var z = ZipFile.OpenRead(zip))
            {
                foreach (var e in z.Entries)
                {
                    int i = e.FullName.IndexOf('/');
                    if (i < 0) continue;
                    string rel = e.FullName.Substring(i + 1);
                    bool keep = rel == "index.html" || (rel.StartsWith("trophies/") && rel.EndsWith(".js") && rel.IndexOf('/', 9) < 0);
                    if (keep) e.ExtractToFile(Path.Combine(stage, rel.Replace('/', Path.DirectorySeparatorChar)), true);
                }
            }
            if (!File.Exists(Path.Combine(stage, "index.html"))) throw new Exception("index.html absent de l'archive.");
            SwapGame(stage);
        }

        void InstallFromFolder(string src)
        {
            string stage = GameDir + ".new";
            if (Directory.Exists(stage)) Directory.Delete(stage, true);
            Directory.CreateDirectory(Path.Combine(stage, "trophies"));
            string idx = Path.Combine(src, "index.html");
            if (!File.Exists(idx)) idx = Path.Combine(src, "clutch-division.html");
            if (!File.Exists(idx)) throw new Exception("Ce dossier ne contient pas index.html.");
            File.Copy(idx, Path.Combine(stage, "index.html"), true);
            string tro = Path.Combine(src, "trophies");
            if (Directory.Exists(tro)) foreach (var f in Directory.GetFiles(tro, "*.js")) File.Copy(f, Path.Combine(stage, "trophies", Path.GetFileName(f)), true);
            SwapGame(stage);
        }

        void SwapGame(string stage)
        {
            if (Directory.Exists(GameDir)) Directory.Delete(GameDir, true);
            Directory.Move(stage, GameDir);
            PrepareGame();
        }

        void PrepareGame()
        {
            string idx = Path.Combine(GameDir, "index.html");
            if (!File.Exists(idx)) return;
            string html = File.ReadAllText(idx, Encoding.UTF8);
            const string tag = "<script src=\"cd-client.js\"></script>";
            if (html.IndexOf(tag, StringComparison.Ordinal) < 0) File.WriteAllText(idx, html + "\n" + tag + "\n", new UTF8Encoding(false));
            WriteClientJs();
        }

        string BootJs()
        {
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("cdboot"))
            using (var r = new StreamReader(s, Encoding.UTF8)) return r.ReadToEnd();
        }

        void WriteClientJs()
        {
            if (!Directory.Exists(GameDir)) return;
            var mods = new List<object>();
            foreach (var m in ReadList(ModsManifest))
            {
                if (!(m.ContainsKey("on") && (bool)m["on"])) continue;
                string file = Path.Combine(ModsDir, (string)m["id"] + ".json");
                if (!File.Exists(file)) continue;
                string text = File.ReadAllText(file, Encoding.UTF8);
                var o = new Dictionary<string, object>();
                o["id"] = m["id"]; o["name"] = m["name"]; o["game"] = m["game"]; o["h"] = Hash(text); o["text"] = text;
                mods.Add(o);
            }
            var imgs = new List<object>();
            foreach (var m in ReadList(ImgManifest))
            {
                string file = Path.Combine(ImgDir, (string)m["id"] + ".txt");
                if (!File.Exists(file)) continue;
                var o = new Dictionary<string, object>();
                o["id"] = m["id"]; o["k"] = m["kind"]; o["n"] = m["name"]; o["d"] = File.ReadAllText(file, Encoding.UTF8);
                imgs.Add(o);
            }
            object restore = null;
            if (File.Exists(RestoreFile))
            {
                string text = File.ReadAllText(RestoreFile, Encoding.UTF8);
                var r = new Dictionary<string, object>();
                r["id"] = Hash(text) + "-" + File.GetLastWriteTimeUtc(RestoreFile).Ticks;
                r["text"] = text;
                restore = r;
            }
            var data = new Dictionary<string, object>();
            data["client"] = LauncherVersion; data["mods"] = mods; data["images"] = imgs; data["restore"] = restore;
            File.WriteAllText(Path.Combine(GameDir, "cd-client.js"), "window.CD_CLIENT=" + Json.Serialize(data) + ";\n" + BootJs(), new UTF8Encoding(false));
        }

        static string Hash(string s)
        {
            using (var sha = SHA1.Create())
            {
                var b = sha.ComputeHash(Encoding.UTF8.GetBytes(s));
                var sb = new StringBuilder();
                for (int i = 0; i < 6; i++) sb.Append(b[i].ToString("x2"));
                return sb.ToString();
            }
        }

        // ------------------------------------------------------------ lancement
        static string FindBrowser()
        {
            foreach (var exe in new[] { "msedge.exe", "chrome.exe" })
                foreach (var hive in new[] { Registry.CurrentUser, Registry.LocalMachine })
                {
                    try
                    {
                        using (var k = hive.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\" + exe))
                        {
                            var p = k == null ? null : k.GetValue("") as string;
                            if (!string.IsNullOrEmpty(p) && File.Exists(p)) return p;
                        }
                    }
                    catch { }
                }
            foreach (var p in new[] { @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe", @"C:\Program Files\Microsoft\Edge\Application\msedge.exe", @"C:\Program Files\Google\Chrome\Application\chrome.exe", @"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe" })
                if (File.Exists(p)) return p;
            return null;
        }

        void Play()
        {
            if (busy) return;
            if (!IsInstalled()) { InstallOnline(); return; }
            string br = FindBrowser();
            if (br == null) { MessageBox.Show(this, "Microsoft Edge ou Google Chrome est nécessaire pour ouvrir la fenêtre de jeu.", "Clutch Division", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                PrepareGame();
                string url = new Uri(Path.Combine(GameDir, "index.html")).AbsoluteUri;
                string w = (string)settings["window"];
                string size = w == "full" ? "--start-fullscreen" : "--window-size=" + w.Replace('x', ',');
                Process.Start(new ProcessStartInfo(br, "--app=\"" + url + "\" --user-data-dir=\"" + ProfileDir + "\" --no-first-run --no-default-browser-check " + size) { UseShellExecute = false });
                Status("Bon match !", Ui.Good);
                if (Flag("closeOnPlay")) Close();
            }
            catch (Exception ex) { Status("Lancement impossible : " + ex.Message, Ui.Warn); }
        }

        // ------------------------------------------------------------ patchs, portraits et logos
        List<Dictionary<string, object>> ReadList(string file)
        {
            var list = new List<Dictionary<string, object>>();
            try
            {
                if (!File.Exists(file)) return list;
                var arr = Json.DeserializeObject(File.ReadAllText(file, Encoding.UTF8)) as object[];
                if (arr != null) foreach (var o in arr) { var d = o as Dictionary<string, object>; if (d != null) list.Add(d); }
            }
            catch { }
            return list;
        }

        void WriteList(string file, List<Dictionary<string, object>> list)
        {
            File.WriteAllText(file, Json.Serialize(list), new UTF8Encoding(false));
            WriteClientJs();
            RefreshMods();
        }

        void RefreshMods()
        {
            int patches = ReadList(ModsManifest).Count, por = 0, lg = 0;
            foreach (var m in ReadList(ImgManifest)) { if ((string)m["kind"] == "logo") lg++; else por++; }
            lblMods.Text = patches + " patch" + (patches > 1 ? "s" : "") + " · " + por + " portrait" + (por > 1 ? "s" : "") + " · " + lg + " logo" + (lg > 1 ? "s" : "") + " installés";
        }

        void AddPatch()
        {
            using (var f = new OpenFileDialog { Filter = "Patch JSON (*.json)|*.json", Title = "Choisis un patch de clubs ou de joueurs", Multiselect = true })
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                var list = ReadList(ModsManifest);
                int n = 0;
                foreach (var path in f.FileNames)
                {
                    string text;
                    try { text = File.ReadAllText(path, Encoding.UTF8); Json.DeserializeObject(text); }
                    catch { MessageBox.Show(this, Path.GetFileName(path) + " n'est pas un JSON valide.", "Clutch Division", MessageBoxButtons.OK, MessageBoxIcon.Warning); continue; }
                    if (Regex.IsMatch(text, "\"app\"\\s*:\\s*\"clutch-division\""))
                    {
                        if (MessageBox.Show(this, Path.GetFileName(path) + " est une sauvegarde complète, pas un patch.\n\nL'importer comme sauvegarde ?", "Clutch Division", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) ImportSaveFile(path);
                        continue;
                    }
                    string game = AskGame(Path.GetFileNameWithoutExtension(path));
                    if (game == null) continue;
                    string id = Hash(text + DateTime.UtcNow.Ticks);
                    File.Copy(path, Path.Combine(ModsDir, id + ".json"), true);
                    var m = new Dictionary<string, object>();
                    m["id"] = id; m["name"] = Path.GetFileNameWithoutExtension(path); m["game"] = game; m["on"] = true; m["added"] = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                    list.Add(m);
                    n++;
                }
                WriteList(ModsManifest, list);
                if (n > 0) Status(n + " patch" + (n > 1 ? "s" : "") + " ajouté" + (n > 1 ? "s" : "") + " : installé" + (n > 1 ? "s" : "") + " au prochain lancement.", Ui.Good);
            }
        }

        void AddImages(string kind)
        {
            using (var f = new OpenFileDialog { Filter = "Images (*.png;*.jpg;*.jpeg;*.webp;*.gif)|*.png;*.jpg;*.jpeg;*.webp;*.gif", Title = kind == "logo" ? "Logos : nomme chaque image comme le club ou son sigle" : "Portraits : nomme chaque image comme le joueur", Multiselect = true })
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                var list = ReadList(ImgManifest);
                int n = 0, bad = 0;
                foreach (var path in f.FileNames)
                {
                    string data = ImageToDataUrl(path, kind == "logo" ? 160 : 128);
                    if (data == null) { bad++; continue; }
                    string name = Path.GetFileNameWithoutExtension(path);
                    list.RemoveAll(x => (string)x["kind"] == kind && string.Equals((string)x["name"], name, StringComparison.OrdinalIgnoreCase));
                    string id = Hash(kind + name + DateTime.UtcNow.Ticks);
                    File.WriteAllText(Path.Combine(ImgDir, id + ".txt"), data, new UTF8Encoding(false));
                    var m = new Dictionary<string, object>();
                    m["id"] = id; m["kind"] = kind; m["name"] = name; m["added"] = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                    list.Add(m);
                    n++;
                }
                WriteList(ImgManifest, list);
                Status(n + (kind == "logo" ? " logo" : " portrait") + (n > 1 ? "s" : "") + " ajouté" + (n > 1 ? "s" : "") + (bad > 0 ? " (" + bad + " image(s) illisible(s))" : "") + " : installé" + (n > 1 ? "s" : "") + " au prochain lancement.", bad > 0 ? Ui.Warn : Ui.Good);
            }
        }

        static string ImageToDataUrl(string path, int max)
        {
            try
            {
                using (var src = Image.FromFile(path))
                {
                    float k = Math.Min(1f, (float)max / Math.Max(src.Width, src.Height));
                    int w = Math.Max(1, (int)(src.Width * k)), h = Math.Max(1, (int)(src.Height * k));
                    using (var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb))
                    {
                        using (var g = Graphics.FromImage(bmp))
                        {
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            g.SmoothingMode = SmoothingMode.HighQuality;
                            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            g.DrawImage(src, 0, 0, w, h);
                        }
                        using (var ms = new MemoryStream()) { bmp.Save(ms, ImageFormat.Png); return "data:image/png;base64," + Convert.ToBase64String(ms.ToArray()); }
                    }
                }
            }
            catch { return null; }
        }

        string AskGame(string name)
        {
            using (var dlg = new Form())
            {
                dlg.Text = "Pour quel jeu ?";
                dlg.BackColor = Color.FromArgb(22, 25, 40);
                dlg.ForeColor = Ui.Text;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MinimizeBox = false; dlg.MaximizeBox = false;
                dlg.ClientSize = new Size(440, 150);
                dlg.Controls.Add(Ui.Lbl("« " + name + " » est un patch pour quel mode ?", Ui.Body(10.5f), Ui.Text, 20, 18, 400, 44));
                string res = null;
                var vl = new UiButton("VL Manager (5v5)", Ui.Red) { Location = new Point(20, 80), Size = new Size(190, 44) };
                var lr = new UiButton("LR Manager (3v3)", Ui.Blue) { Location = new Point(230, 80), Size = new Size(190, 44) };
                vl.Click += delegate { res = "vl"; dlg.Close(); };
                lr.Click += delegate { res = "lr"; dlg.Close(); };
                dlg.Controls.Add(vl);
                dlg.Controls.Add(lr);
                dlg.ShowDialog(this);
                return res;
            }
        }

        void ManageMods()
        {
            using (var dlg = new Form())
            {
                dlg.Text = "Patchs, portraits et logos";
                dlg.BackColor = Color.FromArgb(22, 25, 40);
                dlg.ForeColor = Ui.Text;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MinimizeBox = false; dlg.MaximizeBox = false;
                dlg.ClientSize = new Size(620, 420);
                var lv = new ListView { View = View.Details, FullRowSelect = true, CheckBoxes = true, BackColor = Color.FromArgb(31, 35, 52), ForeColor = Ui.Text, BorderStyle = BorderStyle.None, Font = Ui.Body(10f), HeaderStyle = ColumnHeaderStyle.Nonclickable };
                lv.SetBounds(16, 16, 588, 330);
                lv.Columns.Add("Nom", 260); lv.Columns.Add("Type", 170); lv.Columns.Add("Ajouté le", 140);
                foreach (var m in ReadList(ModsManifest))
                {
                    var it = new ListViewItem((string)m["name"]);
                    it.SubItems.Add("Patch " + ((string)m["game"] == "lr" ? "LR Manager" : "VL Manager"));
                    it.SubItems.Add(m.ContainsKey("added") ? (string)m["added"] : "");
                    it.Checked = m.ContainsKey("on") && (bool)m["on"];
                    it.Tag = "p:" + m["id"];
                    lv.Items.Add(it);
                }
                foreach (var m in ReadList(ImgManifest))
                {
                    var it = new ListViewItem((string)m["name"]);
                    it.SubItems.Add((string)m["kind"] == "logo" ? "Logo de club" : "Portrait");
                    it.SubItems.Add(m.ContainsKey("added") ? (string)m["added"] : "");
                    it.Checked = true;
                    it.Tag = "i:" + m["id"];
                    lv.Items.Add(it);
                }
                var del = new UiButton("Supprimer la sélection", Ui.Chip) { Location = new Point(16, 360), Size = new Size(220, 42) };
                var ok = new UiButton("Fermer", Ui.Red) { Location = new Point(484, 360), Size = new Size(120, 42) };
                del.Click += delegate
                {
                    var ids = new List<string>();
                    foreach (ListViewItem it in lv.SelectedItems) ids.Add((string)it.Tag);
                    if (ids.Count == 0) return;
                    var mods = ReadList(ModsManifest).FindAll(m => !ids.Contains("p:" + m["id"]));
                    var imgs = ReadList(ImgManifest).FindAll(m => !ids.Contains("i:" + m["id"]));
                    foreach (var id in ids)
                    {
                        string f = id.StartsWith("p:") ? Path.Combine(ModsDir, id.Substring(2) + ".json") : Path.Combine(ImgDir, id.Substring(2) + ".txt");
                        try { File.Delete(f); } catch { }
                    }
                    foreach (ListViewItem it in lv.SelectedItems) lv.Items.Remove(it);
                    File.WriteAllText(ImgManifest, Json.Serialize(imgs), new UTF8Encoding(false));
                    WriteList(ModsManifest, mods);
                };
                ok.Click += delegate { dlg.Close(); };
                dlg.Controls.Add(lv);
                dlg.Controls.Add(Ui.Lbl("Décocher un patch le met en pause. Ce qui est déjà installé dans le jeu y reste : retire-le dans Mods & données si besoin.", Ui.Body(8.5f), Ui.Dim, 246, 360, 230, 44));
                dlg.Controls.Add(del);
                dlg.Controls.Add(ok);
                dlg.FormClosing += delegate
                {
                    var mods = ReadList(ModsManifest);
                    foreach (ListViewItem it in lv.Items)
                        foreach (var m in mods) if ("p:" + m["id"] == (string)it.Tag) m["on"] = it.Checked;
                    WriteList(ModsManifest, mods);
                };
                dlg.ShowDialog(this);
            }
        }

        // ------------------------------------------------------------ sauvegardes
        void ImportSave()
        {
            using (var f = new OpenFileDialog { Filter = "Export Clutch Division (*.json)|*.json", Title = "Choisis le fichier « Exporter mes données »" })
                if (f.ShowDialog(this) == DialogResult.OK) ImportSaveFile(f.FileName);
        }

        void ImportSaveFile(string path)
        {
            try
            {
                string text = File.ReadAllText(path, Encoding.UTF8);
                var o = Json.DeserializeObject(text) as Dictionary<string, object>;
                if (o == null || !o.ContainsKey("app") || (o["app"] as string) != "clutch-division" || !o.ContainsKey("data"))
                {
                    MessageBox.Show(this, "Ce fichier ne vient pas de « Exporter mes données » de Clutch Division.", "Clutch Division", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                File.Copy(path, RestoreFile, true);
                File.SetLastWriteTimeUtc(RestoreFile, DateTime.UtcNow);
                WriteClientJs();
                RefreshRestore();
                Status("Sauvegarde prête : elle sera chargée quand tu cliqueras sur JOUER.", Ui.Good);
            }
            catch (Exception ex) { Status("Import impossible : " + ex.Message, Ui.Warn); }
        }

        void CancelImport()
        {
            try { if (File.Exists(RestoreFile)) File.Delete(RestoreFile); } catch { }
            WriteClientJs();
            RefreshRestore();
        }

        void RefreshRestore()
        {
            bool has = File.Exists(RestoreFile);
            lblRestore.Text = has ? "Sauvegarde importée le " + File.GetLastWriteTime(RestoreFile).ToString("dd/MM/yyyy à HH:mm") + " (" + Math.Max(1, new FileInfo(RestoreFile).Length / 1024) + " Ko). Elle est chargée une seule fois, au lancement suivant." : "Aucune sauvegarde importée.";
            lblRestore.ForeColor = has ? Ui.Good : Ui.Dim;
        }

        // ------------------------------------------------------------ installation du lanceur
        void InstallLauncher()
        {
            try
            {
                string dir = Path.Combine(Root, "client");
                Directory.CreateDirectory(dir);
                string target = Path.Combine(dir, "ClutchDivision.exe");
                if (!string.Equals(Path.GetFullPath(Application.ExecutablePath), Path.GetFullPath(target), StringComparison.OrdinalIgnoreCase)) File.Copy(Application.ExecutablePath, target, true);
                Shortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Clutch Division.lnk"), target);
                string start = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Clutch Division");
                Directory.CreateDirectory(start);
                Shortcut(Path.Combine(start, "Clutch Division.lnk"), target);
                if (!IsInstalled() && BundledGameDir() != null) InstallFromFolder(BundledGameDir());
                Status("Installé : raccourcis sur le Bureau et dans le menu Démarrer.", Ui.Good);
            }
            catch (Exception ex) { Status("Installation impossible : " + ex.Message, Ui.Warn); }
        }

        static void Shortcut(string lnk, string target)
        {
            var t = Type.GetTypeFromProgID("WScript.Shell");
            object sh = Activator.CreateInstance(t);
            object sc = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, sh, new object[] { lnk });
            var st = sc.GetType();
            st.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { target });
            st.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[] { Path.GetDirectoryName(target) });
            st.InvokeMember("IconLocation", BindingFlags.SetProperty, null, sc, new object[] { target + ",0" });
            st.InvokeMember("Description", BindingFlags.SetProperty, null, sc, new object[] { "Clutch Division" });
            st.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
        }

        static void OpenFolder(string d) { try { Directory.CreateDirectory(d); Process.Start("explorer.exe", "\"" + d + "\""); } catch { } }
        static void Open(string url) { try { Process.Start(url); } catch { } }

        // ------------------------------------------------------------ vérification automatique (dossier de test via CD_CLIENT_ROOT)
        public int SelfTest(string log)
        {
            var sb = new StringBuilder();
            int fails = 0;
            try
            {
                sb.AppendLine("root=" + Root);
                string b = BundledGameDir();
                if (b != null) { InstallFromFolder(b); sb.AppendLine("installed(local)=" + InstalledVersion()); }
                sb.AppendLine("browser=" + (FindBrowser() ?? "none"));
                string js = File.ReadAllText(Path.Combine(GameDir, "cd-client.js"), Encoding.UTF8);
                sb.AppendLine("cd-client.js bytes=" + js.Length + " mods=" + ReadList(ModsManifest).Count + " images=" + ReadList(ImgManifest).Count + " restore=" + File.Exists(RestoreFile));
                using (var wc = Web())
                {
                    var m = Regex.Match(wc.DownloadString(Raw("README.md")), @"\*\*Version ([0-9.]+)\*\*");
                    sb.AppendLine("latest=" + (m.Success ? m.Groups[1].Value : "?"));
                    try { sb.AppendLine("news=" + NewsFrom(wc.DownloadString(Raw("PATCHNOTES.md")))); } catch (Exception ex) { sb.AppendLine("news=ERR " + ex.Message); }
                    string zip = Path.Combine(Root, "telechargement.zip");
                    wc.DownloadFile("https://codeload.github.com/" + Repo + "/zip/refs/heads/main", zip);
                    InstallFromZip(zip);
                    File.Delete(zip);
                    sb.AppendLine("installed(github)=" + InstalledVersion() + " trophies=" + Directory.GetFiles(Path.Combine(GameDir, "trophies"), "*.js").Length);
                }
            }
            catch (Exception ex) { fails++; sb.AppendLine("ERREUR " + ex); }
            File.WriteAllText(log, sb.ToString(), new UTF8Encoding(false));
            return fails;
        }
    }

    // ------------------------------------------------------------------ illustration de fond (dessinée, sans image externe)
    static class Art
    {
        public static Bitmap Render(int W, int H)
        {
            var bmp = new Bitmap(W, H);
            var rnd = new Random(2026);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var bg = new LinearGradientBrush(new Rectangle(0, 0, W, H), Color.FromArgb(12, 14, 30), Color.FromArgb(26, 30, 72), 20f)) g.FillRectangle(bg, 0, 0, W, H);
                Glow(g, W * .74f, H * .40f, 430, Color.FromArgb(70, 70, 90, 200));
                Glow(g, W * .92f, H * .14f, 260, Color.FromArgb(60, 255, 70, 85));

                // faisceaux de projecteurs depuis la scène
                Beam(g, new PointF(W * .70f, H * 1.02f), new PointF(W * .48f, -40), 70, Color.FromArgb(70, 80, 220, 255));
                Beam(g, new PointF(W * .80f, H * 1.02f), new PointF(W * 1.02f, -40), 60, Color.FromArgb(60, 255, 90, 110));
                Beam(g, new PointF(W * .62f, H * 1.02f), new PointF(W * .30f, H * .05f), 50, Color.FromArgb(45, 47, 139, 255));
                Beam(g, new PointF(W * .90f, H * 1.02f), new PointF(W * .70f, -60), 46, Color.FromArgb(55, 120, 230, 255));

                // spots
                foreach (var s in new[] { new PointF(W * .93f, H * .30f), new PointF(W * .72f, H * .52f), new PointF(W * .86f, H * .64f), new PointF(W * .58f, H * .60f) }) Spot(g, s, 26);

                // cartes de joueurs qui volent (comme les feuilles de match)
                Card(g, W * .80f, H * .26f, 150, 190, -18f, Ui.Red);
                Card(g, W * .66f, H * .66f, 120, 150, 14f, Ui.Blue);
                Card(g, W * .93f, H * .62f, 170, 210, 24f, Ui.Red);
                Card(g, W * .70f, H * .06f, 90, 110, -32f, Ui.Blue);
                Card(g, W * .58f, H * .30f, 70, 88, 20f, Color.FromArgb(255, 200, 120));

                // foule
                for (int i = 0; i < 2600; i++)
                {
                    float x = W * .45f + (float)rnd.NextDouble() * W * .58f;
                    float y = H * .70f + (float)Math.Pow(rnd.NextDouble(), .8) * H * .32f;
                    if (y < H * .70f + (x - W * .45f) * -.05f) continue;
                    int a = rnd.Next(60, 220);
                    Color c = rnd.Next(4) == 0 ? Color.FromArgb(a, 255, 205, 120) : rnd.Next(3) == 0 ? Color.FromArgb(a, 255, 90, 110) : Color.FromArgb(a, 110, 220, 255);
                    using (var b = new SolidBrush(c)) g.FillEllipse(b, x, y, 2.2f, 2.2f);
                }
                using (var floor = new LinearGradientBrush(new RectangleF(0, H * .8f, W, H * .2f), Color.FromArgb(0, 8, 10, 22), Color.FromArgb(150, 8, 10, 22), LinearGradientMode.Vertical)) g.FillRectangle(floor, 0, H * .8f, W, H * .2f);

                // fondu sombre à gauche pour la lisibilité
                var blend = new ColorBlend { Colors = new[] { Color.FromArgb(250, 11, 13, 28), Color.FromArgb(235, 11, 13, 28), Color.FromArgb(120, 11, 13, 28), Color.FromArgb(0, 11, 13, 28) }, Positions = new[] { 0f, .42f, .62f, 1f } };
                using (var fade = new LinearGradientBrush(new Rectangle(0, 0, (int)(W * .82f) + 40, H), Color.Black, Color.Black, LinearGradientMode.Horizontal) { InterpolationColors = blend }) g.FillRectangle(fade, 0, 0, W * .82f, H);
                // grain léger
                for (int i = 0; i < 9000; i++)
                    using (var b = new SolidBrush(Color.FromArgb(rnd.Next(4, 12), 255, 255, 255))) g.FillRectangle(b, rnd.Next(W), rnd.Next(H), 1, 1);
            }
            return bmp;
        }

        static void Glow(Graphics g, float x, float y, float r, Color c)
        {
            using (var p = new GraphicsPath())
            {
                p.AddEllipse(x - r, y - r, r * 2, r * 2);
                using (var b = new PathGradientBrush(p) { CenterColor = c, SurroundColors = new[] { Color.FromArgb(0, c) } }) g.FillPath(b, p);
            }
        }

        static void Beam(Graphics g, PointF from, PointF to, float width, Color c)
        {
            float dx = to.X - from.X, dy = to.Y - from.Y, len = (float)Math.Sqrt(dx * dx + dy * dy), nx = -dy / len, ny = dx / len;
            var pts = new[] { new PointF(from.X + nx * 4, from.Y + ny * 4), new PointF(from.X - nx * 4, from.Y - ny * 4), new PointF(to.X - nx * width, to.Y - ny * width), new PointF(to.X + nx * width, to.Y + ny * width) };
            using (var b = new LinearGradientBrush(from, to, c, Color.FromArgb(0, c))) g.FillPolygon(b, pts);
        }

        static void Spot(Graphics g, PointF c, float r)
        {
            Glow(g, c.X, c.Y, r * 2.6f, Color.FromArgb(120, 140, 230, 255));
            using (var b = new SolidBrush(Color.FromArgb(235, 225, 250, 255))) g.FillEllipse(b, c.X - r * .45f, c.Y - r * .45f, r * .9f, r * .9f);
        }

        static void Card(Graphics g, float cx, float cy, float w, float h, float angle, Color edge)
        {
            var st = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(angle);
            var r = new RectangleF(-w / 2, -h / 2, w, h);
            using (var shadow = Ui.Round(new RectangleF(r.X + 6, r.Y + 10, w, h), 8)) using (var sb = new SolidBrush(Color.FromArgb(70, 0, 0, 0))) g.FillPath(sb, shadow);
            using (var p = Ui.Round(r, 8))
            {
                using (var fill = new LinearGradientBrush(r, Color.FromArgb(235, 36, 44, 70), Color.FromArgb(235, 20, 24, 44), LinearGradientMode.Vertical)) g.FillPath(fill, p);
                using (var pen = new Pen(Color.FromArgb(220, edge), Math.Max(2f, w / 40))) g.DrawPath(pen, p);
            }
            using (var head = new SolidBrush(Color.FromArgb(90, edge))) g.FillEllipse(head, -w * .16f, r.Y + h * .12f, w * .32f, w * .32f);
            using (var line = new SolidBrush(Color.FromArgb(120, 200, 215, 240)))
                for (int i = 0; i < 4; i++) g.FillRectangle(line, r.X + w * .14f, r.Y + h * (.56f + i * .1f), w * (i % 2 == 0 ? .72f : .5f), Math.Max(2f, h / 60));
            g.Restore(st);
        }
    }
}
