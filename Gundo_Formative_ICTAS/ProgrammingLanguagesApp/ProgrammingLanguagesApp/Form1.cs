using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProgrammingLanguagesApp
{
    public partial class Form1 : Form
    {
        private Panel pnlWhiteCard;
        private ListBox lstLanguages;
        private TextBox txtInput;
        private Button btnAdd;
        private Button btnRemove;
        private Label lblStatus;
        private Label lblTitle;

        public Form1()
        {
            InitializeCustomComponents();
            this.Shown += (s, e) => CenterTheCard();
            this.Resize += (s, e) => CenterTheCard();
        }

        private void InitializeCustomComponents()
        {
            // --- 1. Form Background Settings ---
            this.Text = "Favourite Programming Languages";
            this.Size = new Size(1100, 850);
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.StartPosition = FormStartPosition.CenterScreen;

            // --- 2. The White "Card" (Expanded to fit everything) ---
            pnlWhiteCard = new Panel();
            pnlWhiteCard.Size = new Size(950, 650);
            pnlWhiteCard.BackColor = Color.White;
            pnlWhiteCard.BorderStyle = BorderStyle.FixedSingle;

            // --- 3. Title (Fixed to show the full word "Languages") ---
            lblTitle = new Label();
            lblTitle.Text = "My Favourite Programming Languages"; // Full text restored
            lblTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            // Size increased to 800 to prevent text cutting
            lblTitle.Size = new Size(800, 80);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point((950 - 800) / 2, 20);

            // --- 4. ListBox (Widened to be larger than the heading area) ---
            lstLanguages = new ListBox();
            lstLanguages.Font = new Font("Segoe UI", 12);
            lstLanguages.Size = new Size(850, 280); // Massive width
            lstLanguages.Location = new Point(50, 110);
            lstLanguages.BorderStyle = BorderStyle.FixedSingle;

            // --- 5. TextBox (Matching the ListBox width) ---
            txtInput = new TextBox();
            txtInput.Size = new Size(850, 35);
            txtInput.Location = new Point(50, 410);
            txtInput.Font = new Font("Segoe UI", 12);
            txtInput.PlaceholderText = "Enter programming language";

            // --- 6. Buttons ---
            btnAdd = new Button()
            {
                Text = "Add Language",
                Size = new Size(160, 50),
                Location = new Point(50, 470),
                BackColor = Color.FromArgb(50, 100, 230),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += (s, e) => AddLanguage();

            btnRemove = new Button()
            {
                Text = "Remove",
                Size = new Size(160, 50),
                Location = new Point(220, 470),
                BackColor = Color.FromArgb(220, 30, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.Click += (s, e) => RemoveLanguage();

            // --- 7. Status Label ---
            lblStatus = new Label();
            lblStatus.Text = "";
            lblStatus.Font = new Font("Segoe UI", 9.5f, FontStyle.Italic);
            lblStatus.ForeColor = Color.DimGray;
            lblStatus.Size = new Size(850, 30);
            lblStatus.Location = new Point(50, 540);

            // Assembly
            pnlWhiteCard.Controls.AddRange(new Control[] { lblTitle, lstLanguages, txtInput, btnAdd, btnRemove, lblStatus });
            this.Controls.Add(pnlWhiteCard);

            CenterTheCard();
        }

        private void CenterTheCard()
        {
            if (pnlWhiteCard != null)
            {
                int centerX = (this.ClientSize.Width - pnlWhiteCard.Width) / 2;
                int centerY = (this.ClientSize.Height - pnlWhiteCard.Height) / 2;
                pnlWhiteCard.Location = new Point(centerX, centerY);
            }
        }

        private void AddLanguage()
        {
            string input = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(input)) return; // Prevents empty input

            if (lstLanguages.Items.Contains(input)) // Prevents duplicate languages
            {
                MessageBox.Show("Language already exists!");
            }
            else
            {
                lstLanguages.Items.Add(input);
                // Shows date and time of addition
                lblStatus.Text = $"Added '{input}' at {DateTime.Now:dd MMM yyyy HH:mm:ss}";
                txtInput.Clear();
                txtInput.Focus();
            }
        }

        private void RemoveLanguage()
        {
            if (lstLanguages.SelectedItem != null) // Allows removal of selected item
            {
                string removed = lstLanguages.SelectedItem.ToString();
                lstLanguages.Items.Remove(removed);
                lblStatus.Text = $"Removed '{removed}' at {DateTime.Now:dd MMM yyyy HH:mm:ss}";
            }
        }
    }
}