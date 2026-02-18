Public Class Form1
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim num1 As Integer
        Dim num2 As Integer
        Dim sum As Integer
        Dim product As Integer
        Dim difference As Integer

        Try
            num1 = CInt(txtNUM1.Text)
            num2 = CInt(txtNUM2.Text)

            sum = num1 + num2
            product = num1 * num2
            difference = num1 - num2

            lblResult.Text = "SUM = " & sum & vbNewLine &
                     "Product = " & product & vbNewLine &
                     "Difference = " & difference
        Catch ex As Exception
            lblResult.Text = "error enter a valid input"
        End Try

    End Sub
End Class
