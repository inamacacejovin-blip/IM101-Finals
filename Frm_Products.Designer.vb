
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class Frm_Products
        Inherits System.Windows.Forms.Form

        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then
                    components.Dispose()
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        DataGridView1 = New DataGridView()
        LabelProductName = New Label()
        LabelCategory = New Label()
        LabelVariant = New Label()
        LabelSaleType = New Label()
        Label = New Label()
        LabelPrice = New Label()
        LabelIsActive = New Label()
        TextBoxProductName = New TextBox()
        TextBoxCategory = New TextBox()
        TextBoxVariant = New TextBox()
        TextBoxSaleType = New TextBox()
        TextBoxLabel = New TextBox()
        TextBoxPrice = New TextBox()
        TextBoxSearch = New TextBox()
        CheckBoxIsActive = New CheckBox()
        ButtonNew = New Button()
        ButtonUpdate = New Button()
        ButtonDelete = New Button()
        ButtonClear = New Button()
        LabelSearch = New Label()
        ButtonSearch = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(12, 101)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(801, 444)
        DataGridView1.TabIndex = 0
        ' 
        ' LabelProductName
        ' 
        LabelProductName.AutoSize = True
        LabelProductName.Location = New Point(850, 101)
        LabelProductName.Name = "LabelProductName"
        LabelProductName.Size = New Size(104, 20)
        LabelProductName.TabIndex = 1
        LabelProductName.Text = "Product Name"
        ' 
        ' LabelCategory
        ' 
        LabelCategory.AutoSize = True
        LabelCategory.Location = New Point(850, 145)
        LabelCategory.Name = "LabelCategory"
        LabelCategory.Size = New Size(69, 20)
        LabelCategory.TabIndex = 2
        LabelCategory.Text = "Category"
        ' 
        ' LabelVariant
        ' 
        LabelVariant.AutoSize = True
        LabelVariant.Location = New Point(850, 190)
        LabelVariant.Name = "LabelVariant"
        LabelVariant.Size = New Size(55, 20)
        LabelVariant.TabIndex = 3
        LabelVariant.Text = "Variant"
        ' 
        ' LabelSaleType
        ' 
        LabelSaleType.AutoSize = True
        LabelSaleType.Location = New Point(850, 243)
        LabelSaleType.Name = "LabelSaleType"
        LabelSaleType.Size = New Size(72, 20)
        LabelSaleType.TabIndex = 4
        LabelSaleType.Text = "Sale Type"
        ' 
        ' Label
        ' 
        Label.AutoSize = True
        Label.Location = New Point(850, 290)
        Label.Name = "Label"
        Label.Size = New Size(45, 20)
        Label.TabIndex = 5
        Label.Text = "Label"
        ' 
        ' LabelPrice
        ' 
        LabelPrice.AutoSize = True
        LabelPrice.Location = New Point(850, 334)
        LabelPrice.Name = "LabelPrice"
        LabelPrice.Size = New Size(41, 20)
        LabelPrice.TabIndex = 6
        LabelPrice.Text = "Price"
        ' 
        ' LabelIsActive
        ' 
        LabelIsActive.AutoSize = True
        LabelIsActive.Location = New Point(850, 375)
        LabelIsActive.Name = "LabelIsActive"
        LabelIsActive.Size = New Size(62, 20)
        LabelIsActive.TabIndex = 7
        LabelIsActive.Text = "Is active"
        ' 
        ' TextBoxProductName
        ' 
        TextBoxProductName.Location = New Point(960, 94)
        TextBoxProductName.Name = "TextBoxProductName"
        TextBoxProductName.Size = New Size(181, 27)
        TextBoxProductName.TabIndex = 8
        ' 
        ' TextBoxCategory
        ' 
        TextBoxCategory.Location = New Point(960, 138)
        TextBoxCategory.Name = "TextBoxCategory"
        TextBoxCategory.Size = New Size(181, 27)
        TextBoxCategory.TabIndex = 9
        ' 
        ' TextBoxVariant
        ' 
        TextBoxVariant.Location = New Point(960, 183)
        TextBoxVariant.Name = "TextBoxVariant"
        TextBoxVariant.Size = New Size(181, 27)
        TextBoxVariant.TabIndex = 10
        ' 
        ' TextBoxSaleType
        ' 
        TextBoxSaleType.Location = New Point(960, 236)
        TextBoxSaleType.Name = "TextBoxSaleType"
        TextBoxSaleType.Size = New Size(181, 27)
        TextBoxSaleType.TabIndex = 11
        ' 
        ' TextBoxLabel
        ' 
        TextBoxLabel.Location = New Point(960, 283)
        TextBoxLabel.Name = "TextBoxLabel"
        TextBoxLabel.Size = New Size(181, 27)
        TextBoxLabel.TabIndex = 12
        ' 
        ' TextBoxPrice
        ' 
        TextBoxPrice.Location = New Point(960, 327)
        TextBoxPrice.Name = "TextBoxPrice"
        TextBoxPrice.Size = New Size(181, 27)
        TextBoxPrice.TabIndex = 13
        ' 
        ' TextBoxSearch
        ' 
        TextBoxSearch.Location = New Point(576, 68)
        TextBoxSearch.Name = "TextBoxSearch"
        TextBoxSearch.Size = New Size(237, 27)
        TextBoxSearch.TabIndex = 15
        ' 
        ' CheckBoxIsActive
        ' 
        CheckBoxIsActive.AutoSize = True
        CheckBoxIsActive.Location = New Point(960, 375)
        CheckBoxIsActive.Name = "CheckBoxIsActive"
        CheckBoxIsActive.Size = New Size(72, 24)
        CheckBoxIsActive.TabIndex = 16
        CheckBoxIsActive.Text = "Active"
        ' 
        ' ButtonNew
        ' 
        ButtonNew.Location = New Point(850, 455)
        ButtonNew.Name = "ButtonNew"
        ButtonNew.Size = New Size(117, 38)
        ButtonNew.TabIndex = 17
        ButtonNew.Text = "New"
        ' 
        ' ButtonUpdate
        ' 
        ButtonUpdate.Location = New Point(994, 455)
        ButtonUpdate.Name = "ButtonUpdate"
        ButtonUpdate.Size = New Size(117, 38)
        ButtonUpdate.TabIndex = 18
        ButtonUpdate.Text = "Update"
        ' 
        ' ButtonDelete
        ' 
        ButtonDelete.Location = New Point(850, 505)
        ButtonDelete.Name = "ButtonDelete"
        ButtonDelete.Size = New Size(117, 38)
        ButtonDelete.TabIndex = 19
        ButtonDelete.Text = "Delete"
        ' 
        ' ButtonClear
        ' 
        ButtonClear.Location = New Point(994, 505)
        ButtonClear.Name = "ButtonClear"
        ButtonClear.Size = New Size(117, 38)
        ButtonClear.TabIndex = 20
        ButtonClear.Text = "Clear"
        ' 
        ' LabelSearch
        ' 
        LabelSearch.AutoSize = True
        LabelSearch.BackColor = SystemColors.ControlLightLight
        LabelSearch.Location = New Point(585, 71)
        LabelSearch.Name = "LabelSearch"
        LabelSearch.Size = New Size(30, 20)
        LabelSearch.TabIndex = 21
        LabelSearch.Text = "🔍︎"
        ' 
        ' ButtonSearch
        ' 
        ButtonSearch.Location = New Point(476, 68)
        ButtonSearch.Name = "ButtonSearch"
        ButtonSearch.Size = New Size(94, 29)
        ButtonSearch.TabIndex = 22
        ButtonSearch.Text = "Search"
        ButtonSearch.UseVisualStyleBackColor = True
        ' 
        ' Frm_Products
        ' 
        ClientSize = New Size(1153, 566)
        Controls.Add(ButtonSearch)
        Controls.Add(LabelSearch)
        Controls.Add(DataGridView1)
        Controls.Add(LabelProductName)
        Controls.Add(LabelCategory)
        Controls.Add(LabelVariant)
        Controls.Add(LabelSaleType)
        Controls.Add(Label)
        Controls.Add(LabelPrice)
        Controls.Add(LabelIsActive)
        Controls.Add(TextBoxProductName)
        Controls.Add(TextBoxCategory)
        Controls.Add(TextBoxVariant)
        Controls.Add(TextBoxSaleType)
        Controls.Add(TextBoxLabel)
        Controls.Add(TextBoxPrice)
        Controls.Add(TextBoxSearch)
        Controls.Add(CheckBoxIsActive)
        Controls.Add(ButtonNew)
        Controls.Add(ButtonUpdate)
        Controls.Add(ButtonDelete)
        Controls.Add(ButtonClear)
        Name = "Frm_Products"
        Text = "Products Management"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents DataGridView1 As DataGridView

    Friend WithEvents LabelProductName As Label
    Friend WithEvents LabelCategory As Label
    Friend WithEvents LabelVariant As Label
    Friend WithEvents LabelSaleType As Label
    Friend WithEvents Label As Label
    Friend WithEvents LabelPrice As Label
    Friend WithEvents LabelIsActive As Label

    Friend WithEvents TextBoxProductName As TextBox
    Friend WithEvents TextBoxCategory As TextBox
    Friend WithEvents TextBoxVariant As TextBox
    Friend WithEvents TextBoxSaleType As TextBox
    Friend WithEvents TextBoxLabel As TextBox
    Friend WithEvents TextBoxPrice As TextBox
    Friend WithEvents TextBoxSearch As TextBox

    Friend WithEvents CheckBoxIsActive As CheckBox

    Friend WithEvents ButtonNew As Button
    Friend WithEvents ButtonUpdate As Button
    Friend WithEvents ButtonDelete As Button
    Friend WithEvents ButtonClear As Button
    Friend WithEvents LabelSearch As Label
    Friend WithEvents ButtonSearch As Button

End Class

