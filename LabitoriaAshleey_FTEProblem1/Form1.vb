Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        DataGridView1.Columns.Add("ArtworkTitle", "Artwork Title")
        DataGridView1.Columns.Add("Artist", "Artist")
        DataGridView1.Columns.Add("Category", "Category")
        DataGridView1.Columns.Add("Price", "Prices")

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If txtArtist.Text.Trim() = "" Then
            MessageBox.Show("Please enter the artwork title.", "Missing Input",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtArtist.Focus()
            Return
        End If

        If txtArtist.Text.Trim() = "" Then
            MessageBox.Show("Please enter the artist name.", "Missing Input",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtArtist.Focus()
            Return
        End If

        If comboBoxCategory.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a category.", "Missing Input",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            comboBoxCategory.Focus()
            Return
        End If

        If txtPrice.Text.Trim() = "" Then
            MessageBox.Show("Please enter the price.", "Missing Input",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPrice.Focus()
            Return
        End If

        Dim priceValue As Double
        If Not Double.TryParse(txtPrice.Text, priceValue) OrElse priceValue < 0 Then
            MessageBox.Show("Invalid price. Please enter a positive number.", "Invalid Input",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPrice.Focus()
            Return
        End If

        DataGridView1.Rows.Add(txtArtist.Text.Trim(),
                               txtArtist.Text.Trim(),
                               comboBoxCategory.SelectedItem.ToString(),
                               priceValue.ToString("N2"))

        txtArtist.Clear()
        txtArtist.Clear()
        txtPrice.Clear()
        comboBoxCategory.SelectedIndex = -1
    End Sub

    Private Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles btnAnalyze.Click
        Try
            If DataGridView1.Rows.Count = 0 Then
                MessageBox.Show("There are no artworks to analyze.", "No Data",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim total As Double = 0
            Dim count As Integer = 0

            For Each row As DataGridViewRow In DataGridView1.Rows
                If row.IsNewRow Then Continue For
                Dim cellValue = row.Cells("Price").Value
                If cellValue IsNot Nothing Then
                    Dim price As Double
                    If Double.TryParse(cellValue.ToString(), price) Then
                        total += price
                        count += 1
                    End If
                End If
            Next

            If count = 0 Then
                MessageBox.Show("No valid price data found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim average As Double = total / count

            MessageBox.Show($"Total Artworks: {count}" & vbCrLf &
                            $"Total Value: ₱{total:N2}" & vbCrLf &
                            $"Average Price: ₱{average:N2}",
                            "Exhibit Analysis", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred while analyzing the data." & vbCrLf & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Try
            If DataGridView1.Rows.Count = 0 Then
                MessageBox.Show("There is nothing to clear.", "Notice",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            DataGridView1.Rows.Clear()
            MessageBox.Show("All artworks have been cleared.", "Cleared",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("An error occurred while clearing the list." & vbCrLf & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
