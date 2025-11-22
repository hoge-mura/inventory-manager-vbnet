Imports System.Data.SQLite

Public Class Form1
    Private currentId As Integer = -1
    Private Function ToCsvField(value As Object) As String
        Dim s As String = If(value Is Nothing, "", value.ToString())
        Dim needQuote As Boolean = s.Contains(",") OrElse s.Contains("""") OrElse s.Contains(vbCr) OrElse s.Contains(vbLf)
        If s.Contains("""") Then
            s = s.Replace("""", """""") ' ダブルクォートは2つにエスケープ
        End If
        If needQuote Then
            s = """" & s & """"
        End If
        Return s
    End Function

    Private Sub ApplySafetyStyles()
        Try
            Dim threshold As Integer = Convert.ToInt32(nudSafe.Value)

            For Each row As DataGridViewRow In dgvInventory.Rows
                If row.IsNewRow Then Continue For

                ' null/空対応しつつ数量を取得
                Dim qtyVal As Object = row.Cells("quantity").Value
                Dim qty As Integer = 0
                If qtyVal IsNot Nothing AndAlso Integer.TryParse(qtyVal.ToString(), qty) Then
                    ' 初期化（デフォルト見た目に戻す）
                    row.DefaultCellStyle.BackColor = Color.White
                    row.DefaultCellStyle.ForeColor = Color.Black
                    row.DefaultCellStyle.Font = dgvInventory.DefaultCellStyle.Font

                    ' しきい値未満なら警告色
                    If qty < threshold Then
                        row.DefaultCellStyle.BackColor = Color.MistyRose
                        row.DefaultCellStyle.ForeColor = Color.Firebrick
                        If chkBold IsNot Nothing AndAlso chkBold.Checked Then
                            row.DefaultCellStyle.Font = New Font(dgvInventory.Font, FontStyle.Bold)
                        End If
                    End If
                End If
            Next
        Catch ex As Exception
            ' ここは静かに無視でもOK
        End Try
    End Sub


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Using conn As New SQLiteConnection("Data Source=inventory.db;Version=3;")
                conn.Open()

                '=== テーブル作成 ===
                Dim createTableSql As String =
                "CREATE TABLE IF NOT EXISTS inventory (" &
                "id INTEGER PRIMARY KEY AUTOINCREMENT," &
                "product_name TEXT NOT NULL," &
                "quantity INTEGER," &
                "price REAL" &
                ");"
                Using cmd As New SQLiteCommand(createTableSql, conn)
                    cmd.ExecuteNonQuery()
                End Using

                '=== 初期データは空のときだけ投入 ===
                SeedIfEmpty(conn)
            End Using

            ' 画面起動時に一覧を読み込む
            LoadInventory()

        Catch ex As Exception
            MessageBox.Show("起動エラー: " & ex.Message)
        End Try
    End Sub
    Private Sub dgvInventory_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvInventory.CellClick
        If e.RowIndex < 0 Then Return
        Dim row = dgvInventory.Rows(e.RowIndex)

        If row.Cells("id").Value IsNot Nothing Then
            currentId = Convert.ToInt32(row.Cells("id").Value)
        Else
            currentId = -1
        End If

        If row.Cells("product_name").Value IsNot Nothing Then
            txtName.Text = row.Cells("product_name").Value.ToString()
        Else
            txtName.Text = ""
        End If

        If row.Cells("quantity").Value IsNot Nothing Then
            Dim q As Integer
            If Integer.TryParse(row.Cells("quantity").Value.ToString(), q) Then
                nudQty.Value = Math.Max(nudQty.Minimum, Math.Min(nudQty.Maximum, q))
            Else
                nudQty.Value = 0
            End If
        Else
            nudQty.Value = 0
        End If

        ' priceは小数あり得るのでDecimalで
        If row.Cells("price").Value IsNot Nothing Then
            txtPrice.Text = row.Cells("price").Value.ToString()
        Else
            txtPrice.Text = ""
        End If
    End Sub

    Private Sub SeedIfEmpty(conn As SQLiteConnection)
        ' テーブルの件数を確認して、0件ならサンプル投入
        Dim countSql = "SELECT COUNT(*) FROM inventory;"
        Using cmd As New SQLiteCommand(countSql, conn)
            Dim cnt As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            If cnt = 0 Then
                Dim insertSql As String =
                "INSERT INTO inventory (product_name, quantity, price) VALUES " &
                "('トナーA', 10, 2500)," &
                "('インクB', 5, 1800)," &
                "('紙C', 20, 500);"
                Using insertCmd As New SQLiteCommand(insertSql, conn)
                    insertCmd.ExecuteNonQuery()
                End Using
            End If
        End Using
    End Sub

    Private Sub LoadInventory(Optional keyword As String = "")
        Try
            Using conn As New SQLiteConnection("Data Source=inventory.db;Version=3;")
                conn.Open()

                Dim sql As String =
                "SELECT id, product_name, quantity, price, (quantity * price) AS amount " &
                "FROM inventory"

                If Not String.IsNullOrWhiteSpace(keyword) Then
                    sql &= " WHERE product_name LIKE @kw"
                End If

                Using da As New SQLiteDataAdapter(sql, conn)
                    If Not String.IsNullOrWhiteSpace(keyword) Then
                        da.SelectCommand.Parameters.AddWithValue("@kw", "%" & keyword & "%")
                    End If

                    Dim dt As New DataTable()
                    da.Fill(dt)
                    dgvInventory.DataSource = dt
                End Using
            End Using

            ' DataGridViewの見た目少し整える
            dgvInventory.ReadOnly = True
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvInventory.Columns("id").HeaderText = "ID"
            dgvInventory.Columns("product_name").HeaderText = "商品名"
            dgvInventory.Columns("quantity").HeaderText = "数量"
            dgvInventory.Columns("price").HeaderText = "単価"
            dgvInventory.Columns("amount").HeaderText = "金額"
            ApplySafetyStyles()
        Catch ex As Exception
            MessageBox.Show("一覧読み込みエラー: " & ex.Message)
        End Try
    End Sub
    Private Sub ClearInputs()
        txtName.Text = ""
        nudQty.Value = 0
        txtPrice.Text = ""
        txtName.Focus()
    End Sub


    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        LoadInventory()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        ' 入力バリデーション
        Dim name As String = txtName.Text.Trim()
        If String.IsNullOrWhiteSpace(name) Then
            MessageBox.Show("商品名を入力してください。")
            txtName.Focus()
            Return
        End If

        Dim qty As Integer = Convert.ToInt32(nudQty.Value)

        Dim price As Decimal
        If Not Decimal.TryParse(txtPrice.Text.Trim(), price) Then
            MessageBox.Show("単価は数値で入力してください。")
            txtPrice.Focus()
            Return
        End If
        If price < 0D Then
            MessageBox.Show("単価は0以上を入力してください。")
            txtPrice.Focus()
            Return
        End If

        Try
            Using conn As New SQLite.SQLiteConnection("Data Source=inventory.db;Version=3;")
                conn.Open()

                Dim sql As String =
                "INSERT INTO inventory (product_name, quantity, price) " &
                "VALUES (@name, @qty, @price);"

                Using cmd As New SQLite.SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@name", name)
                    cmd.Parameters.AddWithValue("@qty", qty)
                    cmd.Parameters.AddWithValue("@price", price)
                    Dim rows = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        ' 反映
                        LoadInventory()
                        ClearInputs()
                    Else
                        MessageBox.Show("登録に失敗しました。")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("登録エラー: " & ex.Message)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearInputs()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If currentId <= 0 Then
            MessageBox.Show("更新する行を一覧から選択してください。")
            Return
        End If

        Dim name As String = txtName.Text.Trim()
        If String.IsNullOrWhiteSpace(name) Then
            MessageBox.Show("商品名を入力してください。")
            txtName.Focus()
            Return
        End If

        Dim qty As Integer = Convert.ToInt32(nudQty.Value)

        Dim price As Decimal
        If Not Decimal.TryParse(txtPrice.Text.Trim(), price) OrElse price < 0D Then
            MessageBox.Show("単価は0以上の数値で入力してください。")
            txtPrice.Focus()
            Return
        End If

        Try
            Using conn As New SQLite.SQLiteConnection("Data Source=inventory.db;Version=3;")
                conn.Open()

                Dim sql As String =
                "UPDATE inventory " &
                "SET product_name = @name, quantity = @qty, price = @price " &
                "WHERE id = @id;"

                Using cmd As New SQLite.SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@name", name)
                    cmd.Parameters.AddWithValue("@qty", qty)
                    cmd.Parameters.AddWithValue("@price", price)
                    cmd.Parameters.AddWithValue("@id", currentId)

                    Dim rows = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        LoadInventory()
                        MessageBox.Show("更新しました。")
                    Else
                        MessageBox.Show("更新対象が見つかりませんでした。")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("更新エラー: " & ex.Message)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If currentId <= 0 Then
            MessageBox.Show("削除する行を一覧から選択してください。")
            Return
        End If

        Dim res = MessageBox.Show("選択中のデータを削除します。よろしいですか？",
                              "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If res <> DialogResult.Yes Then Return

        Try
            Using conn As New SQLite.SQLiteConnection("Data Source=inventory.db;Version=3;")
                conn.Open()

                Dim sql As String = "DELETE FROM inventory WHERE id = @id;"
                Using cmd As New SQLite.SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", currentId)
                    Dim rows = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        LoadInventory()
                        ClearInputs()
                        currentId = -1
                        MessageBox.Show("削除しました。")
                    Else
                        MessageBox.Show("削除対象が見つかりませんでした。")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("削除エラー: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim kw = txtSearch.Text.Trim()
        LoadInventory(kw)
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True ' ピンッという音の抑制
            btnSearch.PerformClick()
        End If
    End Sub

    Private Sub btnClearSearch_Click(sender As Object, e As EventArgs) Handles btnClearSearch.Click
        txtSearch.Text = ""
        LoadInventory() ' 全件表示に戻す
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            ' いま画面に表示されているデータから出力（フィルタ後でもOK）
            Dim dt As DataTable = TryCast(dgvInventory.DataSource, DataTable)
            If dt Is Nothing OrElse dt.Rows.Count = 0 Then
                MessageBox.Show("出力するデータがありません。")
                Return
            End If

            Using sfd As New SaveFileDialog()
                sfd.Title = "CSVファイルの保存先を選択"
                sfd.Filter = "CSVファイル (*.csv)|*.csv|すべてのファイル (*.*)|*.*"
                sfd.FileName = "inventory_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & ".csv"

                If sfd.ShowDialog() <> DialogResult.OK Then Return

                Dim sb As New System.Text.StringBuilder()

                ' ヘッダー行
                For i As Integer = 0 To dt.Columns.Count - 1
                    sb.Append(ToCsvField(dt.Columns(i).ColumnName))
                    If i < dt.Columns.Count - 1 Then sb.Append(",")
                Next
                sb.AppendLine()

                ' データ行
                For Each r As DataRow In dt.Rows
                    For i As Integer = 0 To dt.Columns.Count - 1
                        sb.Append(ToCsvField(r(i)))
                        If i < dt.Columns.Count - 1 Then sb.Append(",")
                    Next
                    sb.AppendLine()
                Next

                Dim enc = System.Text.Encoding.GetEncoding(932) ' = Shift_JIS
                Dim bytes = enc.GetBytes(sb.ToString())
                System.IO.File.WriteAllBytes(sfd.FileName, bytes)

                MessageBox.Show("CSVを出力しました。" & vbCrLf & sfd.FileName)
            End Using

        Catch ex As Exception
            MessageBox.Show("CSV出力エラー: " & ex.Message)
        End Try
    End Sub

    Private Sub nudSafe_ValueChanged(sender As Object, e As EventArgs) Handles nudSafe.ValueChanged
        ApplySafetyStyles()
    End Sub

    Private Sub chkBold_CheckedChanged(sender As Object, e As EventArgs) Handles chkBold.CheckedChanged
        ApplySafetyStyles()
    End Sub

    Private Sub btnExportLowStock_Click(sender As Object, e As EventArgs) Handles btnExportLowstock.Click
        Try
            Dim dt As DataTable = TryCast(dgvInventory.DataSource, DataTable)
            If dt Is Nothing OrElse dt.Rows.Count = 0 Then
                MessageBox.Show("データがありません。")
                Return
            End If

            Dim threshold As Integer = Convert.ToInt32(nudSafe.Value)

            ' 在庫が閾値未満の行を抽出
            Dim lowStock = dt.AsEnumerable().Where(Function(r)
                                                       Dim qty As Integer = 0
                                                       If r("quantity") IsNot DBNull.Value Then
                                                           Integer.TryParse(r("quantity").ToString(), qty)
                                                       End If
                                                       Return qty < threshold
                                                   End Function)

            If Not lowStock.Any() Then
                MessageBox.Show("発注候補（在庫が閾値未満）の商品はありません。")
                Return
            End If

            ' 出力用DataTableを作る
            Dim outTable As DataTable = dt.Clone()
            For Each r In lowStock
                outTable.ImportRow(r)
            Next

            ' 保存ダイアログ
            Using sfd As New SaveFileDialog()
                sfd.Title = "発注候補CSVを保存"
                sfd.Filter = "CSVファイル (*.csv)|*.csv|すべてのファイル (*.*)|*.*"
                sfd.FileName = "order_candidates_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & ".csv"

                If sfd.ShowDialog() <> DialogResult.OK Then Return

                Dim sb As New System.Text.StringBuilder()

                ' ヘッダー
                For i As Integer = 0 To outTable.Columns.Count - 1
                    sb.Append(ToCsvField(outTable.Columns(i).ColumnName))
                    If i < outTable.Columns.Count - 1 Then sb.Append(",")
                Next
                sb.AppendLine()

                ' データ行
                For Each r As DataRow In outTable.Rows
                    For i As Integer = 0 To outTable.Columns.Count - 1
                        sb.Append(ToCsvField(r(i)))
                        If i < outTable.Columns.Count - 1 Then sb.Append(",")
                    Next
                    sb.AppendLine()
                Next

                ' Shift_JISで保存（Excel用）
                Dim enc = System.Text.Encoding.GetEncoding(932)
                Dim bytes = enc.GetBytes(sb.ToString())
                System.IO.File.WriteAllBytes(sfd.FileName, bytes)

                MessageBox.Show("発注候補CSVを出力しました。" & vbCrLf & sfd.FileName)
            End Using

        Catch ex As Exception
            MessageBox.Show("発注候補出力エラー: " & ex.Message)
        End Try
    End Sub


End Class
