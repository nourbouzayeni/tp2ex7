Public Class Form1
    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub annul_Click(sender As Object, e As EventArgs) Handles annul.Click
        txtcode.Text = ""
        txtqte.Text = ""
        txtdesi.Text = ""
        txtprix.Text = ""
        Label6.Text = ""
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnajout.Click
        Dim code As Integer
        Dim prix As Double
        Dim designation As String
        Dim qte As Integer
        Dim a As article
        Dim test = True
        If Integer.TryParse(txtcode.Text, code) Then
            a.code = txtcode.Text
        Else
            MessageBox.Show("code erroné")
            test = False
        End If
        If Double.TryParse(txtprix.Text, prix) Then

            a.prix = txtprix.Text
        Else
            MessageBox.Show("prix invalide")
            test = False
        End If
        If Integer.TryParse(txtqte.Text, qte) AndAlso
        CInt(txtqte.Text) > 0 Then
            a.qte = txtqte.Text
        Else
            MessageBox.Show("quantité invalide")
            test = False
        End If
        If txtdesi.Text = "" Then
            MessageBox.Show("valeur invalide")
            test = False
        Else
            a.designation = txtdesi.Text

        End If
        If test Then
            ajouter(a)
            MessageBox.Show("ajouter avec succés")
        Else
            Exit Sub
        End If
    End Sub

    Private Sub btnaffiche_Click(sender As Object, e As EventArgs) Handles btnaffiche.Click
        dgv.Rows.Clear()
        If listearticles.Count = 0 Then
            MessageBox.Show("aucun article a afficher")
            Exit Sub
        End If
        For Each ar As article In listearticles
            dgv.Rows.Add(ar.code, ar.designation, ar.prix, ar.qte)
        Next
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", 9, FontStyle.Bold)

        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue
        Try
        Catch ex As Exception
            MessageBox.Show($"Erreur lors de la mise à jour de l'affichage: {ex.Message}", "Erreur")
        End Try
    End Sub

    Private Sub txtcode_TextChanged(sender As Object, e As EventArgs) Handles txtcode.TextChanged

    End Sub

    Private Sub txtcode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcode.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso
      e.KeyChar <> " " AndAlso
      e.KeyChar <> ControlChars.Back Then
            e.Handled = True
        End If
    End Sub

    Private Sub btnstock_Click(sender As Object, e As EventArgs) Handles btnstock.Click
        MessageBox.Show("le stock final :" & stocktotale())
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
        Dim Ar As article = ArticleLePlusCher()

        Label6.Text = "l'article le plus cher est " & Ar.designation & " avec un prix de " & Ar.prix
    End Sub

    Private Sub annul_MouseEnter(sender As Object, e As EventArgs) Handles annul.MouseEnter
        annul.BackColor = Color.IndianRed
        annul.Cursor = Cursors.Hand

    End Sub

    Private Sub annul_MouseLeave(sender As Object, e As EventArgs) Handles annul.MouseLeave
        annul.BackColor = Color.Red


    End Sub

    Private Sub btnajout_MouseEnter(sender As Object, e As EventArgs) Handles btnajout.MouseEnter
        btnajout.BackColor = Color.LawnGreen
        btnajout.Cursor = Cursors.Hand

    End Sub

    Private Sub btnajout_MouseLeave(sender As Object, e As EventArgs) Handles btnajout.MouseLeave
        btnajout.BackColor = Color.Green

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label7.Text = Date.Today.ToLongDateString()
        Me.BackColor = Color.Ivory
    End Sub

    Private Sub dgv_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellContentClick


    End Sub
End Class
