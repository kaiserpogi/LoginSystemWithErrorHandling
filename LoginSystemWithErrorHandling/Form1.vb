Public Class Form1
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        Dim un As String
        Dim pw As String
        Try

            If txtUsername.Text = "" Then
                Throw New Exception

            Else
                un += txtUsername.Text
            End If

            If txtPassword.Text = "" Then
                Throw New Exception

            Else
                pw += txtUsername.Text
            End If

            If un <> "" And pw <> "" Then
                lblResult.Text = $"Username: {un} 

                                   r Password: {pw}"
            End If

        Catch ex As Exception
            lblResult.Text = "Field is empty!"

            If un <> "" And pw <> "" Then
                lblResult.Text = $"Username: {un} 
                                    Password: {pw}"

            End If

        End Try
    End Sub
End Class
