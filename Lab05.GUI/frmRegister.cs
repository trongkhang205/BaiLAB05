using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Lab05.BUS;
using Lab05.DAL.Entities;

namespace Lab05.GUI
{
    public partial class frmRegister : Form
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();
        private readonly MajorService majorService = new MajorService();

        public frmRegister()
        {
            InitializeComponent();
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {
            try
            {
                LoadFaculties();
                SetGridViewStyle(dgvStudents);
                SetUpDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SetUpDataGridView()
        {
            // Xóa các cột tự động tạo
            dgvStudents.Columns.Clear();

            // Thêm cột checkbox
            DataGridViewCheckBoxColumn chkColumn = new DataGridViewCheckBoxColumn();
            chkColumn.HeaderText = "Chọn";
            chkColumn.Name = "chkSelect";
            chkColumn.Width = 50;
            dgvStudents.Columns.Add(chkColumn);

            // Thêm cột MSSV
            dgvStudents.Columns.Add("StudentID", "MSSV");
            dgvStudents.Columns[1].Width = 100;

            // Thêm cột Họ tên
            dgvStudents.Columns.Add("FullName", "Họ Tên");
            dgvStudents.Columns[2].Width = 150;

            // Thêm cột Điểm TB
            dgvStudents.Columns.Add("AverageScore", "Điểm TB");
            dgvStudents.Columns[3].Width = 80;
        }

        private void LoadFaculties()
        {
            var faculties = facultyService.GetAll();
            cmbFaculty.DataSource = faculties;
            cmbFaculty.DisplayMember = "FacultyName";
            cmbFaculty.ValueMember = "FacultyID";

            if (faculties.Count > 0)
            {
                cmbFaculty.SelectedIndex = 0;
            }
        }

        private void cmbFaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFaculty.SelectedValue != null)
            {
                int facultyId = (int)cmbFaculty.SelectedValue;
                LoadMajorsByFaculty(facultyId);
                LoadStudentsWithoutMajor(facultyId);
            }
        }

        private void LoadMajorsByFaculty(int facultyId)
        {
            var majors = majorService.GetByFacultyId(facultyId);
            cmbMajor.DataSource = majors;
            cmbMajor.DisplayMember = "Name";
            cmbMajor.ValueMember = "MajorID";

            if (majors.Count > 0)
            {
                cmbMajor.SelectedIndex = 0;
            }
        }

        private void LoadStudentsWithoutMajor(int facultyId)
        {
            var students = studentService.GetAll()
                .Where(s => s.FacultyID == facultyId && s.MajorID == null)
                .ToList();

            BindGrid(students);
        }

        private void BindGrid(List<Student> students)
        {
            dgvStudents.Rows.Clear();
            foreach (var student in students)
            {
                int index = dgvStudents.Rows.Add();
                dgvStudents.Rows[index].Cells["chkSelect"].Value = false; // Checkbox
                dgvStudents.Rows[index].Cells["StudentID"].Value = student.StudentID;
                dgvStudents.Rows[index].Cells["FullName"].Value = student.FullName;
                dgvStudents.Rows[index].Cells["AverageScore"].Value = student.AverageScore;
            }
        }

        private void SetGridViewStyle(DataGridView dgview)
        {
            dgview.BorderStyle = BorderStyle.None;
            dgview.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dgview.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgview.BackgroundColor = Color.White;
            dgview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbMajor.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn chuyên ngành!");
                    return;
                }

                // Đếm số sinh viên được chọn
                int selectedCount = 0;
                foreach (DataGridViewRow row in dgvStudents.Rows)
                {
                    DataGridViewCheckBoxCell chk = (DataGridViewCheckBoxCell)row.Cells["chkSelect"];
                    if (chk.Value != null && (bool)chk.Value)
                    {
                        selectedCount++;
                    }
                }

                if (selectedCount == 0)
                {
                    MessageBox.Show("Vui lòng chọn ít nhất một sinh viên!");
                    return;
                }

                // Confirm dialog
                var result = MessageBox.Show(
                    $"Bạn có chắc muốn đăng ký chuyên ngành '{cmbMajor.Text}' cho {selectedCount} sinh viên?",
                    "Xác nhận đăng ký",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                    return;

                int majorId = (int)cmbMajor.SelectedValue;
                int registeredCount = 0;

                foreach (DataGridViewRow row in dgvStudents.Rows)
                {
                    DataGridViewCheckBoxCell chk = (DataGridViewCheckBoxCell)row.Cells["chkSelect"];
                    if (chk.Value != null && (bool)chk.Value)
                    {
                        int studentId = Convert.ToInt32(row.Cells["StudentID"].Value);
                        var student = studentService.FindById(studentId);
                        if (student != null)
                        {
                            student.MajorID = majorId;
                            studentService.InsertUpdate(student);
                            registeredCount++;
                        }
                    }
                }

                if (registeredCount > 0)
                {
                    MessageBox.Show($"Đã đăng ký thành công {registeredCount} sinh viên!");
                    // Refresh lại danh sách
                    int facultyId = (int)cmbFaculty.SelectedValue;
                    LoadStudentsWithoutMajor(facultyId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                DataGridViewCheckBoxCell chk = (DataGridViewCheckBoxCell)row.Cells[0];
                chk.Value = chkSelectAll.Checked;
            }
        }
    }
}
