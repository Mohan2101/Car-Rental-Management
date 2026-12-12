Public Class AddCar

    Private Sub SaveCars()
        Try
            Me.Validate()
            Me.ListOfCarsBindingSource.EndEdit()
            Me.TableAdapterManager.UpdateAll(Me.ListOfCarsDataSet)
            MessageBox.Show("Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Unable to save car record: " & ex.Message, "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ListOfCarsBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ListOfCarsBindingNavigatorSaveItem.Click
        SaveCars()
    End Sub

    Private Sub AddCar_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.ListOfCarsTableAdapter.Fill(Me.ListOfCarsDataSet.ListOfCars)
        Catch ex As Exception
            MessageBox.Show("Unable to load cars: " & ex.Message, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Using open As New OpenFileDialog()
            open.Filter = "Image Files(*.png; *.jpg; *.bmp)|*.png; *.jpg; *.bmp"
            If open.ShowDialog() = DialogResult.OK Then
                Try
                    Using tempImg As Image = Image.FromFile(open.FileName)
                        PicturePictureBox.Image = New Bitmap(tempImg)
                    End Using
                    Me.PicturePictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
                Catch ex As Exception
                    MessageBox.Show("Unable to load selected image: " & ex.Message, "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub

    Private Sub button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles button2.Click
        Me.Close()
    End Sub

    Private Sub button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles button4.Click
        Plate_NoTextBox.Clear()
        Car_NameTextBox.Clear()
        ColorTextBox.Clear()
        QuantityTextBox.Clear()
        Rent_DayTextBox.Clear()
        PicturePictureBox.Image = Nothing
    End Sub

    Private Sub BindingNavigatorAddNewItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingNavigatorAddNewItem.Click

    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Me.BindingNavigatorAddNewItem.PerformClick()
    End Sub

    Private Sub button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles button1.Click
        SaveCars()
    End Sub

    Private Sub BindingNavigatorDeleteItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BindingNavigatorDeleteItem.Click

    End Sub
End Class