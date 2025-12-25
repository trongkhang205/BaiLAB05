# Hệ thống Quản lý Sinh viên

## Tính năng chính

### 1. Quản lý Sinh viên (Form1)
- **Thêm/Sửa/Xóa sinh viên**
- **Upload avatar**: Lưu vào thư mục `Images/` với tên `{StudentID}.{extension}`
- **Lọc sinh viên**: Checkbox "Chưa đăng ký chuyên ngành" để hiển thị chỉ sinh viên chưa có major
- **Tìm kiếm và chỉnh sửa**: Click vào dòng trong DataGridView để load thông tin

### 2. Đăng ký Chuyên ngành (frmRegister)
- **Chọn Khoa**: Combobox tự động load các chuyên ngành của khoa đó
- **Hiển thị sinh viên**: Chỉ sinh viên của khoa đã chọn và chưa có chuyên ngành
- **Đăng ký hàng loạt**: Check chọn nhiều sinh viên và đăng ký cùng lúc
- **Checkbox "Chọn tất cả"**: Chọn/bỏ chọn tất cả sinh viên

### 3. Các tính năng bổ sung

#### Thông báo và Xác nhận
- ✅ **Xác nhận xóa**: Dialog "Bạn có chắc muốn xóa?" khi xóa sinh viên
- ✅ **Xác nhận đăng ký**: Dialog xác nhận trước khi đăng ký chuyên ngành cho nhiều sinh viên
- ✅ **Xác nhận thoát**: Dialog "Bạn có chắc muốn thoát ứng dụng?" khi đóng form chính
- ✅ **Thông báo thành công**: Hiển thị message khi thao tác thành công

#### Nút điều khiển
- ✅ **Nút "Quay lại"**: Reset form về trạng thái ban đầu, xóa tất cả input

#### Xuất báo cáo
- ✅ **Menu "Xuất báo cáo"**: Xuất danh sách sinh viên hiện tại ra file CSV
- ✅ **Lọc theo điều kiện**: Xuất theo trạng thái checkbox "Chưa đăng ký chuyên ngành"
- ✅ **Thông tin đầy đủ**: Bao gồm MSSV, Họ tên, Khoa, Chuyên ngành, Điểm TB

## Cấu trúc Database

```sql
-- Chạy script trong temp.sql để tạo database StudentDB
```

### Các bảng:
- **Faculties**: Thông tin khoa
- **Majors**: Thông tin chuyên ngành (thuộc khoa)
- **Students**: Thông tin sinh viên (có avatar, major nullable)

## Cách sử dụng

### Khởi động
1. Chạy SQL script để tạo database
2. Mở ứng dụng → Form quản lý sinh viên hiện ra

### Quản lý sinh viên
1. **Thêm mới**: Điền thông tin → Click "Add/Update"
2. **Sửa**: Click vào dòng trong bảng → Sửa thông tin → Click "Add/Update"
3. **Xóa**: Chọn dòng → Click "Delete" → Xác nhận
4. **Upload ảnh**: Click "..." → Chọn file ảnh → Tự động lưu với tên MSSV
5. **Lọc**: Check/Uncheck "Chưa đăng ký chuyên ngành"

### Đăng ký chuyên ngành
1. Vào Menu "Chức Năng" → "Đăng ký chuyên ngành"
2. Chọn Khoa trong combobox
3. Check chọn sinh viên cần đăng ký
4. Chọn chuyên ngành trong combobox
5. Click "Đăng ký" → Xác nhận

### Xuất báo cáo
1. Menu "Chức Năng" → "Xuất báo cáo"
2. Chọn bộ lọc nếu cần (checkbox)
3. Chọn đường dẫn lưu file CSV
4. File sẽ chứa thông tin đầy đủ của các sinh viên

## Lưu ý kỹ thuật

- **Connection String**: Cập nhật trong `Lab05.DAL\App.Config`
- **Avatar**: Lưu trong thư mục `bin/Debug/Images/`
- **MajorID**: `null` = chưa có chuyên ngành, có giá trị = đã có chuyên ngành
- **Navigation Properties**: Sử dụng Include() để load quan hệ Faculty/Major

## Kiến trúc ứng dụng

- **3 tầng**: DAL (Data Access) - BUS (Business Logic) - GUI (Presentation)
- **Entity Framework**: Code First với DbContext
- **LINQ**: Query dữ liệu với Include navigation properties
