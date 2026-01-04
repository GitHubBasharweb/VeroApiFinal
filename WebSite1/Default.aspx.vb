
Partial Class _Default
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Request.QueryString("type") = "MobileApp" And Request.QueryString("data") <> "" Then

            Dim data As String = Request.QueryString("data").ToString().Replace("٠", "0").Replace("١", "1").Replace("٢", "2").Replace("٣", "3").Replace("٤", "4").Replace("٥", "5").Replace("٦", "6").Replace("٧", "7").Replace("٨", "8").Replace("٩", "9")
            Dim DataArr As String() = data.Split("@")


        ElseIf Request.QueryString("type") = "MobileAppSales" And Request.QueryString("data") <> "" Then


        ElseIf Request.QueryString("type") = "MobileAppEdit" And Request.QueryString("data") <> "" Then


        ElseIf Request.QueryString("type") = "MobileAppSalesEdit" And Request.QueryString("data") <> "" Then


        ElseIf Request.QueryString("type") = "MobileAppProjects" And Request.QueryString("data") <> "" Then



        End If
    End Sub
End Class
