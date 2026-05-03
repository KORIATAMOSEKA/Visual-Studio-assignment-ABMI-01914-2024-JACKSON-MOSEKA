Public Class Form1
# Imports System

#  Module StudentGradingSystem

    Sub Main()
            Dim totalCAT As Double
            Dim finalPercentage As Double
            Dim grade As String
            Dim status As String
            Dim continueApp As String = "y"

            While continueApp.ToLower() = "y"
                Console.Clear()
                Console.WriteLine("=== Student Grading System ===")

                ' 1. Integrity Check: Input Validation Loop
                Do
                    Console.Write("Enter Total CAT Marks (0 - 30): ")
                    If Double.TryParse(Console.ReadLine(), totalCAT) Then
                        If totalCAT >= 0 And totalCAT <= 30 Then
                            Exit Do
                        Else
                            Console.WriteLine("Error: Mark must be between 0 and 30.")
                        End If
                    Else
                        Console.WriteLine("Error: Please enter a valid numeric value.")
                    End If
                Loop While True

                ' 2. Use of Functions for Calculation and Moderation
                finalPercentage = CalculatePercentage(totalCAT)
                grade = AssignGrade(finalPercentage)
                status = DeterminePassStatus(grade)

                ' 3. Use of Procedure to Display Results
                DisplayResults(totalCAT, finalPercentage, grade, status)

                Console.Write(vbCrLf & "Process another student? (y/n): ")
                continueApp = Console.ReadLine()
            End While
        End Sub

        ' Function: Moderates the score by scaling it to a 100% scale
        Function CalculatePercentage(ByVal score As Double) As Double
            ' Formula: (Score / Max CAT) * 100
            Return (score / 30) * 100
        End Function

        ' Function: Assigns grades based on moderated score (Conditional Statements)
        Function AssignGrade(ByVal percentage As Double) As String
            If percentage >= 70 Then
                Return "A"
            ElseIf percentage >= 60 Then
                Return "B"
            ElseIf percentage >= 50 Then
                Return "C"
            ElseIf percentage >= 40 Then
                Return "D"
            Else
                Return "E"
            End If
        End Function

        ' Function: Determines if the student passed or failed
        Function DeterminePassStatus(ByVal grade As String) As String
            ' Logic: D and above is a Pass, E is a Fail
            If grade = "E" Then
                Return "FAIL"
            Else
                Return "PASS"
            End If
        End Function

        ' Procedure: Handles all console output
        Sub DisplayResults(ByVal cat As Double, ByVal perc As Double, ByVal g As String, ByVal s As String)
            Console.WriteLine(New String("-"c, 30))
            Console.WriteLine($"Raw CAT Score:   {cat}/30")
            Console.WriteLine($"Moderated Score: {perc:F2}%")
            Console.WriteLine($"Final Grade:     {g}")
            Console.WriteLine($"Status:          {s}")
            Console.WriteLine(New String("-"c, 30))
        End Sub

    End Module
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
