using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace ZipExtractor
{
    public partial class ModernMainForm : Form
    {
        private readonly string _archiveFilePath;
        private Panel headerPanel;
        private PictureBox iconBox;
        private Label titleLabel;
        private Label subtitleLabel;
        private Button openButton;
        private Button extractButton;
        private Panel progressPanel;
        private ProgressBar progressBar;
        private Label progressLabel;
        private Label progressDetailLabel;
        private Panel contentPanel;
        private bool _isDarkMode;

        public ModernMainForm(string archiveFilePath)
        {
            _archiveFilePath = archiveFilePath;
            _isDarkMode = IsSystemDarkMode();
            InitializeComponents();
            SetupModernUI();
            InitializeForm();
        }

        private void InitializeComponents()
        {
            this.SuspendLayout();

            // Main form setup
            this.Size = new Size(480, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = _isDarkMode ? Color.FromArgb(32, 32, 32) : Color.FromArgb(243, 243, 243);
            this.Font = new Font("Segoe UI", 9F);

            // Header Panel
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(0, 120, 215), // Windows accent blue
                Padding = new Padding(20, 15, 20, 15)
            };

            // Icon
            iconBox = new PictureBox
            {
                Size = new Size(32, 32),
                Location = new Point(20, 24),
                BackColor = Color.Transparent,
                Image = CreateArchiveIcon()
            };

            // Title
            titleLabel = new Label
            {
                Text = "Archive Extractor",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(65, 20),
                BackColor = Color.Transparent
            };

            // Subtitle
            subtitleLabel = new Label
            {
                Text = "Modern archive management",
                ForeColor = _isDarkMode ? Color.FromArgb(200, 200, 200) : Color.FromArgb(230, 230, 230),
                Font = new Font("Segoe UI", 9F),
                AutoSize = true,
                Location = new Point(65, 45),
                BackColor = Color.Transparent
            };

            // Content area
            var contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _isDarkMode ? Color.FromArgb(37, 37, 38) : Color.Transparent,
                Padding = new Padding(30, 30, 30, 20)
            };

            // Archive info label
            var archiveInfoLabel = new Label
            {
                Text = "Ready to process archive",
                Font = new Font("Segoe UI", 10F),
                ForeColor = _isDarkMode ? Color.FromArgb(200, 200, 200) : Color.FromArgb(100, 100, 100),
                AutoSize = true,
                Location = new Point(30, 100),
                MaximumSize = new Size(420, 0)
            };

            // Open Button
            openButton = CreateModernButton("🗂️ Deschidere", new Point(50, 150));
            openButton.Click += OpenButton_Click;

            // Extract Button  
            extractButton = CreateModernButton("📦 Extragere", new Point(250, 150));
            extractButton.Click += ExtractButton_Click;

			// Progress Panel
            progressPanel = new Panel
            {
                Location = new Point(30, 210),
                Size = new Size(420, 60),
                BackColor = _isDarkMode ? Color.FromArgb(45, 45, 48) : Color.FromArgb(250, 250, 250),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                Padding = new Padding(15, 10, 15, 10)
            };
            
            // Apply border color for dark mode
            if (_isDarkMode)
            {
                progressPanel.Paint += (s, e) =>
                {
                    using (var pen = new Pen(Color.FromArgb(80, 80, 80)))
                    {
                        e.Graphics.DrawRectangle(pen, 0, 0, progressPanel.Width - 1, progressPanel.Height - 1);
                    }
                };
            }

            // Progress Bar
            progressBar = new ProgressBar
            {
                Location = new Point(15, 25),
                Size = new Size(390, 8),
                Style = ProgressBarStyle.Continuous,
                BackColor = _isDarkMode ? Color.FromArgb(60, 60, 60) : Color.FromArgb(230, 230, 230),
                ForeColor = _isDarkMode ? Color.FromArgb(0, 120, 215) : Color.FromArgb(0, 120, 215)
            };

            // Progress Label
            progressLabel = new Label
            {
                Text = "Processing...",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = _isDarkMode ? Color.FromArgb(200, 200, 200) : Color.FromArgb(50, 50, 50),
                Location = new Point(15, 5),
                AutoSize = true
            };

            // Progress Detail Label
            progressDetailLabel = new Label
            {
                Text = "Please wait...",
                Font = new Font("Segoe UI", 8F),
                ForeColor = _isDarkMode ? Color.FromArgb(160, 160, 160) : Color.FromArgb(120, 120, 120),
                Location = new Point(15, 40),
                AutoSize = true
            };

            // Add controls
            headerPanel.Controls.AddRange(new Control[] { iconBox, titleLabel, subtitleLabel });
            progressPanel.Controls.AddRange(new Control[] { progressLabel, progressBar, progressDetailLabel });
            contentPanel.Controls.AddRange(new Control[] { archiveInfoLabel, openButton, extractButton, progressPanel });
            
            this.Controls.AddRange(new Control[] { headerPanel, contentPanel });
            this.contentPanel = contentPanel;

            this.ResumeLayout(false);
        }

        private Button CreateModernButton(string text, Point location)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(160, 45),
                Location = location,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = _isDarkMode ? Color.FromArgb(0, 102, 204) : Color.FromArgb(0, 120, 215),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = _isDarkMode ? Color.FromArgb(28, 151, 234) : Color.FromArgb(0, 103, 184);
            button.FlatAppearance.MouseDownBackColor = _isDarkMode ? Color.FromArgb(0, 84, 166) : Color.FromArgb(0, 90, 158);

            return button;
        }

        private Image CreateArchiveIcon()
        {
            var bitmap = new Bitmap(32, 32);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                
                // Draw folder background
                using (var brush = new SolidBrush(Color.FromArgb(255, 193, 7)))
                {
                    g.FillRoundedRectangle(brush, new Rectangle(4, 8, 24, 20), 3);
                }
                
                // Draw zipper line
                using (var pen = new Pen(Color.FromArgb(158, 158, 158), 2))
                {
                    g.DrawLine(pen, 8, 16, 28, 16);
                }
            }
            return bitmap;
        }

        private void SetupModernUI()
        {
            // Enable visual styles for modern appearance
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | 
                         ControlStyles.UserPaint | 
                         ControlStyles.ResizeRedraw |
                         ControlStyles.SupportsTransparentBackColor, true);
        }

        private void InitializeForm()
        {
            if (string.IsNullOrEmpty(_archiveFilePath) || !File.Exists(_archiveFilePath))
            {
                subtitleLabel.Text = "No valid archive selected";
                openButton.Enabled = false;
                extractButton.Enabled = false;
                return;
            }

            // Update UI with archive info
            string fileName = Path.GetFileName(_archiveFilePath);
            string extension = Path.GetExtension(_archiveFilePath).ToUpper();
            
            titleLabel.Text = $"Archive Extractor - {extension}";
            subtitleLabel.Text = $"{fileName} • {GetArchiveFormatName(extension)}";
        }

        private void OpenButton_Click(object sender, EventArgs e)
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "explorer.exe",
                    Arguments = $"\"{_archiveFilePath}\"",
                    UseShellExecute = true
                };
                Process.Start(startInfo);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la deschiderea fișierului: {ex.Message}", "Eroare", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void ExtractButton_Click(object sender, EventArgs e)
        {
            // All major formats are now supported for direct extraction
            await ExtractArchiveAsync();
        }

        private async Task ExtractArchiveAsync()
        {
            try
            {
                string extension = Path.GetExtension(_archiveFilePath).ToLower();
                string formatName = GetArchiveFormatName(extension);
                
                // Show progress
                progressPanel.Visible = true;
                openButton.Enabled = false;
                extractButton.Enabled = false;

                UpdateProgress(0, $"Pregătire extragere {formatName}...");
                await Task.Delay(200);
                
                string extractPath = Path.Combine(Path.GetDirectoryName(_archiveFilePath), 
                                                 Path.GetFileNameWithoutExtension(_archiveFilePath));

                UpdateProgress(25, "Creare director destinație...");
                if (!Directory.Exists(extractPath))
                {
                    Directory.CreateDirectory(extractPath);
                }
                await Task.Delay(200);

                UpdateProgress(50, "Extragere fișiere...");

                // Use different extraction methods based on format
                if (extension == ".zip")
                {
                    // Use built-in .NET ZIP extraction for better performance
                    await Task.Run(() => ZipFile.ExtractToDirectory(_archiveFilePath, extractPath, true));
                }
                else
                {
                    // Use SharpCompress for other formats (7Z, RAR, TAR, GZ, etc.)
                    await Task.Run(() => ExtractWithSharpCompress(_archiveFilePath, extractPath));
                }

                UpdateProgress(85, "Finalizare...");
                File.Delete(_archiveFilePath);
                await Task.Delay(200);

                UpdateProgress(100, "Complet!");
                await Task.Delay(500);

                // Open extracted folder
                var startInfo = new ProcessStartInfo
                {
                    FileName = "explorer.exe",
                    Arguments = $"\"{extractPath}\"",
                    UseShellExecute = true
                };
                Process.Start(startInfo);

                this.Close();
            }
            catch (Exception ex)
            {
                progressPanel.Visible = false;
                openButton.Enabled = true;
                extractButton.Enabled = true;
                
                MessageBox.Show($"Eroare la extragerea fișierului: {ex.Message}", "Eroare", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExtractWithSharpCompress(string archivePath, string extractPath)
        {
            try
            {
                var extension = Path.GetExtension(archivePath).ToLower();
                
                // Try to use system tools for extraction
                if (extension == ".7z" || extension == ".rar")
                {
                    ExtractWith7Zip(archivePath, extractPath);
                }
                else if (extension == ".tar" || extension == ".gz" || extension == ".bz2")
                {
                    ExtractWithSystemTools(archivePath, extractPath);
                }
                else
                {
                    throw new NotSupportedException($"Formatul {extension} nu este încă suportat pentru extragere directă");
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Nu s-a putut extrage arhiva: {ex.Message}", ex);
            }
        }

        private void ExtractWith7Zip(string archivePath, string extractPath)
        {
            var sevenZipPaths = new[]
            {
                @"C:\Program Files\7-Zip\7z.exe",
                @"C:\Program Files (x86)\7-Zip\7z.exe",
                @"7z.exe" // If it's in PATH
            };

            string sevenZipPath = null;
            foreach (var path in sevenZipPaths)
            {
                if (File.Exists(path) || path == "7z.exe")
                {
                    sevenZipPath = path;
                    break;
                }
            }

            if (sevenZipPath == null)
                throw new FileNotFoundException("7-Zip nu este instalat. Instalează 7-Zip pentru suport complet.");

            var startInfo = new ProcessStartInfo
            {
                FileName = sevenZipPath,
                Arguments = $"x \"{archivePath}\" -o\"{extractPath}\" -y",
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            using (var process = Process.Start(startInfo))
            {
                process.WaitForExit();
                if (process.ExitCode != 0)
                {
                    var error = process.StandardError.ReadToEnd();
                    throw new InvalidOperationException($"Eroare la extragere: {error}");
                }
            }
        }

        private void ExtractWithSystemTools(string archivePath, string extractPath)
        {
            var extension = Path.GetExtension(archivePath).ToLower();
            
            if (extension == ".tar" || extension == ".gz" || extension == ".bz2")
            {
                // Try PowerShell Expand-Archive for some formats
                var startInfo = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-Command \"Expand-Archive -Path '{archivePath}' -DestinationPath '{extractPath}' -Force\"",
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                using (var process = Process.Start(startInfo))
                {
                    process.WaitForExit();
                    if (process.ExitCode != 0)
                    {
                        throw new NotSupportedException($"Format {extension} nu poate fi decomprimat automat");
                    }
                }
            }
            else
            {
                throw new NotSupportedException($"Format {extension} nu este încă suportat pentru extragere directă");
            }
        }

        private void UpdateProgress(int value, string detail)
        {
            progressBar.Value = value;
            progressDetailLabel.Text = detail;
            progressLabel.Text = $"Procesare... {value}%";
            Application.DoEvents();
        }

        private string GetArchiveFormatName(string extension)
        {
            return extension.ToLower() switch
            {
                ".zip" => "Arhive ZIP",
                ".rar" => "Arhive RAR",
                ".7z" => "Arhive 7-Zip", 
                ".tar" => "Arhive TAR",
                ".gz" => "Arhive GZIP",
                ".bz2" => "Arhive BZIP2",
                ".xz" => "Arhive XZ",
                ".cab" => "Arhive CAB",
                ".iso" => "Imagini ISO",
                ".ace" => "Arhive ACE",
                ".arj" => "Arhive ARJ",
                _ => "Arhive"
            };
        }

        private bool IsSystemDarkMode()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    var value = key?.GetValue("AppsUseLightTheme");
                    return value is int intValue && intValue == 0;
                }
            }
            catch
            {
                return false;
            }
        }
    }

    // Extension method for rounded rectangles
    public static class GraphicsExtensions
    {
        public static void FillRoundedRectangle(this Graphics graphics, Brush brush, Rectangle bounds, int cornerRadius)
        {
            using (GraphicsPath path = GetRoundedRectPath(bounds, cornerRadius))
            {
                graphics.FillPath(brush, path);
            }
        }

        private static GraphicsPath GetRoundedRectPath(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            if (radius == 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            // top left arc  
            path.AddArc(arc, 180, 90);

            // top right arc  
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);

            // bottom right arc  
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // bottom left arc
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }
    }
}