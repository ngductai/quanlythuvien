Imports System.Windows.Forms

Public Class FrmMain
    Inherits Form

    Private btnSach As Button
    Private btnDocGia As Button
    Private btnPhieuMuon As Button

    Public Sub New()
        Me.Text = "Quan Ly Thu Vien - Main"
        Me.Width = 400
        Me.Height = 200
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        btnSach = New Button() With {.Text = "Quản lý Sách", .Left = 30, .Top = 30, .Width = 300}
        btnDocGia = New Button() With {.Text = "Quản lý Độc giả", .Left = 30, .Top = 70, .Width = 300}
        btnPhieuMuon = New Button() With {.Text = "Phiếu mượn", .Left = 30, .Top = 110, .Width = 300}

        AddHandler btnSach.Click, Sub(s, e) Dim f = New FrmSach() : f.Show()
        AddHandler btnDocGia.Click, Sub(s, e) Dim f = New FrmDocGia() : f.Show()
        AddHandler btnPhieuMuon.Click, Sub(s, e) Dim f = New FrmPhieuMuon() : f.Show()

        Me.Controls.AddRange(New Control() {btnSach, btnDocGia, btnPhieuMuon})
    End Sub
End Class
