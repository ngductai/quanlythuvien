Imports System.Windows.Forms
Imports System.Data

Public Class FrmDocGia
    Inherits Form

    Private db As New DatabaseHelper()
    Private dgv As DataGridView
    Private txtMa, txtTen, txtSDT, txtDiaChi As TextBox
    Private dtNgaySinh As DateTimePicker
    Private cbGT As ComboBox
    Private btnThem, btnSua, btnXoa, btnReload As Button

    Public Sub New()
        Me.Text = "Quản lý Độc giả"
        Me.Width = 800
        Me.Height = 450
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        dgv = New DataGridView() With {.Left = 10, .Top = 10, .Width = 760, .Height = 200, .ReadOnly = True, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill}

        Dim lblX As Integer = 10, lblY As Integer = 220, lblW As Integer = 80, ctrlX As Integer = 100, ctrlW As Integer = 250, rowH As Integer = 30

        Dim lblMa = New Label() With {.Text = "Mã DG", .Left = lblX, .Top = lblY, .Width = lblW}
        txtMa = New TextBox() With {.Left = ctrlX, .Top = lblY, .Width = ctrlW}

        Dim lblTen = New Label() With {.Text = "Họ tên", .Left = lblX, .Top = lblY + rowH, .Width = lblW}
        txtTen = New TextBox() With {.Left = ctrlX, .Top = lblY + rowH, .Width = ctrlW}

        Dim lblSDT = New Label() With {.Text = "SĐT", .Left = lblX, .Top = lblY + rowH * 2, .Width = lblW}
        txtSDT = New TextBox() With {.Left = ctrlX, .Top = lblY + rowH * 2, .Width = ctrlW}

        Dim lblGT = New Label() With {.Text = "Giới tính", .Left = lblX + 380, .Top = lblY, .Width = lblW}
        cbGT = New ComboBox() With {.Left = ctrlX + 380, .Top = lblY, .Width = 120}
        cbGT.Items.AddRange(New String() {"NAM", "NU"})

        Dim lblDia = New Label() With {.Text = "Địa chỉ", .Left = lblX + 380, .Top = lblY + rowH, .Width = lblW}
        txtDiaChi = New TextBox() With {.Left = ctrlX + 380, .Top = lblY + rowH, .Width = 250}

        Dim lblNS = New Label() With {.Text = "Ngày sinh", .Left = lblX, .Top = lblY + rowH * 3, .Width = lblW}
        dtNgaySinh = New DateTimePicker() With {.Left = ctrlX, .Top = lblY + rowH * 3, .Width = 200, .Format = DateTimePickerFormat.Short}

        btnThem = New Button() With {.Text = "Thêm", .Left = 10, .Top = lblY + rowH * 4 + 10, .Width = 100}
        btnSua = New Button() With {.Text = "Sửa", .Left = 120, .Top = lblY + rowH * 4 + 10, .Width = 100}
        btnXoa = New Button() With {.Text = "Xóa", .Left = 230, .Top = lblY + rowH * 4 + 10, .Width = 100}
        btnReload = New Button() With {.Text = "Tải lại", .Left = 340, .Top = lblY + rowH * 4 + 10, .Width = 100}

        AddHandler btnThem.Click, AddressOf btnThem_Click
        AddHandler btnSua.Click, AddressOf btnSua_Click
        AddHandler btnXoa.Click, AddressOf btnXoa_Click
        AddHandler btnReload.Click, Sub(s, e) LoadData()
        AddHandler dgv.SelectionChanged, AddressOf dgv_SelectionChanged

        Me.Controls.AddRange(New Control() {dgv, lblMa, txtMa, lblTen, txtTen, lblSDT, txtSDT, lblGT, cbGT, lblDia, txtDiaChi, lblNS, dtNgaySinh, btnThem, btnSua, btnXoa, btnReload})

        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            Dim dt As DataTable = db.GetData("SELECT MADG, HOTENDG, CONVERT(varchar(10), NGAYSINH, 103) AS NGAYSINH, SDT, GT, DIACHI FROM DOCGIA")
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs)
        Try
            Dim sql As String = String.Format("INSERT INTO DOCGIA VALUES('{0}', N'{1}', '{2}', '{3}', N'{4}', N'{5}')", txtMa.Text.Trim(), txtTen.Text.Trim(), dtNgaySinh.Value.ToString("yyyy-MM-dd"), txtSDT.Text.Trim(), cbGT.Text.Trim(), txtDiaChi.Text.Trim())
            db.ExecuteNonQuery(sql)
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs)
        Try
            Dim sql As String = String.Format("UPDATE DOCGIA SET HOTENDG=N'{0}', NGAYSINH='{1}', SDT='{2}', GT=N'{3}', DIACHI=N'{4}' WHERE MADG='{5}'", txtTen.Text.Trim(), dtNgaySinh.Value.ToString("yyyy-MM-dd"), txtSDT.Text.Trim(), cbGT.Text.Trim(), txtDiaChi.Text.Trim(), txtMa.Text.Trim())
            db.ExecuteNonQuery(sql)
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi sửa: " & ex.Message)
        End Try
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs)
        Try
            Dim sql As String = String.Format("DELETE FROM DOCGIA WHERE MADG='{0}'", txtMa.Text.Trim())
            db.ExecuteNonQuery(sql)
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa: " & ex.Message)
        End Try
    End Sub

    Private Sub dgv_SelectionChanged(sender As Object, e As EventArgs)
        If dgv.CurrentRow Is Nothing Then Return
        Try
            txtMa.Text = Convert.ToString(dgv.CurrentRow.Cells("MADG").Value)
            txtTen.Text = Convert.ToString(dgv.CurrentRow.Cells("HOTENDG").Value)
            txtSDT.Text = Convert.ToString(dgv.CurrentRow.Cells("SDT").Value)
            cbGT.Text = Convert.ToString(dgv.CurrentRow.Cells("GT").Value)
            txtDiaChi.Text = Convert.ToString(dgv.CurrentRow.Cells("DIACHI").Value)
            Dim d As String = Convert.ToString(dgv.CurrentRow.Cells("NGAYSINH").Value)
            If Not String.IsNullOrEmpty(d) Then
                Dim dt As DateTime
                If DateTime.TryParse(d, dt) Then dtNgaySinh.Value = dt
            End If
        Catch ex As Exception
            ' ignore
        End Try
    End Sub
End Class
