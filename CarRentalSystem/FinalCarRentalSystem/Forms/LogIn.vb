Imports System.Data.OleDb

Public Class LogIn

    Private Sub OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK.Click
        If String.IsNullOrEmpty(UsernameTextBox.Text.Trim()) OrElse String.IsNullOrEmpty(PasswordTextBox.Text) Then
            MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            UsernameTextBox.Focus()
            Return
        End If

        If ask() Then
            PasswordTextBox.Clear()
            Main_Form.Show()
            Me.Hide()
        Else
            MessageBox.Show("Invalid Username or Password!", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error)
            PasswordTextBox.Clear()
            PasswordTextBox.Focus()
        End If
    End Sub

    Private Sub Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel.Click
        Me.Close()
    End Sub

    Private Sub LogIn_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        UsernameTextBox.Focus()
    End Sub

    Public Function ask() As Boolean
        Try
            Using con As New OleDbConnection(My.Settings.CarRentalSystem1ConnectionString)
                Using cmd As New OleDbCommand("SELECT COUNT(*) FROM Admin WHERE Username = ? AND [Password] = ?", con)
                    cmd.Parameters.AddWithValue("@Username", UsernameTextBox.Text.Trim())
                    cmd.Parameters.AddWithValue("@Password", PasswordTextBox.Text)
                    con.Open()
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    Return count > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Database connection error: " & ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

End Class
