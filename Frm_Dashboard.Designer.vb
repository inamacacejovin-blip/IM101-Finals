<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Dashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        Label4 = New Label()
        PanelTotalProducts = New Panel()
        LabelTotalProducts = New Label()
        PanelLowStocksAlert = New Panel()
        LabelLowStockAlert = New Label()
        PanelTransactions = New Panel()
        LabelTransaction = New Label()
        ButtonManageProducts = New Button()
        ButtonStockInflow = New Button()
        ButtonStockOutflow = New Button()
        ButtonInventoryLedger = New Button()
        ButtonLogout = New Button()
        Panel1.SuspendLayout()
        PanelTotalProducts.SuspendLayout()
        PanelLowStocksAlert.SuspendLayout()
        PanelTransactions.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Teal
        Panel1.Controls.Add(Label4)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1153, 39)
        Panel1.TabIndex = 0
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(12, 9)
        Label4.Name = "Label4"
        Label4.Size = New Size(209, 20)
        Label4.TabIndex = 3
        Label4.Text = "Dashboard - Welcome, Admin"
        ' 
        ' PanelTotalProducts
        ' 
        PanelTotalProducts.BackColor = Color.LightSeaGreen
        PanelTotalProducts.Controls.Add(LabelTotalProducts)
        PanelTotalProducts.Location = New Point(65, 61)
        PanelTotalProducts.Name = "PanelTotalProducts"
        PanelTotalProducts.Size = New Size(335, 58)
        PanelTotalProducts.TabIndex = 1
        ' 
        ' LabelTotalProducts
        ' 
        LabelTotalProducts.AutoSize = True
        LabelTotalProducts.Font = New Font("Microsoft Sans Serif", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelTotalProducts.Location = New Point(3, 16)
        LabelTotalProducts.Name = "LabelTotalProducts"
        LabelTotalProducts.Size = New Size(165, 25)
        LabelTotalProducts.TabIndex = 0
        LabelTotalProducts.Text = "Total Products: "
        ' 
        ' PanelLowStocksAlert
        ' 
        PanelLowStocksAlert.BackColor = Color.MintCream
        PanelLowStocksAlert.Controls.Add(LabelLowStockAlert)
        PanelLowStocksAlert.Location = New Point(406, 61)
        PanelLowStocksAlert.Name = "PanelLowStocksAlert"
        PanelLowStocksAlert.Size = New Size(335, 58)
        PanelLowStocksAlert.TabIndex = 2
        ' 
        ' LabelLowStockAlert
        ' 
        LabelLowStockAlert.AutoSize = True
        LabelLowStockAlert.Font = New Font("Microsoft Sans Serif", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelLowStockAlert.Location = New Point(3, 16)
        LabelLowStockAlert.Name = "LabelLowStockAlert"
        LabelLowStockAlert.Size = New Size(187, 25)
        LabelLowStockAlert.TabIndex = 1
        LabelLowStockAlert.Text = "Low Stock Alerts: "
        ' 
        ' PanelTransactions
        ' 
        PanelTransactions.BackColor = Color.MediumTurquoise
        PanelTransactions.Controls.Add(LabelTransaction)
        PanelTransactions.Location = New Point(747, 61)
        PanelTransactions.Name = "PanelTransactions"
        PanelTransactions.Size = New Size(335, 58)
        PanelTransactions.TabIndex = 3
        ' 
        ' LabelTransaction
        ' 
        LabelTransaction.AutoSize = True
        LabelTransaction.Font = New Font("Microsoft Sans Serif", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelTransaction.Location = New Point(3, 16)
        LabelTransaction.Name = "LabelTransaction"
        LabelTransaction.Size = New Size(227, 25)
        LabelTransaction.TabIndex = 2
        LabelTransaction.Text = "Today's Transactions:"
        ' 
        ' ButtonManageProducts
        ' 
        ButtonManageProducts.BackColor = SystemColors.HighlightText
        ButtonManageProducts.Font = New Font("Microsoft Sans Serif", 12.0F)
        ButtonManageProducts.Location = New Point(56, 278)
        ButtonManageProducts.Name = "ButtonManageProducts"
        ButtonManageProducts.Size = New Size(230, 137)
        ButtonManageProducts.TabIndex = 4
        ButtonManageProducts.Text = "Manage Products"
        ButtonManageProducts.UseVisualStyleBackColor = False
        ' 
        ' ButtonStockInflow
        ' 
        ButtonStockInflow.BackColor = SystemColors.HighlightText
        ButtonStockInflow.Font = New Font("Microsoft Sans Serif", 12.0F)
        ButtonStockInflow.Location = New Point(324, 278)
        ButtonStockInflow.Name = "ButtonStockInflow"
        ButtonStockInflow.Size = New Size(230, 137)
        ButtonStockInflow.TabIndex = 5
        ButtonStockInflow.Text = "Stock Inflow"
        ButtonStockInflow.UseVisualStyleBackColor = False
        ' 
        ' ButtonStockOutflow
        ' 
        ButtonStockOutflow.BackColor = SystemColors.HighlightText
        ButtonStockOutflow.Font = New Font("Microsoft Sans Serif", 12.0F)
        ButtonStockOutflow.Location = New Point(596, 278)
        ButtonStockOutflow.Name = "ButtonStockOutflow"
        ButtonStockOutflow.Size = New Size(230, 137)
        ButtonStockOutflow.TabIndex = 6
        ButtonStockOutflow.Text = "Stock Outflow"
        ButtonStockOutflow.UseVisualStyleBackColor = False
        ' 
        ' ButtonInventoryLedger
        ' 
        ButtonInventoryLedger.BackColor = SystemColors.HighlightText
        ButtonInventoryLedger.Font = New Font("Microsoft Sans Serif", 12.0F)
        ButtonInventoryLedger.Location = New Point(869, 278)
        ButtonInventoryLedger.Name = "ButtonInventoryLedger"
        ButtonInventoryLedger.Size = New Size(230, 137)
        ButtonInventoryLedger.TabIndex = 7
        ButtonInventoryLedger.Text = "Inventory Ledger"
        ButtonInventoryLedger.UseVisualStyleBackColor = False
        ' 
        ' ButtonLogout
        ' 
        ButtonLogout.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        ButtonLogout.BackColor = Color.Azure
        ButtonLogout.Location = New Point(1015, 517)
        ButtonLogout.Name = "ButtonLogout"
        ButtonLogout.Size = New Size(126, 37)
        ButtonLogout.TabIndex = 8
        ButtonLogout.Text = "Logout"
        ButtonLogout.UseVisualStyleBackColor = False
        ' 
        ' Frm_Dashboard
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.PaleTurquoise
        ClientSize = New Size(1153, 566)
        Controls.Add(ButtonLogout)
        Controls.Add(ButtonInventoryLedger)
        Controls.Add(ButtonStockOutflow)
        Controls.Add(ButtonStockInflow)
        Controls.Add(ButtonManageProducts)
        Controls.Add(PanelTransactions)
        Controls.Add(PanelLowStocksAlert)
        Controls.Add(PanelTotalProducts)
        Controls.Add(Panel1)
        Name = "Frm_Dashboard"
        Text = "Form_Dashboard"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        PanelTotalProducts.ResumeLayout(False)
        PanelTotalProducts.PerformLayout()
        PanelLowStocksAlert.ResumeLayout(False)
        PanelLowStocksAlert.PerformLayout()
        PanelTransactions.ResumeLayout(False)
        PanelTransactions.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PanelTotalProducts As Panel
    Friend WithEvents PanelLowStocksAlert As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PanelTransactions As Panel

    Friend WithEvents ButtonManageProducts As Button
    Friend WithEvents ButtonStockInflow As Button
    Friend WithEvents ButtonStockOutflow As Button
    Friend WithEvents ButtonInventoryLedger As Button
    Friend WithEvents ButtonLogout As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents LabelTotalProducts As Label
    Friend WithEvents LabelLowStockAlert As Label
    Friend WithEvents LabelTransaction As Label
End Class
