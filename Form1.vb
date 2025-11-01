Imports System.Data.SqlClient
Public Class Form1
    Dim con As New SqlConnection("Data Source=DESKTOP-NE0G3FO\SQLEXPRESS01;Initial Catalog=names1;Integrated Security=True;TrustServerCertificate=True")

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'Names1DataSet12.Library_Final' table. You can move, or remove it, as needed.
        Me.Library_FinalTableAdapter7.Fill(Me.Names1DataSet12.Library_Final)
        'TODO: This line of code loads data into the 'Names1DataSet11.Library_Final' table. You can move, or remove it, as needed.
        Me.Library_FinalTableAdapter6.Fill(Me.Names1DataSet11.Library_Final)
        Me.Library_FinalTableAdapter5.Fill(Me.Names1DataSet10.Library_Final)
        Me.Library_FinalTableAdapter4.Fill(Me.Names1DataSet9.Library_Final)
        LoadingDataInGrid()
    End Sub


    Private Sub btn_Insert_Click(sender As Object, e As EventArgs) Handles btn_Insert.Click
        Try
            Dim studentID As Integer = CInt(txtStudent_ID.Text)
            Dim studentName As String = txtStudent_Name.Text
            Dim bookBorrow As String = txtBook_Borrow.Text
            Dim quantity As Integer = CInt(txtQuantity.Text)
            Dim contactNumber As Integer = CInt(txt_Contact_Number.Text)
            Dim address As String = txtAddress.Text

            Dim borrowDate As Date = dtpDate.Value.Date
            Dim borrowTime As TimeSpan = dtpTime.Value.TimeOfDay

            Dim query As String = "INSERT INTO Library_Final ([Student ID], [Student Name], [Book Borrow], Quantity, Date, Time, [Contact Number], Address) 
                       VALUES (@StudentID, @StudentName, @BookBorrow, @Quantity, @Date, @Time, @ContactNumber, @Address)"

            Using con As New SqlConnection("Data Source=DESKTOP-NE0G3FO\SQLEXPRESS01;Initial Catalog=names1;Integrated Security=True;TrustServerCertificate=True")
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@StudentID", studentID)
                    cmd.Parameters.AddWithValue("@StudentName", studentName)
                    cmd.Parameters.AddWithValue("@BookBorrow", bookBorrow)
                    cmd.Parameters.AddWithValue("@Quantity", quantity)
                    cmd.Parameters.AddWithValue("@Date", borrowDate)
                    cmd.Parameters.AddWithValue("@Time", borrowTime)
                    cmd.Parameters.AddWithValue("@ContactNumber", contactNumber)
                    cmd.Parameters.AddWithValue("@Address", address)

                    con.Open()
                    cmd.ExecuteNonQuery()
                    con.Close()
                End Using
            End Using

            MessageBox.Show("Record inserted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadingDataInGrid()

        Catch ex As Exception
            MessageBox.Show("Error inserting data: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadingDataInGrid()
        Try
            Using con As New SqlConnection("Data Source=DESKTOP-NE0G3FO\SQLEXPRESS01;Initial Catalog=names1;Integrated Security=True;TrustServerCertificate=True")
                Dim cmd As New SqlCommand("SELECT * FROM Library_Final", con)
                Dim da As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)
                DataGridView1.DataSource = dt
                DataGridView1.AllowUserToAddRows = False
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        End Try
    End Sub

    Private Sub txtStudent_Name_TextChanged(sender As Object, e As EventArgs) Handles txtStudent_Name.TextChanged

    End Sub
End Class
