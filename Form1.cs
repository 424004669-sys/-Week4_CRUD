
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public partial class frmTaskManager : Form
    {
        private readonly StudentRepository repository = new();

        private TextBox txtFullName = new();
        private TextBox txtYear = new();
        private ComboBox cboCourse = new();
        private DataGridView dgvStudents = new();
        private Label lblStatus = new();

        private int selectedId = 0;

        private readonly Color purple =
            Color.FromArgb(120, 99, 156);

        private readonly Color darkPurple =
            Color.FromArgb(73, 54, 95);

        private readonly Color lavender =
            Color.FromArgb(232, 223, 242);

        public frmTaskManager()
        {
            InitializeComponent();
            BuildInterface();

            Shown += (s, e) => LoadStudents();
        }

        // ============================
        // GUI DESIGN
        // ============================

        private void BuildInterface()
        {
            Text = "Student Management System";
            ClientSize = new Size(850, 620);
            MinimumSize = Size;
            BackColor = Color.FromArgb(247, 245, 249);
            Font = new Font("Segoe UI", 10);

            Panel header = new Panel
            {
                Location = new Point(25, 20),
                Size = new Size(800, 90),
                BackColor = lavender
            };

            Label title = new Label
            {
                Text = "Student Management",
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = darkPurple,
                AutoSize = true,
                Location = new Point(18, 10)
            };

            Label subtitle = new Label
            {
                Text = "Manage and organize student records.",
                ForeColor = purple,
                AutoSize = true,
                Location = new Point(21, 58)
            };

            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            Controls.Add(header);

            AddLabel("Full Name", 25, 125);

            txtFullName.SetBounds(25, 150, 800, 30);
            txtFullName.TabIndex = 0;
            Controls.Add(txtFullName);

            AddLabel("Course", 25, 195);
            AddLabel("Year Level (1-4)", 440, 195);

            cboCourse.SetBounds(25, 220, 385, 30);
            cboCourse.DropDownStyle = ComboBoxStyle.DropDownList;

            cboCourse.Items.AddRange(new object[]
            {
                "BSIT", "BSCS", "BSIS", "BSBA", "BSED", "BEED"
            });

            cboCourse.TabIndex = 1;
            Controls.Add(cboCourse);

            txtYear.SetBounds(440, 220, 385, 30);
            txtYear.TabIndex = 2;
            Controls.Add(txtYear);

            Button btnAdd = CreateButton(
                "Add Student", 25, purple, Color.White);

            Button btnUpdate = CreateButton(
                "Update", 230, lavender, darkPurple);

            Button btnDelete = CreateButton(
                "Delete", 435,
                Color.FromArgb(246, 230, 235),
                Color.FromArgb(166, 76, 101));

            Button btnClear = CreateButton(
                "Clear", 640, lavender, darkPurple);

            btnAdd.TabIndex = 3;
            btnUpdate.TabIndex = 4;
            btnDelete.TabIndex = 5;
            btnClear.TabIndex = 6;

            btnAdd.Click += (s, e) => AddStudent();
            btnUpdate.Click += (s, e) => UpdateStudent();
            btnDelete.Click += (s, e) => DeleteStudent();
            btnClear.Click += (s, e) => ClearFields();

            AddLabel("Student Records", 25, 330);

            dgvStudents.SetBounds(25, 360, 800, 205);
            dgvStudents.BackgroundColor = Color.White;
            dgvStudents.BorderStyle = BorderStyle.FixedSingle;
            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.MultiSelect = false;
            dgvStudents.RowHeadersVisible = false;

            dgvStudents.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvStudents.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvStudents.EnableHeadersVisualStyles = false;

            dgvStudents.ColumnHeadersDefaultCellStyle.BackColor =
                lavender;

            dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor =
                darkPurple;

            dgvStudents.DefaultCellStyle.SelectionBackColor =
                purple;

            dgvStudents.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvStudents.CellClick += SelectStudent;
            dgvStudents.TabIndex = 7;

            Controls.Add(dgvStudents);

            lblStatus.SetBounds(25, 580, 800, 25);
            lblStatus.ForeColor = purple;
            lblStatus.Text = "Status: Ready";

            Controls.Add(lblStatus);
        }

        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = darkPurple
            };

            Controls.Add(label);
        }

        private Button CreateButton(
            string text, int x, Color bg, Color fg)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, 270),
                Size = new Size(185, 42),
                BackColor = bg,
                ForeColor = fg,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            Controls.Add(button);
            return button;
        }

        // ============================
        // INPUT VALIDATION
        // ============================

        private bool ValidateInput(out int year)
        {
            year = 0;

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                ShowWarning("Please enter the full name.");
                txtFullName.Focus();
                return false;
            }

            if (txtFullName.Text.Trim().Length > 100)
            {
                ShowWarning(
                    "Full name must not exceed 100 characters.");
                txtFullName.Focus();
                return false;
            }

            if (cboCourse.SelectedIndex == -1)
            {
                ShowWarning("Please select a course.");
                cboCourse.Focus();
                return false;
            }

            if (cboCourse.Text.Length > 20)
            {
                ShowWarning(
                    "Course must not exceed 20 characters.");
                return false;
            }

            if (!int.TryParse(txtYear.Text.Trim(), out year))
            {
                ShowWarning(
                    "Please enter a numeric year level.");
                txtYear.Focus();
                return false;
            }

            if (year < 1 || year > 4)
            {
                ShowWarning(
                    "Year level must be between 1 and 4.");
                txtYear.Focus();
                return false;
            }

            return true;
        }

        private Student GetStudent(int year)
        {
            return new Student
            {
                StudentId = selectedId,
                FullName = txtFullName.Text.Trim(),
                Course = cboCourse.Text,
                YearLevel = year
            };
        }

        // ============================
        // READ
        // ============================

        private void LoadStudents()
        {
            try
            {
                dgvStudents.DataSource = repository.GetAll();

                dgvStudents.Columns["StudentId"].HeaderText = "ID";
                dgvStudents.Columns["FullName"].HeaderText =
                    "Full Name";
                dgvStudents.Columns["YearLevel"].HeaderText =
                    "Year Level";

                dgvStudents.Columns["StudentId"].FillWeight = 40;
                dgvStudents.Columns["FullName"].FillWeight = 160;

                ClearFields();

                lblStatus.Text =
                    $"Status: {dgvStudents.Rows.Count} records loaded.";
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // ============================
        // CREATE
        // ============================

        private void AddStudent()
        {
            if (!ValidateInput(out int year))
                return;

            try
            {
                if (repository.Add(GetStudent(year)))
                {
                    LoadStudents();
                    MessageBox.Show(
                        "Student added successfully.",
                        "Success");

                    lblStatus.Text =
                        "Status: Student added successfully.";
                }
                else
                {
                    ShowWarning("Unable to add the student.");
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // ============================
        // UPDATE
        // ============================

        private void UpdateStudent()
        {
            if (selectedId == 0)
            {
                ShowWarning("Please select a student to update.");
                return;
            }

            if (!ValidateInput(out int year))
                return;

            try
            {
                if (repository.Update(GetStudent(year)))
                {
                    LoadStudents();
                    MessageBox.Show(
                        "Student updated successfully.",
                        "Success");

                    lblStatus.Text =
                        "Status: Student updated successfully.";
                }
                else
                {
                    ShowWarning(
                        "Student record was not found.");
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // ============================
        // DELETE
        // ============================

        private void DeleteStudent()
        {
            if (selectedId == 0)
            {
                ShowWarning("Please select a student to delete.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
            {
                lblStatus.Text = "Status: Deletion canceled.";
                return;
            }

            try
            {
                if (repository.Delete(selectedId))
                {
                    LoadStudents();

                    MessageBox.Show(
                        "Student deleted successfully.",
                        "Success");

                    lblStatus.Text =
                        "Status: Student deleted successfully.";
                }
                else
                {
                    ShowWarning(
                        "Student record was not found.");
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // ============================
        // SELECT AND CLEAR
        // ============================

        private void SelectStudent(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvStudents.Rows[e.RowIndex].DataBoundItem
                is Student student)
            {
                selectedId = student.StudentId;

                txtFullName.Text = student.FullName;
                cboCourse.SelectedItem = student.Course;
                txtYear.Text = student.YearLevel.ToString();

                lblStatus.Text =
                    $"Status: Selected Student ID {selectedId}";
            }
        }

        private void ClearFields()
        {
            selectedId = 0;
            txtFullName.Clear();
            cboCourse.SelectedIndex = -1;
            txtYear.Clear();
            dgvStudents.ClearSelection();
            txtFullName.Focus();

            lblStatus.Text = "Status: Ready";
        }

        // ============================
        // ERROR HANDLING
        // ============================

        private void ShowWarning(string message)
        {
            MessageBox.Show(
                message,
                "Validation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void ShowDatabaseError()
        {
            MessageBox.Show(
                "Unable to access the database. " +
                "Please check the connection and try again.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            lblStatus.Text = "Status: Database connection error.";
        }
    }
}
