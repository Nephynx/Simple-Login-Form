Imports System.Diagnostics.Eventing.Reader

Public Class Form1
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = "username"
        Dim password As String = "password"

        Dim enterUsername As String = txtUsername.Text
        Dim enterPassword As String = txtPassword.Text

        If (username = enterUsername AndAlso password = enterPassword) Then
            lblResult.Text = "You have successfully login!"
        ElseIf (username = enterUsername AndAlso password <> enterPassword) Then
            lblResult.Text = "failed to login, incorrect password!"
        ElseIf (username <> enterUsername AndAlso password = enterPassword) Then
            lblResult.Text = "failed to login, incorrect username!"
        Else
            lblResult.Text = "failed to login, incorrect user input!"
        End If
    End Sub
End Class
