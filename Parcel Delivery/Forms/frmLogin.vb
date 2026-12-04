Public Class frmLogin
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblTitle.Click

    End Sub

    Private Sub lblSubTitle_Click(sender As Object, e As EventArgs) Handles lblSubTitle.Click

    End Sub

    Private Sub pnlLoginCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlLoginCard.Paint

    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs)
        txtEmail.Clear()
        txtPassword.Clear()

        lblStatus.Text = ""

        txtEmail.Focus()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If String.IsNullOrWhiteSpace(txtEmail.Text) Then
            lblStatus.Text = "Please enter your email address."
            txtEmail.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            lblStatus.Text = "Please enter your password."
            txtPassword.Focus()
            Return
        End If
        lblStatus.Text = "Validating credentials..."

    End Sub
End Class