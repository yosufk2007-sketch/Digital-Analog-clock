Imports System.Math
Imports System.Drawing.Drawing2D

Public Class Form1

    '================= CUSTOM TIME =================
    Private CurrentTime As DateTime = DateTime.Now

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Adjustable Analog Clock"
        Me.DoubleBuffered = True
        Me.BackColor = Color.Gray
        lblTime.ForeColor = Color.Lime
        lblTime.Font = New Font("Consolas", 36, FontStyle.Bold)
        lblTime.TextAlign = ContentAlignment.MiddleCenter
        lblTime.Dock = DockStyle.Top
        Timer1.Interval = 1000
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lblTime.Text = DateTime.Now.ToString("HH:mm:ss")
        CurrentTime = CurrentTime.AddSeconds(1)
        Me.Invalidate()
    End Sub

    '================= PAINT =================
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        DrawClockFace(g)
        DrawNumbers(g)
        DrawHands(g)

    End Sub

    '================= CLOCK FACE =================
    Sub DrawClockFace(g As Graphics)

        Dim cx As Integer = Me.ClientSize.Width \ 2
        Dim cy As Integer = Me.ClientSize.Height \ 2
        Dim r As Integer = 170

        g.FillEllipse(Brushes.WhiteSmoke, cx - r, cy - r, r * 2, r * 2)
        g.DrawEllipse(New Pen(Color.Black, 4), cx - r, cy - r, r * 2, r * 2)

    End Sub

    '================= NUMBERS =================
    Sub DrawNumbers(g As Graphics)

        Dim cx As Integer = Me.ClientSize.Width \ 2
        Dim cy As Integer = Me.ClientSize.Height \ 2
        Dim r As Integer = 140

        Dim f As New Font("Arial", 18, FontStyle.Bold)

        For i As Integer = 1 To 12
            Dim angle As Double = i / 12 * 2 * PI
            Dim x As Single = CSng(cx + Sin(angle) * r)
            Dim y As Single = CSng(cy - Cos(angle) * r)
            g.DrawString(i.ToString(), f, Brushes.Black, x - 10, y - 10)
        Next

    End Sub

    '================= HANDS =================
    Sub DrawHands(g As Graphics)

        Dim cx As Integer = Me.ClientSize.Width \ 2
        Dim cy As Integer = Me.ClientSize.Height \ 2

        ' Second
        g.TranslateTransform(cx, cy)
        g.RotateTransform(CurrentTime.Second * 6 - 90)
        g.DrawLine(New Pen(Color.Red, 2), 0, 0, 0, 150)
        g.ResetTransform()

        ' Minute
        g.TranslateTransform(cx, cy)
        g.RotateTransform(CurrentTime.Minute * 6 - 90)
        g.DrawLine(New Pen(Color.Black, 5), 0, 0, 0, 130)
        g.ResetTransform()

        ' Hour
        g.TranslateTransform(cx, cy)
        g.RotateTransform((CurrentTime.Hour Mod 12) * 30 + CurrentTime.Minute * 0.5 - 90)
        g.DrawLine(New Pen(Color.Black, 8), 0, 0, 0, 100)
        g.ResetTransform()

        g.FillEllipse(Brushes.Black, cx - 6, cy - 6, 12, 12)

    End Sub

    '================= ADJUST BUTTONS =================
    Private Sub btnHourPlus_Click(sender As Object, e As EventArgs) Handles btnHourPlus.Click
        CurrentTime = CurrentTime.AddHours(1)
        Me.Invalidate()
    End Sub

    Private Sub btnHourMinus_Click(sender As Object, e As EventArgs) Handles btnHourMinus.Click
        CurrentTime = CurrentTime.AddHours(-1)
        Me.Invalidate()
    End Sub

    Private Sub btnMinPlus_Click(sender As Object, e As EventArgs) Handles btnMinPlus.Click
        CurrentTime = CurrentTime.AddMinutes(1)
        Me.Invalidate()
    End Sub

    Private Sub btnMinMinus_Click(sender As Object, e As EventArgs) Handles btnMinMinus.Click
        CurrentTime = CurrentTime.AddMinutes(-1)
        Me.Invalidate()
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class
