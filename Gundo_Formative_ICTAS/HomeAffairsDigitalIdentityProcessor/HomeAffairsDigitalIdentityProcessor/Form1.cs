using System;
using System.Drawing;
using System.Windows.Forms;

namespace HomeAffairsDigitalIdentityProcessor
{
    public partial class Form1 : Form
    {
        private TextBox txtName, txtID, txtResults;
        private ComboBox cmbCitizenship;
        private Button btnValidate, btnGenerate;
        private Label lblMessage;
        private PictureBox picCrest;
        private Panel pnlContainer;

        public Form1()
        {
            InitializeComponent();
            SetupCustomLayout();
            this.Resize += (s, e) => CenterContainer();
        }

        private void SetupCustomLayout()
        {
            // --- Form Settings ---
            this.Text = "Home Affairs Digital Identity Processor";
            this.Size = new Size(1200, 850);
            this.BackColor = Color.FromArgb(255, 127, 80);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            // --- PictureBox ---
            picCrest = new PictureBox();
            picCrest.Size = new Size(450, 600);
            picCrest.Location = new Point(50, 100);
            picCrest.SizeMode = PictureBoxSizeMode.Zoom;
            picCrest.Anchor = AnchorStyles.Left;
            try
            {
                picCrest.Image = Image.FromFile(@"C:\Users\gundo\Downloads\south-africa-crest.png");
            }
            catch
            {
                picCrest.BackColor = Color.Transparent;
            }

            // --- Container Panel (Widened to 650 to allow labels to spread out) ---
            pnlContainer = new Panel();
            pnlContainer.Size = new Size(650, 650);
            pnlContainer.BackColor = Color.Transparent;

            // --- Title Label ---
            Label lblTitle = new Label();
            lblTitle.Text = "Home Affairs Digital Identity Processor";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.Green;
            lblTitle.Size = new Size(600, 50);
            lblTitle.Location = new Point(0, 0);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            // --- Input Controls (Moved X to 220 so labels have 220px of space) ---
            int labelWidth = 210;
            int inputX = 220;

            Label lblName = new Label() { Text = "Enter your Name:", Location = new Point(0, 70), Size = new Size(labelWidth, 25), Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            txtName = new TextBox() { Location = new Point(inputX, 70), Size = new Size(350, 30), Font = new Font("Segoe UI", 12) };

            Label lblID = new Label() { Text = "Enter your ID:", Location = new Point(0, 120), Size = new Size(labelWidth, 25), Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            txtID = new TextBox() { Location = new Point(inputX, 120), Size = new Size(350, 30), Font = new Font("Segoe UI", 12) };

            Label lblCit = new Label() { Text = "Choose your Citizen:", Location = new Point(0, 170), Size = new Size(labelWidth, 25), Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            cmbCitizenship = new ComboBox() { Location = new Point(inputX, 170), Size = new Size(350, 30), Font = new Font("Segoe UI", 12), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCitizenship.Items.AddRange(new string[] { "South African", "Permanent Resident", "Visitor" });

            // --- Buttons (Centered under the input boxes) ---
            btnValidate = new Button()
            {
                Text = "Validate ID",
                BackColor = Color.Green,
                ForeColor = Color.White,
                Location = new Point(inputX + 100, 220),
                Size = new Size(150, 45),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnValidate.Click += ValidateID_Click;

            lblMessage = new Label() { Text = "", Location = new Point(inputX, 280), Size = new Size(400, 30), Font = new Font("Segoe UI", 11, FontStyle.Italic) };

            txtResults = new TextBox()
            {
                Multiline = true,
                ReadOnly = true,
                Location = new Point(inputX, 320),
                Size = new Size(350, 200),
                BackColor = Color.White,
                Font = new Font("Consolas", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            btnGenerate = new Button()
            {
                Text = "Generate profile",
                BackColor = Color.Green,
                ForeColor = Color.White,
                Location = new Point(inputX + 100, 540),
                Size = new Size(150, 45),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnGenerate.Click += GenerateProfile_Click;

            pnlContainer.Controls.AddRange(new Control[] { lblTitle, lblName, txtName, lblID, txtID, lblCit, cmbCitizenship, btnValidate, lblMessage, txtResults, btnGenerate });

            this.Controls.Add(picCrest);
            this.Controls.Add(pnlContainer);

            CenterContainer();
        }

        private void CenterContainer()
        {
            int centerX = (this.ClientSize.Width + picCrest.Width) / 2 - (pnlContainer.Width / 2);
            int centerY = (this.ClientSize.Height - pnlContainer.Height) / 2;
            pnlContainer.Location = new Point(Math.Max(picCrest.Right + 40, centerX), centerY);
        }

        private void ValidateID_Click(object sender, EventArgs e)
        {
            string id = txtID.Text.Trim();
            if (id.Length == 13 && long.TryParse(id, out _))
            {
                CitizenProfile temp = new CitizenProfile(txtName.Text, id, cmbCitizenship.Text);
                lblMessage.Text = $"Valid ID. Citizen is {temp.Age} years old.";
            }
            else
            {
                lblMessage.Text = "Invalid ID. Must be 13 numeric digits.";
            }
        }

        private void GenerateProfile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || txtID.Text.Length != 13 || cmbCitizenship.SelectedIndex == -1)
            {
                MessageBox.Show("Please validate all inputs first.");
                return;
            }

            CitizenProfile profile = new CitizenProfile(txtName.Text, txtID.Text, cmbCitizenship.Text);
            txtResults.Clear();
            txtResults.AppendText("**** DIGITAL CITIZEN SUMMARY ****" + Environment.NewLine);
            txtResults.AppendText($"Name: {profile.FullName}" + Environment.NewLine);
            txtResults.AppendText($"ID Number: {profile.IDNumber}" + Environment.NewLine);
            txtResults.AppendText($"Age: {profile.Age}" + Environment.NewLine);
            txtResults.AppendText($"Citizenship: {profile.CitizenshipStatus}" + Environment.NewLine);
            txtResults.AppendText($"Validation: Valid ID. Citizen is {profile.Age} years old." + Environment.NewLine);
            txtResults.AppendText($"Processed at: Home Affairs Digital Desk" + Environment.NewLine);
            txtResults.AppendText($"Timestamp: {DateTime.Now:yyyy/MM/dd HH:mm:ss}");
        }
    }
}