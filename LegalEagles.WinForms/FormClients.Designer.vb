<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormClients
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents dgvClients As DataGridView
    Friend WithEvents btnPrev As Button
    Friend WithEvents btnNext As Button
    Friend WithEvents lblPageInfo As Label
    Friend WithEvents btnCreate As Button

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        dgvClients = New DataGridView()
        btnPrev = New Button()
        btnNext = New Button()
        lblPageInfo = New Label()
        btnCreate = New Button()
        CType(dgvClients, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvClients
        ' 
        dgvClients.AllowUserToAddRows = False
        dgvClients.AllowUserToDeleteRows = False
        dgvClients.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvClients.Location = New Point(12, 12)
        dgvClients.MultiSelect = False
        dgvClients.Name = "dgvClients"
        dgvClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvClients.Size = New Size(760, 330)
        dgvClients.TabIndex = 0
        ' 
        ' btnPrev
        ' 
        btnPrev.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnPrev.Location = New Point(12, 390)
        btnPrev.Name = "btnPrev"
        btnPrev.Size = New Size(90, 30)
        btnPrev.TabIndex = 2
        btnPrev.Text = "Previous"
        ' 
        ' btnNext
        ' 
        btnNext.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnNext.Location = New Point(108, 390)
        btnNext.Name = "btnNext"
        btnNext.Size = New Size(90, 30)
        btnNext.TabIndex = 3
        btnNext.Text = "Next"
        ' 
        ' lblPageInfo
        ' 
        lblPageInfo.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblPageInfo.AutoSize = True
        lblPageInfo.Location = New Point(220, 395)
        lblPageInfo.Name = "lblPageInfo"
        lblPageInfo.Size = New Size(48, 17)
        lblPageInfo.TabIndex = 4
        lblPageInfo.Text = "Page 1"
        ' 
        ' btnCreate
        ' 
        btnCreate.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnCreate.BackColor = Color.SeaGreen
        btnCreate.FlatStyle = FlatStyle.Flat
        btnCreate.ForeColor = Color.White
        btnCreate.Location = New Point(660, 350)
        btnCreate.Name = "btnCreate"
        btnCreate.Size = New Size(110, 30)
        btnCreate.TabIndex = 1
        btnCreate.Text = "Create"
        btnCreate.UseVisualStyleBackColor = False
        ' 
        ' FormClients
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(dgvClients)
        Controls.Add(btnCreate)
        Controls.Add(btnPrev)
        Controls.Add(btnNext)
        Controls.Add(lblPageInfo)
        Name = "FormClients"
        Text = "Clients Management"
        CType(dgvClients, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

End Class
