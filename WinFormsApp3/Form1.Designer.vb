<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Timer1 = New Timer(components)
        btnHourPlus = New Button()
        btnHourMinus = New Button()
        btnMinPlus = New Button()
        btnMinMinus = New Button()
        lblTime = New Label()
        Label1 = New Label()
        SuspendLayout()
        ' 
        ' Timer1
        ' 
        Timer1.Enabled = True
        Timer1.Interval = 1000
        ' 
        ' btnHourPlus
        ' 
        btnHourPlus.Location = New Point(232, 553)
        btnHourPlus.Margin = New Padding(3, 4, 3, 4)
        btnHourPlus.Name = "btnHourPlus"
        btnHourPlus.Size = New Size(86, 31)
        btnHourPlus.TabIndex = 0
        btnHourPlus.Text = "Hour +"
        btnHourPlus.UseVisualStyleBackColor = True
        ' 
        ' btnHourMinus
        ' 
        btnHourMinus.Location = New Point(339, 553)
        btnHourMinus.Margin = New Padding(3, 4, 3, 4)
        btnHourMinus.Name = "btnHourMinus"
        btnHourMinus.Size = New Size(86, 31)
        btnHourMinus.TabIndex = 1
        btnHourMinus.Text = "Hour -"
        btnHourMinus.UseVisualStyleBackColor = True
        ' 
        ' btnMinPlus
        ' 
        btnMinPlus.Location = New Point(447, 553)
        btnMinPlus.Margin = New Padding(3, 4, 3, 4)
        btnMinPlus.Name = "btnMinPlus"
        btnMinPlus.Size = New Size(86, 31)
        btnMinPlus.TabIndex = 2
        btnMinPlus.Text = "Min +"
        btnMinPlus.UseVisualStyleBackColor = True
        ' 
        ' btnMinMinus
        ' 
        btnMinMinus.Location = New Point(554, 553)
        btnMinMinus.Margin = New Padding(3, 4, 3, 4)
        btnMinMinus.Name = "btnMinMinus"
        btnMinMinus.Size = New Size(86, 31)
        btnMinMinus.TabIndex = 3
        btnMinMinus.Text = "Min-"
        btnMinMinus.UseVisualStyleBackColor = True
        ' 
        ' lblTime
        ' 
        lblTime.AutoSize = True
        lblTime.Location = New Point(41, 19)
        lblTime.Name = "lblTime"
        lblTime.Size = New Size(53, 20)
        lblTime.TabIndex = 4
        lblTime.Text = "Label1"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Consolas", 21.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.SkyBlue
        Label1.Location = New Point(323, 2)
        Label1.Name = "Label1"
        Label1.Size = New Size(579, 43)
        Label1.TabIndex = 5
        Label1.Text = "Designed By: Muhammad Yousuf"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(914, 600)
        Controls.Add(Label1)
        Controls.Add(lblTime)
        Controls.Add(btnMinMinus)
        Controls.Add(btnMinPlus)
        Controls.Add(btnHourMinus)
        Controls.Add(btnHourPlus)
        Margin = New Padding(3, 4, 3, 4)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Timer1 As Timer
    Friend WithEvents btnHourPlus As Button
    Friend WithEvents btnHourMinus As Button
    Friend WithEvents btnMinPlus As Button
    Friend WithEvents btnMinMinus As Button
    Friend WithEvents lblTime As Label
    Friend WithEvents Label1 As Label


End Class
