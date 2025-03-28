<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOverwrite
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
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

    'Windows フォーム デザイナで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナで必要です。
    'Windows フォーム デザイナを使用して変更できます。  
    'コード エディタを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmOverwrite))
        Me.lblMessage = New System.Windows.Forms.Label()
        Me.btnOverwrite = New System.Windows.Forms.Button()
        Me.btnSkip = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.chkEver = New System.Windows.Forms.CheckBox()
        Me.btnBackup = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblMessage
        '
        Me.lblMessage.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.lblMessage.Location = New System.Drawing.Point(12, 23)
        Me.lblMessage.Name = "lblMessage"
        Me.lblMessage.Size = New System.Drawing.Size(529, 69)
        Me.lblMessage.TabIndex = 0
        '
        'btnOverwrite
        '
        Me.btnOverwrite.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnOverwrite.Location = New System.Drawing.Point(28, 103)
        Me.btnOverwrite.Name = "btnOverwrite"
        Me.btnOverwrite.Size = New System.Drawing.Size(73, 29)
        Me.btnOverwrite.TabIndex = 1
        Me.btnOverwrite.Text = "上書き"
        Me.btnOverwrite.UseVisualStyleBackColor = True
        '
        'btnSkip
        '
        Me.btnSkip.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnSkip.Location = New System.Drawing.Point(279, 103)
        Me.btnSkip.Name = "btnSkip"
        Me.btnSkip.Size = New System.Drawing.Size(73, 29)
        Me.btnSkip.TabIndex = 3
        Me.btnSkip.Text = "スキップ"
        Me.btnSkip.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnCancel.Location = New System.Drawing.Point(375, 103)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(148, 29)
        Me.btnCancel.TabIndex = 4
        Me.btnCancel.Text = "インストールのキャンセル"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'chkEver
        '
        Me.chkEver.AutoSize = True
        Me.chkEver.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.chkEver.Location = New System.Drawing.Point(187, 148)
        Me.chkEver.Name = "chkEver"
        Me.chkEver.Size = New System.Drawing.Size(180, 17)
        Me.chkEver.TabIndex = 5
        Me.chkEver.Text = "以降のファイルに同じ処理を行う"
        Me.chkEver.UseVisualStyleBackColor = True
        '
        'btnBackup
        '
        Me.btnBackup.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnBackup.Location = New System.Drawing.Point(116, 103)
        Me.btnBackup.Name = "btnBackup"
        Me.btnBackup.Size = New System.Drawing.Size(148, 29)
        Me.btnBackup.TabIndex = 2
        Me.btnBackup.Text = "バックアップを残して上書き"
        Me.btnBackup.UseVisualStyleBackColor = True
        '
        'frmOverwrite
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(553, 184)
        Me.Controls.Add(Me.btnBackup)
        Me.Controls.Add(Me.chkEver)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnSkip)
        Me.Controls.Add(Me.btnOverwrite)
        Me.Controls.Add(Me.lblMessage)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmOverwrite"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "[上書きの確認]"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblMessage As System.Windows.Forms.Label
    Friend WithEvents btnOverwrite As System.Windows.Forms.Button
    Friend WithEvents btnSkip As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents chkEver As System.Windows.Forms.CheckBox
    Friend WithEvents btnBackup As System.Windows.Forms.Button
End Class
