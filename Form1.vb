Public Class Form1
    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

    End Sub
    End Public Class Form1

    Public Class Artwork
        Public Property Title As String
        Public Property Artist As String
        Public Property Price As Decimal
        Public Property Category As String
    End Class


    Dim artworks As New List(Of Artwork)


    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try

            If txtTitle.Text = "" Or txtArtist.Text = "" Or txtPrice.Text = "" Then
                MessageBox.Show("Please fill in all fields.")
                Exit Sub
            End If


            Dim art As New Artwork()
            art.Title = txtTitle.Text
            art.Artist = txtArtist.Text
            art.Price = CDec(txtPrice.Text)
            art.Category = cboCategory.Text

            artworks.Add(art)

            lstArtworks.Items.Add($"{art.Title} by {art.Artist} - {art.Category} - ₱{art.Price}")


            txtTitle.Clear()
            txtArtist.Clear()
            txtPrice.Clear()
            cboCategory.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("Invalid input. Please check your data.")
        End Try
    End Sub



