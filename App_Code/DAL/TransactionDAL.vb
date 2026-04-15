' In TransactionDAL.vb
Public Shared Sub ProcessTransaction(accountID As Integer, typeID As Integer,
                                     amount As Decimal, desc As String, userID As Integer)
    Using conn = DBConnection.GetConnection()
        conn.Open()
        Dim tran = conn.BeginTransaction()
        Try
            ' Insert transaction record
            Dim sql1 = "INSERT INTO Transactions (AccountID, TransactionTypeID, Amount,
                        TransactionDate, Description, PerformedBy)
                        VALUES (@accID, @typeID, @amt, NOW(), @desc, @uid)"
            Dim cmd1 As New MySqlCommand(sql1, conn, tran)
            cmd1.Parameters.AddWithValue("@accID", accountID)
            cmd1.Parameters.AddWithValue("@typeID", typeID)
            cmd1.Parameters.AddWithValue("@amt", amount)
            cmd1.Parameters.AddWithValue("@desc", desc)
            cmd1.Parameters.AddWithValue("@uid", userID)
            cmd1.ExecuteNonQuery()

            ' Update account balance (1=Deposit, 2=Withdrawal)
            Dim balSQL = If(typeID = 1,
                "UPDATE Accounts SET Balance = Balance + @amt WHERE AccountID = @accID",
                "UPDATE Accounts SET Balance = Balance - @amt WHERE AccountID = @accID")
            Dim cmd2 As New MySqlCommand(balSQL, conn, tran)
            cmd2.Parameters.AddWithValue("@amt", amount)
            cmd2.Parameters.AddWithValue("@accID", accountID)
            cmd2.ExecuteNonQuery()

            tran.Commit()
        Catch ex As Exception
            tran.Rollback()
            Throw
        End Try
    End Using
End Sub