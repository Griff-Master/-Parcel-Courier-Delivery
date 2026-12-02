<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSplash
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSplash))
        lblTitle = New Label()
        lblSubtitle = New Label()
        picSpinner = New PictureBox()
        lblStatus = New Label()
        lblDots = New Label()
        lblCheck = New Label()
        lblWelcome = New Label()
        lblCopyright = New Label()
        lblVersion = New Label()
        pnlBottomAccent = New Panel()
        tmrAnimation = New Timer(components)
        picLogo = New PictureBox()
        CType(picSpinner, ComponentModel.ISupportInitialize).BeginInit()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.BackColor = Color.Transparent
        lblTitle.Font = New Font("Segoe UI", 32F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.FromArgb(CByte(23), CByte(59), CByte(112))
        lblTitle.Location = New Point(223, 42)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(574, 86)
        lblTitle.TabIndex = 0
        lblTitle.Text = "PARCEL DELIVERY"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSubtitle.ForeColor = Color.DimGray
        lblSubtitle.Location = New Point(266, 141)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(462, 38)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "COURIER MANAGEMENT SYSTEM"
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' picSpinner
        ' 
        picSpinner.BackColor = Color.Transparent
        picSpinner.Location = New Point(391, 370)
        picSpinner.Name = "picSpinner"
        picSpinner.Size = New Size(150, 75)
        picSpinner.SizeMode = PictureBoxSizeMode.CenterImage
        picSpinner.TabIndex = 2
        picSpinner.TabStop = False
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblStatus.ForeColor = Color.FromArgb(CByte(85), CByte(85), CByte(85))
        lblStatus.Location = New Point(320, 481)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(306, 36)
        lblStatus.TabIndex = 3
        lblStatus.Text = "Connecting to Database"
        lblStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblDots
        ' 
        lblDots.AutoSize = True
        lblDots.Font = New Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDots.ForeColor = Color.RoyalBlue
        lblDots.Location = New Point(620, 481)
        lblDots.Name = "lblDots"
        lblDots.Size = New Size(36, 36)
        lblDots.TabIndex = 4
        lblDots.Text = "..."
        ' 
        ' lblCheck
        ' 
        lblCheck.AutoSize = True
        lblCheck.Font = New Font("Segoe UI", 60F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCheck.ForeColor = Color.RoyalBlue
        lblCheck.Location = New Point(391, 179)
        lblCheck.Name = "lblCheck"
        lblCheck.Size = New Size(158, 159)
        lblCheck.TabIndex = 5
        lblCheck.Text = "✓"
        lblCheck.TextAlign = ContentAlignment.MiddleCenter
        lblCheck.Visible = False
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWelcome.ForeColor = Color.Navy
        lblWelcome.Location = New Point(299, 532)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(456, 46)
        lblWelcome.TabIndex = 6
        lblWelcome.Text = "Welcome to Parcel Delivery"
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter
        lblWelcome.Visible = False
        ' 
        ' lblCopyright
        ' 
        lblCopyright.AutoSize = True
        lblCopyright.ForeColor = Color.Gray
        lblCopyright.Location = New Point(22, 660)
        lblCopyright.Name = "lblCopyright"
        lblCopyright.Size = New Size(253, 25)
        lblCopyright.TabIndex = 7
        lblCopyright.Text = "© 2026 Parcel Delivery System"
        lblCopyright.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblVersion
        ' 
        lblVersion.AutoSize = True
        lblVersion.ForeColor = Color.Gray
        lblVersion.Location = New Point(826, 660)
        lblVersion.Name = "lblVersion"
        lblVersion.Size = New Size(111, 25)
        lblVersion.TabIndex = 8
        lblVersion.Text = "v1.0.0 • beta"
        lblVersion.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' pnlBottomAccent
        ' 
        pnlBottomAccent.BackColor = Color.RoyalBlue
        pnlBottomAccent.Dock = DockStyle.Bottom
        pnlBottomAccent.Location = New Point(0, 709)
        pnlBottomAccent.Name = "pnlBottomAccent"
        pnlBottomAccent.Size = New Size(949, 11)
        pnlBottomAccent.TabIndex = 9
        ' 
        ' tmrAnimation
        ' 
        ' 
        ' picLogo
        ' 
        picLogo.BackColor = Color.Transparent
        picLogo.Image = CType(resources.GetObject("picLogo.Image"), Image)
        picLogo.Location = New Point(77, 42)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(150, 86)
        picLogo.SizeMode = PictureBoxSizeMode.Zoom
        picLogo.TabIndex = 10
        picLogo.TabStop = False
        ' 
        ' frmSplash
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(949, 720)
        Controls.Add(picLogo)
        Controls.Add(pnlBottomAccent)
        Controls.Add(lblVersion)
        Controls.Add(lblCopyright)
        Controls.Add(lblWelcome)
        Controls.Add(lblCheck)
        Controls.Add(lblDots)
        Controls.Add(lblStatus)
        Controls.Add(picSpinner)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "✓"
        CType(picSpinner, ComponentModel.ISupportInitialize).EndInit()
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents picSpinner As PictureBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblDots As Label
    Friend WithEvents lblCheck As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblCopyright As Label
    Friend WithEvents lblVersion As Label
    Friend WithEvents pnlBottomAccent As Panel
    Friend WithEvents tmrAnimation As Timer
    Friend WithEvents picLogo As PictureBox
End Class
