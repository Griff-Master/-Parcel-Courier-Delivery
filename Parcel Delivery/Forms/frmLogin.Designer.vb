<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlLoginCard = New Panel()
        lblStatus = New Label()
        btnLogin = New Button()
        txtPassword = New TextBox()
        lblPassword = New Label()
        txtEmail = New TextBox()
        lblEmail = New Label()
        lblInstruction = New Label()
        lblWelcome = New Label()
        pnlHeader = New Panel()
        lblSubTitle = New Label()
        lblTitle = New Label()
        pnlLoginCard.SuspendLayout()
        pnlHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlLoginCard
        ' 
        pnlLoginCard.BackColor = Color.WhiteSmoke
        pnlLoginCard.BorderStyle = BorderStyle.FixedSingle
        pnlLoginCard.Controls.Add(lblStatus)
        pnlLoginCard.Controls.Add(btnLogin)
        pnlLoginCard.Controls.Add(txtPassword)
        pnlLoginCard.Controls.Add(lblPassword)
        pnlLoginCard.Controls.Add(txtEmail)
        pnlLoginCard.Controls.Add(lblEmail)
        pnlLoginCard.Controls.Add(lblInstruction)
        pnlLoginCard.Controls.Add(lblWelcome)
        pnlLoginCard.Controls.Add(pnlHeader)
        pnlLoginCard.Font = New Font("Segoe UI", 9.0F)
        pnlLoginCard.Location = New Point(96, 12)
        pnlLoginCard.Name = "pnlLoginCard"
        pnlLoginCard.RightToLeft = RightToLeft.Yes
        pnlLoginCard.Size = New Size(374, 398)
        pnlLoginCard.TabIndex = 0
        ' 
        ' lblStatus
        ' 
        lblStatus.BackColor = Color.Transparent
        lblStatus.ForeColor = Color.DarkSlateGray
        lblStatus.Location = New Point(43, 351)
        lblStatus.Name = "lblStatus"
        lblStatus.RightToLeft = RightToLeft.No
        lblStatus.Size = New Size(267, 27)
        lblStatus.TabIndex = 9
        lblStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.RoyalBlue
        btnLogin.BackgroundImageLayout = ImageLayout.Stretch
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(19, 305)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(305, 32)
        btnLogin.TabIndex = 7
        btnLogin.Text = "LOGIN"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' txtPassword
        ' 
        txtPassword.AcceptsTab = True
        txtPassword.BackColor = Color.White
        txtPassword.BorderStyle = BorderStyle.FixedSingle
        txtPassword.Font = New Font("Segoe UI", 11.0F)
        txtPassword.Location = New Point(29, 250)
        txtPassword.Name = "txtPassword"
        txtPassword.PlaceholderText = "Enter your password"
        txtPassword.RightToLeft = RightToLeft.No
        txtPassword.Size = New Size(295, 27)
        txtPassword.TabIndex = 6
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPassword.Location = New Point(26, 228)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(73, 19)
        lblPassword.TabIndex = 5
        lblPassword.Text = "Password"
        ' 
        ' txtEmail
        ' 
        txtEmail.BackColor = Color.White
        txtEmail.BorderStyle = BorderStyle.FixedSingle
        txtEmail.Font = New Font("Segoe UI", 11.0F)
        txtEmail.Location = New Point(29, 198)
        txtEmail.Name = "txtEmail"
        txtEmail.PlaceholderText = "Enter your email address"
        txtEmail.RightToLeft = RightToLeft.No
        txtEmail.Size = New Size(295, 27)
        txtEmail.TabIndex = 4
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblEmail.Location = New Point(26, 176)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(101, 19)
        lblEmail.TabIndex = 3
        lblEmail.Text = "Email address"
        ' 
        ' lblInstruction
        ' 
        lblInstruction.AutoSize = True
        lblInstruction.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblInstruction.ForeColor = Color.DarkSlateGray
        lblInstruction.Location = New Point(80, 137)
        lblInstruction.Name = "lblInstruction"
        lblInstruction.RightToLeft = RightToLeft.No
        lblInstruction.Size = New Size(193, 19)
        lblInstruction.TabIndex = 2
        lblInstruction.Text = "Sign in to access your account"
        lblInstruction.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWelcome.ForeColor = Color.Navy
        lblWelcome.Location = New Point(80, 96)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(179, 32)
        lblWelcome.TabIndex = 1
        lblWelcome.Text = "Welcome Back"
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.Navy
        pnlHeader.Controls.Add(lblSubTitle)
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Location = New Point(15, 3)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(343, 81)
        pnlHeader.TabIndex = 0
        ' 
        ' lblSubTitle
        ' 
        lblSubTitle.AutoSize = True
        lblSubTitle.BackColor = Color.Transparent
        lblSubTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSubTitle.ForeColor = Color.WhiteSmoke
        lblSubTitle.Location = New Point(60, 43)
        lblSubTitle.Name = "lblSubTitle"
        lblSubTitle.Size = New Size(218, 19)
        lblSubTitle.TabIndex = 1
        lblSubTitle.Text = "COURIER MANAGEMENT SYSTEM"
        lblSubTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.BackColor = Color.Transparent
        lblTitle.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(51, -3)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(244, 37)
        lblTitle.TabIndex = 0
        lblTitle.Text = "PARCEL DELIVERY"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(562, 450)
        Controls.Add(pnlLoginCard)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Parcel Delivery - Login"
        pnlLoginCard.ResumeLayout(False)
        pnlLoginCard.PerformLayout()
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlLoginCard As Panel
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubTitle As Label
    Friend WithEvents lblInstruction As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lblStatus As Label
End Class
