Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Net
Imports System.Net.Security
Imports System.Net.SecurityProtocolType
Imports System.Security.Cryptography
Imports System.Security.Cryptography.X509Certificates
Imports System.Web.Hosting.HostingEnvironment

#Const DebugVersion = False   '' Set to true to allow rule selection via input string (including generating character lists in output)
#Const StringBuilder = False  '' Set to true and recompile to use stringbuilder rather than string concatenation. Tests suggest there's very little to choose performance-wise

Public Enum ConfigTypes
    ExternalFile
    ConfigData
End Enum

Public Module StartupCheck   '' Static module used to check if this is the "Master" DLL on Scriptalizer server, or a licensed DLL on a customer's own server
    Public CheckedOK As Boolean? = True ' <<<<<<<<<<<<< Dont leave this like this for deployment you tit!!!!!!!!!!!!!!!
    Public LocalKey As String = String.Empty
    Private LogLock As New Object()
    Public retstring As String = ""

    Public Sub Startcheck()
        If LocalKey = String.Empty Then  '' Will only be true on first call after loading DLL into memory
            LocalKey = (File.ReadAllText(MapPath("\App_Data\Licenses.txt")) & Space(36)).Substring(0, 36).ToUpper() '' get the FIRST API Key in the licenses file
            'retstring = retstring & "-" & LocalKey
        End If

        If HashCompute(LocalKey, 5665810) = vbTab & "6??#V^F????" & vbCr & "w?cj?q?" Then  '' 5665810 is a magic number; means nothing but DO NOT CHANGE!
            CheckedOK = True       '' All OK, first key in license file is known as master key so we're running the "master" DLL.
            Exit Sub
        End If

        Dim Localsalt As String = String.Empty
        Dim NumSalt As Int32 = 0
        Randomize(Now.Ticks)
        Dim Random_Number As Random = New Random()
        For i As Integer = 0 To 6   '' Generate a 7-character string + 7-digit number to use as a salt
            Dim r As Integer = Random_Number.Next(0, 36)
            Localsalt &= "09FHUJBCNTLW26KAS8VX3ZQM4DYGPOI175ER".Substring(r, 1)
            NumSalt = (NumSalt * 10) + r
            System.Diagnostics.Debug.Print(r.ToString() & " " & NumSalt & " " & Localsalt)
        Next
        Dim localhash As String = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(HashCompute(LocalKey, NumSalt))) '' Generate a hash using our API key + randomised salt
        LogMessage("Numsalt=" & NumSalt.ToString() & " localsalt=" & Localsalt)
        Dim remotehash As String = SendCall(LocalKey & Localsalt)    '' Send our API key + randomised salt to the master server
        CheckedOK = remotehash = localhash  '' If our own hash matches the master's version, all is good - we're licensed :-)
        retstring = remotehash & "-" & localhash
    End Sub

    Private Function SendCall(param As String) As String
        '' Call the master DLL to get it's version of the hash of our API + Salt
        Dim sResponse As String = String.Empty
        Try
            ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol Or Ssl3 Or Tls12
            ServicePointManager.ServerCertificateValidationCallback = New RemoteCertificateValidationCallback(AddressOf ValidateRemoteCertificate)
            Dim req As HttpWebRequest = DirectCast(WebRequest.Create("https://scriptalizer.co.uk/LicenseCheck.aspx?x=" & param), HttpWebRequest)
            req.Method = "GET"
            req.Timeout = 10000
            req.ContentType = "text/plain; charset=utf-8"
            req.ContentLength = 0
            Dim rsp As HttpWebResponse = DirectCast(req.GetResponse(), HttpWebResponse)
            Dim sr As New StreamReader(rsp.GetResponseStream())
            sResponse = sr.ReadToEnd()
            sr.Close()
        Catch ex As Exception
            If TypeOf ex Is WebException Then
                Try
                    Dim rsp As HttpWebResponse = CType(ex, WebException).Response
                    If rsp IsNot Nothing Then
                        Dim str As New IO.StreamReader(rsp.GetResponseStream())
                        sResponse = str.ReadToEnd()
                        str.Close()
                    End If
                Finally
                End Try
            End If
            sResponse = "!" & ex.Message
        End Try

        Return sResponse
    End Function

    Private Function ValidateRemoteCertificate(ByVal sender As Object, ByVal certificate As X509Certificate, ByVal chain As X509Chain, ByVal policyErrors As SslPolicyErrors) As Boolean
        Return policyErrors = SslPolicyErrors.None  '' return false if there are any security policy errors, as that may indicate a hacking attempt
    End Function

    Private Function HashCompute(sPassword As String, nSalt As Int32) As String
        '' utility function to generate a SHA1x hash from our API key and one-time salt
        Dim encoder As New ASCIIEncoding()
        Dim _secrets As [Byte]() = encoder.GetBytes(sPassword)

        Dim _salts As [Byte]() = New [Byte](3) {}
        If nSalt < 0 Then
            nSalt = 0 - nSalt
        End If

        _salts(0) = 0
        _salts(1) = CType((nSalt >> 16) Mod 255, [Byte])
        _salts(2) = CType((nSalt >> 8) Mod 255, [Byte])
        _salts(3) = CType((nSalt) Mod 255, [Byte])

        Dim toHash As [Byte]() = New [Byte](_secrets.Length + (_salts.Length - 1)) {}
        Array.Copy(_secrets, 0, toHash, 0, _secrets.Length)
        Array.Copy(_salts, 0, toHash, _secrets.Length, _salts.Length)
        Dim sha1x As SHA1
        sha1x = SHA1.Create()
        Dim computedHash As [Byte]() = sha1x.ComputeHash(toHash)
        LogMessage("Hashing" & sPassword & ":" & nSalt.ToString() & " =  " & encoder.GetString(computedHash))
        Return encoder.GetString(computedHash)
    End Function

    Private Sub LogMessage(msg As String)
        '' utility to write to our logfile. A new file is created for each day.
        Dim fn As String = System.Web.Hosting.HostingEnvironment.MapPath("/app_data/logs/") & String.Format("{0:yyyyMMdd}", DateTime.Today) & ".log"
        SyncLock LogLock  '' ensure single-threaded write access to logfile
            Using sw As New StreamWriter(fn, True)
                sw.WriteLine(msg)
                sw.Flush()
                sw.Close()
            End Using
        End SyncLock
    End Sub
End Module

'' ****************************************************************************************************************************
'' ****************************************************************************************************************************
'' IMPORTANT ''  Don't forget to include a SIGNED version for redistribution, and an UNSIGNED version for the live website  ***
'' *** ^^^^^^^^^^^^         IGNORE ABOVE INSTRUCION; DLL is no longer distributed in that way :-)         ^^^^^^^^^^^^^^^^^ ***
'' ****************************************************************************************************************************
'' ****************************************************************************************************************************

