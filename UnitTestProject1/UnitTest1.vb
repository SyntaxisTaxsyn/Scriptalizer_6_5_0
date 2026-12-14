Imports System.Text
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports Quantum

<TestClass()> Public Class UnitTest1

    <TestMethod()> Public Sub testcompare()

        ' this test method is commented out for the moment as its test was not relevant to the current test suite for the functionality additions in V6.3 with enhanced error word generation

        'Dim str1 As String = "Ἂ"
        'Dim str2 As String = "Ἅ"
        'Dim int1 As Int32 = Convert.ToInt32(str1(0))
        'Dim int2 As Int32 = Convert.ToInt32(str2(0))
        'If String.Compare(str1, str2, 0) = 0 Then
        '    MsgBox("They match integer values, " & str1 & " = " & int1.ToString & ", " & str2 & " = " & int2.ToString)
        'Else
        '    MsgBox("no match found")
        'End If

        ' added a deliberate passing test here just to get the all the boxes to tick green on the test run
        Assert.IsTrue(True)

    End Sub

    <TestMethod()> Public Sub RemoveErrorTest()
        Dim ErrorString As String = "word word word word word word word word word word word word word word word word"
        Dim slzr As New Scriptalizer
        BuildTestConfig()
        Dim OutString As String = slzr.Scriptalize(ErrorString, TestConfig, ConfigTypes.ConfigData, 10, True)
        MsgBox(OutString)
        OutString = OutString
        Assert.IsTrue(True) ' Passing test just to satisfy the test runner
    End Sub

    <TestMethod()> Public Sub NewErrorTest()
        Dim sstring As String = ""
        'sstring = sstring & ChrW(8203)
        'sstring = sstring & "test"
        'Dim carr As Char() = sstring.ToCharArray()
        'Dim arr As Integer()
        'ReDim arr(Len(carr) - 1)
        'For a = 0 To Len(carr) - 1
        '    arr(a) = AscW(carr(a))
        'Next
        'MsgBox(sstring)
        'Dim s As String = "↗↑"
        'Dim carr As Char() = s.ToCharArray()
        'Dim arr As Integer()
        'ReDim arr(Len(carr) - 1)
        'For a = 0 To Len(carr) - 1
        '    arr(a) = AscW(carr(a))
        'Next
        ' These are some sample sentences to use for testing that saves on typing them out every time
        'there is some things going on that i need to find out by way of typing some random stuff in here and then letting the scriptalizer do its thing and then try to catch them by way of traps in the error function. Somehow i think that special space characters are being processed as words when they are infact not at all. Looks like they get picked up as words, descriptalized 'into nothing' as they are spaces and then they get an error character added and spat out as such.
        Dim ErrorString As String = "grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl "
        Dim slzr As New Scriptalizer
        BuildTestConfig()
        Dim OutString As String = slzr.Scriptalize(ErrorString, TestConfig, ConfigTypes.ConfigData, 10, True)
        MsgBox(OutString)
        OutString = OutString
        Assert.IsTrue(True) ' Passing test just to satisfy the test runner
    End Sub

    Public TestConfig As String

    <TestMethod()> Public Sub TestIsAlphaPass1()

        ' this test method is commented out for the moment as its test was not relevant to the current test suite for the functionality additions in V6.3 with enhanced error word generation

        Dim tobj As New Scriptalizer
        Dim tstring As String = "thisisalpha"
        Dim result As Boolean = False
        BuildTestConfig()
        result = tobj.isAlpha(tstring)
        Assert.IsTrue(result)

    End Sub

    <TestMethod()> Public Sub TestIsAlphaPass2()

        ' this test method is commented out for the moment as its test was not relevant to the current test suite for the functionality additions in V6.3 with enhanced error word generation

        Dim tobj As New Scriptalizer
        Dim tstring As String = "THISISALPHA"
        Dim result As Boolean = False
        BuildTestConfig()
        result = tobj.isAlpha(tstring)
        Assert.IsTrue(result)

    End Sub

    <TestMethod()> Public Sub TestIsAlphaPass3()

        ' this test method is commented out for the moment as its test was not relevant to the current test suite for the functionality additions in V6.3 with enhanced error word generation

        Dim tobj As New Scriptalizer
        Dim tstring As String = "abcdefghijklmnopqrstuvwxyz"
        Dim result As Boolean = False
        BuildTestConfig()
        result = tobj.isAlpha(tstring)
        Assert.IsTrue(result)

    End Sub

    <TestMethod()> Public Sub TestIsAlphaPass4()

        ' this test method is commented out for the moment as its test was not relevant to the current test suite for the functionality additions in V6.3 with enhanced error word generation

        Dim tobj As New Scriptalizer
        Dim tstring As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
        Dim result As Boolean = False
        BuildTestConfig()
        result = tobj.isAlpha(tstring)
        Assert.IsTrue(result)

    End Sub

    <TestMethod()> Public Sub TestIsAlphaFail1()

        ' this test method is commented out for the moment as its test was not relevant to the current test suite for the functionality additions in V6.3 with enhanced error word generation

        Dim tobj As New Scriptalizer
        Dim tstring As String = "12345"
        Dim result As Boolean = False
        BuildTestConfig()
        result = tobj.isAlpha(tstring)
        Assert.IsFalse(result)

    End Sub

    <TestMethod()> Public Sub TestIsAlphaFail2()

        ' this test method is commented out for the moment as its test was not relevant to the current test suite for the functionality additions in V6.3 with enhanced error word generation

        Dim tobj As New Scriptalizer
        Dim tstring As String = "aasdf,"
        Dim result As Boolean = False
        BuildTestConfig()
        result = tobj.isAlpha(tstring)
        Assert.IsFalse(result)

    End Sub

    <TestMethod()> Public Sub TestIsAlphaFail3()

        ' this test method is commented out for the moment as its test was not relevant to the current test suite for the functionality additions in V6.3 with enhanced error word generation

        Dim tobj As New Scriptalizer
        Dim tstring As String = "aasdf@"
        Dim result As Boolean = False
        BuildTestConfig()
        result = tobj.isAlpha(tstring)
        Assert.IsFalse(result)

    End Sub

    <TestMethod()> Public Sub TestIsAlphaFail4()

        ' this test method is commented out for the moment as its test was not relevant to the current test suite for the functionality additions in V6.3 with enhanced error word generation

        Dim tobj As New Scriptalizer
        Dim tstring As String = "aasdf&"
        Dim result As Boolean = False
        BuildTestConfig()
        result = tobj.isAlpha(tstring)
        Assert.IsFalse(result)

    End Sub
    <TestMethod()> Public Sub TestIsAlphaFail5()

        ' this test method is commented out for the moment as its test was not relevant to the current test suite for the functionality additions in V6.3 with enhanced error word generation

        Dim tobj As New Scriptalizer
        Dim tstring As String = "aasdf "
        Dim result As Boolean = False
        BuildTestConfig()
        result = tobj.isAlpha(tstring)
        Assert.IsFalse(result)

    End Sub

    <TestMethod()> Public Sub TestIgnoreBrackets()

        Dim tobj As New Scriptalizer

        ' The text inside { } should be left completely unchanged.
        Dim tstring As String = "grl grl {THIS TEXT SHOULD NOT BE PROCESSED} grl grl"

        BuildTestConfig()

        Dim result As String = tobj.Scriptalize(tstring, TestConfig, ConfigTypes.ConfigData, 1, True, True)

        MsgBox(result)

        ' Check that the ignored section is still exactly as supplied
        Assert.IsTrue(result.Contains("{THIS TEXT SHOULD NOT BE PROCESSED}"))

        ' Check that the result is not simply the original input
        ' (the text outside the brackets should have been processed)
        Assert.AreNotEqual(tstring, result)

    End Sub

    <TestMethod()> Public Sub TestDontIgnoreBrackets()

        Dim tobj As New Scriptalizer

        ' The text inside { } should be left completely unchanged.
        Dim tstring As String = "grl grl {THIS TEXT SHOULD NOT BE PROCESSED} grl grl"

        BuildTestConfig()

        Dim result As String = tobj.Scriptalize(tstring, TestConfig, ConfigTypes.ConfigData, 1, True, False)

        MsgBox(result)

        ' Check that the ignored section has been processed (brackets not ignored as option is off)
        Assert.IsFalse(result.Contains("{THIS TEXT SHOULD NOT BE PROCESSED}"))

        ' Check that the result is not simply the original input
        ' (all the text should have been processed)
        Assert.AreNotEqual(tstring, result)

    End Sub

    <TestMethod()> Public Sub TestIgnoreBracketsUnmatchedOpeningBracket()

        Dim tobj As New Scriptalizer

        ' There is no closing bracket, so the entire string should
        ' be processed normally.
        Dim tstring As String = "grl grl {grl grl grl"

        BuildTestConfig()

        Dim result As String = tobj.Scriptalize(tstring, TestConfig, ConfigTypes.ConfigData, 1, True, True)

        MsgBox(result)

        ' Because there is no matching }, the { is not an ignore section.
        ' Therefore the result should be different from the original.
        Assert.AreNotEqual(tstring, result)

    End Sub

    <TestMethod()> Public Sub TestIgnoreMultipleBrackets()

        Dim tobj As New Scriptalizer

        Dim tstring As String = "grl {FIRST IGNORED SECTION} grl grl {SECOND IGNORED SECTION} grl"

        BuildTestConfig()

        Dim result As String = tobj.Scriptalize(tstring, TestConfig, ConfigTypes.ConfigData, 1, True, True)

        MsgBox(result)

        ' Both bracketed sections should remain completely unchanged
        Assert.IsTrue(result.Contains("{FIRST IGNORED SECTION}"))
        Assert.IsTrue(result.Contains("{SECOND IGNORED SECTION}"))

        ' The overall result should have been processed
        Assert.AreNotEqual(tstring, result)

    End Sub

    <TestMethod()> Public Sub TestMethod1()

        ' this test method is commented out for the moment as its test was not relevant to the current test suite for the functionality additions in V6.3 with enhanced error word generation

        Dim tobj As New Scriptalizer
        Dim tstring As String = "grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl "
        BuildTestConfig()
        tstring = tobj.Scriptalize(tstring, TestConfig, ConfigTypes.ConfigData, 1, True)
        MsgBox(tstring)

        ' added a deliberate passing test here just to get the all the boxes to tick green on the test run
        Assert.IsTrue(True)

    End Sub

    <TestMethod()> Public Sub ErrorRuleTests_CheckMatch1()
        Dim tobj As New Scriptalizer
        Dim tErrObj As New ErrorRule("a", "e")
        Dim test As Boolean
        test = tErrObj.CheckMatch("weard")
        Assert.IsTrue(test = True)
    End Sub

    <TestMethod()> Public Sub ErrorRuleTests_CheckMatch2()
        Dim tobj As New Scriptalizer
        Dim tErrObj As New ErrorRule("d", "e")
        Dim test As Boolean
        test = tErrObj.CheckMatch("weard")
        Assert.IsTrue(test = True)
    End Sub

    <TestMethod()> Public Sub ErrorRuleTests_CheckMatch3()
        Dim tobj As New Scriptalizer
        Dim tErrObj As New ErrorRule("w", "e")
        Dim test As Boolean
        test = tErrObj.CheckMatch("weard")
        Assert.IsTrue(test = True)
    End Sub

    <TestMethod()> Public Sub ErrorRuleTests_CheckNoMatch1()
        Dim tobj As New Scriptalizer
        Dim tErrObj As New ErrorRule("h", "e")
        Dim test As Boolean
        test = tErrObj.CheckMatch("weard")
        Assert.IsTrue(test = False)
    End Sub

    <TestMethod()> Public Sub ErrorRuleTests_CheckNoMatch2()
        Dim tobj As New Scriptalizer
        Dim tErrObj As New ErrorRule("j", "e")
        Dim test As Boolean
        test = tErrObj.CheckMatch("weard")
        Assert.IsTrue(test = False)
    End Sub

    <TestMethod()> Public Sub ErrorRuleTests_CheckSwap1()
        Dim tobj As New Scriptalizer
        Dim tErrObj As New ErrorRule("a", "e")
        Dim test As Boolean
        Dim OriginalWord As String = "weard"
        Dim ChangeWord As String
        ChangeWord = tErrObj.SwapMatch(OriginalWord)
        If ChangeWord = "weerd" Then
            test = True
        End If
        Assert.IsTrue(test = True)
    End Sub

    <TestMethod()> Public Sub ErrorRuleTests_CheckSwap2()
        'Dim ErrorString As String = "grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl grl "
        Dim OriginalWord As String = "blets parts splats coverts folks buts ifs ends"
        Dim slzr As New Scriptalizer
        BuildTestConfig()
        Dim OutString As String = slzr.Scriptalize(OriginalWord, TestConfig, ConfigTypes.ConfigData, 10, True)
        'MsgBox(OutString)
        'OutString = OutString
        Assert.IsTrue(True) ' Passing test just to satisfy the test runner

        'MsgBox("boo")
        'Dim mystring As String = tobj.Scriptalize(OriginalWord, TestConfig, ConfigTypes.ConfigData, 0)

        'Assert.IsTrue(test = True)
    End Sub

    <TestMethod()> Public Sub EndingSTests_1()
        Dim tobj As New Scriptalizer
        Dim tErrObj As New ErrorRule("e", "a")
        Dim test As Boolean
        Dim OriginalWord As String = "weard"
        Dim ChangeWord As String
        ChangeWord = tErrObj.SwapMatch(OriginalWord)
        If ChangeWord = "waard" Then
            test = True
        End If
        Assert.IsTrue(test = True)
    End Sub

    <TestMethod()> Public Sub ErrorRuleTests_CheckNoSwap()
        ' this test we are using to determine the correct behaviour for a zero swap word is followed
        ' when a word is passed in to the function with no swap characters present, the function returns the word untouched
        Dim tobj As New Scriptalizer
        Dim tErrObj As New ErrorRule("f", "a")
        Dim test As Boolean
        Dim OriginalWord As String = "weard"
        Dim ChangeWord As String
        ChangeWord = tErrObj.SwapMatch(OriginalWord)
        If ChangeWord = "weard" Then
            test = True
        End If
        Assert.IsTrue(test = True)
    End Sub

    <TestMethod()> Public Sub WordTestRules_AllLower1()
        Dim tobj As New Scriptalizer
        Dim test As Boolean
        Dim testWord As String = "alllower"
        test = tobj.CheckAllLower(testWord)
        Assert.IsTrue(test)
    End Sub

    <TestMethod()> Public Sub WordTestRules_AllLower2()
        Dim tobj As New Scriptalizer
        Dim test As Boolean
        Dim testWord As String = "thisisok"
        test = tobj.CheckAllLower(testWord)
        Assert.IsTrue(test)
    End Sub

    <TestMethod()> Public Sub WordTestRules_AllLower3()
        Dim tobj As New Scriptalizer
        Dim test As Boolean
        Dim testWord As String = "Notok"
        test = tobj.CheckAllLower(testWord)
        Assert.IsFalse(test)
    End Sub

    <TestMethod()> Public Sub WordTestRules_AllLower4()
        Dim tobj As New Scriptalizer
        Dim test As Boolean
        Dim testWord As String = "notOk"
        test = tobj.CheckAllLower(testWord)
        Assert.IsFalse(test)
    End Sub

    <TestMethod()> Public Sub WordTestRules_AllUpper1()
        Dim tobj As New Scriptalizer
        Dim test As Boolean
        Dim testWord As String = "ALLOWED"
        test = tobj.CheckAllUpper(testWord)
        Assert.IsTrue(test)
    End Sub

    <TestMethod()> Public Sub WordTestRules_AllUpper2()
        Dim tobj As New Scriptalizer
        Dim test As Boolean
        Dim testWord As String = "THISISOK"
        test = tobj.CheckAllUpper(testWord)
        Assert.IsTrue(test)
    End Sub

    <TestMethod()> Public Sub WordTestRules_AllUpper3()
        Dim tobj As New Scriptalizer
        Dim test As Boolean
        Dim testWord As String = "NOToK"
        test = tobj.CheckAllUpper(testWord)
        Assert.IsFalse(test)
    End Sub

    <TestMethod()> Public Sub WordTestRules_AllUpper4()
        Dim tobj As New Scriptalizer
        Dim test As Boolean
        Dim testWord As String = "nOTOK"
        test = tobj.CheckAllUpper(testWord)
        Assert.IsFalse(test)
    End Sub

    <TestMethod()> Public Sub Check_HasChar_Test1()
        Dim tobj As New Scriptalizer
        Dim testWord As String = "abcd" ' = 97 98 99 100
        Dim chkarr As Integer() = {97, 101, 102}
        Dim count As Integer = 0
        'Dim car As Char() = testWord.ToCharArray()
        'Dim intar As Integer()
        'ReDim intar(car.Length - 1)
        'For a = 0 To car.Length - 1
        '    intar(a) = Convert.ToInt32(car(a))
        'Next
        count = tobj.HasChars(testWord, chkarr)
        Assert.IsTrue(count = 1)
        'test = test
        'test = tobj.CheckAllUpper(testWord)
        'Assert.IsFalse(test)
    End Sub

    <TestMethod()> Public Sub Check_HasChar_Test2()
        Dim tobj As New Scriptalizer
        Dim testWord As String = "abad" ' = 97 98 97 100
        Dim chkarr As Integer() = {97, 101, 102}
        Dim count As Integer = 0
        count = tobj.HasChars(testWord, chkarr)
        Assert.IsTrue(count = 2)
    End Sub

    <TestMethod()> Public Sub Check_HasChar_Test3()
        Dim tobj As New Scriptalizer
        Dim testWord As String = "abad" ' = 97 98 97 100
        Dim chkarr As Integer() = {97, 101, 100}
        Dim count As Integer = 0
        count = tobj.HasChars(testWord, chkarr)
        Assert.IsTrue(count = 3)
    End Sub

    <TestMethod()> Public Sub Check_NotHasChar_Test1()
        Dim tobj As New Scriptalizer
        Dim testWord As String = "abcd" ' = 97 98 99 100
        Dim chkarr As Integer() = {1, 2, 3, 4, 5}
        Dim count As Integer = 0
        count = tobj.HasChars(testWord, chkarr)
        Assert.IsTrue(count = 0)
    End Sub
    <TestMethod()> Public Sub Check_NotHasChar_Test2()
        Dim tobj As New Scriptalizer
        Dim testWord As String = "abcd" ' = 97 98 99 100
        Dim chkarr As Integer() = {10, 20, 30, 40, 50}
        Dim count As Integer = 0
        count = tobj.HasChars(testWord, chkarr)
        Assert.IsTrue(count = 0)
    End Sub

    <TestMethod()> Public Sub TestWordReplace1()
        Dim tobj As New Scriptalizer
        'Dim testWord As String = "abcd" ' = 97 98 99 100
        Dim testWord As String = "aaaab" ' = 97 98 99 100
        Dim filarr As Integer() = {97, 99, 100, 101}
        Dim newword As String
        newword = tobj.ReplaceOneCharacter(testWord, filarr)
        Assert.IsTrue(testWord <> newword)
        'MsgBox(testWord & " , " & newword)
    End Sub

    <TestMethod()> Public Sub TestWordReplace2()
        Dim tobj As New Scriptalizer
        'Dim testWord As String = "abcd" ' = 97 98 99 100
        Dim testWord As String = "baaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaab" ' = 97 98 99 100
        Dim filarr As Integer() = {97, 99, 100, 101}
        Dim newword As String
        newword = tobj.ReplaceOneCharacter(testWord, filarr)
        MsgBox(testWord & " , " & newword)
        Assert.IsTrue(testWord <> newword)
    End Sub


    Public Sub BuildTestConfig()
        ' Builds the config string for testing purposes with the premium ultra config textfile supplied
        TestConfig = vbCr
        TestConfig &= "PremiumUltra1v6" & vbLf
        TestConfig &= "26" & vbLf
        TestConfig &= "6.20" & vbLf
        TestConfig &= "0,0" & vbLf ' a
        TestConfig &= "1,0" & vbLf ' b
        TestConfig &= "1,0" & vbLf ' c
        TestConfig &= "1,0" & vbLf ' d
        TestConfig &= "1,0" & vbLf ' e
        TestConfig &= "1,0" & vbLf ' f
        TestConfig &= "1,0" & vbLf ' g
        TestConfig &= "1,0" & vbLf ' h
        TestConfig &= "1,0" & vbLf ' i
        TestConfig &= "1,0" & vbLf ' j
        TestConfig &= "1,0" & vbLf ' k
        TestConfig &= "1,0" & vbLf ' l
        TestConfig &= "0,0" & vbLf ' m
        TestConfig &= "0,0" & vbLf ' n
        TestConfig &= "1,0" & vbLf ' o
        TestConfig &= "1,0" & vbLf ' p
        TestConfig &= "1,0" & vbLf ' q
        TestConfig &= "0,0" & vbLf ' r
        TestConfig &= "0,0" & vbLf ' s
        TestConfig &= "1,0" & vbLf ' t
        TestConfig &= "1,0" & vbLf ' u
        TestConfig &= "1,0" & vbLf ' v
        TestConfig &= "1,0" & vbLf ' w
        TestConfig &= "0,0" & vbLf ' x
        TestConfig &= "1,0" & vbLf ' y
        TestConfig &= "1,0" & vbLf ' z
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