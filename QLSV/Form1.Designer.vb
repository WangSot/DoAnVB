<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        DataDS = New DataGridView()
        BtThem = New Button()
        BtTimKiem = New Button()
        BtXoa = New Button()
        BtThoat = New Button()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        TextBox1 = New TextBox()
        TextBox2 = New TextBox()
        TextBox3 = New TextBox()
        TextBox4 = New TextBox()
        CType(DataDS, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataDS
        ' 
        DataDS.BackgroundColor = SystemColors.Control
        DataDS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataDS.GridColor = SystemColors.Control
        DataDS.Location = New Point(12, 2)
        DataDS.Name = "DataDS"
        DataDS.Size = New Size(776, 249)
        DataDS.TabIndex = 0
        ' 
        ' BtThem
        ' 
        BtThem.Location = New Point(72, 282)
        BtThem.Name = "BtThem"
        BtThem.Size = New Size(75, 23)
        BtThem.TabIndex = 1
        BtThem.Text = "Thêm"
        BtThem.UseVisualStyleBackColor = True
        ' 
        ' BtTimKiem
        ' 
        BtTimKiem.Location = New Point(236, 282)
        BtTimKiem.Name = "BtTimKiem"
        BtTimKiem.Size = New Size(75, 23)
        BtTimKiem.TabIndex = 2
        BtTimKiem.Text = "Tìm Kiếm"
        BtTimKiem.UseVisualStyleBackColor = True
        ' 
        ' BtXoa
        ' 
        BtXoa.Location = New Point(412, 282)
        BtXoa.Name = "BtXoa"
        BtXoa.Size = New Size(75, 23)
        BtXoa.TabIndex = 3
        BtXoa.Text = "Xóa"
        BtXoa.UseVisualStyleBackColor = True
        ' 
        ' BtThoat
        ' 
        BtThoat.ForeColor = Color.Red
        BtThoat.Location = New Point(580, 282)
        BtThoat.Name = "BtThoat"
        BtThoat.Size = New Size(75, 23)
        BtThoat.TabIndex = 4
        BtThoat.Text = "Thoát"
        BtThoat.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(67, 344)
        Label2.Name = "Label2"
        Label2.Size = New Size(79, 15)
        Label2.TabIndex = 6
        Label2.Text = "Mã Khách Hàng:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(67, 390)
        Label3.Name = "Label3"
        Label3.Size = New Size(80, 15)
        Label3.TabIndex = 7
        Label3.Text = "Tên Khách Hàng:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(421, 344)
        Label4.Name = "Label4"
        Label4.Size = New Size(66, 15)
        Label4.TabIndex = 8
        Label4.Text = "Địa Chỉ:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(421, 390)
        Label5.Name = "Label5"
        Label5.Size = New Size(60, 15)
        Label5.TabIndex = 9
        Label5.Text = "Số điện thoại:"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(155, 341)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(240, 23)
        TextBox1.TabIndex = 10
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(155, 382)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(240, 23)
        TextBox2.TabIndex = 11
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(493, 382)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(240, 23)
        TextBox3.TabIndex = 13
        ' 
        ' TextBox4
        ' 
        TextBox4.Location = New Point(493, 341)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(240, 23)
        TextBox4.TabIndex = 12
        ' 
        ' form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(TextBox3)
        Controls.Add(TextBox4)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(BtThoat)
        Controls.Add(BtXoa)
        Controls.Add(BtTimKiem)
        Controls.Add(BtThem)
        Controls.Add(DataDS)
        Name = "form1"
        Text = "Form1"
        CType(DataDS, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataDS As DataGridView
    Friend WithEvents BtThem As Button
    Friend WithEvents BtTimKiem As Button
    Friend WithEvents BtXoa As Button
    Friend WithEvents BtThoat As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox4 As TextBox

End Class
