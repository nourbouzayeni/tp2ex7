Module articles
    Public Structure article
        Dim code As Integer
        Dim designation As String
        Dim prix As Double
        Dim qte As Integer
    End Structure
    Public listearticles As New List(Of article)
    Public Sub ajouter(A As article)
        Dim x As Integer = existe(A)
        If x >= 0 Then
            A.qte = listearticles(x).qte + A.qte
            listearticles(x) = A
        Else
            listearticles.Add(A)
        End If
    End Sub
    Private Function existe(ar As article) As Integer
        For i As Integer = 0 To (listearticles.Count - 1)
            If listearticles(i).code = ar.code Then
                Return i
            End If
        Next
        Return -1
    End Function
    Public Function stocktotale() As Double
        Dim stock As Double = 0
        For i As Integer = 0 To listearticles.Count - 1
            stock += (listearticles(i).prix * listearticles(i).qte)
        Next
        Return stock
    End Function
    Public Function ArticleLePlusCher() As article
        Dim p As Integer = -1
        Dim max As Double = 0
        For i As Integer = 0 To listearticles.Count - 1
            If listearticles(i).prix > max Then
                p = i
            End If
        Next
        Return listearticles(p)
    End Function
End Module
