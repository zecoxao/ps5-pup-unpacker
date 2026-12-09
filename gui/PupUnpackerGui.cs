using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace PupUnpackerGui
{
    public class MainForm : Form
    {
        private TextBox inputBox;
        private TextBox outputBox;
        private TextBox logBox;
        private Button inputBrowse;
        private Button outputBrowse;
        private Button unpackBtn;
        private Label statusLabel;
        private string unpackerPath;

        public MainForm()
        {
            Text = "PS5 PUP Unpacker";
            Width = 720;
            Height = 520;
            MinimumSize = new Size(560, 420);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9f);

            int margin = 12;
            int rowY = margin;

            Label inLabel = new Label();
            inLabel.Text = "Decrypted PUP file (*.pup.dec):";
            inLabel.Location = new Point(margin, rowY);
            inLabel.AutoSize = true;
            Controls.Add(inLabel);
            rowY += 22;

            inputBox = new TextBox();
            inputBox.Location = new Point(margin, rowY);
            inputBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(inputBox);

            inputBrowse = new Button();
            inputBrowse.Text = "Browse...";
            inputBrowse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            inputBrowse.Click += new EventHandler(OnBrowseInput);
            Controls.Add(inputBrowse);
            rowY += 36;

            Label outLabel = new Label();
            outLabel.Text = "Output folder:";
            outLabel.Location = new Point(margin, rowY);
            outLabel.AutoSize = true;
            Controls.Add(outLabel);
            rowY += 22;

            outputBox = new TextBox();
            outputBox.Location = new Point(margin, rowY);
            outputBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(outputBox);

            outputBrowse = new Button();
            outputBrowse.Text = "Browse...";
            outputBrowse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            outputBrowse.Click += new EventHandler(OnBrowseOutput);
            Controls.Add(outputBrowse);
            rowY += 42;

            unpackBtn = new Button();
            unpackBtn.Text = "Unpack";
            unpackBtn.Location = new Point(margin, rowY);
            unpackBtn.Width = 110;
            unpackBtn.Height = 30;
            unpackBtn.Click += new EventHandler(OnUnpack);
            Controls.Add(unpackBtn);

            statusLabel = new Label();
            statusLabel.Location = new Point(margin + 125, rowY + 6);
            statusLabel.AutoSize = true;
            statusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            statusLabel.Text = "";
            Controls.Add(statusLabel);
            rowY += 42;

            Label logLabel = new Label();
            logLabel.Text = "Output log:";
            logLabel.Location = new Point(margin, rowY);
            logLabel.AutoSize = true;
            Controls.Add(logLabel);
            rowY += 20;

            logBox = new TextBox();
            logBox.Multiline = true;
            logBox.ReadOnly = true;
            logBox.ScrollBars = ScrollBars.Vertical;
            logBox.BackColor = Color.White;
            logBox.Font = new Font("Consolas", 9f);
            logBox.Location = new Point(margin, rowY);
            logBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(logBox);

            LayoutControls();
            Resize += new EventHandler(OnResize);

            unpackerPath = LocateUnpacker();
            if (unpackerPath == null)
            {
                Log("WARNING: pup_unpacker.exe not found next to this program.");
                Log("Place pup_unpacker.exe in the same folder as this GUI, then restart.");
                unpackBtn.Enabled = false;
            }
            else
            {
                Log("Using: " + unpackerPath);
            }
        }

        private void LayoutControls()
        {
            int margin = 12;
            int browseW = 90;
            int boxRight = ClientSize.Width - margin - browseW - 6;
            inputBox.Width = boxRight - margin;
            inputBrowse.Location = new Point(ClientSize.Width - margin - browseW, inputBox.Top - 1);
            inputBrowse.Width = browseW;
            outputBox.Width = boxRight - margin;
            outputBrowse.Location = new Point(ClientSize.Width - margin - browseW, outputBox.Top - 1);
            outputBrowse.Width = browseW;
            statusLabel.Width = ClientSize.Width - statusLabel.Left - margin;
            logBox.Width = ClientSize.Width - 2 * margin;
            logBox.Height = ClientSize.Height - logBox.Top - margin;
        }

        private void OnResize(object sender, EventArgs e)
        {
            LayoutControls();
        }

        private string LocateUnpacker()
        {
            string dir = Path.GetDirectoryName(Application.ExecutablePath);
            string local = Path.Combine(dir, "pup_unpacker.exe");
            if (File.Exists(local)) return local;
            // Fallback to the known install location.
            try
            {
                string profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                string binPath = Path.Combine(profile, ".local\\bin\\pup_unpacker.exe");
                if (File.Exists(binPath)) return binPath;
            }
            catch { }
            return null;
        }

        private void OnBrowseInput(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Decrypted PUP (*.pup.dec)|*.pup.dec|All files (*.*)|*.*";
            dlg.Title = "Select a decrypted PUP file";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                inputBox.Text = dlg.FileName;
                if (outputBox.Text.Length == 0)
                {
                    string dir = Path.GetDirectoryName(dlg.FileName);
                    string name = Path.GetFileNameWithoutExtension(dlg.FileName); // strips .dec
                    name = Path.GetFileNameWithoutExtension(name); // strips .pup
                    outputBox.Text = Path.Combine(dir, name + "_extracted");
                }
            }
        }

        private void OnBrowseOutput(object sender, EventArgs e)
        {
            FolderBrowserDialog dlg = new FolderBrowserDialog();
            dlg.Description = "Select the output folder";
            if (outputBox.Text.Length > 0 && Directory.Exists(outputBox.Text))
                dlg.SelectedPath = outputBox.Text;
            if (dlg.ShowDialog() == DialogResult.OK)
                outputBox.Text = dlg.SelectedPath;
        }

        private void Log(string line)
        {
            if (logBox.InvokeRequired)
            {
                logBox.BeginInvoke(new Action<string>(Log), new object[] { line });
                return;
            }
            logBox.AppendText(line + Environment.NewLine);
        }

        private void SetStatus(string text)
        {
            if (statusLabel.InvokeRequired)
            {
                statusLabel.BeginInvoke(new Action<string>(SetStatus), new object[] { text });
                return;
            }
            statusLabel.Text = text;
        }

        private void SetBusy(bool busy)
        {
            if (unpackBtn.InvokeRequired)
            {
                unpackBtn.BeginInvoke(new Action<bool>(SetBusy), new object[] { busy });
                return;
            }
            unpackBtn.Enabled = !busy;
            inputBrowse.Enabled = !busy;
            outputBrowse.Enabled = !busy;
            inputBox.Enabled = !busy;
            outputBox.Enabled = !busy;
            UseWaitCursor = busy;
        }

        private void OnUnpack(object sender, EventArgs e)
        {
            string input = inputBox.Text.Trim();
            string output = outputBox.Text.Trim();

            if (input.Length == 0 || !File.Exists(input))
            {
                MessageBox.Show("Please choose a valid input .pup.dec file.", "PS5 PUP Unpacker",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!input.EndsWith(".pup.dec", StringComparison.OrdinalIgnoreCase))
            {
                DialogResult r = MessageBox.Show(
                    "The tool normally expects a file ending in \".pup.dec\" (an already-decrypted PUP).\n\nTry anyway?",
                    "PS5 PUP Unpacker", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes) return;
            }
            if (output.Length == 0)
            {
                string dir = Path.GetDirectoryName(input);
                output = Path.Combine(dir, "extracted");
                outputBox.Text = output;
            }
            try
            {
                if (!Directory.Exists(output)) Directory.CreateDirectory(output);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not create output folder:\n" + ex.Message, "PS5 PUP Unpacker",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            logBox.Clear();
            Log("Using: " + unpackerPath);
            Log("Input:  " + input);
            Log("Output: " + output);
            Log("----------------------------------------");
            SetBusy(true);
            SetStatus("Unpacking...");

            BackgroundWorker worker = new BackgroundWorker();
            worker.DoWork += delegate(object s, DoWorkEventArgs args)
            {
                args.Result = RunUnpacker(input, output);
            };
            worker.RunWorkerCompleted += delegate(object s, RunWorkerCompletedEventArgs args)
            {
                SetBusy(false);
                if (args.Error != null)
                {
                    Log("ERROR: " + args.Error.Message);
                    SetStatus("Failed.");
                    return;
                }
                int code = (int)args.Result;
                Log("----------------------------------------");
                Log("Process exited with code " + code + ".");
                if (code == 0)
                {
                    SetStatus("Done.");
                    DialogResult r = MessageBox.Show("Unpacking finished.\n\nOpen the output folder?",
                        "PS5 PUP Unpacker", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (r == DialogResult.Yes)
                    {
                        try { Process.Start("explorer.exe", "\"" + output + "\""); }
                        catch { }
                    }
                }
                else
                {
                    SetStatus("Finished with exit code " + code + ".");
                }
            };
            worker.RunWorkerAsync();
        }

        private int RunUnpacker(string input, string output)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = unpackerPath;
            psi.Arguments = "\"" + input + "\" \"" + output + "\"";
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.WorkingDirectory = Path.GetDirectoryName(unpackerPath);

            Process p = new Process();
            p.StartInfo = psi;
            p.OutputDataReceived += delegate(object s, DataReceivedEventArgs e)
            {
                if (e.Data != null) Log(e.Data);
            };
            p.ErrorDataReceived += delegate(object s, DataReceivedEventArgs e)
            {
                if (e.Data != null) Log(e.Data);
            };
            p.Start();
            p.BeginOutputReadLine();
            p.BeginErrorReadLine();
            p.WaitForExit();
            return p.ExitCode;
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
