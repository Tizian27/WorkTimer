Imports System.ComponentModel
Imports System.Diagnostics
Public Class Form1
    Dim isRunning As Boolean = False
    Private sw As New Stopwatch()
    Dim history As New BindingList(Of WorkSessions)()
    Dim startZeit As DateTime
    Dim gesamtZeit As TimeSpan


    Private Sub gridSessions_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridSessions.CellContentClick

    End Sub

    Private Sub aktZa_Click(sender As Object, e As EventArgs) Handles akt_za.Click

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sessionBinding.DataSource = history
        gridSessions.DataSource = sessionBinding
        chooseProject.Items.Add("Projekt 1")
        chooseProject.Items.Add("Projekt 2")
        chooseProject.Items.Add("Projekt 3")
    End Sub

    Private Sub stBtn_Click(sender As Object, e As EventArgs) Handles stBtn.Click

        If isRunning Then
            stBtn.Text = "Start"
            UiTimer.Stop()
            sw.Stop()
            history.Add(New WorkSessions With {
                .Projekt = chooseProject.SelectedItem,
                .StartTime = startZeit,
                .EndTime = DateTime.Now,
                .Dauer = sw.Elapsed
            })

            gesamtZeit = TimeSpan.Zero
            For i = 0 To history.Count - 1
                gesamtZeit = gesamtZeit + history.ElementAt(i).Dauer
            Next
            sumTime.Text = String.Format("Gesamt Zeit: {0:00}:{1:00}:{2:00}", gesamtZeit.Hours, gesamtZeit.Minutes, gesamtZeit.Seconds)

        Else

            stBtn.Text = "Stop"
            startZeit = DateTime.Now
            sw.Reset()
            UiTimer.Start()
            sw.Start()
        End If
        isRunning = Not isRunning


    End Sub

    Private Sub UiTimer_Tick(sender As Object, e As EventArgs) Handles UiTimer.Tick
        akt_za.Text = String.Format("{0:00}:{1:00}:{2:00}", sw.Elapsed.Hours, sw.Elapsed.Minutes, sw.Elapsed.Seconds)
    End Sub

    Private Sub sessionBinding_CurrentChanged(sender As Object, e As EventArgs) Handles sessionBinding.CurrentChanged

    End Sub

    Private Sub chooseProject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles chooseProject.SelectedIndexChanged

    End Sub
End Class

Friend Class WorkSessions
    Public Property Projekt As String
    Public Property StartTime As DateTime
    Public Property EndTime As DateTime
    Public Property Dauer As TimeSpan


End Class
