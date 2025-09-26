Imports System.Windows.Forms
Imports System.Data

Public Class FrmSach
    Inherits Form

    Private db As New DatabaseHelper()
    Private dgv As DataGridView
    Private txtMa, txtTen, txtLoai, txtLinhVuc, txtTacGia, txtNXB As TextBox
    Private dtNgayXB As DateTimePicker
    Private btnThem, btnSua, btnXoa, btnReload As Button

    Public Sub New()
        Me.Text = "Quản lý Sách"
        Me.Width = 900
        Me.Height = 500
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        dgv = New DataGridView() With {.Left = 10, .Top = 10, .Width = 860, .Height = 220, .ReadOnly = True, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill}

        Dim lblX As Integer = 10, lblY As Integer = 240, lblW As Integer = 80, ctrlX As Integer = 100, ctrlW As Integer = 240, rowH As Integer = 30

        Dim lblMa = New Label() With {.Text = "Mã sách", .Left = lblX, .Top = lblY, .Width = lblW}
        txtMa = New TextBox() With {.Left = ctrlX, .Top = lblY, .Width = ctrlW}

        Dim lblTen = New Label() With {.Text = "Tên sách", .Left = lblX, .Top = lblY + rowH, .Width = lblW}
        txtTen = New TextBox() With {.Left = ctrlX, .Top = lblY + rowH, .Width = ctrlW}

        Dim lblLoai = New Label() With {.Text = "Loại sách", .Left = lblX + 360, .Top = lblY, .Width = lblW}
        txtLoai = New TextBox() With {.Left = ctrlX + 360, .Top = lblY, .Width = ctrlW}

        Dim lblLinhVuc = New Label() With {.Text = "Lĩnh vực", .Left = lblX + 360, .Top = lblY + rowH, .Width = lblW}
        txtLinhVuc = New TextBox() With {.Left = ctrlX + 360, .Top = lblY + rowH, .Width = ctrlW}

        Dim lblTacGia = New Label() With {.Text = "Tác giả", .Left = lblX, .Top = lblY + rowH * 2, .Width = lblW}
        txtTacGia = New TextBox() With {.Left = ctrlX, .Top = lblY + rowH * 2, .Width = ctrlW}

        Dim lblNXB = New Label() With {.Text = "NXB", .Left = lblX + 360, .Top = lblY + rowH * 2, .Width = lblW}
        txtNXB = New TextBox() With {.Left = ctrlX + 360, .Top = lblY + rowH * 2, .Width = ctrlW}

        Dim lblNgay = New Label() With {.Text = "Ngày xuất bản", .Left = lblX, .Top = lblY + rowH * 3, .Width = lblW}
        dtNgayXB = New DateTimePicker() With {.Left = ctrlX, .Top = lblY + rowH * 3, .Width = ctrlW, .Format = DateTimePickerFormat.Short}

        btnThem = New Button() With {.Text = "Thêm", .Left = 10, .Top = lblY + rowH * 4 + 10, .Width = 100}
        btnSua = New Button() With {.Text = "Sửa", .Left = 120, .Top = lblY + rowH * 4 + 10, .Width = 100}
        btnXoa = New Button() With {.Text = "Xóa", .Left = 230, .Top = lblY + rowH * 4 + 10, .Width = 100}
        btnReload = New Button() With {.Text = "Tải lại", .Left = 340, .Top = lblY + rowH * 4 + 10, .Width = 100}

        AddHandler btnThem.Click, AddressOf btnThem_Click
        AddHandler btnSua.Click, AddressOf btnSua_Click
        AddHandler btnXoa.Click, AddressOf btnXoa_Click
        AddHandler btnReload.Click, Sub(s, e) LoadData()
        AddHandler dgv.SelectionChanged, AddressOf dgv_SelectionChanged

        Me.Controls.AddRange(New Control() {dgv, lblMa, txtMa, lblTen, txtTen, lblLoai, txtLoai, lblLinhVuc, txtLinhVuc, lblTacGia, txtTacGia, lblNXB, txtNXB, lblNgay, dtNgayXB, btnThem, btnSua, btnXoa, btnReload})

        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            Dim dt As DataTable = db.GetData("SELECT MASACH, TENSACH, LOAISACH, LINHVUC, TACGIA, NXB, CONVERT(varchar(10), NGAYXUATBAN, 103) AS NGAYXUATBAN FROM SACH")
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs)
        Try
            Dim sql As String = String.Format("INSERT INTO SACH VALUES('{0}', N'{1}', N'{2}', N'{3}', N'{4}', N'{5}', '{6}')", txtMa.Text.Trim(), txtTen.Text.Trim(), txtLoai.Text.Trim(), txtLinhVuc.Text.Trim(), txtTacGia.Text.Trim(), txtNXB.Text.Trim(), dtNgayXB.Value.ToString("yyyy-MM-dd"))
            db.ExecuteNonQuery(sql)
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs)
        Try
            Dim sql As String = String.Format("UPDATE SACH SET TENSACH=N'{0}', LOAISACH=N'{1}', LINHVUC=N'{2}', TACGIA=N'{3}', NXB=N'{4}', NGAYXUATBAN='{5}' WHERE MASACH='{6}'", txtTen.Text.Trim(), txtLoai.Text.Trim(), txtLinhVuc.Text.Trim(), txtTacGia.Text.Trim(), txtNXB.Text.Trim(), dtNgayXB.Value.ToString("yyyy-MM-dd"), txtMa.Text.Trim())
            db.ExecuteNonQuery(sql)
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi sửa: " & ex.Message)
        End Try
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs)
        Try
            Dim sql As String = String.Format("DELETE FROM SACH WHERE MASACH='{0}'", txtMa.Text.Trim())
            db.ExecuteNonQuery(sql)
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa: " & ex.Message)
        End Try
    End Sub

    Private Sub dgv_SelectionChanged(sender As Object, e As EventArgs)
        If dgv.CurrentRow Is Nothing Then Return
        Try
            txtMa.Text = Convert.ToString(dgv.CurrentRow.Cells("MASACH").Value)
            txtTen.Text = Convert.ToString(dgv.CurrentRow.Cells("TENSACH").Value)
            txtLoai.Text = Convert.ToString(dgv.CurrentRow.Cells("LOAISACH").Value)
            txtLinhVuc.Text = Convert.ToString(dgv.CurrentRow.Cells("LINHVUC").Value)
            txtTacGia.Text = Convert.ToString(dgv.CurrentRow.Cells("TACGIA").Value)
            txtNXB.Text = Convert.ToString(dgv.CurrentRow.Cells("NXB").Value)
            Dim d As String = Convert.ToString(dgv.CurrentRow.Cells("NGAYXUATBAN").Value)
            If Not String.IsNullOrEmpty(d) Then
                Dim dt As DateTime
                If DateTime.TryParse(d, dt) Then dtNgayXB.Value = dt
            End If
        Catch ex As Exception
            ' ignore
        End Try
    End Sub
End Class