'' Version History
'' DLL_Version 6.5.3 - Added an ignore brackets function to the scriptalizer dll call for a feature added on the website
Public Class Scriptalizer
    Implements IDisposable
    Private fontName As String = "unknown"
    Private fontVersion As Decimal = 0.0
    Private CrossoutFrequency As Integer = 0
    Private ReadOnly CrossoutChars As Integer() = {8244, 8354, 8357, 8352, 8353}  '' 1- to 5- character strikethroughs
    Private ReadOnly AnchorChars As Integer() = {9617, 9618, 9619}   '' Define additional anchor strokes here in future with no other code changes
    Private ReadOnly EndstrokeChars As Integer() = {9474, 9508}      '' Define additional end strokes here in future with no other code changes
    Private ReadOnly FilterCharacters As Integer() = {9617, 9618, 9619, 9474, 9508, 8203} '' Filter chars are used to avoid special characters in word replacement for error words
    '' When adding more anchor chars, end stroke chars or special space chars then these must be included in filter chars 
    Private ReadOnly ConfigAnchors(25) As String                     '' Loaded from Config file; 0=never, 1=50% of time, 2=always
    Private ReadOnly ConfigEndStrokes(25) As String                  '' Loaded from Config file; 0=never, 1=50% of time, 2=always
    Private ReadOnly ConfigAnchorsAfterCaps(25) As String            '' Loaded from Config file; 0=never, 1=50% of time, 2=always
    Private FiftyPercent As Boolean = False                 '' Flag to pass indicate only replace 50% of matches
    Private randomiser As Integer = 0                       '' 
    Private replaceoptions As Integer()                     '' temp array referred to in RegExp callback functions; can't be passed as parameter
    Private alternator As Integer = 0                   '' temp flag to toggle true/false in RegExp callback functions
    Private KeepEndChar As Boolean = False                  '' Keep or replace last character of match string
    Private KeepStartChar As Boolean = False                '' Keep or replace first character of match string
    Private MyRandom As New Random() '' NOTE: This *must* be defined as a single instance of random, and not declared NEW within ReplaceLoop. Doing so returns the SAME NUMBERS
    Private ThisHasTriples As Boolean = False
    Private UseTripleToggle As Boolean = False
    Private IgnoreCommas As Boolean = False
    Private IgnoreBrackets As Boolean = False
    Private DLL_Version As String = "6.5.6"
    Public ThisConfig As String
    Public IgnoreCharacters As Boolean

    Public Function GetDLLVersion() As String
        Return DLL_Version
    End Function
    Public Function Scriptalize(InputText As String, Config As String, ConfigType As ConfigTypes, ErrorFrequency As Integer, _ignoreCommas As Boolean) As String
        IgnoreCharacters = False
        IgnoreCommas = _ignoreCommas
        ThisConfig = Config ' Capture the current config for resuse later during the new error function if required
        Try
            If CheckedOK Is Nothing Then  '' PERFORM STARTUP CHECK WITH QuantumEnterprises
                Startcheck()
            End If
            CheckedOK = True
            If Not CheckedOK Then
                Return ("S!006: License key not validated with QuantumEnterprises" & retstring.ToLower)
            End If

            Dim sConfig As String() = Nothing  '' this will hold each line of the config file
            Select Case ConfigType
                Case ConfigTypes.ExternalFile                '' load config from external file (used 99.99% of the time)
                    Try
                        sConfig = File.ReadAllLines(Config)
                    Catch ex0 As Exception
                        Return "S!001: Unable to load config from file " & Config
                    End Try
                Case ConfigTypes.ConfigData                  '' config data is passed in as a parameter
                    If Config.Contains(vbCr) Then
                        sConfig = Config.Split(vbLf)
                    Else
                        sConfig = Config.Split(vbCr)
                    End If
                    For i As Integer = 0 To sConfig.Length - 1
                        sConfig(i) = sConfig(i).Replace(vbCr, "").Replace(vbLf, "")
                    Next
                    'Case ConfigTypes.Standard
                    '' Never implemented
            End Select

            If UBound(sConfig) > 5 Then
                fontName = sConfig(0).Replace("""", "")                     '' Font name is in first line 
                fontVersion = CDec(sConfig(2).Replace("""", String.Empty))  '' Font version is in third line; default font size is in second, but we're not interested in that
                For i As Integer = 0 To 25                                  '' Load config flags into arrays
                    ConfigAnchors(i) = sConfig(i + 3).Split(",")(0)
                    ConfigEndStrokes(i) = sConfig(i + 3).Split(",")(1)
                    If fontVersion > 4.0 Then
                        ConfigAnchorsAfterCaps(i) = sConfig(i + 3 + 26)
                    End If
                Next
            Else
                Return "S!004: Invalid or corrupt Config data"  '' Config data is much too short
            End If

            If fontVersion = 0.0 Then
                Return "S!002: invalid, corrupt or missing config data"
            End If
        Catch x As Exception
            Return "S!003: an Error processing your configuration file. Please contact Quantum Enterprises for support, quoting error message """ & x.Message & """"
        End Try

        Try
            CrossoutFrequency = CInt(ErrorFrequency)
            Return ProcessAll(InputText)             '' This is where the magic happens...
        Catch x1 As Exception
            Return "S!005: Error occurred during scriptalization; Please contact Quantum Enterprises for support, quoting error message """ & x1.Message & """"
        End Try
        Return "S!099: Unexpected program condition; Please contact Quantum Enterprises for support, quoting error message ""S!099"""
    End Function

    Public Function Scriptalize(InputText As String, Config As String, ConfigType As ConfigTypes, ErrorFrequency As Integer, _ignoreCommas As Boolean, _ignoreBrackets As Boolean) As String
        IgnoreCharacters = False
        IgnoreCommas = _ignoreCommas
        IgnoreBrackets = _ignoreBrackets
        ThisConfig = Config ' Capture the current config for resuse later during the new error function if required
        Try
            If CheckedOK Is Nothing Then  '' PERFORM STARTUP CHECK WITH QuantumEnterprises
                Startcheck()
            End If
            CheckedOK = True
            If Not CheckedOK Then
                Return ("S!006: License key not validated with QuantumEnterprises" & retstring.ToLower)
            End If

            Dim sConfig As String() = Nothing  '' this will hold each line of the config file
            Select Case ConfigType
                Case ConfigTypes.ExternalFile                '' load config from external file (used 99.99% of the time)
                    Try
                        sConfig = File.ReadAllLines(Config)
                    Catch ex0 As Exception
                        Return "S!001: Unable to load config from file " & Config
                    End Try
                Case ConfigTypes.ConfigData                  '' config data is passed in as a parameter
                    If Config.Contains(vbCr) Then
                        sConfig = Config.Split(vbLf)
                    Else
                        sConfig = Config.Split(vbCr)
                    End If
                    For i As Integer = 0 To sConfig.Length - 1
                        sConfig(i) = sConfig(i).Replace(vbCr, "").Replace(vbLf, "")
                    Next
                    'Case ConfigTypes.Standard
                    '' Never implemented
            End Select

            If UBound(sConfig) > 5 Then
                fontName = sConfig(0).Replace("""", "")                     '' Font name is in first line 
                fontVersion = CDec(sConfig(2).Replace("""", String.Empty))  '' Font version is in third line; default font size is in second, but we're not interested in that
                For i As Integer = 0 To 25                                  '' Load config flags into arrays
                    ConfigAnchors(i) = sConfig(i + 3).Split(",")(0)
                    ConfigEndStrokes(i) = sConfig(i + 3).Split(",")(1)
                    If fontVersion > 4.0 Then
                        ConfigAnchorsAfterCaps(i) = sConfig(i + 3 + 26)
                    End If
                Next
            Else
                Return "S!004: Invalid or corrupt Config data"  '' Config data is much too short
            End If

            If fontVersion = 0.0 Then
                Return "S!002: invalid, corrupt or missing config data"
            End If
        Catch x As Exception
            Return "S!003: an Error processing your configuration file. Please contact Quantum Enterprises for support, quoting error message """ & x.Message & """"
        End Try

        Try
            CrossoutFrequency = CInt(ErrorFrequency)
            'Return ProcessAll(InputText)             '' This is where the magic happens...

            If Not IgnoreBrackets Then
                ' Normal processing - brackets are not being ignored
                Return ProcessAll(InputText)
            End If

            ' IgnoreBrackets is ON.
            ' Only text contained within a valid { ... } pair is excluded
            ' from ProcessAll(). Everything else is processed normally.

            Dim result As New System.Text.StringBuilder()
            Dim currentPosition As Integer = 0

            While currentPosition < InputText.Length

                ' Find the next opening bracket
                Dim openBracket As Integer = InputText.IndexOf("{"c, currentPosition)

                If openBracket = -1 Then
                    ' No more opening brackets - process everything remaining
                    result.Append(ProcessAll(InputText.Substring(currentPosition)))
                    Exit While
                End If

                ' Look for a matching closing bracket
                Dim closeBracket As Integer = InputText.IndexOf("}"c, openBracket + 1)

                If closeBracket = -1 Then
                    ' No closing bracket, so this is not a valid pair.
                    ' Process everything from here normally.
                    result.Append(ProcessAll(InputText.Substring(currentPosition)))
                    Exit While
                End If

                ' Process everything before the opening bracket
                If openBracket > currentPosition Then
                    result.Append(ProcessAll(InputText.Substring(currentPosition, openBracket - currentPosition)))
                End If

                ' Keep the valid { ... } section completely unchanged
                result.Append(InputText.Substring(openBracket, closeBracket - openBracket + 1))

                ' Continue processing after the closing bracket
                currentPosition = closeBracket + 1

            End While

            Return result.ToString()

        Catch x1 As Exception
            Return "S!005: Error occurred during scriptalization; Please contact Quantum Enterprises for support, quoting error message """ & x1.Message & """"
        End Try
        Return "S!099: Unexpected program condition; Please contact Quantum Enterprises for support, quoting error message ""S!099"""
    End Function

    Public Function Scriptalize(InputText As String, Config As String, ConfigType As ConfigTypes, ErrorFrequency As Integer) As String
        IgnoreCharacters = False
        ThisConfig = Config ' Capture the current config for resuse later during the new error function if required
        Try
            If CheckedOK Is Nothing Then  '' PERFORM STARTUP CHECK WITH QuantumEnterprises
                Startcheck()
            End If
            If Not CheckedOK Then
                Return ("S!006: License key not validated with QuantumEnterprises" & retstring.ToLower)
            End If

            Dim sConfig As String() = Nothing  '' this will hold each line of the config file
            Select Case ConfigType
                Case ConfigTypes.ExternalFile                '' load config from external file (used 99.99% of the time)
                    Try
                        sConfig = File.ReadAllLines(Config)
                    Catch ex0 As Exception
                        Return "S!001: Unable to load config from file " & Config
                    End Try
                Case ConfigTypes.ConfigData                  '' config data is passed in as a parameter
                    If Config.Contains(vbCr) Then
                        sConfig = Config.Split(vbLf)
                    Else
                        sConfig = Config.Split(vbCr)
                    End If
                    For i As Integer = 0 To sConfig.Length - 1
                        sConfig(i) = sConfig(i).Replace(vbCr, "").Replace(vbLf, "")
                    Next
                    'Case ConfigTypes.Standard
                    '' Never implemented
            End Select

            If UBound(sConfig) > 5 Then
                fontName = sConfig(0).Replace("""", "")                     '' Font name is in first line 
                fontVersion = CDec(sConfig(2).Replace("""", String.Empty))  '' Font version is in third line; default font size is in second, but we're not interested in that
                For i As Integer = 0 To 25                                  '' Load config flags into arrays
                    ConfigAnchors(i) = sConfig(i + 3).Split(",")(0)
                    ConfigEndStrokes(i) = sConfig(i + 3).Split(",")(1)
                    If fontVersion > 4.0 Then
                        ConfigAnchorsAfterCaps(i) = sConfig(i + 3 + 26)
                    End If
                Next
            Else
                Return "S!004: Invalid or corrupt Config data"  '' Config data is much too short
            End If

            If fontVersion = 0.0 Then
                Return "S!002: invalid, corrupt or missing config data"
            End If
        Catch x As Exception
            Return "S!003: an Error processing your configuration file. Please contact Quantum Enterprises for support, quoting error message """ & x.Message & """"
        End Try

        Try
            CrossoutFrequency = CInt(ErrorFrequency)
            Return ProcessAll(InputText)             '' This is where the magic happens...
        Catch x1 As Exception
            Return "S!005: Error occurred during scriptalization; Please contact Quantum Enterprises for support, quoting error message """ & x1.Message & """"
        End Try
        Return "S!099: Unexpected program condition; Please contact Quantum Enterprises for support, quoting error message ""S!099"""
    End Function

    Public Function Scriptalize(IgnoreChars As Boolean, InputText As String, Config As String, ConfigType As ConfigTypes, ErrorFrequency As Integer) As String
        IgnoreCharacters = IgnoreChars
        ThisConfig = Config ' Capture the current config for resuse later during the new error function if required
        Try
            If CheckedOK Is Nothing Then  '' PERFORM STARTUP CHECK WITH QuantumEnterprises
                Startcheck()
            End If
            If Not CheckedOK Then
                Return ("S!006: License key not validated with QuantumEnterprises" & retstring.ToLower)
            End If

            Dim sConfig As String() = Nothing  '' this will hold each line of the config file
            Select Case ConfigType
                Case ConfigTypes.ExternalFile                '' load config from external file (used 99.99% of the time)
                    Try
                        sConfig = File.ReadAllLines(Config)
                    Catch ex0 As Exception
                        Return "S!001: Unable to load config from file " & Config
                    End Try
                Case ConfigTypes.ConfigData                  '' config data is passed in as a parameter
                    If Config.Contains(vbCr) Then
                        sConfig = Config.Split(vbLf)
                    Else
                        sConfig = Config.Split(vbCr)
                    End If
                    For i As Integer = 0 To sConfig.Length - 1
                        sConfig(i) = sConfig(i).Replace(vbCr, "").Replace(vbLf, "")
                    Next
                    'Case ConfigTypes.Standard
                    '' Never implemented
            End Select

            If UBound(sConfig) > 5 Then
                fontName = sConfig(0).Replace("""", "")                     '' Font name is in first line 
                fontVersion = CDec(sConfig(2).Replace("""", String.Empty))  '' Font version is in third line; default font size is in second, but we're not interested in that
                For i As Integer = 0 To 25                                  '' Load config flags into arrays
                    ConfigAnchors(i) = sConfig(i + 3).Split(",")(0)
                    ConfigEndStrokes(i) = sConfig(i + 3).Split(",")(1)
                    If fontVersion > 4.0 Then
                        ConfigAnchorsAfterCaps(i) = sConfig(i + 3 + 26)
                    End If
                Next
            Else
                Return "S!004: Invalid or corrupt Config data"  '' Config data is much too short
            End If

            If fontVersion = 0.0 Then
                Return "S!002: invalid, corrupt or missing config data"
            End If
        Catch x As Exception
            Return "S!003: an Error processing your configuration file. Please contact Quantum Enterprises for support, quoting error message """ & x.Message & """"
        End Try

        Try
            CrossoutFrequency = CInt(ErrorFrequency)
            Return ProcessAll(InputText)             '' This is where the magic happens...
        Catch x1 As Exception
            Return "S!005: Error occurred during scriptalization; Please contact Quantum Enterprises for support, quoting error message """ & x1.Message & """"
        End Try
        Return "S!099: Unexpected program condition; Please contact Quantum Enterprises for support, quoting error message ""S!099"""
    End Function

    Private Function ProcessAll(sInput As String) As String
        Dim rules As Boolean() = {False, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True} ' array of rules to process (includes "rules" to insert mistakes). EXTEND this array if new rules added!
        Dim sOutput As String = sInput

        ' PS Debug
        rules(1) = True ' process anchor
        rules(2) = True ' words end in e no endstroke
        rules(3) = True ' anchor after capital & process endstroke
        rules(4) = True ' words starting with r
        rules(5) = True ' words starting with s 
        rules(6) = True ' words starting with m
        rules(7) = True ' words starting with n
        rules(8) = True ' words ending with g
        rules(9) = True ' words ending with y 
        rules(10) = True ' words ending with t
        rules(11) = True ' words ending with x
        rules(12) = True ' words ending with s
        rules(13) = True ' replace char pairs
        rules(14) = True ' double small letters
        rules(15) = True ' oo letter pairs
        rules(16) = True ' single letters
        rules(17) = True ' process number triples
        rules(18) = True ' process single numbers
        rules(19) = True ' process word end only e
        rules(20) = True ' words ending with o
        rules(21) = True ' words ending with p
        rules(22) = True ' words ending with w
        rules(23) = True ' words ending with e
        rules(24) = True ' deduplicate
        rules(25) = True ' crossing out

#If DebugVersion Then    '' In debug mode we can turn rules on or off, or generate a character set output
        If sInput.StartsWith("RULES:") Then
            sOutput = sInput.Substring(6)
            sOutput = sOutput.Substring(0, sOutput.IndexOf(";"))
            For i As Integer = 1 To 25
                rules(i) = False
            Next
            For Each r As String In sOutput.Split(",")
                If IsNumeric(Trim(r)) Then
                    rules(CInt(Trim(r))) = True
                End If
            Next
            sOutput = sInput.Substring(sInput.IndexOf(";") + 1)
        ElseIf sInput = "DEBUG:CHARS" Then
            Return GenerateChars()
        End If
#End If
        If Not sOutput.EndsWith(" ") Then
            sOutput &= " "
        End If
        Dim rule As Integer = 0 '' For debugging purposes only
        Try   '' we now sequentially apply each rule in turn (but only if that rule is enabled; rules can be disabled only when running the debug version)
            '' we could make the tests 'If rules(rule) Then' dependent on compiler option, but that would make the source almost unreadable!
            '1 Check starting letters and compare with config file. Add anchor stroke before letter if called for.
            rule = 1
            If rules(rule) Then
                For letter As Integer = 0 To 25
                    sOutput = ProcessAnchor(sOutput, letter)
                Next
            End If

            If Not fontVersion < 3.0 Then
                '2	Words ending in 'e' no end stroke (ver 3.00 and above)
                rule = 2
                If rules(rule) Then
                    ConfigEndStrokes(Asc("e") - Asc("a")) = 0 '' ALWAYS switch off end-strokes for "e"
                End If

                If Not fontVersion < 4.02 Then
                    '3	Anchor added on second letter after a capital letter (ver 4.02 and above)
                    rule = 3
                    If rules(rule) Then
                        For letter As Integer = 0 To 25
                            sOutput = ProcessAnchorAfterCapital(sOutput, letter)
                        Next
                    End If

                End If ' v4.02
            End If     ' v3.00

            '3	Check ending letters, and compare with config. file. Add ending stroke after letter if called for. (Leave space)
            rule = 3 '' we have TWO rule three's.... 
            If rules(rule) Then
                For letter As Integer = 0 To 25
                    sOutput = ProcessEndStroke(sOutput, letter)
                Next
            End If

            '4	Check for words starting with 'r' or '<anchor>r' and replace with alternative (ALT+181)
            rule = 4
            If rules(rule) Then
                If Not fontVersion > 5 Then
                    sOutput = ProcessWordStart(sOutput, "r", {9569}, True)
                Else
                    If fontVersion >= 6 Then
                        sOutput = ProcessWordStart(sOutput, "r", {9569, 167, 1025, 8608}, True)
                    Else
                        sOutput = ProcessWordStart(sOutput, "r", {9569, 167}, True)
                    End If
                End If
            End If

            '5	Check for words starting with 's' or '<anchor> s' and replace with alternative (ALT+182)
            rule = 5
            If rules(rule) Then
                If Not fontVersion < 5.0 Then
                    If fontVersion >= 6 Then
                        sOutput = ProcessWordStart(sOutput, "s", {-8486, -9570, -1026, -8609}, True)
                    Else
                        sOutput = ProcessWordStart(sOutput, "s", {-8486, -9570}, True)
                    End If
                Else
                    sOutput = ProcessWordStart(sOutput, "s", {9570}, True)
                End If
            End If

            '6	Check for words starting with 'm' or '<anchor> m' and replace with alternative (ALT+283)
            rule = 6
            If rules(rule) Then
                If fontVersion >= 6 Then
                    sOutput = ProcessWordStart(sOutput, "m", {8592, 1106}, True)
                Else
                    sOutput = ProcessWordStart(sOutput, "m", {8592}, True)
                End If

            End If

            '7	Check for words starting with 'n' or '<anchor> n' and replace with alternative (ALT+284)
            rule = 7
            If rules(rule) Then
                If fontVersion >= 6 Then
                    sOutput = ProcessWordStart(sOutput, "n", {8735, 1107}, True)
                Else
                    sOutput = ProcessWordStart(sOutput, "n", {8735}, True)
                End If

            End If

            If Not fontVersion < 3.0 Then
                '11	Check for words starting with 'x' or  '<anchor> 'x' and replace with alternative ChrW$(8250) (ver 3.00 and above)
                rule = 11
                If rules(rule) Then
                    If fontVersion >= 6 Then
                        sOutput = ProcessWordStart(sOutput, "x", {8250, 8605}, True)
                    Else
                        sOutput = ProcessWordStart(sOutput, "x", {8250}, True)
                    End If

                End If
            End If

            '12	Check for words ending with 's' or <ending stroke> s' and replace with alterative (ALT+183) 
            rule = 12
            If rules(rule) Then
                If Not fontVersion < 5.0 Then
                    If fontVersion >= 6 Then
                        sOutput = ProcessWordEnd(sOutput, "s", {8494, 9558, 1027, 8610}, True)
                    Else
                        sOutput = ProcessWordEnd(sOutput, "s", {-8494, -9558}, True)
                    End If
                Else
                    sOutput = ProcessWordEnd(sOutput, "s", {9558}, True)
                End If
            End If

            If Not fontVersion < 2.0 Then
                '8	Check for words ending with 'g' and replace with alternative ChrW$(8776) (ver 2.00 and above)
                rule = 8
                If rules(rule) Then
                    If fontVersion < 5.0 Then                                           '' DTP added 19/7/17
                        sOutput = ProcessWordEnd(sOutput, "g", {8776}, False)
                    Else
                        If fontVersion >= 6 Then
                            sOutput = ProcessWordEnd(sOutput, "g", {8776, 8525, 8598, 8611}, False)
                        Else
                            sOutput = ProcessWordEnd(sOutput, "g", {8776, 8525}, False)     '' DTP added 19/7/17
                        End If

                    End If
                End If

                '9	Check for words ending with 'y' and replace with alternative ChrW$(8800) (ver 2.00 and above)
                rule = 9
                If rules(rule) Then
                    If fontVersion < 5.0 Then
                        sOutput = ProcessWordEnd(sOutput, "y", {8800}, False)
                    Else
                        If fontVersion >= 6 Then
                            sOutput = ProcessWordEnd(sOutput, "y", {8800, 8526, 8599, 8612}, False)
                        Else
                            sOutput = ProcessWordEnd(sOutput, "y", {8800, 8526}, False)
                        End If

                    End If
                End If

                '10	Check for words ending with 't' and replace with alternative ChrW$(8801) (ver 2.00 and above)
                rule = 10
                If rules(rule) Then
                    If fontVersion < 5.0 Then
                        sOutput = ProcessWordEnd(sOutput, "t", {8801}, False)
                    Else
                        If fontVersion >= 6 Then
                            sOutput = ProcessWordEnd(sOutput, "t", {8801, 8580, 8600, 8613}, False)
                        Else
                            sOutput = ProcessWordEnd(sOutput, "t", {8801, 8580}, False)
                        End If

                    End If
                End If

                If Not fontVersion < 3.0 Then
                    '20	Words ending with 'o' replaced with 'chr$(8225)' (ver 3.00 and above)
                    rule = 20
                    If rules(rule) Then
                        If fontVersion < 5.0 Then
                            sOutput = ProcessWordEnd(sOutput, "o", {8225}, False)
                        Else
                            If fontVersion >= 6 Then
                                sOutput = ProcessWordEnd(sOutput, "o", {8225, 8706, 8602, 8614}, False)
                            Else
                                sOutput = ProcessWordEnd(sOutput, "o", {8225, 8706}, False)
                            End If

                        End If
                    End If

                    '21	Words ending with 'p' replaced with 'chr$(8240)' (ver 3.00 and above)
                    rule = 21
                    If rules(rule) Then
                        If fontVersion >= 6 Then
                            sOutput = ProcessWordEnd(sOutput, "p", {8240, 8603}, False)
                        Else
                            sOutput = ProcessWordEnd(sOutput, "p", {8240}, False)
                        End If

                    End If

                    '22	Words ending with 'w' replaced with 'chr$(8249)' (ver 3.00 and above)
                    rule = 22
                    If rules(rule) Then
                        If fontVersion >= 6 Then
                            sOutput = ProcessWordEnd(sOutput, "w", {8249, 8604}, False)
                        Else
                            sOutput = ProcessWordEnd(sOutput, "w", {8249}, False)
                        End If

                    End If

                    '19	Words ending with 'e' replaced with 'chr$(8224)' (ver 3.00 and above)
                    If Not fontVersion < 4.0 Then
                        '23	Words ending with 'e' replaced with 'chr$(8224)' or chr$(8730) or chr$(8224) at random (ver 4.00 and above)
                        '' From Alan: "8730 was turning in to a ‘V’ so we changed to 8804"
                        rule = 23
                        If rules(rule) Then
                            If fontVersion >= 6 Then
                                sOutput = ProcessWordEnd(sOutput, "e", {8224, 8804, 8721, 8601, 8606, 8607}, False)
                            Else
                                sOutput = ProcessWordEnd(sOutput, "e", {8224, 8804, 8721}, False)
                            End If

                        End If

                    Else
                        rule = 19
                        If rules(rule) Then
                            sOutput = ProcessWordEnd(sOutput, "e", {8224}, False)
                        End If
                    End If  ' v4.00
                End If      ' v3.00
            End If          ' v2.00

            '13	Check for and replace 'on', 'or', 'os', 'th', 'ff', 'gg', 'll', 'mm', 'nn', 'pp', 'rr', 'ss', 'tt' and replace with alternatives ('th' has 3 random choices).
            rule = 13
            If rules(rule) Then
                If fontVersion >= 6 Then
                    sOutput = ProcessPairs(sOutput, "on", {9557, 1028, 1029})
                    sOutput = ProcessPairs(sOutput, "or", {9571, 1030, 1031})
                    sOutput = ProcessPairs(sOutput, "os", {9553, 1032, 1033})
                    sOutput = ProcessPairs(sOutput, "th", {8596, 9650, 9660, 1108, 1109, 1110})
                    sOutput = ProcessPairs(sOutput, "ff", {9565, 1036, 1038})
                    sOutput = ProcessPairs(sOutput, "gg", {9564, 1039, 1040})
                    sOutput = ProcessPairs(sOutput, "ll", {9563, 1041, 1042})
                    sOutput = ProcessPairs(sOutput, "mm", {9488, 1043, 1044})
                    sOutput = ProcessPairs(sOutput, "nn", {9492, 1045, 1046})
                    sOutput = ProcessPairs(sOutput, "pp", {9524, 1047, 1048})
                    sOutput = ProcessPairs(sOutput, "rr", {9516, 1049, 1050})
                    sOutput = ProcessPairs(sOutput, "ss", {9500, 1051, 1052})
                    sOutput = ProcessPairs(sOutput, "tt", {9472, 1053, 1054})
                    ' These letter pairs only exist in V6 onwards - PS
                    sOutput = ProcessPairs(sOutput, "of", {7971, 7972})
                    sOutput = ProcessPairs(sOutput, "ot", {7973, 7974})
                    sOutput = ProcessPairs(sOutput, "ou", {7975, 7976})
                    sOutput = ProcessPairs(sOutput, "ve", {7977, 7978})
                    sOutput = ProcessPairs(sOutput, "wa", {7979, 7980})
                    sOutput = ProcessPairs(sOutput, "wh", {7981, 7982})
                Else
                    sOutput = ProcessPairs(sOutput, "on", {9557})
                    sOutput = ProcessPairs(sOutput, "or", {9571})
                    sOutput = ProcessPairs(sOutput, "os", {9553})
                    sOutput = ProcessPairs(sOutput, "th", {8596, 9650, 9660})
                    sOutput = ProcessPairs(sOutput, "ff", {9565})
                    sOutput = ProcessPairs(sOutput, "gg", {9564})
                    sOutput = ProcessPairs(sOutput, "ll", {9563})
                    sOutput = ProcessPairs(sOutput, "mm", {9488})
                    sOutput = ProcessPairs(sOutput, "nn", {9492})
                    sOutput = ProcessPairs(sOutput, "pp", {9524})
                    sOutput = ProcessPairs(sOutput, "rr", {9516})
                    sOutput = ProcessPairs(sOutput, "ss", {9500})
                    sOutput = ProcessPairs(sOutput, "tt", {9472})
                End If
            End If

            '14	Double small letters (not covered above) the second letter is changed
            rule = 14
            If rules(rule) Then
                If fontVersion >= 6 Then
                    sOutput = ProcessSecondOfPair(sOutput, "a", {9532, 9567, 9566, 1055, 1056, 1057})
                    sOutput = ProcessSecondOfPair(sOutput, "b", {9562, 1058})
                    sOutput = ProcessSecondOfPair(sOutput, "c", {9556, 9577, 1059, 1060})
                    sOutput = ProcessSecondOfPair(sOutput, "d", {9568, 9574, 1061, 1062})
                    sOutput = ProcessSecondOfPair(sOutput, "e", {9552, 9580, 9575, 1063, 1064, 1065})
                    sOutput = ProcessSecondOfPair(sOutput, "h", {9554, 9560, 1070, 1071})
                    sOutput = ProcessSecondOfPair(sOutput, "i", {9555, 9578, 9579, 1072, 1073, 1074})
                    sOutput = ProcessSecondOfPair(sOutput, "j", {9496, 1075})
                    sOutput = ProcessSecondOfPair(sOutput, "k", {9484, 1076})
                    sOutput = ProcessSecondOfPair(sOutput, "u", {9668, 1096, 1097})
                    sOutput = ProcessSecondOfPair(sOutput, "v", {8597, 1098})
                    sOutput = ProcessSecondOfPair(sOutput, "w", {9644, 8252, 1099, 1100})
                    sOutput = ProcessSecondOfPair(sOutput, "x", {8616, 1101})
                    sOutput = ProcessSecondOfPair(sOutput, "y", {8593, 8595, 1102, 1103})
                    sOutput = ProcessSecondOfPair(sOutput, "z", {8594, 1105})
                Else
                    sOutput = ProcessSecondOfPair(sOutput, "a", {9532, 9567, 9566})
                    sOutput = ProcessSecondOfPair(sOutput, "b", {9562})
                    sOutput = ProcessSecondOfPair(sOutput, "c", {9556, 9577})
                    sOutput = ProcessSecondOfPair(sOutput, "d", {9568, 9574})
                    sOutput = ProcessSecondOfPair(sOutput, "e", {9552, 9580, 9575})
                    sOutput = ProcessSecondOfPair(sOutput, "h", {9554, 9560})
                    sOutput = ProcessSecondOfPair(sOutput, "i", {9555, 9578, 9579})
                    sOutput = ProcessSecondOfPair(sOutput, "j", {9496})
                    sOutput = ProcessSecondOfPair(sOutput, "k", {9484})
                    sOutput = ProcessSecondOfPair(sOutput, "u", {9668})
                    sOutput = ProcessSecondOfPair(sOutput, "v", {8597})
                    sOutput = ProcessSecondOfPair(sOutput, "w", {9644, 8252})
                    sOutput = ProcessSecondOfPair(sOutput, "x", {8616})
                    sOutput = ProcessSecondOfPair(sOutput, "y", {8593, 8595})
                    sOutput = ProcessSecondOfPair(sOutput, "z", {8594})
                End If

            End If

            '15	Check for 'oo' and replace with alternative. (Don't worry that this may miss some of the above pairs)
            rule = 15
            If rules(rule) Then
                If fontVersion >= 6 Then
                    sOutput = ProcessPairs(sOutput, "oo", {9559, 1034, 1035})
                Else
                    sOutput = ProcessPairs(sOutput, "oo", {9559})
                End If

            End If

            '16	Replace all remaining individual letters at random based on number present (e.g. there is standard 'e' plus 3 alternatives)
            rule = 16
            If rules(rule) Then
                sOutput = ProcessAllSingleLetters(sOutput)
            End If

            If Not fontVersion < 2.0 Then
                '17	Check for double numbers, replace the second number with an alternative (ver 2.00 and above)
                rule = 17
                If rules(rule) Then

                    If fontVersion >= 6.0 Then
                        sOutput = ProcessNumberTriples(sOutput, "0", {48, 8359, 1111})
                        sOutput = ProcessNumberTriples(sOutput, "1", {49, 8453, 1112})
                        sOutput = ProcessNumberTriples(sOutput, "2", {50, 8470, 1113})
                        sOutput = ProcessNumberTriples(sOutput, "3", {51, 8532, 1114})
                        sOutput = ProcessNumberTriples(sOutput, "4", {52, 8539, 1115})
                        sOutput = ProcessNumberTriples(sOutput, "5", {53, 8540, 1116})
                        sOutput = ProcessNumberTriples(sOutput, "6", {54, 8541, 1118})
                        sOutput = ProcessNumberTriples(sOutput, "7", {55, 8542, 1119})
                        sOutput = ProcessNumberTriples(sOutput, "8", {56, 8710, 1168})
                        sOutput = ProcessNumberTriples(sOutput, "9", {57, 8725, 1169})
                    End If

                    If fontVersion >= 6.0 Then
                        sOutput = ProcessNumberPairs(sOutput, "0", {48, 8359, 1111}, True)
                        sOutput = ProcessNumberPairs(sOutput, "1", {49, 8453, 1112}, True)
                        sOutput = ProcessNumberPairs(sOutput, "2", {50, 8470, 1113}, True)
                        sOutput = ProcessNumberPairs(sOutput, "3", {51, 8532, 1114}, True)
                        sOutput = ProcessNumberPairs(sOutput, "4", {52, 8539, 1115}, True)
                        sOutput = ProcessNumberPairs(sOutput, "5", {53, 8540, 1116}, True)
                        sOutput = ProcessNumberPairs(sOutput, "6", {54, 8541, 1118}, True)
                        sOutput = ProcessNumberPairs(sOutput, "7", {55, 8542, 1119}, True)
                        sOutput = ProcessNumberPairs(sOutput, "8", {56, 8710, 1168}, True)
                        sOutput = ProcessNumberPairs(sOutput, "9", {57, 8725, 1169}, True)
                    Else
                        sOutput = ProcessNumberPairs(sOutput, "0", {48, 8359})
                        sOutput = ProcessNumberPairs(sOutput, "1", {49, 8453})
                        sOutput = ProcessNumberPairs(sOutput, "2", {50, 8470})
                        sOutput = ProcessNumberPairs(sOutput, "3", {51, 8532})
                        sOutput = ProcessNumberPairs(sOutput, "4", {52, 8539})
                        sOutput = ProcessNumberPairs(sOutput, "5", {53, 8540})
                        sOutput = ProcessNumberPairs(sOutput, "6", {54, 8541})
                        sOutput = ProcessNumberPairs(sOutput, "7", {55, 8542})
                        sOutput = ProcessNumberPairs(sOutput, "8", {56, 8710})
                        sOutput = ProcessNumberPairs(sOutput, "9", {57, 8725})
                    End If

                End If

                '18	Replace all remaining numbers on a random basis with alternatives (ver 2.00 and above)
                rule = 18
                If rules(rule) Then
                    sOutput = ProcessAllSingleNumbers(sOutput)
                End If
            End If ' v2.00

            rule = 24
            If rules(rule) Then
                sOutput = DeDuplicate(sOutput)
            End If

            If Not fontVersion < 3.0 Then
                rule = 25
                If rules(rule) Then
                    If CrossoutFrequency > 0 Then
                        sOutput = CrossingsOut2(sOutput)
                    End If
                End If
            End If

            ' process space characters for V6 fonts and above. This has to be done after the crossing out because the space characters dont get processed properly otherwise
            If fontVersion >= 6 Then
                sOutput = ProcessSpaceCharacter(sOutput, " ", {32, 7983, 7984})
                sOutput = CycleCapitalGlyphs(sOutput)
            End If

            ' Protect breaks introduced by alternate glyphs and keep word separators breakable.
            Const AdjacentGlyph As String = "[^\s\u200B\u1F2F\u1F30\u2060]"
            Const NumberAndCapitalVariants As String = "[\u20A7\u20AA\u2116]" ' 0, H, 2
            Const SymbolsBeforeVariant As String =
                "[\u0024\u0025\u0029\u002B\u002C\u002E\u003A\u003B\u005C\u005D\u00A2\u00A3\u20AC]"
            Const SymbolsAfterVariant As String =
                "[\u0024\u0025\u0028\u002B\u005B\u005C\u007B\u00A2\u00A3\u20AC]"
            Dim protectedBoundaryPattern As String =
                "(?<=[\u203C\u263B])(?=" & AdjacentGlyph & ")|" &
                "(?<=" & AdjacentGlyph & ")(?=\u263B)|" &
                "(?<=" & NumberAndCapitalVariants & ")(?=" & NumberAndCapitalVariants & "|" & SymbolsAfterVariant & ")|" &
                "(?<=" & SymbolsBeforeVariant & ")(?=" & NumberAndCapitalVariants & ")"

            sOutput = Regex.Replace(sOutput, protectedBoundaryPattern, ChrW(&H2060).ToString())

        Catch ex As Exception
            sOutput = "Oops.. something went wrong in rule " & rule.ToString() & ": " & ex.Message & vbCrLf & sOutput
        End Try
        Return sOutput
    End Function

    Private Function CycleCapitalGlyphs(inputText As String) As String
        ' A through Z, in the order used by the V6 substitutions in ProcessAllSingleLetters.
        Dim cycles As Integer()() = {
        New Integer() {65, 8615, 8630, 8617},
        New Integer() {66, 8618},
        New Integer() {67, 8619, 8620},
        New Integer() {68, 8621, 8622},
        New Integer() {69, 8623, 8624, 8625},
        New Integer() {70, 8626, 8627},
        New Integer() {71, 8628, 8629},
        New Integer() {72, 8362, 7936},
        New Integer() {73, 8745, 8744, 7937},
        New Integer() {74, 7938},
        New Integer() {75, 7939},
        New Integer() {76, 7940, 7941},
        New Integer() {77, 7942, 7943},
        New Integer() {78, 7944, 7945},
        New Integer() {79, 7946, 7947},
        New Integer() {80, 7948, 7949},
        New Integer() {81},
        New Integer() {82, 7950, 7951},
        New Integer() {83, 7952, 7953, 7954},
        New Integer() {84, 7955, 7956, 7957},
        New Integer() {85, 7960, 7961},
        New Integer() {86, 7962},
        New Integer() {87, 7963},
        New Integer() {88, 7964, 7965},
        New Integer() {89, 7968},
        New Integer() {90, 7969, 7970}
    }
        If IgnoreCharacters Then cycles(7) = New Integer() {72, 7936}

        Dim letterByGlyph As New Dictionary(Of Char, Integer)
        Dim nextPositions(cycles.Length - 1) As Integer
        For letterIndex As Integer = 0 To cycles.Length - 1
            For Each glyph As Integer In cycles(letterIndex)
                letterByGlyph.Add(ChrW(glyph), letterIndex)
            Next
        Next

        ' Read the original glyphs once so replacements never advance another cycle.
        Dim output As Char() = inputText.ToCharArray()
        For i As Integer = 0 To output.Length - 1
            Dim letterIndex As Integer
            If letterByGlyph.TryGetValue(output(i), letterIndex) Then
                Dim cycle As Integer() = cycles(letterIndex)
                Dim position As Integer = nextPositions(letterIndex)
                output(i) = ChrW(cycle(position))
                nextPositions(letterIndex) = (position + 1) Mod cycle.Length
            End If
        Next
        Return New String(output)
    End Function

#If DebugVersion Then
    Private Function GenerateChars() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("Font name: " & fontName & " version: " & fontVersion.ToString("0.00"))
        sb.AppendLine("A B C D E F G H I J K L M N O P Q R S T U V W X Y Z")
        sb.AppendLine("0" & ChrW(8359) & " 1" & ChrW(8453) & " 2" & ChrW(8470) & " 3" & ChrW(8532) & " 4" & ChrW(8539) & " 5" & ChrW(8540) & " 6" & ChrW(8541) & " 7" & ChrW(8542) & " 8" & ChrW(8710) & " 9" & ChrW(8725))
        sb.AppendLine("Anchors: " & ChrW(9617) & " " & ChrW(9618) & " " & ChrW(9619))
        sb.AppendLine("Endstrokes: " & ChrW(9474) & " " & ChrW(9508))
        sb.AppendLine("Char / Alt1 / Alt2 / Alt3 / Start1 / Start2 / End1 / End2 / Double1")
        sb.AppendLine("a / " & ChrW(9532) & " / " & ChrW(9567) & " / " & ChrW(9566) & " / / / / /")
        sb.AppendLine("b / " & ChrW(9562) & " / / / / / / /")
        sb.AppendLine("c / " & ChrW(9556) & " / " & ChrW(9577) & " / / / / / /")
        sb.AppendLine("d / " & ChrW(9574) & " / " & ChrW(9568) & " / / / / / /")
        sb.AppendLine("e / " & ChrW(9552) & " / " & ChrW(9580) & " / " & ChrW(9575) & " / / / " & ChrW(8224) & " / " & ChrW(8721) & " / " & ChrW(8804) & " /")
        sb.AppendLine("f / " & ChrW(9576) & " / " & ChrW(9572) & " / / / / / /" & ChrW(9565))
        sb.AppendLine("g / " & ChrW(9573) & " / " & ChrW(9561) & " / / / / " & ChrW(8776) & " / " & ChrW(8525) & " /" & ChrW(9564))
        sb.AppendLine("h / " & ChrW(9560) & " / " & ChrW(9554) & " / / / / / /")
        sb.AppendLine("i / " & ChrW(9555) & " / " & ChrW(9579) & " / " & ChrW(9578) & " / / / / /")
        sb.AppendLine("j / " & ChrW(9496) & " / / / / / / /")
        sb.AppendLine("k / " & ChrW(9484) & " / / / / / / /")
        sb.AppendLine("l / " & ChrW(9608) & " / " & ChrW(9604) & " / / / / / / " & ChrW(9563))
        sb.AppendLine("m / " & ChrW(9612) & " / " & ChrW(9616) & " / / " & ChrW(8592) & " / / / / " & ChrW(9488))
        sb.AppendLine("n / " & ChrW(9600) & " / " & ChrW(9787) & " / " & ChrW(8471) & " / " & ChrW(8735) & " / / / / " & ChrW(9492))
        sb.AppendLine("o / " & ChrW(9829) & " / " & ChrW(9830) & " / / / / " & ChrW(8225) & " / " & ChrW(8706) & " /")
        sb.AppendLine("p / " & ChrW(9827) & " / " & ChrW(9824) & " / / / / " & ChrW(8240) & " / / " & ChrW(9524))
        sb.AppendLine("q / / / / / / / /")
        sb.AppendLine("r / " & ChrW(9688) & " / " & ChrW(9675) & " / / " & ChrW(9569) & " / " & Chr(167) & " / / / " & ChrW(9516))
        sb.AppendLine("s / " & ChrW(9689) & " / " & ChrW(9794) & " / " & ChrW(9792) & " / " & ChrW(9570) & " / " & ChrW(9558) & " / " & ChrW(8486) & " / " & ChrW(8494) & " / " & ChrW(9500))
        sb.AppendLine("t / " & ChrW(9834) & " / " & ChrW(9835) & " / " & ChrW(9788) & " / / / " & ChrW(8801) & " / " & ChrW(8580) & " / " & ChrW(9472))
        sb.AppendLine("u / " & ChrW(9658) & " / " & ChrW(9668) & " / / / / / /")
        sb.AppendLine("v / " & ChrW(8597) & " / / / / / / /")
        sb.AppendLine("w / " & ChrW(9644) & " / " & ChrW(8252) & " / / / / " & ChrW(8249) & " / /")
        sb.AppendLine("x / " & ChrW(8616) & " / / / " & ChrW(8250) & " / / / /")
        sb.AppendLine("y / " & ChrW(8593) & " / " & ChrW(8595) & " / / / / " & ChrW(8800) & " / " & ChrW(8526) & " /")
        sb.AppendLine("z / " & ChrW(8594) & " / / / / / / /")
        sb.AppendLine("on: " & ChrW(9557) & " or: " & ChrW(9571) & " os: " & ChrW(9553) & " oo: " & ChrW(9559))
        sb.AppendLine("th: " & ChrW(8596) & " / " & ChrW(9650) & " / " & ChrW(9660))
        sb.AppendLine("I:  " & ChrW(8734) & " / " & ChrW(8747) & " / " & ChrW(8745) & " / " & ChrW(8744))
        sb.AppendLine("! "" £ $ % ^ & * ( ) - + = : ; ' @ # [ ] , . / \ € ~")
        Return sb.ToString() & vbCrLf & vbCrLf & vbCrLf
    End Function
#End If

    Private Function DeDuplicate(ByVal sInput As String) As String
        '' A final attempt to ensure no identical glyph pairs remain.  It searches sequentially through the text to find pairs; if found, it will try repeatedly to find a random alternative glyph that is different
        Const retrymax = 10   '' up to a maximum of 10 times; then it gives up on this duplicate and moves on to the next
        For i As Integer = 1 To sInput.Length - 1
            Dim retries As Integer = 0
            Dim newchar As String = sInput.Substring(i, 1)
            Dim lastchar As String = sInput.Substring(i - 1, 1)
            Dim newint As Int32 = Convert.ToInt32(newchar(0)) ' Added by P.S 25/11/2021 - Convert character into integer representation for comparison purposes
            Dim lastint As Int32 = Convert.ToInt32(lastchar(0))
            If newint = lastint Then 'String.Compare(newchar, lastchar, 0) = 0 Then ' Internal string.compare library has some inconsistencies when comparing same characters with different accents in foreign unicode character area
                Dim dupchar As String = Descriptalize(newchar) ' Replaced the comparison above with checking integer values of characters for match determination, all other existing code remains unchanged
                If dupchar.Length > 0 Then
                    While newchar = sInput.Substring(i - 1, 1) And retries < retrymax
                        retries += 1
                        newchar = ProcessAllSingleNumbers(ProcessAllSingleLetters(dupchar))
                    End While
                    If retries < retrymax Then
                        Mid(sInput, i, 1) = newchar
                    End If
                End If
            End If
        Next
        Return sInput
    End Function

#Region "Anchors"
    Private Function ProcessAnchor(ByVal sInput As String, letter As Integer) As String
        Return ProcessAnyAnchor(sInput, "(\s|\(|\)|\'|\-|\"")" & Chr(letter + Asc("a")), letter, ConfigAnchors(letter))
    End Function

    Private Function ProcessAnchorAfterCapital(ByVal sInput As String, letter As Integer) As String
        Return ProcessAnyAnchor(sInput, "[A-Z]" & Chr(letter + Asc("a")), letter, ConfigAnchorsAfterCaps(letter))
    End Function

    Private Function ProcessAnyAnchor(ByVal sInput As String, find As String, letter As Integer, letterconfig As String) As String
        If letterconfig = "0" Then '' No anchor required according to config file
            Return sInput
        End If
        If letterconfig = "2" Then  '' Randomise anchor; only use the anchor 50% of the time
            FiftyPercent = True
        Else
            FiftyPercent = False    '' Always insert an anchor for this letter
        End If
        replaceoptions = AnchorChars
        Dim MatchEval As New MatchEvaluator(AddressOf ReplaceAnchor)
        Return Regex.Replace(sInput, find, MatchEval, RegexOptions.Multiline)  '' we use Regular Expressions to do the matching, with a custom routine invoked for the actual replacement
    End Function

    Private Function ReplaceAnchor(ByVal m As Match) As String
        If FiftyPercent Then
            If Rnd() < 0.5 Then
                Return m.ToString()
            End If
        End If
        Dim selchar As Integer = replaceoptions(MyRandom.Next(0, replaceoptions.Length))
        If selchar < 256 Then
            Return m.ToString().Substring(0, 1) & Chr(selchar) & m.ToString().Substring(1)
        End If
        Return m.ToString().Substring(0, 1) & ChrW(selchar) & m.ToString().Substring(1)
    End Function
#End Region

#Region "EndStrokes"
    Private Function ProcessEndStroke(ByVal sInput As String, letter As Integer) As String
        If ConfigEndStrokes(letter) = "0" Then '' No anchor required according to config file
            Return sInput
        End If
        If ConfigEndStrokes(letter) = "2" Then
            FiftyPercent = True
        Else
            FiftyPercent = False
        End If
        replaceoptions = EndstrokeChars
        Dim MatchEval As New MatchEvaluator(AddressOf ReplaceEndStrokes)

        Return Regex.Replace(sInput, Chr(letter + Asc("a")) & "(\s|$)", MatchEval, RegexOptions.Multiline)
    End Function

    Private Function ReplaceEndStrokes(ByVal m As Match) As String
        If FiftyPercent Then
            If Rnd() < 0.5 Then
                Return m.ToString()
            End If
        End If
        Dim selchar As Integer = replaceoptions(MyRandom.Next(0, replaceoptions.Length))
        If selchar < 256 Then
            Return m.ToString().Substring(0, 1) & Chr(selchar) & m.ToString().Substring(1)
        End If
        Return m.ToString().Substring(0, 1) & ChrW(selchar) & m.ToString().Substring(1)
    End Function
#End Region
    Private Function CheckNoIllegalWordCharacters(ByRef word As String) As Boolean

        Dim BanList As New List(Of Char)
        Dim Result As Boolean = True

        BanList.Add(ChrW(7985))
        BanList.Add(ChrW(7986))
        BanList.Add(ChrW(7987))
        BanList.Add(ChrW(7988))
        BanList.Add(ChrW(7989))
        BanList.Add(ChrW(7990))
        BanList.Add(ChrW(7991))
        BanList.Add(ChrW(7992))
        BanList.Add(ChrW(7993))
        BanList.Add(ChrW(7994))
        BanList.Add(ChrW(7995))
        BanList.Add(ChrW(7996))
        BanList.Add(ChrW(7997))
        BanList.Add(ChrW(7998))
        BanList.Add(ChrW(7999))
        BanList.Add(ChrW(8000))
        BanList.Add(ChrW(8001))
        BanList.Add(ChrW(8002))
        BanList.Add(ChrW(8003))
        BanList.Add(ChrW(8004))
        BanList.Add(ChrW(8005))
        BanList.Add(ChrW(8008))
        BanList.Add(ChrW(8009))
        BanList.Add(ChrW(8010))
        BanList.Add(ChrW(8011))
        BanList.Add(ChrW(8012))
        BanList.Add(ChrW(8013))
        BanList.Add(ChrW(8016))
        BanList.Add(ChrW(8017))
        BanList.Add(ChrW(8018))
        BanList.Add(ChrW(8019))
        BanList.Add(ChrW(8020))
        BanList.Add(ChrW(8021))
        BanList.Add(ChrW(8022))
        BanList.Add(ChrW(8023))
        BanList.Add(ChrW(8025))

        For Each w In BanList
            If word.Contains(w) Then
                Result = False
            End If
        Next

        Return Result

    End Function

    Public Function HasChars(ByRef word As String, ByRef checkarray As Integer()) As Integer
        ' Checks if the supplied word has any of the characters present in the check array 
        ' return true if the characters are found
        Dim carr As Char() = word.ToCharArray()
        Dim iarr As Integer()
        ReDim iarr(carr.Length - 1)
        Dim count As Integer = 0

        ' get the integer info for each of the characters in the string
        For index = 0 To carr.Length - 1
            iarr(index) = Convert.ToInt32(carr(index))
        Next

        ' Check if the integerized character is present in the input word
        For a = 0 To checkarray.Length - 1
            For b = 0 To iarr.Length - 1
                If iarr(b) = checkarray(a) Then
                    count += 1
                End If
            Next
        Next

        Return count

    End Function

    Public Function isAlpha(ByVal s As String) As Boolean
        If s Is Nothing Then Return False
        For Each c As Char In s
            If Not Char.IsLetter(c) Then Return False
        Next
        Return True
    End Function

    Private Function CrossingsOut2(ByVal sInput As String) As String
        ' this function is to replace the original crossing out function as the original functionality has been superceded
        ' by a new request from andrew, where the behaviour was significantly different from the old rules and hence
        ' it warranted an entirely new function being created instead of reworking the old one

        'The general working order of the function is described here
        '
        ' Test for words that are either all lower case or all upper case
        ' Words that do not above criteria will not be considered for the rest of the function
        '
        ' Considering either upper or lower case test for the following
        ' (Note - for all match cases, the crossing out character will be added after, im just avoiding writing it at the end of every check condition)
        '
        ' check for word with u then replace first u with o
        ' check for word with o then replace first o with u
        ' check for word with a then replace first a with e
        ' check for word with e then replace first e with a
        ' for words with no vowels, replace the first y with i
        ' if no vowels and no y's then continue to process the word as error in the previous manner

        ' Lower case rules
        Dim Rulel1 As ErrorRule = New ErrorRule("u", "o")
        Dim Rulel2 As ErrorRule = New ErrorRule("o", "u")
        Dim Rulel3 As ErrorRule = New ErrorRule("a", "e")
        Dim Rulel4 As ErrorRule = New ErrorRule("e", "a")
        Dim Rulel5 As ErrorRule = New ErrorRule("y", "i")
        Dim Rulel6 As ErrorRule = New ErrorRule("i", "e")

        ' upper case rules
        Dim Ruleu1 As ErrorRule = New ErrorRule("U", "O")
        Dim Ruleu2 As ErrorRule = New ErrorRule("O", "U")
        Dim Ruleu3 As ErrorRule = New ErrorRule("A", "E")
        Dim Ruleu4 As ErrorRule = New ErrorRule("E", "A")
        Dim Ruleu5 As ErrorRule = New ErrorRule("Y", "I")
        Dim Ruleu6 As ErrorRule = New ErrorRule("I", "E")

        Dim sOutput As String = String.Empty
        Dim words As String() = sInput.Split(" ")
        Dim bReplaced As Boolean = False
        Dim NewRuleApplied As Boolean = False
        Dim IsZeroSpaceChar As Boolean = False
        Dim NewRuleIsUpper As Boolean = False

        Randomize(Now.Millisecond)
        For w As Integer = 0 To words.Length - 1
            NewRuleApplied = False ' set this here before processing any other logic to avoid it being left on from a previous word
            IsZeroSpaceChar = False
            NewRuleIsUpper = False
            Dim ThisWord As String = words(w)
            If ThisWord = "​" Then IsZeroSpaceChar = True ' This is a special comparison that has a zero width space in the string brackets. If you dont believe it tab along the commas with an arrow key

            ' At this point we need to work out if the word has any anchor chars in it and discount them from the length calculation
            Dim countAnchor As Integer = HasChars(ThisWord, AnchorChars)
            Dim countEndstrokes As Integer = HasChars(ThisWord, EndstrokeChars)
            Dim ActualWordLength As Integer = Len(ThisWord) - (countAnchor + countEndstrokes) ' This measures the length of the word minus any special characters
            ' This is required to get the correct length of crossing out character for the error word
            Dim LengthMeasureWord As String = ""
            Dim OriginalLength As Integer = 0

            If ActualWordLength < 6 And ActualWordLength > 0 Then ' Len(ThisWord) < 6 And Len(ThisWord) > 0 Then
                If Rnd(w) < 1 / CrossoutFrequency Then
                    If CheckNoIllegalWordCharacters(ThisWord) And IsZeroSpaceChar = False Then
                        ' At this point we have decided that this word is going to recieve an error character and stroke
                        Dim badword As String = ThisWord.Replace("​", "") ' remove zero width space characters from the badword prior to replacement
                        Dim checkword As String = badword
                        ' Get a copy of the word back by descriptalizing it 
                        Dim OriginalWord As String = Descriptalize(badword)
                        LengthMeasureWord = OriginalWord.Replace(" ", "") ' Remove the spaces from the original word
                        LengthMeasureWord = StripZeroWidthChars(OriginalWord) ' Remove zero width chars
                        OriginalLength = Len(LengthMeasureWord)
                        Dim SwappedWord As String = ""
                        Dim lengthReduce As Integer = countAnchor + countEndstrokes
                        If badword.Contains("​") Then
                            badword = badword ' looking for a word with a zero width space character inside it
                        End If
                        If OriginalLength > 5 Then GoTo SkipThisError
                        If Len(ThisWord) < 2 Then
                            ThisWord = ThisWord
                        End If

                        If CheckAllLower(OriginalWord) Then
                            Select Case True
                                Case Rulel1.CheckMatch(OriginalWord)
                                    SwappedWord = Rulel1.SwapMatch(OriginalWord)
                                    NewRuleApplied = True
                                Case Rulel2.CheckMatch(OriginalWord)
                                    SwappedWord = Rulel2.SwapMatch(OriginalWord)
                                    NewRuleApplied = True
                                Case Rulel3.CheckMatch(OriginalWord)
                                    SwappedWord = Rulel3.SwapMatch(OriginalWord)
                                    NewRuleApplied = True
                                Case Rulel4.CheckMatch(OriginalWord)
                                    SwappedWord = Rulel4.SwapMatch(OriginalWord)
                                    NewRuleApplied = True
                                Case Rulel5.CheckMatch(OriginalWord)
                                    SwappedWord = Rulel5.SwapMatch(OriginalWord)
                                    NewRuleApplied = True
                                Case Rulel6.CheckMatch(OriginalWord)
                                    SwappedWord = Rulel6.SwapMatch(OriginalWord)
                                    NewRuleApplied = True
                            End Select
                        End If

                        ' Exception detection goes here

                        ' Not all lower case
                        If CheckAllLower(OriginalWord) = False Then
                            ' This is here to stop the scriptalizer processing any errors (new or classic style) on any words who are not all lower case
                            ' as these have been determined to not be working well during testing
                            GoTo SkipThisError
                        End If

                        ' Not alphanumeric
                        If isAlpha(OriginalWord) = False Then
                            GoTo SkipThisError ' Cant process words with special characters in them
                        End If

                        ' Maybe
                        If NewRuleApplied Then
                            ' Take new word with swapped character and rescriptalize it...
                            ' Make a new instance of the scriptalizer to call to avoid resetting any of the global variables in this call :)
                            Dim Rescriptalizer As New Scriptalizer
                            SwappedWord = Rescriptalizer.Scriptalize(SwappedWord, ThisConfig, ConfigTypes.ConfigData, 0) ' we are only to scriptalize this 1 word and so we pass 0 in as error freq to avoid ending up inside this loop again :)
                            'SwappedWord = Left(SwappedWord, SwappedWord.Length - 2) ' Here we attempt to trim the trailing space off the recursive scriptalizer call
                            SwappedWord = StripZeroWidthChars(SwappedWord) ' New function to get rid of the zero width space chars as they mess up the processing later on
                            badword = SwappedWord

                            ' In here you should re-calculate the anchor chars for the rescriptalized word now
                            countAnchor = HasChars(SwappedWord, AnchorChars)
                            countEndstrokes = HasChars(SwappedWord, EndstrokeChars)
                            ActualWordLength = Len(SwappedWord) - (countAnchor + countEndstrokes)

                        End If

                        Dim newchar As String
                        Dim newBadWord As String

                        ' This bit should work as before as it was lifted from original function
                        If Not NewRuleApplied Then
                            ' old rules apply, the new rules for the error have not been applied and so we fall back to the original algorithm
                            newchar = Chr(MyRandom.Next(Asc("a"), Asc("z"))) '' get a new random character
                            Dim i As Integer = 0
                            badword = ThisWord ' reassigning this here if it is not a new rule error word should restore the original functionality
                            'newBadWord = ThisWord

                            newBadWord = ReplaceOneCharacter(ThisWord, FilterCharacters) ' new error word processing script that avoids processing the anchor characters
                            badword = newBadWord

                        End If

                        ' Get length of the word minus the special characters for an accurate cross out char
                        Dim newword As String = New String(ChrW(CrossoutChars(OriginalLength - 1)), 1) & badword & ThisWord
                        If OriginalLength = 2 Then
                            OriginalWord = OriginalWord
                        End If
                        'words(w) = New String(ChrW(CrossoutChars(OriginalLength - 1)), 1) & badword & " " & ThisWord

                        words(w) = newword

                        bReplaced = True
SkipThisError:
                    End If
                End If
            End If

        Next

        ' if replacements have been made then join the words back up to the original array and return the modified string
        If bReplaced Then
            Return Join(words, " ")
        End If

        ' When no replacements have been made return the original input
        Return sInput

    End Function

    '    Private Function CrossingsOut2(ByVal sInput As String) As String
    '        ' this function is to replace the original crossing out function as the original functionality has been superceded
    '        ' by a new request from andrew, where the behaviour was significantly different from the old rules and hence
    '        ' it warranted an entirely new function being created instead of reworking the old one

    '        'The general working order of the function is described here
    '        '
    '        ' Test for words that are either all lower case or all upper case
    '        ' Words that do not above criteria will not be considered for the rest of the function
    '        '
    '        ' Considering either upper or lower case test for the following
    '        ' (Note - for all match cases, the crossing out character will be added after, im just avoiding writing it at the end of every check condition)
    '        '
    '        ' check for word with u then replace first u with o
    '        ' check for word with o then replace first o with u
    '        ' check for word with a then replace first a with e
    '        ' check for word with e then replace first e with a
    '        ' for words with no vowels, replace the first y with i
    '        ' if no vowels and no y's then continue to process the word as error in the previous manner
    '        '
    '        ' Still to check with andrew, if the word has multiple vowels in, then do we substitute all of the cases or just only one sub per word?
    '        '

    '        ' Todo

    '        ' Create a rule system for adding the check and replace in the error word (similar to the way that letter rules for subs are handled)
    '        ' This is in case in the future we want to add more rules based on additional requirements, then we can just simply update the rules for what to look for and what to replace

    '        ' Modify the function call to CrossingsOut to take a single word as the input and return. We will process the words in here and if no rules are found to match then we fall back to original processing

    '        ' Add the skeleton of the crossing out word processing here to grab the words out of the process text and parse them for rule matches

    '        ' Hookup to unit tests and feed the function with some values to determine accuracy
    '        ' Hookup the DLL to test web api to see the results for the site DLL
    '        ' Check the uprevved dll with the desktop scriptalizer app (ask the question if it is desired to update the desktop app with the new dll)
    '        ' Get the dll loaded onto the test site (find the details for where that lives again, i think its one that you made), and get andrew to test it
    '        ' Confirm all working ok, rework where required and then issue

    '        ' since the words are already scriptalized when we get in here there are a few more extra steps required before processing
    '        ' Decide to pick a word for applying error function
    '        ' Make a copy of the word as is
    '        ' Descriptalize a copy of the word to get the plain english represetation
    '        ' Check for the new rules applying to the word
    '        ' If a new rule is found then mark the position of the character to be replaced
    '        ' Replace the character with the substitute
    '        ' Switch the new character into the original word in the correct location
    '        ' Output this and continue the function

    '        ' Lower case rules
    '        Dim Rulel1 As ErrorRule = New ErrorRule("u", "o")
    '        Dim Rulel2 As ErrorRule = New ErrorRule("o", "u")
    '        Dim Rulel3 As ErrorRule = New ErrorRule("a", "e")
    '        Dim Rulel4 As ErrorRule = New ErrorRule("e", "a")
    '        Dim Rulel5 As ErrorRule = New ErrorRule("y", "i")

    '        ' upper case rules
    '        Dim Ruleu1 As ErrorRule = New ErrorRule("U", "O")
    '        Dim Ruleu2 As ErrorRule = New ErrorRule("O", "U")
    '        Dim Ruleu3 As ErrorRule = New ErrorRule("A", "E")
    '        Dim Ruleu4 As ErrorRule = New ErrorRule("E", "A")
    '        Dim Ruleu5 As ErrorRule = New ErrorRule("Y", "I")

    '        Dim sOutput As String = String.Empty
    '        Dim words As String() = sInput.Split(" ")
    '        Dim bReplaced As Boolean = False
    '        Dim NewRuleApplied As Boolean = False
    '        Dim IsZeroSpaceChar As Boolean = False
    '        Dim NewRuleIsUpperCase As Boolean = False

    '        Randomize(Now.Millisecond)
    '        For w As Integer = 0 To words.Length - 1
    '            NewRuleApplied = False ' Prevent this variable from being still set from a previous call
    '            IsZeroSpaceChar = False
    '            Dim ThisWord As String = words(w)
    '            If ThisWord = "​" Then IsZeroSpaceChar = True ' This is a special comparison that has a zero width space in the string brackets. If you dont believe it tab along the commas with an arrow key

    '            ' At this point we need to work out if the word has any anchor chars in it and discount them from the length calculation
    '            Dim countAnchor As Integer = HasChars(ThisWord, AnchorChars)
    '            Dim countEndstrokes As Integer = HasChars(ThisWord, EndstrokeChars)
    '            Dim ActualWordLength As Integer = Len(ThisWord) - (countAnchor + countEndstrokes) ' This measures the length of the word minus any special characters
    '            ' This is required to get the correct length of crossing out character for the error word
    '            Dim LengthMeasureWord As String = ""
    '            Dim OriginalLength As Integer = 0

    '            If ActualWordLength < 6 And ActualWordLength > 0 Then ' Len(ThisWord) < 6 And Len(ThisWord) > 0 Then
    '                If Rnd(w) < 1 / CrossoutFrequency Then
    '                    If CheckNoIllegalWordCharacters(ThisWord) And IsZeroSpaceChar = False Then
    '                        ' At this point we have decided that this word is going to recieve an error character and stroke
    '                        Dim badword As String = ThisWord
    '                        Dim checkword As String = badword
    '                        ' Get a copy of the word back by descriptalizing it 
    '                        Dim OriginalWord As String = Descriptalize(badword)
    '                        LengthMeasureWord = OriginalWord.Replace(" ", "") ' Remove the spaces from the original word
    '                        LengthMeasureWord = StripZeroWidthChars(OriginalWord) ' Remove zero width chars
    '                        OriginalLength = Len(LengthMeasureWord)
    '                        Dim SwappedWord As String = ""
    '                        Dim lengthReduce As Integer = countAnchor + countEndstrokes
    '                        If OriginalLength > 5 Then GoTo SkipThisError
    '                        If Len(ThisWord) < 2 Then
    '                            ThisWord = ThisWord
    '                        End If

    '                        If CheckAllLower(OriginalWord) Then
    '                            Select Case True
    '                                Case Rulel1.CheckMatch(OriginalWord)
    '                                    SwappedWord = Rulel1.SwapMatch(OriginalWord)
    '                                    NewRuleApplied = True
    '                                Case Rulel2.CheckMatch(OriginalWord)
    '                                    SwappedWord = Rulel2.SwapMatch(OriginalWord)
    '                                    NewRuleApplied = True
    '                                Case Rulel3.CheckMatch(OriginalWord)
    '                                    SwappedWord = Rulel3.SwapMatch(OriginalWord)
    '                                    NewRuleApplied = True
    '                                Case Rulel4.CheckMatch(OriginalWord)
    '                                    SwappedWord = Rulel4.SwapMatch(OriginalWord)
    '                                    NewRuleApplied = True
    '                                Case Rulel5.CheckMatch(OriginalWord)
    '                                    SwappedWord = Rulel5.SwapMatch(OriginalWord)
    '                                    NewRuleApplied = True
    '                            End Select
    '                        End If

    '                        If CheckAllUpper(OriginalWord) Then
    '                            Select Case True
    '                                Case Ruleu1.CheckMatch(OriginalWord)
    '                                    SwappedWord = Ruleu1.SwapMatch(OriginalWord)
    '                                    NewRuleApplied = True
    '                                    NewRuleIsUpperCase = True
    '                                Case Ruleu2.CheckMatch(OriginalWord)
    '                                    SwappedWord = Ruleu2.SwapMatch(OriginalWord)
    '                                    NewRuleApplied = True
    '                                    NewRuleIsUpperCase = True
    '                                Case Ruleu3.CheckMatch(OriginalWord)
    '                                    SwappedWord = Ruleu3.SwapMatch(OriginalWord)
    '                                    NewRuleApplied = True
    '                                    NewRuleIsUpperCase = True
    '                                Case Ruleu4.CheckMatch(OriginalWord)
    '                                    SwappedWord = Ruleu4.SwapMatch(OriginalWord)
    '                                    NewRuleApplied = True
    '                                    NewRuleIsUpperCase = True
    '                                Case Ruleu5.CheckMatch(OriginalWord)
    '                                    SwappedWord = Ruleu5.SwapMatch(OriginalWord)
    '                                    NewRuleApplied = True
    '                                    NewRuleIsUpperCase = True
    '                            End Select
    '                        End If

    '                        ' Maybe
    '                        If NewRuleApplied Then
    '                            ' Take new word with swapped character and rescriptalize it...
    '                            ' Make a new instance of the scriptalizer to call to avoid resetting any of the global variables in this call :)
    '                            Dim Rescriptalizer As New Scriptalizer
    '                            SwappedWord = Rescriptalizer.Scriptalize(SwappedWord, ThisConfig, ConfigTypes.ConfigData, 0) ' we are only to scriptalize this 1 word and so we pass 0 in as error freq to avoid ending up inside this loop again :)
    '                            'SwappedWord = Left(SwappedWord, SwappedWord.Length - 2) ' Here we attempt to trim the trailing space off the recursive scriptalizer call
    '                            SwappedWord = StripZeroWidthChars(SwappedWord) ' New function to get rid of the zero width space chars as they mess up the processing later on
    '                            badword = SwappedWord

    '                            ' In here you should re-calculate the anchor chars for the rescriptalized word now
    '                            countAnchor = HasChars(SwappedWord, AnchorChars)
    '                            countEndstrokes = HasChars(SwappedWord, EndstrokeChars)
    '                            ActualWordLength = Len(SwappedWord) - (countAnchor + countEndstrokes)

    '                        End If


    '                        ' This bit should work as before as it was lifted from original function
    '                        If Not NewRuleApplied Then
    '                            ' old rules apply, the new rules for the error have not been applied and so we fall back to the original algorithm
    '                            Dim newchar As String = Chr(MyRandom.Next(Asc("a"), Asc("z"))) '' get a new random character
    '                            Dim i As Integer = 0
    '                            badword = ThisWord ' reassigning this here if it is not a new rule error word should restore the original functionality

    '                            badword = ReplaceOneCharacter(ThisWord, FilterCharacters) ' new error word processing script that avoids processing the anchor characters

    '                        End If

    '                        ' Get length of the word minus the special characters for an accurate cross out char
    '                        Dim newword As String = New String(ChrW(CrossoutChars(OriginalLength - 1)), 1) & badword & " " & ThisWord
    '                        'words(w) = New String(ChrW(CrossoutChars(OriginalLength - 1)), 1) & badword & " " & ThisWord
    '                        words(w) = newword

    '                        bReplaced = True
    'SkipThisError:
    '                    End If
    '                End If
    '            End If

    '        Next

    '        ' if replacements have been made then join the words back up to the original array and return the modified string
    '        If bReplaced Then
    '            Return Join(words, " ")
    '        End If

    '        ' When no replacements have been made return the original input
    '        Return sInput

    '    End Function

    Public Function StripZeroWidthChars(ByRef word As String) As String
        Dim newword As String
        newword = word.Replace("​", "")
        Return newword
    End Function

    ''' <summary>
    ''' Take an input word and find a random character in the word to replace with another random character. The character to get replaced must not match any of the filter chars supplied
    ''' </summary>
    ''' <param name="word">The word to replace a charcter in</param>
    ''' <param name="filter">Array of filters to check the input word for when selecting a replacement character</param>
    ''' <returns>The original word with 1 character replaced and the special charcters that were filtered still in the original location </returns>
    Public Function ReplaceOneCharacter(ByRef word As String, ByRef filter As Integer()) As String
        Dim wlen As Integer = Len(word)
        Dim RPos As Integer
        Dim SelectionFound As Boolean = False
        Dim carr As Char() = word.ToCharArray()
        Dim arr As Integer()
        ReDim arr(Len(carr) - 1)
        Dim InterruptCount As Integer = 0
        For a = 0 To Len(carr) - 1 ' this converts each of the characters in the string array into their unicode byte value equivalent
            arr(a) = AscW(carr(a)) ' this is for checking the filter chars against the selection char 
        Next
        Dim charrand As Char

        ' Step 1 select a random character to replace
        ' Step 2 check the selected character does not match any of the input filter strings
        ' Step 3 if the selected character matches a filter return to step 1
        ' Step 4 select a random replacement char to apply for the selected char
        ' Step 5 check the replace char doesnt match what was there previously. if same as original retutn to step 4 and reselect
        ' Stpe 6 put the substitute in the word, put it back to a string and then return it to caller

        Do
            ' Step 1
            RPos = MyRandom.Next(0, wlen)
            If RPos = wlen Then RPos = wlen - 1 ' makes sure the array access doesnt go out of bounds on the upper limit
            SelectionFound = True
            InterruptCount += 1
            ' Step 2
            For Each i In filter
                If arr(RPos) = i Then SelectionFound = False
            Next
        Loop Until SelectionFound = True Or InterruptCount > 999 ' If Step 2 is complete the execution will drop out of here next

        If InterruptCount > 999 Then Return word ' we cant find a replacement for this word so we stop processing and just return the original word unchanged

        InterruptCount = 0 ' reset for next loop

        Do
            ' Step 4
            charrand = Chr(MyRandom.Next(Asc("a"), Asc("z")))
            SelectionFound = True
            InterruptCount += 1
            ' Step 5
            If carr(RPos).ToString = charrand Then SelectionFound = False
        Loop Until SelectionFound = True Or InterruptCount > 999

        If InterruptCount > 999 Then Return word ' same catch as above, couldnt find a substitute character for the word so we just return original

        ' Step 6
        carr(RPos) = charrand
        Dim newWord As String = New String(carr)

        Return newWord

    End Function


    ''' <summary>
    ''' We are checking here if the word contains all lower case characters
    ''' </summary>
    ''' <param name="word">string containing the word to check for lowercase characters</param>
    ''' <returns>True if the word is all lower case, false if not</returns>
    Public Function CheckAllLower(ByRef word As String) As Boolean
        Dim result As Boolean = True
        Dim charArray() As Char = word.ToCharArray()
        For Each chr As Char In charArray
            If Char.IsUpper(chr) Then
                result = False
                Exit For
            End If
        Next
        Return result
    End Function

    ''' <summary>
    ''' We are checking here if the word contains all upper case characters
    ''' </summary>
    ''' <param name="word">string containing the word to check for uppercase characters</param>
    ''' <returns>True if the word is all upper case, false if not</returns>
    Public Function CheckAllUpper(ByRef word As String) As Boolean
        Dim result As Boolean = True
        Dim charArray() As Char = word.ToCharArray()
        For Each chr As Char In charArray
            If Char.IsLower(chr) Then
                result = False
                Exit For
            End If
        Next
        Return result
    End Function


    ''' <summary>
    ''' This is the original crossings out function that has been deprecated in version 6.4. Left in here as a reference to how it was done before
    ''' On debug of the new version it was found out that there were in fact many bugs in the original functionality hence almost none of it remains in the newest version
    ''' </summary>
    ''' <param name="sInput"></param>
    ''' <returns></returns>
    Private Function CrossingsOut(ByVal sInput As String) As String
        Dim sOutput As String = String.Empty
        Dim words As String() = sInput.Split(" ")
        Dim iCounter As Integer = 0
        Dim bReplaced As Boolean = False
        Randomize(Now.Millisecond)
        For w As Integer = 0 To words.Length - 1
            Dim ThisWord As String = words(w)
            If Len(ThisWord) < 6 And Len(ThisWord) > 0 Then
                If Rnd(w) < 1 / CrossoutFrequency Then
                    ' check if any punctuation characters are in this word before applying the rule
                    If CheckNoIllegalWordCharacters(ThisWord) Then
                        Dim badword As String = ThisWord
                        Dim newchar As String = Chr(MyRandom.Next(Asc("a"), Asc("z"))) '' get a new random character
                        Dim i As Integer = 0
                        While (Not Mid(badword, MyRandom.Next(1, badword.Length), 1) = newchar) And (i < 3) '' while the existing = new, loop    
                            newchar = Chr(MyRandom.Next(Asc("a"), Asc("z")))                                '' and try again
                            i += 1
                        End While
                        Mid(badword, MyRandom.Next(1, badword.Length), 1) = newchar    '' replace random character
                        ''words(w) = New String(ChrW(CrossoutChars(Len(ThisWord) - 1)), Len(ThisWord)) & badword & " " & ThisWord  '' fix Feb 2021
                        words(w) = New String(ChrW(CrossoutChars(Len(ThisWord) - 1)), 1) & badword & " " & ThisWord                '' fix Feb 2021

                        bReplaced = True
                    End If
                End If
            End If
        Next
        If bReplaced Then
            Return Join(words, " ")
        End If

        Return sInput
    End Function

    Private Function ProcessAllSingleLetters(ByVal sInput As String) As String

        Dim sOutput As String = sInput

        If fontVersion >= 6 Then
            sOutput = ProcessSingleLetter(sOutput, "a", {97, 9532, 9567, 9566, 1055, 1056, 1057})
            sOutput = ProcessSingleLetter(sOutput, "b", {98, 9562, 1058})
            sOutput = ProcessSingleLetter(sOutput, "c", {99, 9556, 9577, 1059, 1060})
            sOutput = ProcessSingleLetter(sOutput, "d", {100, 9568, 9574, 1061, 1062})
        Else
            sOutput = ProcessSingleLetter(sOutput, "a", {97, 9532, 9567, 9566})
            sOutput = ProcessSingleLetter(sOutput, "b", {98, 9562})
            sOutput = ProcessSingleLetter(sOutput, "c", {99, 9556, 9577})
            sOutput = ProcessSingleLetter(sOutput, "d", {100, 9568, 9574})
        End If

        If fontVersion < 4.0 Then
            sOutput = ProcessSingleLetter(sOutput, "e", {101, 9552, 9580, 9575})
        Else
            If fontVersion >= 6 Then
                sOutput = ProcessSingleLetter(sOutput, "e", {101, 9552, 9580, 9575, 1063, 1064, 1065})
            Else
                sOutput = ProcessSingleLetter(sOutput, "e", {101, 9552, 9580, 9575})
            End If
        End If

        If fontVersion >= 6 Then
            sOutput = ProcessSingleLetter(sOutput, "f", {102, 9572, 9576, 1066, 1067})
            sOutput = ProcessSingleLetter(sOutput, "g", {103, 9561, 9573, 1068, 1069})
            sOutput = ProcessSingleLetter(sOutput, "h", {104, 9554, 9560, 1070, 1071})
            sOutput = ProcessSingleLetter(sOutput, "i", {105, 9555, 9578, 9579, 1072, 1073, 1074})
            sOutput = ProcessSingleLetter(sOutput, "j", {106, 9496, 1075})
            sOutput = ProcessSingleLetter(sOutput, "k", {107, 9484, 1076})
            sOutput = ProcessSingleLetter(sOutput, "l", {108, 9604, 9608, 1077, 1078})
            sOutput = ProcessSingleLetter(sOutput, "m", {109, 9612, 9616, 1079, 1080})
        Else
            sOutput = ProcessSingleLetter(sOutput, "f", {102, 9572, 9576})
            sOutput = ProcessSingleLetter(sOutput, "g", {103, 9561, 9573})
            sOutput = ProcessSingleLetter(sOutput, "h", {104, 9554, 9560})
            sOutput = ProcessSingleLetter(sOutput, "i", {105, 9555, 9578, 9579})
            sOutput = ProcessSingleLetter(sOutput, "j", {106, 9496})
            sOutput = ProcessSingleLetter(sOutput, "k", {107, 9484})
            sOutput = ProcessSingleLetter(sOutput, "l", {108, 9604, 9608})
            sOutput = ProcessSingleLetter(sOutput, "m", {109, 9612, 9616})
        End If

        If fontVersion < 5.0 Then
            sOutput = ProcessSingleLetter(sOutput, "n", {110, 9600, 9787})
        Else
            If fontVersion >= 6 Then
                sOutput = ProcessSingleLetter(sOutput, "n", {110, 8471, 9600, 9787, 1081, 1082})
            Else
                sOutput = ProcessSingleLetter(sOutput, "n", {110, 8471, 9600, 9787})
            End If
        End If

        If fontVersion >= 6 Then
            sOutput = ProcessSingleLetter(sOutput, "o", {111, 9829, 9830, 1083, 1084})
            sOutput = ProcessSingleLetter(sOutput, "p", {112, 9824, 9827, 1085, 1086})
            sOutput = ProcessSingleLetter(sOutput, "q", {113, 1087}) ' Added on 20/03/2024 - For some reason q was never added to the V6 font processing so has never been here!
            sOutput = ProcessSingleLetter(sOutput, "r", {114, 9675, 9688, 1088, 1089})
            sOutput = ProcessSingleLetter(sOutput, "s", {115, 9689, 9792, 9794, 1090, 1091, 1092})
            sOutput = ProcessSingleLetter(sOutput, "t", {116, 9788, 9834, 9835, 1093, 1094, 1095})
            sOutput = ProcessSingleLetter(sOutput, "u", {117, 9658, 9668, 1096, 1097})
            sOutput = ProcessSingleLetter(sOutput, "v", {118, 8597, 1098})
            sOutput = ProcessSingleLetter(sOutput, "w", {119, 9644, 8252, 1099, 1100})
            sOutput = ProcessSingleLetter(sOutput, "x", {120, 8616, 1101})
            sOutput = ProcessSingleLetter(sOutput, "y", {121, 8593, 8595, 1102, 1103})
            sOutput = ProcessSingleLetter(sOutput, "z", {122, 8594, 1105})
        Else
            sOutput = ProcessSingleLetter(sOutput, "o", {111, 9829, 9830})
            sOutput = ProcessSingleLetter(sOutput, "p", {112, 9824, 9827})
            sOutput = ProcessSingleLetter(sOutput, "r", {114, 9675, 9688})
            sOutput = ProcessSingleLetter(sOutput, "s", {115, 9689, 9792, 9794})
            sOutput = ProcessSingleLetter(sOutput, "t", {116, 9788, 9834, 9835})
            sOutput = ProcessSingleLetter(sOutput, "u", {117, 9658, 9668})
            sOutput = ProcessSingleLetter(sOutput, "v", {118, 8597})
            sOutput = ProcessSingleLetter(sOutput, "w", {119, 9644, 8252})
            sOutput = ProcessSingleLetter(sOutput, "x", {120, 8616})
            sOutput = ProcessSingleLetter(sOutput, "y", {121, 8593, 8595})
            sOutput = ProcessSingleLetter(sOutput, "z", {122, 8594})
        End If

        If Not fontVersion < 5.1 Then
            If fontVersion >= 6 Then
                sOutput = ProcessSingleLetter(sOutput, "I", {73, 8745, 8744, 7937})
            Else
                sOutput = ProcessSingleLetter(sOutput, "I", {73, 8745, 8744})
            End If

        End If

        ' Added capital letter processing for V6
        If fontVersion >= 6 Then
            sOutput = ProcessSingleLetter(sOutput, "A", {65, 8615, 8630, 8617})
            sOutput = ProcessSingleLetter(sOutput, "B", {66, 8618})
            sOutput = ProcessSingleLetter(sOutput, "C", {67, 8619, 8620})
            sOutput = ProcessSingleLetter(sOutput, "D", {68, 8621, 8622})
            sOutput = ProcessSingleLetter(sOutput, "E", {69, 8623, 8624, 8625})
            sOutput = ProcessSingleLetter(sOutput, "F", {70, 8626, 8627})
            sOutput = ProcessSingleLetter(sOutput, "G", {71, 8628, 8629})

            If IgnoreCharacters Then
                sOutput = ProcessSingleLetter(sOutput, "H", {72, 7936}) '8362 omitted for word calls
            Else
                sOutput = ProcessSingleLetter(sOutput, "H", {72, 8362, 7936})
            End If

            sOutput = ProcessSingleLetter(sOutput, "J", {74, 7938})
            sOutput = ProcessSingleLetter(sOutput, "K", {75, 7939})
            sOutput = ProcessSingleLetter(sOutput, "L", {76, 7940, 7941})
            sOutput = ProcessSingleLetter(sOutput, "M", {77, 7942, 7943})
            sOutput = ProcessSingleLetter(sOutput, "N", {78, 7944, 7945})
            sOutput = ProcessSingleLetter(sOutput, "O", {79, 7946, 7947})
            sOutput = ProcessSingleLetter(sOutput, "P", {80, 7948, 7949})
            'sOutput = ProcessSingleLetter(sOutput, "Q", {81}) '' Not sure why but this isnt in the list... Will ask andrew
            sOutput = ProcessSingleLetter(sOutput, "R", {82, 7950, 7951})
            sOutput = ProcessSingleLetter(sOutput, "S", {83, 7952, 7953, 7954})
            sOutput = ProcessSingleLetter(sOutput, "T", {84, 7955, 7956, 7957})
            sOutput = ProcessSingleLetter(sOutput, "U", {85, 7960, 7961})
            sOutput = ProcessSingleLetter(sOutput, "V", {86, 7962})
            sOutput = ProcessSingleLetter(sOutput, "W", {87, 7963})
            sOutput = ProcessSingleLetter(sOutput, "X", {88, 7964, 7965})
            sOutput = ProcessSingleLetter(sOutput, "Y", {89, 7968})
            sOutput = ProcessSingleLetter(sOutput, "Z", {90, 7969, 7970})
        End If

        ' Added special character processing for V6
        If fontVersion >= 6 Then
            'sOutput = ProcessSingleLetter(sOutput, " ", {32, 7983, 7984}) ' word wrap problems have caused this function to be moved to its own special subroutine
            sOutput = ProcessSingleLetter(sOutput, "\!", {33, 7985, 7986})
            sOutput = ProcessSingleLetter(sOutput, "'", {39, 7987, 7988})
            sOutput = ProcessSingleLetter(sOutput, """", {34, 7989, 7990}) ' << This could be fun with regex...

            If Not IgnoreCommas Then
                sOutput = ProcessSingleLetter(sOutput, ",", {44, 7991, 7992, 7993}) ' Add logic to skip this feature depending on dll call switch
            End If

            sOutput = ProcessSingleLetter(sOutput, "\.", {46, 7994, 7995, 7996})
            sOutput = ProcessSingleLetter(sOutput, "#", {35, 7997, 7998})
            sOutput = ProcessSingleLetter(sOutput, "\$", {36, 7999, 8000})
            sOutput = ProcessSingleLetter(sOutput, "%", {37, 8001})
            sOutput = ProcessSingleLetter(sOutput, "&", {38, 8002, 8003})
            sOutput = ProcessSingleLetter(sOutput, "\(", {40, 8004})
            sOutput = ProcessSingleLetter(sOutput, "\)", {41, 8005})
            sOutput = ProcessSingleLetter(sOutput, "\*", {42, 8008}) ' << and this one
            sOutput = ProcessSingleLetter(sOutput, "-", {45, 8009})
            sOutput = ProcessSingleLetter(sOutput, "/", {47, 8010})
            sOutput = ProcessSingleLetter(sOutput, ":", {58, 8011})
            sOutput = ProcessSingleLetter(sOutput, ";", {59, 8012, 8013})
            sOutput = ProcessSingleLetter(sOutput, "\?", {63, 8016, 8017})
            sOutput = ProcessSingleLetter(sOutput, "@", {64, 8018, 8019})
            sOutput = ProcessSingleLetter(sOutput, "\\", {92, 8020})
            sOutput = ProcessSingleLetter(sOutput, "£", {163, 8021, 8022})
            sOutput = ProcessSingleLetter(sOutput, "€", {128, 8023, 8025})
        End If

        Return sOutput
    End Function

    Private Function ProcessAllSingleNumbers(sInput As String) As String
        Dim sOutput As String = sInput
        If Not fontVersion < 2 Then
            If fontVersion > 6 Then
                sOutput = ProcessSingleLetter(sOutput, "0", {48, 8359, 1111})
                sOutput = ProcessSingleLetter(sOutput, "1", {49, 8453, 1112})
                sOutput = ProcessSingleLetter(sOutput, "2", {50, 8470, 1113})
                sOutput = ProcessSingleLetter(sOutput, "3", {51, 8532, 1114})
                sOutput = ProcessSingleLetter(sOutput, "4", {52, 8539, 1115})
                sOutput = ProcessSingleLetter(sOutput, "5", {53, 8540, 1116})
                sOutput = ProcessSingleLetter(sOutput, "6", {54, 8541, 1118})
                sOutput = ProcessSingleLetter(sOutput, "7", {55, 8542, 1119})
                sOutput = ProcessSingleLetter(sOutput, "8", {56, 8710, 1168})
                sOutput = ProcessSingleLetter(sOutput, "9", {57, 8725, 1169})
            Else
                sOutput = ProcessSingleLetter(sOutput, "0", {48, 8359})
                sOutput = ProcessSingleLetter(sOutput, "1", {49, 8453})
                sOutput = ProcessSingleLetter(sOutput, "2", {50, 8470})
                sOutput = ProcessSingleLetter(sOutput, "3", {51, 8532})
                sOutput = ProcessSingleLetter(sOutput, "4", {52, 8539})
                sOutput = ProcessSingleLetter(sOutput, "5", {53, 8540})
                sOutput = ProcessSingleLetter(sOutput, "6", {54, 8541})
                sOutput = ProcessSingleLetter(sOutput, "7", {55, 8542})
                sOutput = ProcessSingleLetter(sOutput, "8", {56, 8710})
                sOutput = ProcessSingleLetter(sOutput, "9", {57, 8725})
            End If
        End If
        Return sOutput
    End Function

    Private Function ProcessSecondOfPair(ByVal sInput As String, letter As String, chars As Integer()) As String
        Dim MatchEval As New MatchEvaluator(AddressOf Replace2ndOfPair)
        replaceoptions = chars
        Return Regex.Replace(sInput, letter & letter, MatchEval, RegexOptions.Multiline)
    End Function

    Private Function ProcessSingleLetter(ByVal sInput As String, letter As String, newchar As Integer()) As String
        Return LoopAndReplaceRandom(sInput, letter, newchar)
    End Function

    Private Function ProcessSpaceCharacter(ByVal sInput As String, letter As String, newchar As Integer()) As String
        Return LoopAndReplaceRandomSpaceSpecial(sInput, letter, newchar)
    End Function

    Private Function ProcessPairs(ByVal sInput As String, sPair As String, newchar As Integer()) As String
        Return LoopAndReplaceRandom(sInput, sPair, newchar)
    End Function

    Private Function ProcessNumberPairs(ByVal sInput As String, sNumber As String, newchar As Integer()) As String
        Return LoopAndReplaceToggle(sInput, sNumber & sNumber, newchar)
    End Function

    Private Function ProcessNumberPairs(ByVal sInput As String, sNumber As String, newchar As Integer(), HasTriples As Boolean) As String
        Return LoopAndReplaceToggle(sInput, sNumber & sNumber, newchar, True)
    End Function

    Private Function ProcessNumberTriples(ByVal sInput As String, sNumber As String, newchar As Integer()) As String
        Return LoopAndReplaceTriple(sInput, sNumber & sNumber & sNumber, newchar)
    End Function

    Private Function ProcessWordStart(ByVal sInput As String, sLetter As String, newchar As Integer(), includeanchor As Boolean) As String
        '' NEGATIVE char values indicate to TOGGLE between rather than to randomise
        Dim sOutput As String = String.Empty
#If StringBuilder Then
        Dim find As New StringBuilder("(\s" & sLetter & "|^" & sLetter)
        For i As Integer = 0 To AnchorChars.Length - 1
            find.Append("|\" & ChrW(AnchorChars(i)) & sLetter)
        Next
        find.Append(")")
#Else
        Dim find As String = "(\s" & sLetter & "|^" & sLetter
        For i As Integer = 0 To AnchorChars.Length - 1
            find &= "|\" & ChrW(AnchorChars(i)) & sLetter
        Next
        find &= ")"
#End If
        KeepStartChar = True
        If newchar(0) > 0 Then ' randomise
            sOutput = LoopAndReplaceRandom(sInput, find.ToString(), newchar)
            KeepStartChar = False '' Turn off the keepstart flag
            Return sOutput
        End If
        ' The code after this line would appear to not get used as the previous function will always return when the correct arguments have been supplied
        ' Applied a debug stop here in case an instance occurs where it would have - check all usages of this function!
        For i As Integer = 0 To newchar.Length - 1
            newchar(i) = 0 - newchar(i)
        Next
        Return LoopAndReplaceAlternate(sInput, find.ToString(), newchar)
    End Function

    Private Function ProcessWordEnd(ByVal sInput As String, sLetter As String, newchar As Integer(), includeend As Boolean) As String
        Dim sOutput As String = String.Empty
#If StringBuilder Then
        Dim find As New StringBuilder(sLetter & "(\s|$")
        For i As Integer = 0 To EndstrokeChars.Length - 1
            find.Append("|\" & ChrW(EndstrokeChars(i)))
        Next
        find.Append(")")
#Else
        Dim find As String = sLetter & "(\s|$"
        For i As Integer = 0 To EndstrokeChars.Length - 1
            find &= "|\" & ChrW(EndstrokeChars(i))
        Next
        find &= ")"
#End If
        ' for future readers of this code the regex expression built at this point is contained in the variable find
        ' and looks like this "e(\s|$|\│|\┤)"
        ' and means this search for e and (\s= find whitespace | OR $=end of string | OR \ not sure what this means | OR endstrokechar 1 │ | OR endstrokechar 2 ┤)

        KeepEndChar = True
        '' NEGATIVE char values indicate to TOGGLE between rather than to randomise
        If newchar(0) > 0 Then
            sOutput = LoopAndReplaceRandom(sInput, find.ToString(), newchar) ' "word end" includes punctuation
            KeepEndChar = False '' Turn off the keepend flag
            Return sOutput
        End If

        For i As Integer = 0 To newchar.Length - 1
            newchar(i) = 0 - newchar(i)
        Next
        sOutput = LoopAndReplaceAlternate(sInput, find.ToString(), newchar)
        KeepEndChar = False  '' Turn off the keepend flag
        Return sOutput
    End Function

#Region "RegExpIterators"
    Private Function LoopAndReplaceRandom(ByVal sInput As String, ByVal Find As String, ByVal Replace As Integer()) As String
        Dim MatchEval As New MatchEvaluator(AddressOf ReplaceRandom)
        replaceoptions = Replace
        Return Regex.Replace(sInput, Find, MatchEval, RegexOptions.Multiline)
    End Function

    Private Function LoopAndReplaceRandomSpaceSpecial(ByVal sInput As String, ByVal Find As String, ByVal Replace As Integer()) As String
        Dim MatchEval As New MatchEvaluator(AddressOf ReplaceRandomSpaceSpecial)
        replaceoptions = Replace
        Return Regex.Replace(sInput, Find, MatchEval, RegexOptions.Multiline)
    End Function

    Private Function LoopAndReplaceToggle(ByVal sInput As String, ByVal Find As String, ByVal Replace As Integer()) As String
        If Not Replace.Length = 2 Then ' should never be allowed
            If Replace(0) < 256 Then
                sInput = Regex.Replace(sInput, Find, Chr(Replace(0)), RegexOptions.Multiline)
            Else
                sInput = Regex.Replace(sInput, Find, ChrW(Replace(0)), RegexOptions.Multiline)
            End If
        End If
        Dim MatchEval As New MatchEvaluator(AddressOf ReplaceToggle)
        replaceoptions = Replace
        Return Regex.Replace(sInput, Find, MatchEval, RegexOptions.Multiline)
    End Function

    Private Function LoopAndReplaceToggle(ByVal sInput As String, ByVal Find As String, ByVal Replace As Integer(), HasTriples As Boolean) As String
        If Not Replace.Length = 3 Then ' should never be allowed
            If Replace(0) < 256 Then
                sInput = Regex.Replace(sInput, Find, Chr(Replace(0)), RegexOptions.Multiline)
            Else
                sInput = Regex.Replace(sInput, Find, ChrW(Replace(0)), RegexOptions.Multiline)
            End If
        End If
        Dim MatchEval As New MatchEvaluator(AddressOf ReplaceToggle)
        replaceoptions = Replace
        ThisHasTriples = HasTriples
        Return Regex.Replace(sInput, Find, MatchEval, RegexOptions.Multiline)
    End Function

    Private Function LoopAndReplaceTriple(ByVal sInput As String, ByVal Find As String, ByVal Replace As Integer()) As String
        If Not Replace.Length = 3 Then ' should never be allowed
            If Replace(0) < 256 Then
                sInput = Regex.Replace(sInput, Find, Chr(Replace(0)), RegexOptions.Multiline)
            Else
                sInput = Regex.Replace(sInput, Find, ChrW(Replace(0)), RegexOptions.Multiline)
            End If
        End If
        Dim MatchEval As New MatchEvaluator(AddressOf ReplaceTriple)
        replaceoptions = Replace
        Return Regex.Replace(sInput, Find, MatchEval, RegexOptions.Multiline)
    End Function

    Private Function LoopAndReplaceAlternate(ByVal sInput As String, ByVal Find As String, ByVal Replace As Integer()) As String

        If fontVersion >= 6 Then
            If Replace.Length > 2 Then
                ' nothing required in here, we are just skipping logic that doesnt apply to this font version
            Else
                If Not Replace.Length = 2 Then ' should never be allowed
                    If Replace(0) < 256 Then
                        sInput = Regex.Replace(sInput, Find, Chr(Replace(0)), RegexOptions.Multiline)
                    Else
                        sInput = Regex.Replace(sInput, Find, ChrW(Replace(0)), RegexOptions.Multiline)
                    End If
                End If
            End If
        Else
            If Not Replace.Length = 2 Then ' should never be allowed
                If Replace(0) < 256 Then
                    sInput = Regex.Replace(sInput, Find, Chr(Replace(0)), RegexOptions.Multiline)
                Else
                    sInput = Regex.Replace(sInput, Find, ChrW(Replace(0)), RegexOptions.Multiline)
                End If
            End If
        End If

        Dim MatchEval As New MatchEvaluator(AddressOf ReplaceAlternate)
        replaceoptions = Replace
        Return Regex.Replace(sInput, Find, MatchEval, RegexOptions.Multiline)

    End Function

    Private Function ReplaceRandom(ByVal m As Match) As String
        Dim sOutput As String = String.Empty

        Randomize(Now.Ticks + randomiser)
        randomiser = (randomiser + 1) Mod 8192
        Dim selchar As Integer = replaceoptions(MyRandom.Next(0, replaceoptions.Length))
        If KeepStartChar Then
            If m.Length > 1 Then '' match may be only 1 character if matching with start-of-string or end-of-string
                sOutput = m.ToString().Substring(0, 1)
            End If
        End If
        If selchar < 256 Then
            sOutput &= Chr(selchar)
        Else
            sOutput &= ChrW(selchar)
        End If
        If KeepEndChar Then
            If m.Length > 1 Then '' match may be only 1 character if matching with start-of-string or end-of-string
                sOutput &= m.ToString().Substring(m.ToString().Length - 1)
            End If
        End If
        Return sOutput
    End Function

    Private Function ReplaceRandomSpaceSpecial(ByVal m As Match) As String
        Dim sOutput As String = String.Empty

        Randomize(Now.Ticks + randomiser)
        randomiser = (randomiser + 1) Mod 8192
        Dim selchar As Integer = replaceoptions(MyRandom.Next(0, replaceoptions.Length))
        If KeepStartChar Then
            If m.Length > 1 Then '' match may be only 1 character if matching with start-of-string or end-of-string
                sOutput = m.ToString().Substring(0, 1)
            End If
        End If
        If selchar < 256 Then
            sOutput &= Chr(selchar)
        Else
            sOutput &= ChrW(selchar)
        End If
        If KeepEndChar Then
            If m.Length > 1 Then '' match may be only 1 character if matching with start-of-string or end-of-string
                sOutput &= m.ToString().Substring(m.ToString().Length - 1)
            End If
        End If
        sOutput = sOutput & ChrW(8203) ' This is a zero width space character to aid in word wrap functionality on text displays

        Return sOutput

    End Function

    Private Function Replace2ndOfPair(ByVal m As Match) As String
        Dim sOutput As String = String.Empty

        Randomize(Now.Ticks + randomiser)
        randomiser = (randomiser + 1) Mod 8192
        Dim selchar As Integer = replaceoptions(MyRandom.Next(0, replaceoptions.Length))
        If m.Length > 1 Then '' should always be > 1
            sOutput = m.ToString().Substring(0, 1)
        End If
        If selchar < 256 Then
            sOutput &= Chr(selchar)
        Else
            sOutput &= ChrW(selchar)
        End If
        Return sOutput
    End Function

    Private Function ReplaceToggle(ByVal m As Match) As String
        Dim selchar0 As Integer = replaceoptions(0)
        Dim selchar1 As Integer = replaceoptions(1)
        Dim selchar2 As Integer
        If ThisHasTriples Then
            ' This will bomb out if you try to call it with a fiont version less than 6 is why its in an if catch
            selchar2 = replaceoptions(2)
        End If
#If StringBuilder Then
        Dim sOutput As New StringBuilder()
#Else
        Dim sOutput As String = String.Empty
#End If
        If KeepStartChar Then
            If m.Length > 1 Then '' match may be only 1 character if matching with start-of-string or end-of-string
#If StringBuilder Then
                sOutput.append(m.ToString().Substring(0, 1))
#Else
                sOutput = m.ToString().Substring(0, 1)
#End If
            End If
        End If
        If selchar0 < 256 Then
#If StringBuilder Then
            sOutput.Append(Chr(selchar0))
#Else
            sOutput &= Chr(selchar0)
#End If
        Else
#If StringBuilder Then
            sOutput.Append(ChrW(selchar0))
#Else
            sOutput &= ChrW(selchar0)
#End If
        End If
        If selchar1 < 256 Then
#If StringBuilder Then
            sOutput.Append(Chr(selchar1))
#Else

            sOutput &= Chr(selchar1)
#End If
        Else
#If StringBuilder Then
            sOutput.Append(ChrW(selchar1))
#Else

            If ThisHasTriples Then
                If UseTripleToggle Then
                    sOutput &= ChrW(selchar1)
                    UseTripleToggle = False
                Else
                    sOutput &= ChrW(selchar2)
                    UseTripleToggle = True
                End If
            Else
                sOutput &= ChrW(selchar1)
            End If


#End If
        End If
        If KeepEndChar Then
            If m.Length > 1 Then '' match may be only 1 character if matching with start-of-string or end-of-string
#If StringBuilder Then
                sOutput.Append(m.ToString().Substring(m.ToString().Length - 1))
#Else
                sOutput &= m.ToString().Substring(m.ToString().Length - 1)
#End If
            End If
        End If
        Return sOutput.ToString()
    End Function

    Private Function ReplaceTriple(ByVal m As Match) As String
        Dim selchar0 As Integer = replaceoptions(0)
        Dim selchar1 As Integer = replaceoptions(1)
        Dim selchar2 As Integer = replaceoptions(2)
        Dim sOutput As String = String.Empty

        If selchar0 < 256 Then
            sOutput &= Chr(selchar0)
        Else
            sOutput &= ChrW(selchar0)
        End If
        If selchar1 < 256 Then
            sOutput &= Chr(selchar1)
        Else
            sOutput &= ChrW(selchar1)
        End If
        If selchar2 < 256 Then
            sOutput &= Chr(selchar2)
        Else
            sOutput &= ChrW(selchar2)
        End If

        Return sOutput.ToString()

    End Function

    Private Function ReplaceAlternate(ByVal m As Match) As String
        Dim selchar As Integer
        Dim sOutput As String = String.Empty

        selchar = replaceoptions(alternator)
        alternator += 1
        If alternator > replaceoptions.Length - 1 Then
            alternator = 0
        End If

        'If fontVersion >= 6 Then

        'End If

        'If alternator Then
        '    selchar = replaceoptions(0)
        'Else
        '    selchar = replaceoptions(1)
        'End If
        'alternator = Not alternator

        If KeepStartChar Then
            If m.Length > 1 Then '' match may be only 1 character if matching with start-of-string or end-of-string
                sOutput = m.ToString().Substring(0, 1)
            End If
        End If
        If selchar < 256 Then
            sOutput &= Chr(selchar)
        Else
            sOutput &= ChrW(selchar)
        End If
        If KeepEndChar Then
            If m.Length > 1 Then '' match may be only 1 character if matching with start-of-string or end-of-string
                sOutput &= m.ToString().Substring(m.ToString().Length - 1)
            End If
        End If
        Return sOutput
    End Function
#End Region

    Public Function Descriptalize(ByVal sInput As String) As String
        '' This function should be updated whenever new glyphs are added. No need for version tests however.
        Dim sOutput As String = sInput
        sOutput = RemoveChars(sOutput, AnchorChars)
        sOutput = RemoveChars(sOutput, EndstrokeChars)
        sOutput = ReplaceChars(sOutput, {9557, 9571, 9553, 9559, 9565, 9564, 9563, 9488, 9492, 9524, 9516, 9500, 9472}, {"on", "or", "os", "oo", "ff", "gg", "ll", "mm", "nn", "pp", "rr", "ss", "tt"})
        sOutput = ReplaceChars(sOutput, {8596, 9650, 9660}, {"th", "th", "th"})
        sOutput = ReplaceChars(sOutput, {9532, 9567, 9566, 9562, 9556, 9577, 9574, 9568, 9552, 9580, 9575, 9572, 9576, 9561, 9573, 9554, 9560}, {"a", "a", "a", "b", "c", "c", "d", "d", "e", "e", "e", "f", "f", "g", "g", "h", "h"})
        sOutput = ReplaceChars(sOutput, {9555, 9579, 9578, 9496, 9484, 9604, 9608, 9612, 9616, 9600}, {"i", "i", "i", "j", "k", "l", "l", "m", "m", "n"})
        sOutput = ReplaceChars(sOutput, {9787, 9829, 9830, 9824, 9827, 167, 9569, 9688, 9675, 9689, 9792, 9794, 9834, 9835, 9788, 9658, 9668, 8597, 9644, 8252, 8616, 8593, 8595, 8594}, {"n", "o", "o", "p", "p", "r", "r", "r", "r", "s", "s", "s", "t", "t", "t", "u", "u", "v", "w", "w", "x", "y", "y", "z"})
        sOutput = ReplaceChars(sOutput, {8592, 8735, 8359, 8453, 8470, 8532, 8539, 8540, 8541, 8542, 8710, 8725}, {"m", "n", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9"})
        sOutput = ReplaceChars(sOutput, {8776, 8800, 8801, 8580, 8224, 8225, 8706, 8240, 8249, 8250, 8721, 8804, 8471, 0, 8486, 8494, 8525, 8526, 8580, 8706}, {"g", "y", "t", "t", "e", "o", "o", "p", "w", "x", "e", "e", "n", "r", "s", "s", "g", "y", "t", "o"})
        sOutput = ReplaceChars(sOutput, {8734, 8747, 8745, 8744}, {"I", "I", "I", "I"})
        sOutput = ReplaceChars(sOutput, {9569, 9570, 9558}, {"r", "s", "s"})


        ' the follwing is added for V6 fonts and above
        sOutput = ReplaceChars(sOutput, {1025, 1026, 1027}, {"r", "s", "s"})
        sOutput = ReplaceChars(sOutput, {1028, 1029, 1030, 1031, 1032, 1033, 1034, 1035, 1036, 1038, 1039, 1040, 1041, 1042}, {"on", "on", "or", "or", "os", "os", "oo", "oo", "ff", "ff", "gg", "gg", "ll", "ll"})
        sOutput = ReplaceChars(sOutput, {1043, 1044, 1045, 1046, 1047, 1048, 1049, 1050, 1051, 1052, 1053, 1054}, {"mm", "mm", "nn", "nn", "pp", "pp", "rr", "rr", "ss", "ss", "tt", "tt"})
        sOutput = ReplaceChars(sOutput, {1055, 1056, 1057, 1058, 1059, 1060, 1061, 1062, 1063, 1064, 1065, 1066, 1067, 1068, 1069}, {"a", "a", "a", "b", "c", "c", "d", "d", "e", "e", "e", "f", "f", "g", "g"})
        sOutput = ReplaceChars(sOutput, {1070, 1071, 1072, 1073, 1074, 1075, 1076, 1077, 1078, 1079, 1080, 1081, 1082, 1083, 1084}, {"h", "h", "i", "i", "i", "j", "k", "l", "l", "m", "m", "n", "n", "o", "o"})
        sOutput = ReplaceChars(sOutput, {1085, 1086, 1087, 1088, 1089, 1090, 1091, 1092, 1093, 1094, 1095, 1096, 1097, 1098}, {"p", "p", "q", "r", "r", "s", "s", "s", "t", "t", "t", "u", "u", "v"})
        sOutput = ReplaceChars(sOutput, {1099, 1100, 1101, 1102, 1103, 1105, 1106, 1107}, {"w", "w", "x", "y", "y", "z", "m", "n"})
        sOutput = ReplaceChars(sOutput, {1108, 1109, 1110}, {"th", "th", "th"})
        sOutput = ReplaceChars(sOutput, {1111, 1112, 1113, 1114, 1115, 1116, 1118, 1119, 1168, 1169}, {"0", "1", "2", "3", "4", "5", "6", "7", "8", "9"})
        sOutput = ReplaceChars(sOutput, {8598, 8599, 8600, 8601, 8602, 8603, 8604, 8605, 8606, 8607, 8608, 8609, 8610, 8611}, {"g", "y", "t", "e", "o", "p", "w", "x", "e", "e", "r", "s", "s", "g"}) ' try again
        sOutput = ReplaceChars(sOutput, {8612, 8613, 8614}, {"y", "t", "o"})
        sOutput = ReplaceChars(sOutput, {8615, 8630, 8617, 8618, 8619, 8620, 8621, 8622, 8623, 8624, 8625, 8626, 8627, 8628, 8629}, {"A", "A", "A", "B", "C", "C", "D", "D", "E", "E", "E", "F", "F", "G", "G"})
        sOutput = ReplaceChars(sOutput, {8362, 7936, 7937, 7938, 7939, 7940, 7941, 7942, 7943, 7944, 7945, 7946, 7947, 7948, 7949}, {"H", "H", "I", "J", "K", "L", "L", "M", "M", "N", "N", "O", "O", "P", "P"})
        sOutput = ReplaceChars(sOutput, {7950, 7951, 7952, 7953, 7954, 7955, 7956, 7957, 7960, 7961, 7962, 7963, 7964, 7965, 7968, 7969, 7970}, {"R", "R", "S", "S", "S", "T", "T", "T", "U", "U", "V", "W", "X", "X", "Y", "Z", "Z"})
        sOutput = ReplaceChars(sOutput, {7971, 7972, 7973, 7974, 7975, 7976, 7977, 7978, 7979, 7980, 7981, 7982}, {"of", "of", "ot", "ot", "ou", "ou", "ve", "ve", "wa", "wa", "wh", "wh"})
        sOutput = ReplaceChars(sOutput, {7983, 7984, 7985, 7986, 7987, 7988, 7989, 7990, 7991, 7992, 7993, 7994, 7995, 7996}, {" ", " ", "!", "!", "'", "'", """", """", ",", ",", ",", ".", ".", "."})
        sOutput = ReplaceChars(sOutput, {7997, 7998, 7999, 8000, 8001, 8002, 8003, 8004, 8005, 8008, 8009, 8010, 8011, 8012, 8013}, {"#", "#", "$", "$", "%", "&", "&", "(", ")", "*", "-", "/", ":", ";", ";"})
        sOutput = ReplaceChars(sOutput, {8016, 8017, 8018, 8019, 8020, 8021, 8022, 8023, 8025}, {"?", "?", "@", "@", "\", "£", "£", "€", "€"})

        ' this has to be called after all the other replacements are done !!
        sOutput = RemoveErrorWords(sOutput, CrossoutChars)

        ' Finally strip the zero width space characters out
        sOutput = RemoveZeroWidthSpaces(sOutput)
        sOutput = sOutput.Replace(ChrW(&H2060).ToString(), String.Empty)

        Return sOutput

    End Function

    Public Function RemoveZeroWidthSpaces(ByRef sinput As String)
        Dim newstr As String
        newstr = sinput.Replace("​", "")
        Return newstr
    End Function


    Public Function RemoveErrorWords(ByRef sinput As String, ByVal chars As Integer()) As String
        ' this function finds any error characters in the string and removes the word from the list
        'Private ReadOnly CrossoutChars As Integer() = {8244, 8354, 8357, 8352, 8353}

        Dim slist As List(Of String) = New List(Of String)
        slist = sinput.Split(" ").ToList()
        Dim nlist As List(Of String) = New List(Of String)
        Dim addflag As Boolean

        For a = 0 To slist.Count - 1
            addflag = True
            Select Case True
                Case slist(a).Contains("‴")
                    addflag = False
                Case slist(a).Contains("₢")
                    addflag = False
                Case slist(a).Contains("₥")
                    addflag = False
                Case slist(a).Contains("₠")
                    addflag = False
                Case slist(a).Contains("₡")
                    addflag = False
                Case slist(a) = "​" ' this is a sero width space character, dont be fooled!
                    addflag = False
                Case slist(a) = "" ' this is am empty string. These have to be removed from the output as well
                    addflag = False
            End Select
            If addflag Then
                nlist.Add(slist(a))
            End If
        Next

        RemoveErrorWords = String.Join(" ", nlist) ' returns the filtered list with spaces added back in

    End Function

    Private Function RemoveChars(ByVal sInput As String, chars As Integer()) As String
        Dim sOutput As String = sInput
        For Each i As Integer In chars
            If i < 256 Then
                sOutput = sOutput.Replace(Chr(i), String.Empty)
            Else
                sOutput = sOutput.Replace(ChrW(i), String.Empty)
            End If
        Next
        Return sOutput
    End Function

    Private Function ReplaceChars(ByVal sInput As String, chars As Integer(), letters As String()) As String
        Dim sOutput As String = sInput
        For i As Integer = 0 To chars.Length - 1
            If chars(i) < 256 Then
                sOutput = sOutput.Replace(Chr(chars(i)), letters(i))
            Else
                sOutput = sOutput.Replace(ChrW(chars(i)), letters(i))
            End If
        Next
        Return sOutput
    End Function

#Region "IDisposable Support"
    Private disposedValue As Boolean ' To detect redundant calls

    ' IDisposable
    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not disposedValue Then
            MyRandom = Nothing
        End If
        disposedValue = True
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        Dispose(True)
    End Sub
#End Region
End Class

Public Class ErrorRule
    Dim FindChar As Char
    Dim SwapChar As Char

    Public Sub New(ByRef f As Char, ByRef s As Char)
        FindChar = f
        SwapChar = s
    End Sub

    Public Function CheckMatch(ByRef word As String) As Boolean
        ' this function looks at the word that has been passed in and checks if any of the characters match the findchar
        ' if a match is found the function returns true
        ' the calling program would then call the SwapMatch function to get the characters swapped
        Dim result As Boolean = False
        If word.Contains(FindChar) Then
            result = True
        End If
        Return result
    End Function

    Public Function SwapMatch(ByRef word As String) As String
        ' in this function we only want to replace the first instance of the match character then assign the result to return
        ' for this reason we first convert the string to a char array so we can check each individual character
        ' when a match character is found we set the match flag and exit the for
        ' the char array is recombined into a string and returned to the callee
        Dim result As String
        Dim charArray() As Char = word.ToCharArray()
        Dim found As Boolean = False
        For a = 0 To charArray.Length - 1
            If Not found Then
                If charArray(a) = FindChar Then
                    charArray(a) = SwapChar
                    found = True
                End If
            End If
            If found Then Exit For
        Next
        ' whether we find anything or not we reconstruct the string and return it anyway as the calling function would break otherwise
        result = New String(charArray)
        Return result
    End Function
End Class
