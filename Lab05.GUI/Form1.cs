using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Lab05.BUS;
using Lab05.DAL.Entities;

namespace Lab05.GUI
{
    public partial class Form1 : Form
    {
        private StudentService studentService = new StudentService();
        private FacultyService facultyService = new FacultyService();
        private string selectedImagePath = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFaculties();
            LoadStudents();
            
            // Đăng ký sự kiện cho checkbox
            chkUnregisterMajor.CheckedChanged += chkUnregisterMajor_CheckedChanged;
        }

        private void LoadFaculties()
        {
            try
            {
                var faculties = facultyService.GetAll();
                cmbKhoa.DataSource = faculties;
                cmbKhoa.DisplayMember = "FacultyName";
                cmbKhoa.ValueMember = "FacultyID";
                
                // Set default selection
                if (faculties.Count > 0)
                {
                    cmbKhoa.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối database: " + ex.Message);
            }
        }

        private void LoadStudents()
        {
            try
            {
                // Lấy danh sách sinh viên từ CSDL
                var students = chkUnregisterMajor.Checked ?
                    studentService.GetAllHasNoMajor() :
                    studentService.GetAll();

                // Fill vào DataGridView
                BindGrid(students);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        private void BindGrid(List<Student> listStudent)
        {
            dgvStudents.Rows.Clear();
            foreach (var item in listStudent)
            {
                int index = dgvStudents.Rows.Add();
                dgvStudents.Rows[index].Cells[0].Value = item.StudentID;
                dgvStudents.Rows[index].Cells[1].Value = item.FullName;
                if (item.Faculty != null)
                    dgvStudents.Rows[index].Cells[2].Value = item.Faculty.FacultyName;
                dgvStudents.Rows[index].Cells[3].Value = item.AverageScore + "";
                if (item.Major != null)
                    dgvStudents.Rows[index].Cells[4].Value = item.Major.Name + "";
                ShowAvatar(item.Avatar);
            }
        }

        private void ShowAvatar(string avatarFileName)
        {
            if (!string.IsNullOrEmpty(avatarFileName))
            {
                string imagePath = Path.Combine(Application.StartupPath, "Images", avatarFileName);
                if (File.Exists(imagePath))
                {
                    picAvatar.Image = Image.FromFile(imagePath);
                }
                else
                {
                    picAvatar.Image = null;
                }
            }
            else
            {
                picAvatar.Image = null;
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = openFile.FileName;
                picAvatar.Image = Image.FromFile(selectedImagePath);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrEmpty(txtHoTen.Text))
                {
                    MessageBox.Show("Vui lòng nhập họ tên!");
                    return;
                }
                if (string.IsNullOrEmpty(txtDTB.Text) || !double.TryParse(txtDTB.Text, out double score))
                {
                    MessageBox.Show("Vui lòng nhập điểm trung bình hợp lệ!");
                    return;
                }

                int studentId;
                if (txtMSSV.Tag != null)
                {
                    studentId = (int)txtMSSV.Tag;
                }
                else
                {
                    if (!int.TryParse(txtMSSV.Text, out studentId))
                    {
                        MessageBox.Show("Vui lòng nhập MSSV hợp lệ!");
                        return;
                    }
                }

                var student = new Student
                {
                    StudentID = studentId,
                    FullName = txtHoTen.Text,
                    FacultyID = (int)cmbKhoa.SelectedValue,
                    MajorID = null, // Mặc định chưa có chuyên ngành
                    AverageScore = score,
                    Avatar = null
                };

                // Xử lý lưu avatar
                if (!string.IsNullOrEmpty(selectedImagePath))
                {
                    string imagesDir = Path.Combine(Application.StartupPath, "Images");
                    if (!Directory.Exists(imagesDir))
                        Directory.CreateDirectory(imagesDir);

                    string fileName = student.StudentID + Path.GetExtension(selectedImagePath);
                    string destPath = Path.Combine(imagesDir, fileName);
                    File.Copy(selectedImagePath, destPath, true);

                    // Lưu tên file vào database
                    student.Avatar = fileName;
                }

                studentService.InsertUpdate(student);
                LoadStudents();
                ClearForm();
                MessageBox.Show("Thêm/cập nhật thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null)
            {
                if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    var student = (Student)dgvStudents.CurrentRow.DataBoundItem;
                    studentService.Delete(student.StudentID);
                    LoadStudents();
                    ClearForm();
                    MessageBox.Show("Xóa thành công!");
                }
            }
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Lấy StudentID từ cột đầu tiên
                int studentId = Convert.ToInt32(dgvStudents.Rows[e.RowIndex].Cells[0].Value);
                var student = studentService.FindById(studentId);

                if (student != null)
                {
                    txtMSSV.Text = student.StudentID.ToString();
                    txtMSSV.Tag = student.StudentID;
                    txtHoTen.Text = student.FullName;
                    cmbKhoa.SelectedValue = student.FacultyID;
                    txtDTB.Text = student.AverageScore.ToString();

                    // Load avatar từ database
                    ShowAvatar(student.Avatar);
                }
            }
        }

        private void chkUnregisterMajor_CheckedChanged(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void chkUnregisterMajor_CheckedChanged(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void ClearForm()
        {
            txtMSSV.Text = "";
            txtMSSV.Tag = null;
            txtHoTen.Text = "";
            txtDTB.Text = "";
            picAvatar.Image = null;
            selectedImagePath = "";
        }

        private void dangKyChuyenNganhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRegister frm = new frmRegister();
            frm.ShowDialog();
            // Refresh lại danh sách sau khi đăng ký
            LoadStudents();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            MessageBox.Show("Đã reset form!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void xuatBaoCaoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy danh sách sinh viên hiện tại (đã lọc theo checkbox)
                var students = chkUnregisterMajor.Checked ?
                    studentService.GetAllHasNoMajor() :
                    studentService.GetAll();

                if (students.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất báo cáo!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo SaveFileDialog để chọn nơi lưu file
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                saveFileDialog.FileName = $"BaoCaoSinhVien_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                saveFileDialog.Title = "Chọn nơi lưu báo cáo";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Xuất dữ liệu ra file CSV
                    ExportToCSV(students, saveFileDialog.FileName);
                    MessageBox.Show($"Đã xuất báo cáo thành công!\nĐường dẫn: {saveFileDialog.FileName}",
                                  "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCSV(List<Student> students, string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                // Ghi header
                writer.WriteLine("MSSV,Họ Tên,Khoa,Chuyên ngành,Điểm TB");

                // Ghi dữ liệu
                foreach (var student in students)
                {
                    string facultyName = student.Faculty?.FacultyName ?? "N/A";
                    string majorName = student.Major?.Name ?? "Chưa có chuyên ngành";
                    string line = $"{student.StudentID},\"{student.FullName}\",\"{facultyName}\",\"{majorName}\",{student.AverageScore}";
                    writer.WriteLine(line);
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc muốn thoát ứng dụng?", "Xác nhận thoát",
                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true; // Hủy việc đóng form
            }
        }
    }
}
