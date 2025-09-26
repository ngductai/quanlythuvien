Imports System.Windows.Forms
Imports System.Data

Public Class FrmPhieuMuon
    Inherits Form

    Private db As New DatabaseHelper()
    Private dgv As DataGridView
    Private txtPhieu As TextBox
    Private cbNV, cbDG, cbSach As ComboBox
    Private dtNgay As DateTimePicker
    Private btnThem, btnXoa, btnReload As Button

    Public Sub New()
        Me.Text = "Phiếu mượn"
        Me.Width = 900
        Me.Height = 500
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        dgv = New DataGridView() With {.Left = 10, .Top = 10, .Width = 860, .Height = 220, .ReadOnly = True, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill}

        Dim lblX As Integer = 10, lblY As Integer = 240, lblW As Integer = 100, ctrlX As Integer = 120, ctrlW As Integer = 240, rowH As Integer = 35

        Dim lblPhieu = New Label() With {.Text = "Mã phiếu", .Left = lblX, .Top = lblY, .Width = lblW}
        txtPhieu = New TextBox() With {.Left = ctrlX, .Top = lblY, .Width = ctrlW}

        Dim lblNV = New Label() With {.Text = "Mã NV", .Left = lblX, .Top = lblY + rowH, .Width = lblW}
        cbNV = New ComboBox() With {.Left = ctrlX, .Top = lblY + rowH, .Width = ctrlW}

        Dim lblDG = New Label() With {.Text = "Mã DG", .Left = lblX + 400, .Top = lblY, .Width = lblW}
        cbDG = New ComboBox() With {.Left = ctrlX + 400, .Top = lblY, .Width = ctrlW}

        Dim lblSach = New Label() With {.Text = "Mã Sách", .Left = lblX + 400, .Top = lblY + rowH, .Width = lblW}
        cbSach = New ComboBox() With {.Left = ctrlX + 400, .Top = lblY + rowH, .Width = ctrlW}

        Dim lblNgay = New Label() With {.Text = "Ngày mượn", .Left = lblX, .Top = lblY + rowH * 2, .Width = lblW}
        dtNgay = New DateTimePicker() With {.Left = ctrlX, .Top = lblY + rowH * 2, .Width = ctrlW, .Format = DateTimePickerFormat.Short}

        btnThem = New Button() With {.Text = "Lập phiếu", .Left = 10, .Top = lblY + rowH * 3 + 10, .Width = 120}
        btnXoa = New Button() With {.Text = "Xóa phiếu", .Left = 140, .Top = lblY + rowH * 3 + 10, .Width = 120}
        btnReload = New Button() With {.Text = "Tải lại", .Left = 270, .Top = lblY + rowH * 3 + 10, .Width = 120}

        AddHandler btnThem.Click, AddressOf btnThem_Click
        AddHandler btnXoa.Click, AddressOf btnXoa_Click
        AddHandler btnReload.Click, Sub(s, e) LoadData()

        Me.Controls.AddRange(New Control() {dgv, lblPhieu, txtPhieu, lblNV, cbNV, lblDG, cbDG, lblSach, cbSach, lblNgay, dtNgay, btnThem, btnXoa, btnReload})

        LoadData()
        LoadCombo()
    End Sub

    Private Sub LoadData()
        Try
            Dim dt As DataTable = db.GetData("" &
                "SELECT c.MAPHIEU, c.MADG, c.MANV, c.MASACH, CONVERT(varchar(10), c.NGAYLAPPHIEU, 103) AS NGAYLAPPHIEU " &
                "FROM CTPM c ORDER BY c.MAPHIEU")
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadCombo()
        Try
            Dim dtnv = db.GetData("SELECT MANV FROM NHANVIEN")
            cbNV.DataSource = dtnv
            cbNV.DisplayMember = "MANV"
            cbNV.ValueMember = "MANV"

            Dim dtdg = db.GetData("SELECT MADG FROM DOCGIA")
            cbDG.DataSource = dtdg
            cbDG.DisplayMember = "MADG"
            cbDG.ValueMember = "MADG"

            Dim dts = db.GetData("SELECT MASACH FROM SACH")
            cbSach.DataSource = dts
            cbSach.DisplayMember = "MASACH"
            cbSach.ValueMember = "MASACH"
        Catch ex As Exception
            ' ignore
        End Try
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs)
        Try
            ' Insert into PHIEUMUON (if not exists) then add to CTPM
            Dim exists = db.ExecuteScalar(String.Format("SELECT COUNT(*) FROM PHIEUMUON WHERE MAPHIEU='{0}'", txtPhieu.Text.Trim()))
            If Convert.ToInt32(exists) = 0 Then
                Dim sql1 = String.Format("INSERT INTO PHIEUMUON VALUES('{0}', '{1}', '{2}')", txtPhieu.Text.Trim(), cbNV.SelectedValue, dtNgay.Value.ToString("yyyy-MM-dd"))
                db.ExecuteNonQuery(sql1)
            End If

            Dim sql2 = String.Format("INSERT INTO CTPM VALUES('{0}', '{1}', '{2}', '{3}', '{4}')", txtPhieu.Text.Trim(), cbDG.SelectedValue, cbNV.SelectedValue, cbSach.SelectedValue, dtNgay.Value.ToString("yyyy-MM-dd"))
            db.ExecuteNonQuery(sql2)
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lập phiếu: " & ex.Message)
        End Try
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs)
        Try
            Dim sql As String = String.Format("DELETE FROM CTPM WHERE MAPHIEU='{0}'", txtPhieu.Text.Trim())
            db.ExecuteNonQuery(sql)
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa phiếu: " & ex.Message)
        End Try
    End Sub
End Class
