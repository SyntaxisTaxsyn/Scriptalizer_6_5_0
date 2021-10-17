Imports System.Text
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports Quantum

<TestClass()> Public Class UnitTest1

    Public TestConfig As String

    <TestMethod()> Public Sub TestMethod1()
        Dim tobj As New Scriptalizer
        Dim tstring As String = "e e e e e e e e e e e e e e e e e e e e e e e e e e e e "
        BuildTestConfig()
        tstring = tobj.Scriptalize(tstring, TestConfig, ConfigTypes.ConfigData, 0)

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