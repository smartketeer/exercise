Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Public Property TextBox2 As Object

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim firstname As String
        Dim lastname As String
        Dim gender As String
        Dim occupation As String


        firstname = txtfirstname.Text
        lastname = txtlastname.Text
        gender = txtgender.Text
        occupation = lstoccupation.Text

        MsgBox("Hello " & firstname & " " & lastname & " you are " & gender & "." & " Good to know you're a  " & occupation)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim country As String = TextBox1.Text.Trim().ToLower()
        Dim greeting As String = ""

        If country = "philippines" Then
            greeting = "Magandang Araw!"
        ElseIf country = "usa" Or country = "united states" Or country = "america" Then
            greeting = "Good day!"
        ElseIf country = "japan" Then
            greeting = "こんにちは (Konnichiwa)!"
        ElseIf country = "france" Then
            greeting = "Bonjour!"
        ElseIf country = "spain" Then
            greeting = "¡Buen día!"
        Else
            greeting = "Hello! (Default Greeting)"
        End If

        MessageBox.Show(greeting, "Greeting")
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Dim num1 As Double
        Dim num2 As Double

        num1 = number1.Text
        num2 = number2.Text

        If Double.TryParse(number1.Text, num1) AndAlso Double.TryParse(number2.Text, num2) Then
            Dim result As Double

            If lstsoperation.SelectedItem IsNot Nothing Then
                Dim operation As String = lstsoperation.SelectedItem.ToString()

                If operation = "+" Then
                    result = num1 + num2
                ElseIf operation = "-" Then
                    result = num1 - num2
                ElseIf operation = "*" Then
                    result = num1 * num2
                ElseIf operation = "/" Then
                    If num2 <> 0 Then
                        result = num1 / num2
                    Else
                        MessageBox.Show("Cannot divide by zero.", "Error")
                        Exit Sub
                    End If
                Else
                    MessageBox.Show("Invalid operation.", "Error")
                    Exit Sub
                End If


                MessageBox.Show("Result: " & result.ToString(), "Calculation Result")
            Else
                MessageBox.Show("Please select an operation.", "Error")
            End If
        Else
            MessageBox.Show("Please enter valid numbers.", "Error")
        End If
    End Sub

    Private Sub calcugrade_Click(sender As Object, e As EventArgs) Handles calcugrade.Click
        Dim gradeValue As Double

        If Double.TryParse(grade.Text, gradeValue) Then
            Dim result As String = ""


            If gradeValue >= 75 And gradeValue <= 100 Then
                result = "Status: Passed"
            ElseIf gradeValue >= 2.0 And gradeValue <= 4.0 Then
                result = "Status: Passed"
            ElseIf gradeValue < 75 Or gradeValue < 2.0 Then
                result = "Status: Failed"
            Else
                result = "Invalid grade input!"
            End If

            MessageBox.Show(result, "Grade Evaluation")
        Else
            MessageBox.Show("Please enter a valid grade.", "Error")
        End If
    End Sub
End Class

