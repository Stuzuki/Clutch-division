// Clutch Division — client PC (Windows, .NET Framework 4.5+)
// Installe et met à jour le jeu depuis GitHub, gère les mods et l'import de sauvegarde, lance le jeu dans sa propre fenêtre.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Clutch Division")]
[assembly: AssemblyProduct("Clutch Division — client PC")]
[assembly: AssemblyVersion("1.0.0.0")]

namespace ClutchDivision
{
    static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length >= 2 && args[0] == "--selftest") return new MainForm().SelfTest(args[1]);
            if (args.Length >= 2 && args[0] == "--shot")
            {
                var f = new MainForm { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000), ShowInTaskbar = false };
                f.Shown += delegate
                {
                    f.Refresh();
                    if (args.Length >= 3) f.ShowTab(int.Parse(args[2]));
                    Application.DoEvents();
                    using (var bmp = new Bitmap(f.Width, f.Height)) { f.DrawToBitmap(bmp, new Rectangle(0, 0, f.Width, f.Height)); bmp.Save(args[1]); }
                    f.Close();
                };
                Application.Run(f);
                return 0;
            }
            Application.Run(new MainForm());
            return 0;
        }
    }

    static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(15, 17, 21);
        public static readonly Color Panel = Color.FromArgb(23, 26, 33);
        public static readonly Color Panel2 = Color.FromArgb(31, 35, 44);
        public static readonly Color Line = Color.FromArgb(44, 49, 60);
        public static readonly Color Text = Color.FromArgb(236, 238, 242);
        public static readonly Color Dim = Color.FromArgb(150, 156, 170);
        public static readonly Color Accent = Color.FromArgb(255, 70, 85);
        public static readonly Color Good = Color.FromArgb(52, 211, 153);
        public static readonly Color Warn = Color.FromArgb(245, 158, 11);

        public static Button Btn(string text, bool primary)
        {
            var b = new Button();
            b.Text = text;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = primary ? 0 : 1;
            b.FlatAppearance.BorderColor = Line;
            b.BackColor = primary ? Accent : Panel2;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI Semibold", 10f);
            b.Cursor = Cursors.Hand;
            b.Height = 38;
            return b;
        }

        public static Label Lbl(string text, float size, Color color, bool bold)
        {
            var l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            l.Font = new Font(bold ? "Segoe UI Semibold" : "Segoe UI", size);
            return l;
        }
    }

    class MainForm : Form
    {
        const string Repo = "Stuzuki/Clutch-division";
        const string ClientVersion = "1.0.0";

        readonly string Root, GameDir, ModsDir, ProfileDir, SavesDir, ModsManifest, RestoreFile;
        readonly JavaScriptSerializer Json = new JavaScriptSerializer();

        Label lblInstalled, lblLatest, lblStatus, lblRestore, lblBrowser;
        Button btnPlay, btnUpdate;
        ListView lvMods;
        Panel pageMods, pageSaves, pageOptions;
        readonly List<Button> tabButtons = new List<Button>();
        string latestVersion;
        volatile bool busy;

        public MainForm()
        {
            Json.MaxJsonLength = int.MaxValue;
            Root = Environment.GetEnvironmentVariable("CD_CLIENT_ROOT");
            if (string.IsNullOrEmpty(Root)) Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ClutchDivision");
            GameDir = Path.Combine(Root, "game");
            ModsDir = Path.Combine(Root, "mods");
            ProfileDir = Path.Combine(Root, "profile");
            SavesDir = Path.Combine(Root, "saves");
            ModsManifest = Path.Combine(ModsDir, "mods.json");
            RestoreFile = Path.Combine(SavesDir, "import.json");
            Directory.CreateDirectory(Root);
            Directory.CreateDirectory(ModsDir);
            Directory.CreateDirectory(SavesDir);

            Text = "Clutch Division";
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            BackColor = Theme.Bg;
            ForeColor = Theme.Text;
            Font = new Font("Segoe UI", 10f);
            ClientSize = new Size(980, 620);
            MinimumSize = new Size(860, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BuildUi();
            Shown += delegate { Startup(); };
        }

        // ---------------------------------------------------------------- interface
        void BuildUi()
        {
            var header = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Theme.Panel };
            header.Paint += delegate (object s, PaintEventArgs e) { e.Graphics.FillRectangle(new SolidBrush(Theme.Accent), 0, header.Height - 3, header.Width, 3); };
            var title = Theme.Lbl("CLUTCH DIVISION", 24f, Color.White, true);
            title.Location = new Point(28, 14);
            var sub = Theme.Lbl("Client PC · VL Manager et LR Manager", 10f, Theme.Dim, false);
            sub.Location = new Point(32, 58);
            header.Controls.Add(title);
            header.Controls.Add(sub);

            var left = new Panel { Dock = DockStyle.Left, Width = 300, BackColor = Theme.Bg, Padding = new Padding(24, 24, 12, 24) };
            btnPlay = Theme.Btn("JOUER", true);
            btnPlay.Font = new Font("Segoe UI Black", 16f);
            btnPlay.Height = 64;
            btnPlay.SetBounds(24, 24, 252, 64);
            btnPlay.Click += delegate { Play(); };
            btnUpdate = Theme.Btn("Installer le jeu", false);
            btnUpdate.SetBounds(24, 100, 252, 40);
            btnUpdate.Click += delegate { InstallOnline(); };
            lblInstalled = Theme.Lbl("Version installée : —", 10f, Theme.Text, false);
            lblInstalled.Location = new Point(26, 156);
            lblLatest = Theme.Lbl("Dernière version : recherche…", 10f, Theme.Dim, false);
            lblLatest.Location = new Point(26, 180);
            lblStatus = new Label { AutoSize = false, ForeColor = Theme.Dim, BackColor = Color.Transparent, Font = new Font("Segoe UI", 9.5f) };
            lblStatus.SetBounds(26, 214, 250, 120);
            var note = new Label { AutoSize = false, ForeColor = Theme.Dim, BackColor = Color.Transparent, Font = new Font("Segoe UI", 9f),
                Text = "Le jeu s'ouvre dans sa propre fenêtre. Les graphismes 3D et les mises à jour ont besoin d'Internet." };
            note.SetBounds(26, 350, 250, 60);
            left.Controls.AddRange(new Control[] { btnPlay, btnUpdate, lblInstalled, lblLatest, lblStatus, note });

            var right = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Bg, Padding = new Padding(12, 20, 24, 24) };
            var tabs = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, BackColor = Theme.Bg, Padding = new Padding(0) };
            var body = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Panel, Padding = new Padding(20) };
            pageMods = BuildModsPage();
            pageSaves = BuildSavesPage();
            pageOptions = BuildOptionsPage();
            body.Controls.Add(pageMods);
            body.Controls.Add(pageSaves);
            body.Controls.Add(pageOptions);
            foreach (var t in new[] { new KeyValuePair<string, Panel>("Mods", pageMods), new KeyValuePair<string, Panel>("Sauvegardes", pageSaves), new KeyValuePair<string, Panel>("Options", pageOptions) })
            {
                var page = t.Value;
                var b = Theme.Btn(t.Key, false);
                b.Width = 150;
                b.Margin = new Padding(0, 0, 8, 6);
                b.Click += delegate { ShowPage(page, (Button)null); };
                b.Tag = page;
                tabButtons.Add(b);
                tabs.Controls.Add(b);
            }
            right.Controls.Add(body);
            right.Controls.Add(tabs);

            Controls.Add(right);
            Controls.Add(left);
            Controls.Add(header);
            ShowPage(pageMods, null);
        }

        void ShowPage(Panel page, Button unused)
        {
            pageMods.Visible = page == pageMods;
            pageSaves.Visible = page == pageSaves;
            pageOptions.Visible = page == pageOptions;
            foreach (var b in tabButtons)
            {
                bool on = b.Tag == page;
                b.BackColor = on ? Theme.Accent : Theme.Panel2;
                b.FlatAppearance.BorderSize = on ? 0 : 1;
            }
        }

        public void ShowTab(int i) { ShowPage(i == 1 ? pageSaves : i == 2 ? pageOptions : pageMods, null); }

        Panel Page()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Panel };
            p.ControlAdded += delegate (object s, ControlEventArgs e) { var l = e.Control as Label; if (l != null) l.UseMnemonic = false; };
            p.Resize += delegate { foreach (Control c in p.Controls) { var l = c as Label; if (l != null && !l.AutoSize) l.Width = Math.Max(120, p.ClientSize.Width - l.Left); } };
            return p;
        }

        Panel BuildModsPage()
        {
            var p = Page();
            var h = Theme.Lbl("Mods installés", 13f, Color.White, true);
            h.Location = new Point(0, 0);
            var d = new Label { AutoSize = false, ForeColor = Theme.Dim, Font = new Font("Segoe UI", 9.5f),
                Text = "Ajoute tes packs de clubs et de joueurs (fichiers JSON, même format que « Importer » dans le jeu). Le jeu les installe tout seul au prochain lancement ; ils s'appliquent aux nouvelles parties. L'import depuis le jeu reste possible." };
            d.SetBounds(0, 30, 600, 56);
            d.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lvMods = new ListView { View = View.Details, FullRowSelect = true, CheckBoxes = true, HeaderStyle = ColumnHeaderStyle.Nonclickable, BackColor = Theme.Panel2, ForeColor = Theme.Text, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 10f) };
            lvMods.OwnerDraw = true;
            lvMods.DrawColumnHeader += delegate (object s, DrawListViewColumnHeaderEventArgs e)
            {
                e.Graphics.FillRectangle(new SolidBrush(Theme.Line), e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Header.Text, new Font("Segoe UI Semibold", 9.5f), new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height), Theme.Dim, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            };
            lvMods.DrawItem += delegate (object s, DrawListViewItemEventArgs e) { e.DrawDefault = true; };
            lvMods.DrawSubItem += delegate (object s, DrawListViewSubItemEventArgs e) { e.DrawDefault = true; };
            lvMods.Columns.Add("Nom", 260);
            lvMods.Columns.Add("Jeu", 120);
            lvMods.Columns.Add("Ajouté le", 140);
            lvMods.Resize += delegate { lvMods.Columns[0].Width = Math.Max(160, lvMods.ClientSize.Width - 262); };
            lvMods.SetBounds(0, 92, 600, 300);
            lvMods.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvMods.ItemChecked += delegate (object s, ItemCheckedEventArgs e) { if (!loadingMods) SaveModStates(); };
            var add = Theme.Btn("Ajouter un mod…", true);
            add.SetBounds(0, 404, 170, 38);
            add.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            add.Click += delegate { AddMod(); };
            var del = Theme.Btn("Supprimer", false);
            del.SetBounds(180, 404, 120, 38);
            del.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            del.Click += delegate { DeleteMod(); };
            var open = Theme.Btn("Ouvrir le dossier", false);
            open.SetBounds(310, 404, 160, 38);
            open.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            open.Click += delegate { OpenFolder(ModsDir); };
            p.Controls.AddRange(new Control[] { h, d, lvMods, add, del, open });
            return p;
        }

        Panel BuildSavesPage()
        {
            var p = Page();
            var h = Theme.Lbl("Sauvegardes", 13f, Color.White, true);
            h.Location = new Point(0, 0);
            var d = new Label { AutoSize = false, ForeColor = Theme.Dim, Font = new Font("Segoe UI", 9.5f),
                Text = "Le client a ses propres sauvegardes, séparées de ton navigateur.\n\n1. Dans ton navigateur (ou sur claude.ai), ouvre Mods & données → « Exporter mes données ».\n2. Ici, clique sur « Importer une sauvegarde » et choisis ce fichier.\n3. Lance le jeu : ta partie est chargée automatiquement (l'ancienne partie du client est gardée en copie de secours).\n\nPour exporter depuis le client, utilise « Exporter mes données » dans le jeu : le fichier arrive dans tes Téléchargements." };
            d.SetBounds(0, 30, 600, 190);
            d.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            var imp = Theme.Btn("Importer une sauvegarde…", true);
            imp.SetBounds(0, 230, 210, 38);
            imp.Click += delegate { ImportSave(); };
            var cancel = Theme.Btn("Annuler l'import", false);
            cancel.SetBounds(220, 230, 150, 38);
            cancel.Click += delegate { CancelImport(); };
            var dl = Theme.Btn("Ouvrir les Téléchargements", false);
            dl.SetBounds(380, 230, 210, 38);
            dl.Click += delegate { OpenFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads")); };
            lblRestore = new Label { AutoSize = false, ForeColor = Theme.Dim, Font = new Font("Segoe UI", 9.5f) };
            lblRestore.SetBounds(0, 282, 600, 60);
            lblRestore.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            p.Controls.AddRange(new Control[] { h, d, imp, cancel, dl, lblRestore });
            return p;
        }

        Panel BuildOptionsPage()
        {
            var p = Page();
            var h = Theme.Lbl("Options", 13f, Color.White, true);
            h.Location = new Point(0, 0);
            lblBrowser = new Label { AutoSize = false, ForeColor = Theme.Dim, Font = new Font("Segoe UI", 9.5f) };
            lblBrowser.SetBounds(0, 32, 600, 44);
            int y = 84;
            Action<string, EventHandler> add = delegate (string text, EventHandler click)
            {
                var b = Theme.Btn(text, false);
                b.SetBounds(0, y, 330, 38);
                b.Click += click;
                p.Controls.Add(b);
                y += 46;
            };
            add("Installer Clutch Division sur ce PC (raccourcis)", delegate { InstallClient(); });
            add("Réinstaller le jeu depuis GitHub", delegate { InstallOnline(); });
            add("Installer le jeu depuis un dossier…", delegate { InstallFromFolderPick(); });
            add("Ouvrir le dossier du jeu", delegate { OpenFolder(Root); });
            add("Page GitHub du jeu", delegate { Open("https://github.com/" + Repo); });
            var v = Theme.Lbl("Client " + ClientVersion + " · dossier : " + Root, 9f, Theme.Dim, false);
            v.Location = new Point(0, y + 8);
            p.Controls.Add(h);
            p.Controls.Add(lblBrowser);
            p.Controls.Add(v);
            return p;
        }

        void Status(string text, Color c)
        {
            if (InvokeRequired) { BeginInvoke(new Action(delegate { Status(text, c); })); return; }
            lblStatus.Text = text;
            lblStatus.ForeColor = c;
        }

        // ---------------------------------------------------------------- démarrage
        void Startup()
        {
            RefreshInstalled();
            LoadMods();
            RefreshRestore();
            string br = FindBrowser();
            lblBrowser.Text = br != null ? "Navigateur utilisé pour la fenêtre de jeu : " + br : "Aucun navigateur Edge ou Chrome trouvé : installe Microsoft Edge pour jouer.";
            if (!IsInstalled())
            {
                string bundled = BundledGameDir();
                if (bundled != null)
                {
                    try { InstallFromFolder(bundled); Status("Jeu installé depuis le dossier du client.", Theme.Good); }
                    catch (Exception ex) { Status("Installation locale impossible : " + ex.Message, Theme.Warn); }
                    RefreshInstalled();
                }
            }
            CheckLatest();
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

        void RefreshInstalled()
        {
            if (InvokeRequired) { BeginInvoke(new Action(RefreshInstalled)); return; }
            string v = InstalledVersion();
            lblInstalled.Text = "Version installée : " + (v ?? "aucune");
            btnPlay.Enabled = v != null;
            btnPlay.BackColor = v != null ? Theme.Accent : Theme.Panel2;
            UpdateButton();
        }

        void UpdateButton()
        {
            string v = InstalledVersion();
            if (v == null) { btnUpdate.Text = "Installer le jeu"; btnUpdate.BackColor = Theme.Accent; return; }
            bool newer = latestVersion != null && CompareVersions(latestVersion, v) > 0;
            btnUpdate.Text = newer ? "Mettre à jour (" + latestVersion + ")" : "Rechercher une mise à jour";
            btnUpdate.BackColor = newer ? Theme.Accent : Theme.Panel2;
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
            var wc = new WebClient();
            wc.Encoding = Encoding.UTF8;
            wc.Headers.Add("User-Agent", "ClutchDivisionClient");
            return wc;
        }

        void CheckLatest()
        {
            new Thread(delegate ()
            {
                try
                {
                    string readme;
                    using (var wc = Web()) readme = wc.DownloadString("https://raw.githubusercontent.com/" + Repo + "/main/README.md");
                    var m = Regex.Match(readme, @"\*\*Version ([0-9.]+)\*\*");
                    latestVersion = m.Success ? m.Groups[1].Value : null;
                    BeginInvoke(new Action(delegate
                    {
                        lblLatest.Text = "Dernière version : " + (latestVersion ?? "inconnue");
                        UpdateButton();
                        string v = InstalledVersion();
                        if (v != null && latestVersion != null && CompareVersions(latestVersion, v) > 0) Status("Une mise à jour est disponible.", Theme.Warn);
                    }));
                }
                catch
                {
                    BeginInvoke(new Action(delegate { lblLatest.Text = "Dernière version : hors ligne"; }));
                }
            }) { IsBackground = true }.Start();
        }

        // ---------------------------------------------------------------- installation du jeu
        void InstallOnline()
        {
            if (busy) return;
            busy = true;
            btnUpdate.Enabled = false;
            btnPlay.Enabled = false;
            Status("Téléchargement du jeu depuis GitHub…", Theme.Dim);
            new Thread(delegate ()
            {
                string zip = Path.Combine(Root, "telechargement.zip");
                try
                {
                    using (var wc = Web())
                    {
                        wc.DownloadProgressChanged += delegate (object s, DownloadProgressChangedEventArgs e)
                        {
                            Status("Téléchargement du jeu : " + (e.BytesReceived / 1048576) + " Mo…", Theme.Dim);
                        };
                        var done = new ManualResetEvent(false);
                        Exception err = null;
                        wc.DownloadFileCompleted += delegate (object s, System.ComponentModel.AsyncCompletedEventArgs e) { err = e.Error; done.Set(); };
                        wc.DownloadFileAsync(new Uri("https://codeload.github.com/" + Repo + "/zip/refs/heads/main"), zip);
                        done.WaitOne();
                        if (err != null) throw err;
                    }
                    Status("Installation…", Theme.Dim);
                    InstallFromZip(zip);
                    Status("Jeu installé : version " + InstalledVersion() + ".", Theme.Good);
                }
                catch (Exception ex)
                {
                    Status("Échec de l'installation : " + ex.Message, Theme.Warn);
                }
                finally
                {
                    try { if (File.Exists(zip)) File.Delete(zip); } catch { }
                    busy = false;
                    BeginInvoke(new Action(delegate { btnUpdate.Enabled = true; RefreshInstalled(); }));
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
                    if (!keep) continue;
                    e.ExtractToFile(Path.Combine(stage, rel.Replace('/', Path.DirectorySeparatorChar)), true);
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
            if (Directory.Exists(tro))
                foreach (var f in Directory.GetFiles(tro, "*.js")) File.Copy(f, Path.Combine(stage, "trophies", Path.GetFileName(f)), true);
            SwapGame(stage);
        }

        void SwapGame(string stage)
        {
            if (Directory.Exists(GameDir)) Directory.Delete(GameDir, true);
            Directory.Move(stage, GameDir);
            PrepareGame();
        }

        void InstallFromFolderPick()
        {
            using (var f = new FolderBrowserDialog { Description = "Choisis le dossier qui contient index.html (et trophies\\)" })
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                try { InstallFromFolder(f.SelectedPath); Status("Jeu installé depuis le dossier choisi.", Theme.Good); }
                catch (Exception ex) { Status("Installation impossible : " + ex.Message, Theme.Warn); }
                RefreshInstalled();
            }
        }

        // index.html charge cd-client.js (mods et sauvegarde importée)
        void PrepareGame()
        {
            string idx = Path.Combine(GameDir, "index.html");
            if (!File.Exists(idx)) return;
            string html = File.ReadAllText(idx, Encoding.UTF8);
            const string tag = "<script src=\"cd-client.js\"></script>";
            if (html.IndexOf(tag, StringComparison.Ordinal) < 0)
                File.WriteAllText(idx, html + "\n" + tag + "\n", new UTF8Encoding(false));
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
            foreach (var m in ReadMods())
            {
                if (!(m.ContainsKey("on") && (bool)m["on"])) continue;
                string file = Path.Combine(ModsDir, (string)m["id"] + ".json");
                if (!File.Exists(file)) continue;
                string text = File.ReadAllText(file, Encoding.UTF8);
                var o = new Dictionary<string, object>();
                o["id"] = m["id"]; o["name"] = m["name"]; o["game"] = m["game"]; o["h"] = Hash(text); o["text"] = text;
                mods.Add(o);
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
            data["client"] = ClientVersion; data["mods"] = mods; data["restore"] = restore;
            string js = "window.CD_CLIENT=" + Json.Serialize(data) + ";\n" + BootJs();
            File.WriteAllText(Path.Combine(GameDir, "cd-client.js"), js, new UTF8Encoding(false));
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

        // ---------------------------------------------------------------- lancement
        static string FindBrowser()
        {
            foreach (var exe in new[] { "msedge.exe", "chrome.exe" })
            {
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
            }
            foreach (var p in new[] {
                @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
                @"C:\Program Files\Microsoft\Edge\Application\msedge.exe",
                @"C:\Program Files\Google\Chrome\Application\chrome.exe",
                @"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe" })
                if (File.Exists(p)) return p;
            return null;
        }

        void Play()
        {
            if (!IsInstalled()) { InstallOnline(); return; }
            string br = FindBrowser();
            if (br == null) { MessageBox.Show(this, "Microsoft Edge ou Google Chrome est nécessaire pour ouvrir la fenêtre de jeu.", "Clutch Division", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                PrepareGame();
                string url = new Uri(Path.Combine(GameDir, "index.html")).AbsoluteUri;
                string args = "--app=\"" + url + "\" --user-data-dir=\"" + ProfileDir + "\" --no-first-run --no-default-browser-check --window-size=1600,920";
                Process.Start(new ProcessStartInfo(br, args) { UseShellExecute = false });
                Status("Jeu lancé.", Theme.Good);
            }
            catch (Exception ex) { Status("Lancement impossible : " + ex.Message, Theme.Warn); }
        }

        // ---------------------------------------------------------------- mods
        bool loadingMods;

        List<Dictionary<string, object>> ReadMods()
        {
            var list = new List<Dictionary<string, object>>();
            try
            {
                if (!File.Exists(ModsManifest)) return list;
                var arr = Json.DeserializeObject(File.ReadAllText(ModsManifest, Encoding.UTF8)) as object[];
                if (arr != null) foreach (var o in arr) { var d = o as Dictionary<string, object>; if (d != null) list.Add(d); }
            }
            catch { }
            return list;
        }

        void WriteMods(List<Dictionary<string, object>> list)
        {
            File.WriteAllText(ModsManifest, Json.Serialize(list), new UTF8Encoding(false));
            WriteClientJs();
        }

        void LoadMods()
        {
            loadingMods = true;
            lvMods.Items.Clear();
            foreach (var m in ReadMods())
            {
                var it = new ListViewItem((string)m["name"]);
                it.SubItems.Add((string)m["game"] == "lr" ? "LR Manager" : "VL Manager");
                it.SubItems.Add(m.ContainsKey("added") ? (string)m["added"] : "");
                it.Checked = m.ContainsKey("on") && (bool)m["on"];
                it.Tag = m["id"];
                it.ForeColor = Theme.Text;
                it.BackColor = Theme.Panel2;
                lvMods.Items.Add(it);
            }
            loadingMods = false;
        }

        void SaveModStates()
        {
            var list = ReadMods();
            foreach (ListViewItem it in lvMods.Items)
                foreach (var m in list) if ((string)m["id"] == (string)it.Tag) m["on"] = it.Checked;
            WriteMods(list);
        }

        void AddMod()
        {
            using (var f = new OpenFileDialog { Filter = "Pack JSON (*.json)|*.json", Title = "Choisis un pack de clubs ou de joueurs", Multiselect = true })
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                var list = ReadMods();
                foreach (var path in f.FileNames)
                {
                    string text;
                    try { text = File.ReadAllText(path, Encoding.UTF8); Json.DeserializeObject(text); }
                    catch { MessageBox.Show(this, Path.GetFileName(path) + " n'est pas un JSON valide.", "Clutch Division", MessageBoxButtons.OK, MessageBoxIcon.Warning); continue; }
                    if (text.Contains("\"app\":\"clutch-division\"") || text.Contains("\"app\": \"clutch-division\""))
                    {
                        if (MessageBox.Show(this, Path.GetFileName(path) + " est une sauvegarde complète (« Exporter mes données »), pas un mod.\n\nL'importer comme sauvegarde ?", "Clutch Division", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            ImportSaveFile(path);
                        continue;
                    }
                    string game = AskGame(Path.GetFileNameWithoutExtension(path));
                    if (game == null) continue;
                    string id = Hash(text + DateTime.UtcNow.Ticks);
                    File.Copy(path, Path.Combine(ModsDir, id + ".json"), true);
                    var m = new Dictionary<string, object>();
                    m["id"] = id; m["name"] = Path.GetFileNameWithoutExtension(path); m["game"] = game; m["on"] = true; m["added"] = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                    list.Add(m);
                }
                WriteMods(list);
                LoadMods();
                Status("Mods enregistrés : ils seront installés au prochain lancement du jeu.", Theme.Good);
            }
        }

        string AskGame(string name)
        {
            using (var dlg = new Form())
            {
                dlg.Text = "Pour quel jeu ?";
                dlg.BackColor = Theme.Panel;
                dlg.ForeColor = Theme.Text;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MinimizeBox = false; dlg.MaximizeBox = false;
                dlg.ClientSize = new Size(420, 150);
                var l = new Label { Text = "« " + name + " » est un pack pour quel mode ?", AutoSize = false, Font = new Font("Segoe UI", 10f) };
                l.SetBounds(20, 18, 380, 44);
                string res = null;
                var vl = Theme.Btn("VL Manager (5v5)", true); vl.SetBounds(20, 80, 180, 40);
                var lr = Theme.Btn("LR Manager (3v3)", true); lr.SetBounds(220, 80, 180, 40);
                vl.Click += delegate { res = "vl"; dlg.Close(); };
                lr.Click += delegate { res = "lr"; dlg.Close(); };
                dlg.Controls.AddRange(new Control[] { l, vl, lr });
                dlg.ShowDialog(this);
                return res;
            }
        }

        void DeleteMod()
        {
            if (lvMods.SelectedItems.Count == 0) { Status("Sélectionne un mod dans la liste.", Theme.Dim); return; }
            var ids = new List<string>();
            foreach (ListViewItem it in lvMods.SelectedItems) ids.Add((string)it.Tag);
            if (MessageBox.Show(this, "Supprimer " + ids.Count + " mod(s) du client ?\n\nLes clubs et joueurs déjà importés dans le jeu y restent : retire-les dans Mods & données si besoin.", "Clutch Division", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            var list = ReadMods().FindAll(m => !ids.Contains((string)m["id"]));
            foreach (var id in ids) { try { File.Delete(Path.Combine(ModsDir, id + ".json")); } catch { } }
            WriteMods(list);
            LoadMods();
        }

        // ---------------------------------------------------------------- sauvegardes
        void ImportSave()
        {
            using (var f = new OpenFileDialog { Filter = "Export Clutch Division (*.json)|*.json", Title = "Choisis le fichier « Exporter mes données »" })
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                ImportSaveFile(f.FileName);
            }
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
                Status("Sauvegarde prête : elle sera chargée au prochain lancement du jeu.", Theme.Good);
            }
            catch (Exception ex) { Status("Import impossible : " + ex.Message, Theme.Warn); }
        }

        void CancelImport()
        {
            try { if (File.Exists(RestoreFile)) File.Delete(RestoreFile); } catch { }
            WriteClientJs();
            RefreshRestore();
        }

        void RefreshRestore()
        {
            lblRestore.Text = File.Exists(RestoreFile)
                ? "Sauvegarde importée le " + File.GetLastWriteTime(RestoreFile).ToString("dd/MM/yyyy à HH:mm") + " (" + (new FileInfo(RestoreFile).Length / 1024) + " Ko). Elle est chargée une seule fois, au premier lancement qui suit l'import."
                : "Aucune sauvegarde importée.";
            lblRestore.ForeColor = File.Exists(RestoreFile) ? Theme.Good : Theme.Dim;
        }

        // ---------------------------------------------------------------- installation du client
        void InstallClient()
        {
            try
            {
                string dir = Path.Combine(Root, "client");
                Directory.CreateDirectory(dir);
                string target = Path.Combine(dir, "ClutchDivision.exe");
                string self = Application.ExecutablePath;
                if (!string.Equals(Path.GetFullPath(self), Path.GetFullPath(target), StringComparison.OrdinalIgnoreCase)) File.Copy(self, target, true);
                Shortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Clutch Division.lnk"), target);
                string start = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Clutch Division");
                Directory.CreateDirectory(start);
                Shortcut(Path.Combine(start, "Clutch Division.lnk"), target);
                if (!IsInstalled() && BundledGameDir() != null) InstallFromFolder(BundledGameDir());
                Status("Clutch Division est installé : raccourcis sur le Bureau et dans le menu Démarrer.", Theme.Good);
            }
            catch (Exception ex) { Status("Installation impossible : " + ex.Message, Theme.Warn); }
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

        // Vérification automatique (dossier de test via CD_CLIENT_ROOT) : installation locale, mods, sauvegarde, GitHub.
        public int SelfTest(string log)
        {
            var sb = new StringBuilder();
            Action<string> L = delegate (string s) { sb.AppendLine(s); };
            int fails = 0;
            try
            {
                L("root=" + Root);
                string b = BundledGameDir();
                L("bundled=" + (b ?? "none"));
                if (b != null) { InstallFromFolder(b); L("installed(local)=" + InstalledVersion()); }
                L("browser=" + (FindBrowser() ?? "none"));
                string js = File.ReadAllText(Path.Combine(GameDir, "cd-client.js"), Encoding.UTF8);
                L("cd-client.js bytes=" + js.Length + " mods=" + ReadMods().Count + " restore=" + File.Exists(RestoreFile));
                L("index tag=" + File.ReadAllText(Path.Combine(GameDir, "index.html"), Encoding.UTF8).Contains("cd-client.js"));
                using (var wc = Web())
                {
                    var m = Regex.Match(wc.DownloadString("https://raw.githubusercontent.com/" + Repo + "/main/README.md"), @"\*\*Version ([0-9.]+)\*\*");
                    L("latest=" + (m.Success ? m.Groups[1].Value : "?"));
                    string zip = Path.Combine(Root, "telechargement.zip");
                    wc.DownloadFile("https://codeload.github.com/" + Repo + "/zip/refs/heads/main", zip);
                    L("zip bytes=" + new FileInfo(zip).Length);
                    InstallFromZip(zip);
                    File.Delete(zip);
                    L("installed(github)=" + InstalledVersion() + " trophies=" + Directory.GetFiles(Path.Combine(GameDir, "trophies"), "*.js").Length);
                }
            }
            catch (Exception ex) { fails++; L("ERREUR " + ex); }
            File.WriteAllText(log, sb.ToString(), new UTF8Encoding(false));
            return fails;
        }

        static void OpenFolder(string d) { try { Directory.CreateDirectory(d); Process.Start("explorer.exe", "\"" + d + "\""); } catch { } }
        static void Open(string url) { try { Process.Start(url); } catch { } }
    }
}
