

Partial Public Class dsinvoice
    Partial Public Class rptsessionDataTable
        Private Sub rptsessionDataTable_ColumnChanging(sender As Object, e As DataColumnChangeEventArgs) Handles Me.ColumnChanging
            If (e.Column.ColumnName = Me.wast_percColumn.ColumnName) Then
                'Add user code here
            End If

        End Sub

    End Class

    Partial Public Class urd_footerDataTable
        Private Sub urd_footerDataTable_ColumnChanging(sender As Object, e As DataColumnChangeEventArgs) Handles Me.ColumnChanging
            If (e.Column.ColumnName = Me.og_categoryColumn.ColumnName) Then
                'Add user code here
            End If

        End Sub

    End Class
End Class
