Imports Microsoft.Data.SqlClient

Public Class FormClients

    Private ReadOnly connectionString As String =
        "Server=(localdb)\mssqllocaldb;Database=LegalEaglesDb;Trusted_Connection=True;"

    Private pageSize As Integer = 10
    Private currentPage As Integer = 1
    Private totalRecords As Integer

    ' =========================
    ' FORM LOAD
    ' =========================
    Private Sub FormClients_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadTotalRecords()
        LoadClients()
    End Sub

    ' =========================
    ' COUNT RECORDS
    ' =========================
    Private Sub LoadTotalRecords()
        Using con As New SqlConnection(connectionString)
            Using cmd As New SqlCommand("SELECT COUNT(*) FROM Clients", con)
                con.Open()
                totalRecords = Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using
    End Sub

    ' =========================
    ' LOAD PAGED DATA
    ' =========================
    Private Sub LoadClients()
        Dim offset As Integer = (currentPage - 1) * pageSize

        Dim query As String =
        "SELECT Id, FirstName, LastName, Address, Email, MobileNumber, BirthDate
         FROM Clients
         ORDER BY Id
         OFFSET @Offset ROWS
         FETCH NEXT @PageSize ROWS ONLY;"

        Using con As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@Offset", offset)
                cmd.Parameters.AddWithValue("@PageSize", pageSize)

                Dim dt As New DataTable()
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using

                dgvClients.DataSource = dt
            End Using
        End Using

        ' 👇 ADD BUTTON COLUMNS AFTER BINDING
        AddActionButtons()

        UpdatePagingInfo()
    End Sub

    ' =========================
    ' PAGE INFO + BUTTON STATE
    ' =========================
    Private Sub UpdatePagingInfo()
        Dim totalPages As Integer =
            Math.Ceiling(totalRecords / pageSize)

        lblPageInfo.Text = $"Page {currentPage} of {totalPages}"

        btnPrev.Enabled = currentPage > 1
        btnNext.Enabled = currentPage < totalPages
    End Sub

    ' =========================
    ' PREVIOUS PAGE
    ' =========================
    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        If currentPage > 1 Then
            currentPage -= 1
            LoadClients()
        End If
    End Sub

    ' =========================
    ' NEXT PAGE
    ' =========================
    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        Dim totalPages As Integer =
            Math.Ceiling(totalRecords / pageSize)

        If currentPage < totalPages Then
            currentPage += 1
            LoadClients()
        End If
    End Sub

    Private Sub DeleteClient(id As Integer)
        Using con As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(
            "DELETE FROM Clients WHERE Id = @Id", con)

                cmd.Parameters.AddWithValue("@Id", id)
                con.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Sub AddActionButtons()
        ' Prevent duplicate columns
        If dgvClients.Columns.Contains("btnEdit") Then Return

        ' EDIT button
        Dim editButton As New DataGridViewButtonColumn()
        editButton.Name = "btnEdit"
        editButton.HeaderText = "Edit"
        editButton.Text = "Edit"
        editButton.UseColumnTextForButtonValue = True
        editButton.Width = 60

        ' DELETE button
        Dim deleteButton As New DataGridViewButtonColumn()
        deleteButton.Name = "btnDelete"
        deleteButton.HeaderText = "Delete"
        deleteButton.Text = "Delete"
        deleteButton.UseColumnTextForButtonValue = True
        deleteButton.Width = 60

        dgvClients.Columns.Add(editButton)
        dgvClients.Columns.Add(deleteButton)
    End Sub

    Private Sub dgvClients_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvClients.CellContentClick

        ' Ignore header clicks
        If e.RowIndex < 0 Then Exit Sub

        Dim id As Integer =
        Convert.ToInt32(dgvClients.Rows(e.RowIndex).Cells("Id").Value)

        ' EDIT
        If dgvClients.Columns(e.ColumnIndex).Name = "btnEdit" Then
            MessageBox.Show($"Edit client with ID: {id}")
            ' Next step: load into textboxes

            ' DELETE
        ElseIf dgvClients.Columns(e.ColumnIndex).Name = "btnDelete" Then
            Dim result = MessageBox.Show(
            "Are you sure you want to delete this client?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

            If result = DialogResult.Yes Then
                DeleteClient(id)
                LoadTotalRecords()
                LoadClients()
            End If
        End If
    End Sub

    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        MessageBox.Show("Create new client")
        ' Next step: clear textboxes or open Create form
    End Sub
End Class

