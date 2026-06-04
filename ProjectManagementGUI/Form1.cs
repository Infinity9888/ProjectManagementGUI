using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace ProjectManagementGUI
{
    public partial class Form1 : MaterialForm
    {
        private MaterialComboBox comboRole;
        private MaterialTextBox txtName;
        private MaterialTextBox txtEmail;
        private MaterialTextBox txtExtra;
        private MaterialButton btnAdd;
        private MaterialButton btnSave;
        private MaterialButton btnLoad;
        private MaterialListView listViewPeople;

        public Form1()
        {
            InitializeComponent();

            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.BlueGrey800, Primary.BlueGrey900,
                Primary.BlueGrey500, Accent.LightBlue200, TextShade.WHITE);

            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Project Management System";
            this.Size = new System.Drawing.Size(850, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // --- INPUT BLOCK ---
            comboRole = new MaterialComboBox
            {
                Bounds = new System.Drawing.Rectangle(20, 80, 200, 50),
                Hint = "Select Role"
            };
            comboRole.Items.AddRange(new string[] { "Client", "Manager", "Office Worker" });
            comboRole.SelectedIndex = 0;
            comboRole.SelectedIndexChanged += ComboRole_SelectedIndexChanged;
            this.Controls.Add(comboRole);

            txtName = new MaterialTextBox
            {
                Bounds = new System.Drawing.Rectangle(240, 80, 250, 50),
                Hint = "Name"
            };
            this.Controls.Add(txtName);

            txtEmail = new MaterialTextBox
            {
                Bounds = new System.Drawing.Rectangle(510, 80, 280, 50),
                Hint = "Email Address"
            };
            this.Controls.Add(txtEmail);

            txtExtra = new MaterialTextBox
            {
                Bounds = new System.Drawing.Rectangle(20, 150, 470, 50),
                Hint = "Company Name"
            };
            this.Controls.Add(txtExtra);

            btnAdd = new MaterialButton
            {
                Text = "ADD TO LIST",
                Bounds = new System.Drawing.Rectangle(510, 160, 150, 40)
            };
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);

            // --- LIST VIEW BLOCK ---
            listViewPeople = new MaterialListView
            {
                Bounds = new System.Drawing.Rectangle(20, 230, 770, 250),
                View = View.Details,
                FullRowSelect = true
            };
            listViewPeople.Columns.Add("Role", 130);
            listViewPeople.Columns.Add("Name", 180);
            listViewPeople.Columns.Add("Email", 220);
            listViewPeople.Columns.Add("Additional Info", 200);
            this.Controls.Add(listViewPeople);

            // --- FILE OPERATIONS BLOCK ---
            btnSave = new MaterialButton
            {
                Text = "SAVE TO FILE",
                Location = new System.Drawing.Point(20, 500),
                AutoSize = true
            };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnLoad = new MaterialButton
            {
                Text = "READ FROM FILE",
                Location = new System.Drawing.Point(180, 500),
                AutoSize = true
            };
            btnLoad.Click += BtnLoad_Click;
            this.Controls.Add(btnLoad);
        }

        // --- UI LOGIC ---

        private void ComboRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboRole.SelectedIndex == 0) txtExtra.Hint = "Company Name";
            else if (comboRole.SelectedIndex == 1) txtExtra.Hint = "Salary (e.g. 1500.50)";
            else if (comboRole.SelectedIndex == 2) txtExtra.Hint = "Main Skill";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string extra = txtExtra.Text.Trim();

            // 1. ВАЛІДАЦІЯ: Перевірка імені (тільки літери та пробіли, мінімум 2 символи)
            if (!Regex.IsMatch(name, @"^[a-zA-Z\s]+$") || name.Length < 2)
            {
                MaterialMessageBox.Show("Invalid Name! Please use only English letters (minimum 2 characters).", "Validation Error");
                return;
            }

            // 2. ВАЛІДАЦІЯ: Перевірка Email (стандартний формат xxx@yyy.zzz)
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MaterialMessageBox.Show("Invalid Email! Please enter a valid email format (e.g., user@domain.com).", "Validation Error");
                return;
            }

            // 3. ВАЛІДАЦІЯ: Перевірка додаткового поля (не може бути пустим)
            if (string.IsNullOrWhiteSpace(extra))
            {
                MaterialMessageBox.Show("Please fill in the additional information field.", "Validation Error");
                return;
            }

            // Створення об'єктів
            if (comboRole.SelectedIndex == 0) // Client
            {
                Person.AddToList(new Client(name, email, extra));
            }
            else if (comboRole.SelectedIndex == 1) // Manager
            {
                // Валідація зарплати для менеджера
                if (!double.TryParse(extra, out double salary) || salary < 0)
                {
                    MaterialMessageBox.Show("Invalid Salary! Please enter a positive number.", "Validation Error");
                    return;
                }
                Person.AddToList(new Manager(name, email, salary, 0));
            }
            else if (comboRole.SelectedIndex == 2) // Office Worker
            {
                Person.AddToList(new OfficeWorker(name, email, 0, extra));
            }

            RefreshTable();

            txtName.Clear();
            txtEmail.Clear();
            txtExtra.Clear();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (Person.Head == null)
            {
                MaterialMessageBox.Show("The list is empty! Please add at least one person first.", "Warning");
                return;
            }

            // Розумне збереження з урахуванням всіх специфічних полів
            using (StreamWriter writer = new StreamWriter("project_data.txt"))
            {
                Person current = Person.Head;
                while (current != null)
                {
                    string extraData = "None";
                    if (current is Client c) extraData = c.CompanyName;
                    else if (current is Manager m) extraData = m.Salary.ToString();
                    else if (current is OfficeWorker o) extraData = o.CurrentSkill;

                    // Зберігаємо у форматі: Role|Name|Email|ExtraData
                    writer.WriteLine($"{current.GetType().Name}|{current.Name}|{current.Email}|{extraData}");
                    current = current.Next;
                }
            }
            MaterialMessageBox.Show("Data successfully saved to project_data.txt", "Success");
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            if (!File.Exists("project_data.txt"))
            {
                MaterialMessageBox.Show("Save file not found! Please save data first.", "Error");
                return;
            }

            // Очищаємо поточний список перед завантаженням
            Person.Head = null;

            using (StreamReader reader = new StreamReader("project_data.txt"))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] data = line.Split('|');
                    if (data.Length == 4)
                    {
                        if (data[0] == "Client")
                            Person.AddToList(new Client(data[1], data[2], data[3]));
                        else if (data[0] == "Manager")
                        {
                            double.TryParse(data[3], out double salary);
                            Person.AddToList(new Manager(data[1], data[2], salary, 0));
                        }
                        else if (data[0] == "OfficeWorker")
                            Person.AddToList(new OfficeWorker(data[1], data[2], 0, data[3]));
                    }
                }
            }

            RefreshTable(); // Оновлюємо таблицю після завантаження
            MaterialMessageBox.Show("Data loaded successfully from file!", "Success");
        }

        private void RefreshTable()
        {
            listViewPeople.Items.Clear();
            Person current = Person.Head;

            while (current != null)
            {
                var item = new ListViewItem(current.GetType().Name);
                item.SubItems.Add(current.Name);
                item.SubItems.Add(current.Email);

                if (current is Client c) item.SubItems.Add($"Company: {c.CompanyName}");
                else if (current is Manager m) item.SubItems.Add($"Salary: ${m.Salary}");
                else if (current is OfficeWorker o) item.SubItems.Add($"Skill: {o.CurrentSkill}");
                else item.SubItems.Add("");

                listViewPeople.Items.Add(item);
                current = current.Next;
            }
        }
    }
}