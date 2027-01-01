using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace JoyConSimulator
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SimulatorForm());
        }
    }

    internal sealed class DeviceRow
    {
        public CheckBox Connected;
        public ComboBox Type;
        public TextBox Serial;
        public NumericUpDown Battery;
    }

    internal sealed class SimulatorForm : Form
    {
        private readonly DeviceRow[] devices = new DeviceRow[4];
        private readonly Label statusLabel;
        private readonly string configPath;

        public SimulatorForm()
        {
            configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "joycon-simulator.ini");
            Text = "Joy-Con Connection Simulator";
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.FromArgb(246, 247, 249);
            ForeColor = Color.FromArgb(28, 31, 36);
            ClientSize = new Size(710, 310);
            MinimumSize = new Size(726, 349);
            StartPosition = FormStartPosition.CenterScreen;

            var heading = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 15F),
                Location = new Point(18, 14),
                Text = "Virtual controller slots"
            };
            Controls.Add(heading);

            AddHeader("Slot", 18);
            AddHeader("Connected", 76);
            AddHeader("Controller type", 178);
            AddHeader("Serial number", 358);
            AddHeader("Battery", 550);

            for (int i = 0; i < devices.Length; ++i)
                AddDeviceRow(i, 76 + i * 38);

            var saveButton = new Button
            {
                Text = "Apply",
                Location = new Point(478, 244),
                Size = new Size(96, 34),
                FlatStyle = FlatStyle.System
            };
            saveButton.Click += delegate { SaveConfiguration(); };
            Controls.Add(saveButton);

            var launchButton = new Button
            {
                Text = "Launch Toolkit",
                Location = new Point(584, 244),
                Size = new Size(108, 34),
                FlatStyle = FlatStyle.System
            };
            launchButton.Click += delegate { LaunchToolkit(); };
            Controls.Add(launchButton);

            statusLabel = new Label
            {
                AutoEllipsis = true,
                Location = new Point(18, 253),
                Size = new Size(446, 21),
                ForeColor = Color.FromArgb(76, 83, 94),
                Text = "Ready"
            };
            Controls.Add(statusLabel);

            LoadConfiguration();
        }

        private void AddHeader(string text, int left)
        {
            Controls.Add(new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.5F),
                ForeColor = Color.FromArgb(76, 83, 94),
                Location = new Point(left, 52),
                Text = text
            });
        }

        private void AddDeviceRow(int index, int top)
        {
            var slot = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI Semibold", 10F),
                Location = new Point(18, top + 6),
                Size = new Size(46, 24),
                Text = (index + 1).ToString()
            };
            Controls.Add(slot);

            var connected = new CheckBox
            {
                AutoSize = true,
                Location = new Point(100, top + 8),
                Checked = true
            };
            Controls.Add(connected);

            var type = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(178, top + 3),
                Size = new Size(164, 25)
            };
            type.Items.AddRange(new object[] { "Joy-Con (L)", "Joy-Con (R)", "Pro Controller" });
            type.SelectedIndex = index % 2;
            Controls.Add(type);

            var serial = new TextBox
            {
                CharacterCasing = CharacterCasing.Upper,
                Location = new Point(358, top + 3),
                MaxLength = 24,
                Size = new Size(174, 25),
                Text = string.Format("SIM-{0:0000}", index + 1)
            };
            Controls.Add(serial);

            var battery = new NumericUpDown
            {
                Location = new Point(550, top + 3),
                Maximum = 100,
                Minimum = 0,
                Size = new Size(70, 25),
                TextAlign = HorizontalAlignment.Right,
                Value = 100 - index * 20
            };
            Controls.Add(battery);
            Controls.Add(new Label
            {
                AutoSize = true,
                Location = new Point(625, top + 7),
                Text = "%"
            });

            devices[index] = new DeviceRow
            {
                Connected = connected,
                Type = type,
                Serial = serial,
                Battery = battery
            };
        }

        private static string TypeCode(int selectedIndex)
        {
            if (selectedIndex == 0) return "L";
            if (selectedIndex == 1) return "R";
            return "P";
        }

        private void SaveConfiguration()
        {
            var content = new StringBuilder();
            content.AppendLine("[simulator]");
            content.AppendLine("version=1");
            for (int i = 0; i < devices.Length; ++i)
            {
                string serial = devices[i].Serial.Text.Trim();
                if (serial.Length == 0)
                    serial = string.Format("SIM-{0:0000}", i + 1);
                serial = serial.Replace("\r", string.Empty).Replace("\n", string.Empty);

                content.AppendLine();
                content.AppendLine(string.Format("[device{0}]", i + 1));
                content.AppendLine("connected=" + (devices[i].Connected.Checked ? "1" : "0"));
                content.AppendLine("type=" + TypeCode(devices[i].Type.SelectedIndex));
                content.AppendLine("serial=" + serial);
                content.AppendLine("battery=" + ((int)devices[i].Battery.Value));
            }

            string temporaryPath = configPath + ".tmp";
            File.WriteAllText(temporaryPath, content.ToString(), new UTF8Encoding(false));
            if (File.Exists(configPath))
                File.Replace(temporaryPath, configPath, null);
            else
                File.Move(temporaryPath, configPath);
            statusLabel.Text = "Applied " + DateTime.Now.ToString("HH:mm:ss");
        }

        private void LaunchToolkit()
        {
            try
            {
                SaveConfiguration();
                string toolkitPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "jctool.exe");
                if (!File.Exists(toolkitPath))
                    throw new FileNotFoundException("jctool.exe was not found beside the simulator.", toolkitPath);
                Process.Start(new ProcessStartInfo
                {
                    FileName = toolkitPath,
                    Arguments = "--simulate-config \"" + configPath + "\"",
                    UseShellExecute = false,
                    WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory
                });
                statusLabel.Text = "Toolkit launched " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Unable to launch Toolkit",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadConfiguration()
        {
            if (!File.Exists(configPath))
            {
                SaveConfiguration();
                return;
            }

            int currentDevice = -1;
            foreach (string sourceLine in File.ReadAllLines(configPath))
            {
                string line = sourceLine.Trim();
                if (line.StartsWith("[device", StringComparison.OrdinalIgnoreCase) && line.EndsWith("]"))
                {
                    int parsed;
                    string number = line.Substring(7, line.Length - 8);
                    currentDevice = int.TryParse(number, out parsed) ? parsed - 1 : -1;
                    continue;
                }
                if (currentDevice < 0 || currentDevice >= devices.Length)
                    continue;
                int separator = line.IndexOf('=');
                if (separator <= 0)
                    continue;
                string key = line.Substring(0, separator).Trim();
                string value = line.Substring(separator + 1).Trim();
                DeviceRow device = devices[currentDevice];
                if (key.Equals("connected", StringComparison.OrdinalIgnoreCase))
                    device.Connected.Checked = value == "1";
                else if (key.Equals("type", StringComparison.OrdinalIgnoreCase))
                    device.Type.SelectedIndex = value.Equals("L", StringComparison.OrdinalIgnoreCase) ? 0
                        : (value.Equals("R", StringComparison.OrdinalIgnoreCase) ? 1 : 2);
                else if (key.Equals("serial", StringComparison.OrdinalIgnoreCase))
                    device.Serial.Text = value;
                else if (key.Equals("battery", StringComparison.OrdinalIgnoreCase))
                {
                    int percent;
                    if (int.TryParse(value, out percent))
                        device.Battery.Value = Math.Max(0, Math.Min(100, percent));
                }
            }
            statusLabel.Text = "Loaded " + Path.GetFileName(configPath);
        }
    }
}
