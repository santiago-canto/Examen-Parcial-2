Public Class Form1

    Dim puntos As Integer = 0
    Dim tiempo As Integer = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
    End Sub

    Private Sub clickbutton_Click(sender As Object, e As EventArgs) Handles clickbutton.Click
        puntos += 1
        total.Text = puntos
        total.Visible = True
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim Bonus As String = ComboBox1.SelectedItem.ToString()
        If Bonus = "Modo Normal" Then
            puntos += +0
        ElseIf Bonus = "Bonus x2" Then
            puntos += +1
        ElseIf Bonus = "Bonus x3" Then
            puntos += +2
        End If
    End Sub

    Private Sub LabelTiempo_Click(sender As Object, e As EventArgs) Handles LabelTiempo.Click
        LabelTiempo.Text = Timer1.ToString("MM : SS")

    End Sub
End Class
