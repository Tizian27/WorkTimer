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
        stBtn = New Button()
        chooseProject = New ComboBox()
        Button1 = New Button()
        akt_za = New Label()
        Label2 = New Label()
        gridSessions = New DataGridView()
        Label3 = New Label()
        UiTimer = New Timer(components)
        sessionBinding = New BindingSource(components)
        sumTime = New Label()
        CType(gridSessions, ComponentModel.ISupportInitialize).BeginInit()
        CType(sessionBinding, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' stBtn
        ' 
        stBtn.Location = New Point(340, 182)
        stBtn.Name = "stBtn"
        stBtn.Size = New Size(75, 23)
        stBtn.TabIndex = 0
        stBtn.Text = "Start"
        stBtn.UseVisualStyleBackColor = True
        ' 
        ' chooseProject
        ' 
        chooseProject.FormattingEnabled = True
        chooseProject.Location = New Point(12, 50)
        chooseProject.Name = "chooseProject"
        chooseProject.Size = New Size(121, 23)
        chooseProject.TabIndex = 1
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(12, 97)
        Button1.Name = "Button1"
        Button1.Size = New Size(121, 30)
        Button1.TabIndex = 2
        Button1.Text = "Neues Projekt"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' akt_za
        ' 
        akt_za.AutoSize = True
        akt_za.Font = New Font("Segoe UI", 32.0F, FontStyle.Bold)
        akt_za.Location = New Point(277, 110)
        akt_za.Name = "akt_za"
        akt_za.Size = New Size(199, 59)
        akt_za.TabIndex = 3
        akt_za.Text = "00:00:00"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 15.0F)
        Label2.Location = New Point(277, 257)
        Label2.Name = "Label2"
        Label2.Size = New Size(183, 28)
        Label2.TabIndex = 4
        Label2.Text = "Gesamt Zeitanzeige"
        ' 
        ' gridSessions
        ' 
        gridSessions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        gridSessions.Location = New Point(12, 288)
        gridSessions.Name = "gridSessions"
        gridSessions.Size = New Size(776, 82)
        gridSessions.TabIndex = 5
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 15.0F)
        Label3.Location = New Point(12, 9)
        Label3.Name = "Label3"
        Label3.Size = New Size(151, 28)
        Label3.TabIndex = 6
        Label3.Text = "Projekt Auswahl"
        ' 
        ' UiTimer
        ' 
        ' 
        ' sessionBinding
        ' 
        ' 
        ' sumTime
        ' 
        sumTime.AutoSize = True
        sumTime.Font = New Font("Segoe UI", 15.0F)
        sumTime.Location = New Point(340, 389)
        sumTime.Name = "sumTime"
        sumTime.Size = New Size(118, 28)
        sumTime.TabIndex = 7
        sumTime.Text = "Gesamtzeit: "
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(sumTime)
        Controls.Add(Label3)
        Controls.Add(gridSessions)
        Controls.Add(Label2)
        Controls.Add(akt_za)
        Controls.Add(Button1)
        Controls.Add(chooseProject)
        Controls.Add(stBtn)
        Name = "Form1"
        Text = "Form1"
        CType(gridSessions, ComponentModel.ISupportInitialize).EndInit()
        CType(sessionBinding, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents stBtn As Button
    Friend WithEvents chooseProject As ComboBox
    Friend WithEvents Button1 As Button
    Friend WithEvents akt_za As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents gridSessions As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents UiTimer As Timer
    Friend WithEvents sessionBinding As BindingSource
    Friend WithEvents sumTime As Label

End Class
