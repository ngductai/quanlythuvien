Imports System.Data.SqlClient
Imports System.Data

Public Class DatabaseHelper
    Private connectionString As String = "Data Source=.\SQLEXPRESS;Initial Catalog=QUANLYTHUVIEN;Integrated Security=True"

    Public Function GetData(query As String) As DataTable
        Dim dt As New DataTable()
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Using da As New SqlDataAdapter(query, conn)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    Public Sub ExecuteNonQuery(query As String)
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Function ExecuteScalar(query As String) As Object
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function
End Class
