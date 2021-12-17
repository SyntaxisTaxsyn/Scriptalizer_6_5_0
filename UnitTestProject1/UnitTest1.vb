Imports System.Text
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports Quantum

<TestClass()> Public Class UnitTest1

    <TestMethod()> Public Sub testcompare()

        Dim str1 As String = "Ἂ"
        Dim str2 As String = "Ἅ"
        Dim int1 As Int32 = Convert.ToInt32(str1(0))
        Dim int2 As Int32 = Convert.ToInt32(str2(0))
        If String.Compare(str1, str2, 0) = 0 Then
            MsgBox("They match integer values, " & str1 & " = " & int1.ToString & ", " & str2 & " = " & int2.ToString)
        Else
            MsgBox("no match found")
        End If

    End Sub

    Public TestConfig As String

    <TestMethod()> Public Sub TestMethod1()
        Dim tobj As New Scriptalizer
        Dim tstring As String = "PO,PO,PO,PO PO PO PO PO PO PO PO PO "
        BuildTestConfig()
        tstring = tobj.Scriptalize(tstring, TestConfig, ConfigTypes.ConfigData, 10, True)
        MsgBox(tstring)

    End Sub

    Public Sub BuildTestConfig()
        ' Builds the config string for testing purposes with the premium ultra config textfile supplied
        TestConfig = vbCr
        TestConfig &= "PremiumUltra1v6" & vbLf
        TestConfig &= "26" & vbLf
        TestConfig &= "6.20" & vbLf
        TestConfig &= "0,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "0,0" & vbLf
        TestConfig &= "0,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "0,0" & vbLf
        TestConfig &= "0,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "0,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "1,0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0" & vbLf
        TestConfig &= "0"
    End Sub

End Class