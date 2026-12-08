
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace TeamsLauncher
{
    public partial class Form1 : Form
    {
        // Customization settings
        private Color accentColor = Color.FromArgb(43, 105, 190);
        private string appFont = "Segoe UI";
        private float appFontSize = 11;
        private bool darkMode = false;
        private bool preferWeb = false;

        // Interface colors
        private readonly Color navy =
            Color.FromArgb(25, 39, 59);

        private readonly Color lightBackground =
            Color.FromArgb(244, 246, 249);

        private Label statusLabel = null!;

        public Form1()
        {
            InitializeComponent();
            CreateLauncher();
        }

        // MAIN LAUNCHER
        private void CreateLauncher()
        {
            Controls.Clear();

            Text = "Microsoft Launcher";
            Size = new Size(800, 570);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Color bg = darkMode
                ? Color.FromArgb(30, 32, 40)
                : lightBackground;

            Color card = darkMode
                ? Color.FromArgb(43, 46, 56)
                : Color.White;

            Color text = darkMode
                ? Color.White
                : navy;

            Color secondary = darkMode
                ? Color.FromArgb(185, 195, 210)
                : Color.FromArgb(110, 120, 135);

            BackColor = bg;

            // SIDEBAR
            Panel sidebar = new Panel
            {
                Size = new Size(185, 570),
                Location = new Point(0, 0),
                BackColor = darkMode
                    ? Color.FromArgb(20, 23, 31)
                    : navy
            };

            Label logo = new Label
            {
                Text = "◆  LAUNCHER",
                Font = new Font(appFont, 15, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 30),
                AutoSize = true
            };

            Label overview = new Label
            {
                Text = "OVERVIEW",
                Font = new Font(appFont, 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(150, 165, 185),
                Location = new Point(22, 115),
                AutoSize = true
            };

            Button apps = CreateSidebarButton(
                "▦   Applications", 150, true);

            Button settings = CreateSidebarButton(
                "⚙   Settings", 205, false);

            settings.Click += OpenSettings;

            Label version = new Label
            {
                Text = "VERSION 1.1",
                Font = new Font(appFont, 8),
                ForeColor = Color.FromArgb(130, 145, 165),
                Location = new Point(22, 510),
                AutoSize = true
            };

            sidebar.Controls.Add(logo);
            sidebar.Controls.Add(overview);
            sidebar.Controls.Add(apps);
            sidebar.Controls.Add(settings);
            sidebar.Controls.Add(version);

            // MAIN HEADING
            Label heading = new Label
            {
                Text = "Applications",
                Font = new Font(appFont, 24, FontStyle.Bold),
                ForeColor = text,
                Location = new Point(220, 35),
                AutoSize = true
            };

            Label description = new Label
            {
                Text = "Everything you need, in one place.",
                Font = new Font(appFont, appFontSize - 1),
                ForeColor = secondary,
                Location = new Point(222, 82),
                AutoSize = true
            };

            // APPLICATION BUTTONS
            Button teams = CreateAppButton("TEAMS", 220, 145, card, text);
            teams.Click += LaunchTeams;

            Button word = CreateAppButton("WORD", 475, 145, card, text);
            word.Click += OpenWord;

            Button outlook = CreateAppButton("OUTLOOK", 220, 275, card, text);
            outlook.Click += OpenOutlook;

            Button powerpoint = CreateAppButton(
                "POWERPOINT", 475, 275, card, text);
            powerpoint.Click += OpenPowerPoint;

            Button edge = CreateAppButton(
                "MICROSOFT EDGE", 220, 405, card, text);
            edge.Click += OpenEdge;

            Button teamsWeb = CreateAppButton(
                "TEAMS WEB", 475, 405, card, text);
            teamsWeb.Click += OpenTeamsWeb;

            // STATUS BAR
            Panel statusPanel = new Panel
            {
                Location = new Point(185, 510),
                Size = new Size(615, 30),
                BackColor = card
            };

            statusLabel = new Label
            {
                Text = "●  Ready",
                Font = new Font(appFont, 9),
                ForeColor = Color.FromArgb(40, 145, 95),
                Location = new Point(20, 7),
                AutoSize = true
            };

            statusPanel.Controls.Add(statusLabel);

            Controls.Add(sidebar);
            Controls.Add(heading);
            Controls.Add(description);
            Controls.Add(teams);
            Controls.Add(word);
            Controls.Add(outlook);
            Controls.Add(powerpoint);
            Controls.Add(edge);
            Controls.Add(teamsWeb);
            Controls.Add(statusPanel);
        }

        // SIDEBAR BUTTONS
        private Button CreateSidebarButton(
            string title, int y, bool selected)
        {
            return new Button
            {
                Text = title,
                Location = new Point(12, y),
                Size = new Size(160, 40),
                BackColor = selected
                    ? accentColor
                    : (darkMode
                        ? Color.FromArgb(20, 23, 31)
                        : navy),
                ForeColor = Color.White,
                Font = new Font(appFont, 10,
                    selected ? FontStyle.Bold : FontStyle.Regular),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0),
                Cursor = Cursors.Hand
            };
        }

        // APPLICATION BUTTONS
        private Button CreateAppButton(
            string title,
            int x,
            int y,
            Color cardColor,
            Color textColor)
        {
            Button button = new Button
            {
                Text = title,
                Size = new Size(235, 105),
                Location = new Point(x, y),
                BackColor = cardColor,
                ForeColor = textColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font(appFont, appFontSize, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderColor = darkMode
                ? Color.FromArgb(65, 70, 82)
                : Color.FromArgb(225, 230, 237);

            button.FlatAppearance.BorderSize = 1;

            button.FlatAppearance.MouseOverBackColor = darkMode
                ? Color.FromArgb(55, 60, 73)
                : Color.FromArgb(235, 242, 252);

            button.FlatAppearance.MouseDownBackColor = accentColor;

            return button;
        }

        // SETTINGS WINDOW
        private void OpenSettings(object? sender, EventArgs e)
        {
            Form settingsForm = new Form
            {
                Text = "Launcher Settings",
                Size = new Size(460, 550),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = darkMode
                    ? Color.FromArgb(30, 32, 40)
                    : Color.FromArgb(248, 249, 251),
                Font = new Font(appFont, 10)
            };

            Color textColor = darkMode
                ? Color.White
                : navy;

            // Heading
            Label heading = new Label
            {
                Text = "Customize your launcher",
                Font = new Font(appFont, 18, FontStyle.Bold),
                ForeColor = textColor,
                Location = new Point(25, 20),
                AutoSize = true
            };

            settingsForm.Controls.Add(heading);

            // ACCENT COLOR
            AddSettingsLabel(settingsForm,
                "Accent colour", 25, 80, textColor);

            ComboBox colorChoice = new ComboBox
            {
                Location = new Point(25, 110),
                Size = new Size(385, 32),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            colorChoice.Items.AddRange(new object[]
            {
                "Blue",
                "Purple",
                "Green",
                "Orange",
                "Red"
            });

            colorChoice.SelectedItem = GetColorName();

            settingsForm.Controls.Add(colorChoice);

            // FONT
            AddSettingsLabel(settingsForm,
                "Application font", 25, 155, textColor);

            ComboBox fontChoice = new ComboBox
            {
                Location = new Point(25, 185),
                Size = new Size(385, 32),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            fontChoice.Items.AddRange(new object[]
            {
                "Segoe UI",
                "Arial",
                "Calibri",
                "Verdana"
            });

            fontChoice.SelectedItem = appFont;

            settingsForm.Controls.Add(fontChoice);

            // FONT SIZE
            AddSettingsLabel(settingsForm,
                "Font size", 25, 230, textColor);

            NumericUpDown fontSize = new NumericUpDown
            {
                Location = new Point(25, 260),
                Size = new Size(385, 30),
                Minimum = 9,
                Maximum = 16,
                Value = (decimal)appFontSize
            };

            settingsForm.Controls.Add(fontSize);

            // DARK MODE
            CheckBox darkCheck = new CheckBox
            {
                Text = "Enable dark mode",
                Location = new Point(25, 310),
                AutoSize = true,
                ForeColor = textColor,
                Checked = darkMode
            };

            settingsForm.Controls.Add(darkCheck);

            // PREFER WEB
            CheckBox webCheck = new CheckBox
            {
                Text = "Prefer web versions of Office apps",
                Location = new Point(25, 350),
                AutoSize = true,
                ForeColor = textColor,
                Checked = preferWeb
            };

            settingsForm.Controls.Add(webCheck);

            // SAVE BUTTON
            Button saveButton = new Button
            {
                Text = "Save settings",
                Location = new Point(25, 420),
                Size = new Size(185, 42),
                BackColor = accentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font(appFont, 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            saveButton.Click += (s, args) =>
            {
                appFont = fontChoice.SelectedItem?.ToString()
                    ?? "Segoe UI";

                appFontSize = (float)fontSize.Value;
                darkMode = darkCheck.Checked;
                preferWeb = webCheck.Checked;

                switch (colorChoice.SelectedItem?.ToString())
                {
                    case "Purple":
                        accentColor = Color.FromArgb(112, 78, 190);
                        break;

                    case "Green":
                        accentColor = Color.FromArgb(35, 145, 105);
                        break;

                    case "Orange":
                        accentColor = Color.FromArgb(220, 125, 45);
                        break;

                    case "Red":
                        accentColor = Color.FromArgb(195, 65, 75);
                        break;

                    default:
                        accentColor = Color.FromArgb(43, 105, 190);
                        break;
                }

                settingsForm.DialogResult = DialogResult.OK;
                settingsForm.Close();
            };

            settingsForm.Controls.Add(saveButton);

            // RESET BUTTON
            Button resetButton = new Button
            {
                Text = "Reset",
                Location = new Point(225, 420),
                Size = new Size(185, 42),
                BackColor = darkMode
                    ? Color.FromArgb(55, 58, 68)
                    : Color.White,
                ForeColor = textColor,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            resetButton.Click += (s, args) =>
            {
                accentColor = Color.FromArgb(43, 105, 190);
                appFont = "Segoe UI";
                appFontSize = 11;
                darkMode = false;
                preferWeb = false;

                settingsForm.DialogResult = DialogResult.Retry;
                settingsForm.Close();
            };

            settingsForm.Controls.Add(resetButton);

            Label note = new Label
            {
                Text = "Changes apply to your launcher.",
                ForeColor = Color.Gray,
                Font = new Font(appFont, 8),
                Location = new Point(25, 480),
                AutoSize = true
            };

            settingsForm.Controls.Add(note);

            DialogResult result = settingsForm.ShowDialog(this);

            if (result == DialogResult.OK ||
                result == DialogResult.Retry)
            {
                CreateLauncher();
            }
        }

        private void AddSettingsLabel(
            Form form, string title, int x, int y, Color color)
        {
            form.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(x, y),
                ForeColor = color,
                Font = new Font(appFont, 10, FontStyle.Bold),
                AutoSize = true
            });
        }

        private string GetColorName()
        {
            if (accentColor == Color.FromArgb(112, 78, 190))
                return "Purple";

            if (accentColor == Color.FromArgb(35, 145, 105))
                return "Green";

            if (accentColor == Color.FromArgb(220, 125, 45))
                return "Orange";

            if (accentColor == Color.FromArgb(195, 65, 75))
                return "Red";

            return "Blue";
        }

        // GENERIC APPLICATION LAUNCHER
        private void LaunchApp(
            string name, string executable, string webUrl)
        {
            try
            {
                if (preferWeb)
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = webUrl,
                        UseShellExecute = true
                    });

                    statusLabel.Text = "●  Opening " + name + " online";
                    return;
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = executable,
                    UseShellExecute = true
                });

                statusLabel.Text = "●  Opening " + name;
            }
            catch
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = webUrl,
                        UseShellExecute = true
                    });

                    statusLabel.Text = "●  Opening " + name + " online";
                }
                catch
                {
                    statusLabel.Text = "●  Could not open " + name;
                }
            }
        }

        // TEAMS
        private void LaunchTeams(object? sender, EventArgs e)
        {
            if (preferWeb)
            {
                OpenTeamsWeb(sender, e);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "msteams:",
                    UseShellExecute = true
                });

                statusLabel.Text = "●  Opening Teams";
            }
            catch
            {
                statusLabel.Text = "●  Teams could not be opened";
            }
        }

        // TEAMS WEB
        private void OpenTeamsWeb(object? sender, EventArgs e)
        {
            LaunchApp("Teams Web",
                "https://teams.microsoft.com/",
                "https://teams.microsoft.com/");
        }

        // WORD
        private void OpenWord(object? sender, EventArgs e)
        {
            LaunchApp("Word", "winword",
                "https://www.office.com/launch/word");
        }

        // OUTLOOK
        private void OpenOutlook(object? sender, EventArgs e)
        {
            LaunchApp("Outlook", "outlook",
                "https://outlook.office.com/mail/");
        }

        // POWERPOINT
        private void OpenPowerPoint(object? sender, EventArgs e)
        {
            LaunchApp("PowerPoint", "powerpnt",
                "https://www.office.com/launch/powerpoint");
        }

        // EDGE
        private void OpenEdge(object? sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "msedge",
                    UseShellExecute = true
                });

                statusLabel.Text = "●  Opening Microsoft Edge";
            }
            catch
            {
                statusLabel.Text = "●  Edge could not be opened";
            }
        }
    }
}
