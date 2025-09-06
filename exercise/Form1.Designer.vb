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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txtfirstname = New TextBox()
        txtlastname = New TextBox()
        txtgender = New TextBox()
        Button1 = New Button()
        lstoccupation = New ListBox()
        Label4 = New Label()
        TextBox1 = New TextBox()
        Button2 = New Button()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        number1 = New TextBox()
        number2 = New TextBox()
        Button3 = New Button()
        lstsoperation = New ListBox()
        Label8 = New Label()
        grade = New TextBox()
        calcugrade = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(51, 42)
        Label1.Name = "Label1"
        Label1.Size = New Size(64, 15)
        Label1.TabIndex = 0
        Label1.Text = "First Name"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(51, 100)
        Label2.Name = "Label2"
        Label2.Size = New Size(63, 15)
        Label2.TabIndex = 1
        Label2.Text = "Last Name"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(51, 154)
        Label3.Name = "Label3"
        Label3.Size = New Size(45, 15)
        Label3.TabIndex = 2
        Label3.Text = "Gender"
        ' 
        ' txtfirstname
        ' 
        txtfirstname.Location = New Point(190, 49)
        txtfirstname.Name = "txtfirstname"
        txtfirstname.Size = New Size(154, 23)
        txtfirstname.TabIndex = 3
        ' 
        ' txtlastname
        ' 
        txtlastname.Location = New Point(190, 100)
        txtlastname.Name = "txtlastname"
        txtlastname.Size = New Size(154, 23)
        txtlastname.TabIndex = 4
        ' 
        ' txtgender
        ' 
        txtgender.Location = New Point(190, 151)
        txtgender.Name = "txtgender"
        txtgender.Size = New Size(154, 23)
        txtgender.TabIndex = 5
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(269, 197)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 6
        Button1.Text = "Display"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' lstoccupation
        ' 
        lstoccupation.FormattingEnabled = True
        lstoccupation.ItemHeight = 15
        lstoccupation.Items.AddRange(New Object() {"Doctoc", "Teacher", "Engineer", "Nurse", "DPWH", "Contractor", "Chief", "Accountant"})
        lstoccupation.Location = New Point(386, 42)
        lstoccupation.Name = "lstoccupation"
        lstoccupation.Size = New Size(140, 139)
        lstoccupation.TabIndex = 7
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(601, 57)
        Label4.Name = "Label4"
        Label4.Size = New Size(155, 15)
        Label4.TabIndex = 8
        Label4.Text = "What country are you from?"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(601, 92)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(155, 23)
        TextBox1.TabIndex = 9
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(681, 130)
        Button2.Name = "Button2"
        Button2.Size = New Size(75, 23)
        Button2.TabIndex = 10
        Button2.Text = "Greetings"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(49, 258)
        Label5.Name = "Label5"
        Label5.Size = New Size(61, 15)
        Label5.TabIndex = 11
        Label5.Text = "Calculator"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(20, 300)
        Label6.Name = "Label6"
        Label6.Size = New Size(81, 15)
        Label6.TabIndex = 12
        Label6.Text = "Enter Number"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(20, 343)
        Label7.Name = "Label7"
        Label7.Size = New Size(81, 15)
        Label7.TabIndex = 13
        Label7.Text = "Enter Number"
        ' 
        ' number1
        ' 
        number1.Location = New Point(122, 297)
        number1.Name = "number1"
        number1.Size = New Size(100, 23)
        number1.TabIndex = 14
        ' 
        ' number2
        ' 
        number2.Location = New Point(122, 340)
        number2.Name = "number2"
        number2.Size = New Size(100, 23)
        number2.TabIndex = 15
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(147, 381)
        Button3.Name = "Button3"
        Button3.Size = New Size(75, 23)
        Button3.TabIndex = 16
        Button3.Text = "Calculate"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' lstsoperation
        ' 
        lstsoperation.FormattingEnabled = True
        lstsoperation.ItemHeight = 15
        lstsoperation.Items.AddRange(New Object() {"+", "", "-", "", "/", "", "*"})
        lstsoperation.Location = New Point(249, 298)
        lstsoperation.Name = "lstsoperation"
        lstsoperation.Size = New Size(14, 109)
        lstsoperation.TabIndex = 17
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(379, 280)
        Label8.Name = "Label8"
        Label8.Size = New Size(123, 15)
        Label8.TabIndex = 18
        Label8.Text = "Enter your exam score"
        ' 
        ' grade
        ' 
        grade.Location = New Point(386, 310)
        grade.Name = "grade"
        grade.Size = New Size(140, 23)
        grade.TabIndex = 19
        ' 
        ' calcugrade
        ' 
        calcugrade.Location = New Point(451, 354)
        calcugrade.Name = "calcugrade"
        calcugrade.Size = New Size(75, 23)
        calcugrade.TabIndex = 20
        calcugrade.Text = "Get Grade"
        calcugrade.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(calcugrade)
        Controls.Add(grade)
        Controls.Add(Label8)
        Controls.Add(lstsoperation)
        Controls.Add(Button3)
        Controls.Add(number2)
        Controls.Add(number1)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Button2)
        Controls.Add(TextBox1)
        Controls.Add(Label4)
        Controls.Add(lstoccupation)
        Controls.Add(Button1)
        Controls.Add(txtgender)
        Controls.Add(txtlastname)
        Controls.Add(txtfirstname)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Exercise"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtfirstname As TextBox
    Friend WithEvents txtlastname As TextBox
    Friend WithEvents txtgender As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents lstoccupation As ListBox
    Friend WithEvents Label4 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents number1 As TextBox
    Friend WithEvents number2 As TextBox
    Friend WithEvents Button3 As Button
    Friend WithEvents lstsoperation As ListBox
    Friend WithEvents Label8 As Label
    Friend WithEvents grade As TextBox
    Friend WithEvents calcugrade As Button

End Class
