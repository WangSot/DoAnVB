Imports System.Data.SqlClient

Public Class form1
    Dim ketnoi As s
    Dim vitrihientai As Integer = 0
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ketnoi = New SqlConnection("Data Source=NARUYUU\SQLEXPRESS;Initial Catalog=QLSV;Integrated Security=True;Trust Server Certificate=True")
        ketnoi.Open()
        Dim adapter As New sqldataadapter("select * from tblKhachHang", ketnoi)
        Dim dataset As New DataSet
        adapter.Fill(dataset, "tblKhachhang")
        DataDS.DataSource = dataset.Tables("tblKhachHang")
        vitrihientai = 0
        capnhatdatagrid()
    End Sub
    Private Sub load_dulieu()
        Dim dt As New DataTable
        Dim da As New SqlDataAdapter("select * from tblKhachHang", ketnoi)
        da.Fill(dt)
        DataDS.DataSource = dt
    End Sub
    Private Sub capnhatdatagrid()
        If DataDS.Rows.Count > 0 AndAlso vitrihientai >= 0 AndAlso vitrihientai < DataDS.Rows.Count Then
            DataDS.Rows(vitrihientai).Selected = True
            DataDS.CurrentCell = DataDS.Rows(vitrihientai).Cells(0)
        End If
    End Sub

    Private Sub BtThem_Click(sender As Object, e As EventArgs) Handles BtThem.Click
        If TxtMaKhach.Text.Trim() = "" Then
            MsgBox("Khoá chính không được để trống!", vbYes, "Chú ý!!!")
            TxtMaKhach.Focus()
            Exit Sub
        End If
        Dim sqlkiemtra As New SqlDataAdapter("select * from tblKhachHang where MaKH=@MaKH", ketnoi)
        sqlkiemtra.SelectCommand.Parameters.AddWithValue("@MaKH", TxtMaKhach.Text.Trim())
        Dim dbcheck As New DataTable
        sqlkiemtra.Fill(dbcheck)
        If dbcheck.Rows.Count > 0 Then
            MsgBox("Mã khách này đã có, vui lòng nhập lại!", vbYes, "Abort!!!")
            TxtMaKhach.Clear()
            TxtHoTen.Clear()
            TxtDiaChi.Clear()
            TxtDT.Clear()
            TxtMaKhach.Focus()
            Exit Sub
        End If
        Try
            If ketnoi.State = ConnectionState.Closed Then
                ketnoi.Open()
            End If
            Dim sqldangky As New SqlCommand("INSERT INTO tblKhachHang(MaKH, TenKH, DiaChi, SoDienThoai) VALUES (@MaKH,@TenKH,@DiaChi,@DienThoai)", ketnoi)
            sqldangky.Parameters.AddWithValue("@MaKH", TxtMaKhach.Text.Trim())
            sqldangky.Parameters.AddWithValue("@TenKH", TxtHoTen.Text.Trim())
            sqldangky.Parameters.AddWithValue("@DiaChi", TxtDiaChi.Text.Trim())
            sqldangky.Parameters.AddWithValue("@DienThoai", TxtDT.Text.Trim())
            sqldangky.ExecuteNonQuery()
            MsgBox("Thêm thành công!", vbYes, "Abort!!!")
            load_dulieu()
            TxtMaKhach.Clear()
            TxtHoTen.Clear()
            TxtDiaChi.Clear()
            TxtDT.Clear()
            TxtMaKhach.Focus()
        Catch ex As Exception
            MsgBox("Lỗi SQl: " & ex.Message, vbYes, "Lỗi!!!")
        Finally
            ketnoi.Close()
        End Try
    End Sub
End Class