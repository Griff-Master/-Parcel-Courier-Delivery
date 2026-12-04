
Imports System
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Threading.Tasks
Imports MySql.Data.MySqlClient

Public Class frmSplash

    Private spinnerAngle As Integer = 0
    Private dotCount As Integer = 0

    ' Draw the animated circular spinner
    Private Sub picSpinner_Paint(
        sender As Object,
        e As PaintEventArgs
    ) Handles picSpinner.Paint

        Dim graphics As Graphics = e.Graphics
        graphics.SmoothingMode = SmoothingMode.AntiAlias

        Dim centerX As Single = picSpinner.Width / 2.0F
        Dim centerY As Single = picSpinner.Height / 2.0F

        Dim radius As Single = 32
        Dim dotSize As Single = 11

        For i As Integer = 0 To 11

            Dim angle As Double =
                (i * 30 + spinnerAngle) * Math.PI / 180

            Dim x As Single =
                centerX + CSng(Math.Cos(angle) * radius) - dotSize / 2

            Dim y As Single =
                centerY + CSng(Math.Sin(angle) * radius) - dotSize / 2

            Dim brightness As Integer = 80 + ((i * 14) Mod 176)

            Using brush As New SolidBrush(
                Color.FromArgb(brightness, 40, 130, 220))

                graphics.FillEllipse(brush, x, y, dotSize, dotSize)

            End Using

        Next

    End Sub

    ' Animate spinner and loading dots
    Private Sub tmrAnimation_Tick(
        sender As Object,
        e As EventArgs
    ) Handles tmrAnimation.Tick

        spinnerAngle = (spinnerAngle + 10) Mod 360

        picSpinner.Invalidate()

        dotCount = (dotCount + 1) Mod 4

        lblDots.Text = New String("."c, dotCount)

    End Sub

    ' Configure the initial splash screen
    Private Sub frmSplash_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        lblCheck.Visible = False
        lblWelcome.Visible = False

        picSpinner.Visible = True
        lblStatus.Visible = True
        lblDots.Visible = True

        tmrAnimation.Interval = 100
        tmrAnimation.Start()

    End Sub

    ' Start database testing after the splash screen appears
    Private Async Sub frmSplash_Shown(
        sender As Object,
        e As EventArgs
    ) Handles Me.Shown

        Await TestDatabaseConnectionAsync()

    End Sub

    ' Test the actual MySQL database connection
    Private Async Function TestDatabaseConnectionAsync() As Task

        Try
            lblStatus.Text = "Connecting to Database"

            Using connection As MySqlConnection =
                DatabaseConnection.GetConnection()

                Await connection.OpenAsync()

            End Using

            ' Database connection succeeded
            tmrAnimation.Stop()

            picSpinner.Visible = False
            lblStatus.Visible = False
            lblDots.Visible = False

            lblCheck.Visible = True
            lblWelcome.Visible = True

            ' Allow the user to see the success message
            Await Task.Delay(1800)

            ' Open the login form
            Dim loginForm As New frmLogin()
            loginForm.Show()
            'Hide the splash screen
            Me.Hide()

        Catch ex As Exception

            tmrAnimation.Stop()

            picSpinner.Visible = False
            lblDots.Visible = False

            lblCheck.Visible = False
            lblWelcome.Visible = False

            lblStatus.Visible = True
            lblStatus.Text = "Database Connection Failed"

            ' Keep technical details out of the user-facing message
            Diagnostics.Debug.WriteLine(ex.ToString())

            MessageBox.Show(
                "Unable to connect to the database." &
                Environment.NewLine &
                "Please check your MySQL server and database configuration.",
                "Database Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            Me.Close()

        End Try

    End Function

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles picLogo.Click

    End Sub
End Class
