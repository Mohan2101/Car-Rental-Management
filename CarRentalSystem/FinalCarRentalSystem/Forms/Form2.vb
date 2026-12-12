Public Class Form2

    Private Sub SaveBooking()
        Try
            Me.Validate()
            Me.RentBindingSource.EndEdit()
            Me.TableAdapterManager.UpdateAll(Me.Rent_DetailsDataSet)
            MessageBox.Show("Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Unable to save booking: " & ex.Message, "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UpdateTotalDue()
        Total_DueTextBox.Text = (Val(Rent_DayTextBox.Text) * Val(No_of_DaysTextBox.Text)).ToString()
    End Sub

    Private Sub RentBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RentBindingNavigatorSaveItem.Click
        SaveBooking()
    End Sub

    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.CustomerTableAdapter.Fill(Me.CustomerDataSet.Customer)
            Me.ListOfCarsTableAdapter.Fill(Me.ListOfCarsDataSet.ListOfCars)
            Me.Rent_DetailsTableAdapter.Fill(Me.Rent_DetailsDataSet.Rent_Details)
            Me.RentTableAdapter.Fill(Me.Rent_DetailsDataSet.Rent)
        Catch ex As Exception
            MessageBox.Show("Unable to load booking data: " & ex.Message, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub No_of_DaysTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles No_of_DaysTextBox.TextChanged
        UpdateTotalDue()
    End Sub

    Private Sub Rent_DayTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Rent_DayTextBox.TextChanged
        UpdateTotalDue()
    End Sub

    Private Sub Total_DueTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Total_DueTextBox.TextChanged

    End Sub

    Private Sub button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles button3.Click
        BindingNavigatorAddNewItem.PerformClick()
    End Sub

    Private Sub BindingNavigatorAddNewItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingNavigatorAddNewItem.Click

    End Sub

    Private Sub BindingNavigatorDeleteItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingNavigatorDeleteItem.Click

    End Sub

    Private Sub button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles button1.Click
        SaveBooking()
    End Sub

    Private Sub button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles button2.Click
        Me.Close()
    End Sub
End Class
