Public Class Returned_Details

    Private Sub SaveReturnedDetails()
        Try
            Me.Validate()
            Me.ReturnBindingSource.EndEdit()
            Me.TableAdapterManager.UpdateAll(Me.ReturnDataSet)
            MessageBox.Show("Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Unable to save returned details: " & ex.Message, "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ReturnBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReturnBindingNavigatorSaveItem.Click
        SaveReturnedDetails()
    End Sub

    Private Sub Returned_Details_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.ReturnTableAdapter.Fill(Me.ReturnDataSet._Return)
        Catch ex As Exception
            MessageBox.Show("Unable to load returned details: " & ex.Message, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        frmReturn.Show()
    End Sub

    Private Sub button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub BindingNavigatorDeleteItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingNavigatorDeleteItem.Click

    End Sub

    Private Sub Street_AddressLabel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Rent_IDTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Rent_IDTextBox.TextChanged

    End Sub

    Private Sub button6_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles button6.Click
        SaveReturnedDetails()
    End Sub
End Class