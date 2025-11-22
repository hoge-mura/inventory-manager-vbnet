<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.dgvInventory = New System.Windows.Forms.DataGridView()
        Me.btnReload = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.nudQty = New System.Windows.Forms.NumericUpDown()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.btnClearSearch = New System.Windows.Forms.Button()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.nudSafe = New System.Windows.Forms.NumericUpDown()
        Me.chkBold = New System.Windows.Forms.CheckBox()
        Me.btnExportLowstock = New System.Windows.Forms.Button()
        Me.lblVersion = New System.Windows.Forms.Label()
        Me.gbEdit = New System.Windows.Forms.GroupBox()
        Me.gbSearch = New System.Windows.Forms.GroupBox()
        Me.gbOutput = New System.Windows.Forms.GroupBox()
        Me.pnlBottom = New System.Windows.Forms.Panel()
        CType(Me.dgvInventory, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudSafe, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbEdit.SuspendLayout()
        Me.gbSearch.SuspendLayout()
        Me.gbOutput.SuspendLayout()
        Me.pnlBottom.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvInventory
        '
        Me.dgvInventory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvInventory.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvInventory.Location = New System.Drawing.Point(0, 0)
        Me.dgvInventory.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvInventory.Name = "dgvInventory"
        Me.dgvInventory.RowHeadersWidth = 51
        Me.dgvInventory.RowTemplate.Height = 24
        Me.dgvInventory.Size = New System.Drawing.Size(1029, 515)
        Me.dgvInventory.TabIndex = 0
        '
        'btnReload
        '
        Me.btnReload.Location = New System.Drawing.Point(121, 48)
        Me.btnReload.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnReload.Name = "btnReload"
        Me.btnReload.Size = New System.Drawing.Size(109, 25)
        Me.btnReload.TabIndex = 1
        Me.btnReload.Text = "再読み込み"
        Me.btnReload.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(9, 83)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(60, 15)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "数量    :"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(9, 32)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(60, 15)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "商品名 :"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(9, 58)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(60, 15)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "単価    :"
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(77, 29)
        Me.txtName.Margin = New System.Windows.Forms.Padding(4)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(154, 22)
        Me.txtName.TabIndex = 5
        '
        'txtPrice
        '
        Me.txtPrice.Location = New System.Drawing.Point(77, 55)
        Me.txtPrice.Margin = New System.Windows.Forms.Padding(4)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(154, 22)
        Me.txtPrice.TabIndex = 6
        '
        'nudQty
        '
        Me.nudQty.Location = New System.Drawing.Point(77, 81)
        Me.nudQty.Margin = New System.Windows.Forms.Padding(4)
        Me.nudQty.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        Me.nudQty.Name = "nudQty"
        Me.nudQty.Size = New System.Drawing.Size(82, 22)
        Me.nudQty.TabIndex = 7
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(8, 112)
        Me.btnAdd.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(50, 24)
        Me.btnAdd.TabIndex = 8
        Me.btnAdd.Text = "登録"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(182, 112)
        Me.btnClear.Margin = New System.Windows.Forms.Padding(4)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(50, 24)
        Me.btnClear.TabIndex = 9
        Me.btnClear.Text = "クリア"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(124, 112)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(4)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(50, 24)
        Me.btnDelete.TabIndex = 10
        Me.btnDelete.Text = "削除"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Location = New System.Drawing.Point(66, 112)
        Me.btnUpdate.Margin = New System.Windows.Forms.Padding(4)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(50, 24)
        Me.btnUpdate.TabIndex = 11
        Me.btnUpdate.Text = "更新"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(7, 24)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(60, 15)
        Me.Label4.TabIndex = 12
        Me.Label4.Text = "商品名 :"
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(75, 20)
        Me.txtSearch.Margin = New System.Windows.Forms.Padding(4)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(154, 22)
        Me.txtSearch.TabIndex = 13
        '
        'btnSearch
        '
        Me.btnSearch.Location = New System.Drawing.Point(10, 49)
        Me.btnSearch.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(50, 25)
        Me.btnSearch.TabIndex = 14
        Me.btnSearch.Text = "検索"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'btnClearSearch
        '
        Me.btnClearSearch.Location = New System.Drawing.Point(65, 49)
        Me.btnClearSearch.Margin = New System.Windows.Forms.Padding(4)
        Me.btnClearSearch.Name = "btnClearSearch"
        Me.btnClearSearch.Size = New System.Drawing.Size(50, 25)
        Me.btnClearSearch.TabIndex = 15
        Me.btnClearSearch.Text = "クリア"
        Me.btnClearSearch.UseVisualStyleBackColor = True
        '
        'btnExport
        '
        Me.btnExport.Location = New System.Drawing.Point(17, 56)
        Me.btnExport.Margin = New System.Windows.Forms.Padding(4)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(144, 33)
        Me.btnExport.TabIndex = 16
        Me.btnExport.Text = "一覧CSV出力"
        Me.btnExport.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(14, 29)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(75, 15)
        Me.Label5.TabIndex = 17
        Me.Label5.Text = "安全在庫 :"
        '
        'nudSafe
        '
        Me.nudSafe.Location = New System.Drawing.Point(97, 25)
        Me.nudSafe.Margin = New System.Windows.Forms.Padding(4)
        Me.nudSafe.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        Me.nudSafe.Name = "nudSafe"
        Me.nudSafe.Size = New System.Drawing.Size(105, 22)
        Me.nudSafe.TabIndex = 18
        '
        'chkBold
        '
        Me.chkBold.AutoSize = True
        Me.chkBold.Location = New System.Drawing.Point(210, 27)
        Me.chkBold.Margin = New System.Windows.Forms.Padding(4)
        Me.chkBold.Name = "chkBold"
        Me.chkBold.Size = New System.Drawing.Size(110, 19)
        Me.chkBold.TabIndex = 19
        Me.chkBold.Text = "強調 （太字）"
        Me.chkBold.UseVisualStyleBackColor = True
        '
        'btnExportLowstock
        '
        Me.btnExportLowstock.Location = New System.Drawing.Point(172, 56)
        Me.btnExportLowstock.Margin = New System.Windows.Forms.Padding(4)
        Me.btnExportLowstock.Name = "btnExportLowstock"
        Me.btnExportLowstock.Size = New System.Drawing.Size(144, 32)
        Me.btnExportLowstock.TabIndex = 20
        Me.btnExportLowstock.Text = "発注候補CSV出力"
        Me.btnExportLowstock.UseVisualStyleBackColor = True
        '
        'lblVersion
        '
        Me.lblVersion.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblVersion.AutoSize = True
        Me.lblVersion.Location = New System.Drawing.Point(962, 491)
        Me.lblVersion.Name = "lblVersion"
        Me.lblVersion.Size = New System.Drawing.Size(44, 15)
        Me.lblVersion.TabIndex = 21
        Me.lblVersion.Text = "v1.0.0"
        '
        'gbEdit
        '
        Me.gbEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.gbEdit.Controls.Add(Me.Label2)
        Me.gbEdit.Controls.Add(Me.txtName)
        Me.gbEdit.Controls.Add(Me.txtPrice)
        Me.gbEdit.Controls.Add(Me.Label3)
        Me.gbEdit.Controls.Add(Me.btnClear)
        Me.gbEdit.Controls.Add(Me.Label1)
        Me.gbEdit.Controls.Add(Me.nudQty)
        Me.gbEdit.Controls.Add(Me.btnAdd)
        Me.gbEdit.Controls.Add(Me.btnDelete)
        Me.gbEdit.Controls.Add(Me.btnUpdate)
        Me.gbEdit.Location = New System.Drawing.Point(51, 14)
        Me.gbEdit.Name = "gbEdit"
        Me.gbEdit.Size = New System.Drawing.Size(246, 150)
        Me.gbEdit.TabIndex = 22
        Me.gbEdit.TabStop = False
        Me.gbEdit.Text = "在庫編集"
        '
        'gbSearch
        '
        Me.gbSearch.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.gbSearch.Controls.Add(Me.Label4)
        Me.gbSearch.Controls.Add(Me.txtSearch)
        Me.gbSearch.Controls.Add(Me.btnSearch)
        Me.gbSearch.Controls.Add(Me.btnClearSearch)
        Me.gbSearch.Controls.Add(Me.btnReload)
        Me.gbSearch.Location = New System.Drawing.Point(346, 14)
        Me.gbSearch.Name = "gbSearch"
        Me.gbSearch.Size = New System.Drawing.Size(246, 89)
        Me.gbSearch.TabIndex = 23
        Me.gbSearch.TabStop = False
        Me.gbSearch.Text = "検索"
        '
        'gbOutput
        '
        Me.gbOutput.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbOutput.Controls.Add(Me.Label5)
        Me.gbOutput.Controls.Add(Me.btnExport)
        Me.gbOutput.Controls.Add(Me.btnExportLowstock)
        Me.gbOutput.Controls.Add(Me.nudSafe)
        Me.gbOutput.Controls.Add(Me.chkBold)
        Me.gbOutput.Location = New System.Drawing.Point(641, 14)
        Me.gbOutput.Name = "gbOutput"
        Me.gbOutput.Size = New System.Drawing.Size(334, 104)
        Me.gbOutput.TabIndex = 24
        Me.gbOutput.TabStop = False
        Me.gbOutput.Text = "出力 / 安全在庫"
        '
        'pnlBottom
        '
        Me.pnlBottom.Controls.Add(Me.gbOutput)
        Me.pnlBottom.Controls.Add(Me.gbSearch)
        Me.pnlBottom.Controls.Add(Me.gbEdit)
        Me.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBottom.Location = New System.Drawing.Point(0, 331)
        Me.pnlBottom.Name = "pnlBottom"
        Me.pnlBottom.Size = New System.Drawing.Size(1029, 184)
        Me.pnlBottom.TabIndex = 25
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1029, 515)
        Me.Controls.Add(Me.pnlBottom)
        Me.Controls.Add(Me.lblVersion)
        Me.Controls.Add(Me.dgvInventory)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "Form1"
        Me.Text = "在庫管理ツール（VB.NET + SQLite）"
        CType(Me.dgvInventory, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudSafe, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbEdit.ResumeLayout(False)
        Me.gbEdit.PerformLayout()
        Me.gbSearch.ResumeLayout(False)
        Me.gbSearch.PerformLayout()
        Me.gbOutput.ResumeLayout(False)
        Me.gbOutput.PerformLayout()
        Me.pnlBottom.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvInventory As DataGridView
    Friend WithEvents btnReload As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents nudQty As NumericUpDown
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnClearSearch As Button
    Friend WithEvents btnExport As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents nudSafe As NumericUpDown
    Friend WithEvents chkBold As CheckBox
    Friend WithEvents btnExportLowstock As Button
    Friend WithEvents lblVersion As Label
    Friend WithEvents gbEdit As GroupBox
    Friend WithEvents gbSearch As GroupBox
    Friend WithEvents gbOutput As GroupBox
    Friend WithEvents pnlBottom As Panel
End Class
