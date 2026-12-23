Imports System.Drawing.Printing
Imports System.Formats
Imports System.IO
Imports System.Management
Imports System.Media
Imports System.Net.Http
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Text.Json
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Web ' Für HttpUtility.HtmlEncode
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports Markdig
Imports Markdig.Renderers
Imports Markdig.Renderers.Html
Imports Markdig.Syntax
Imports Microsoft.DotNet.DesignTools.Protocol.Endpoints
Imports Microsoft.Web.WebView2.Core
Imports Newtonsoft.Json            ' Für die JSON-Serialisierung
Imports Newtonsoft.Json.Linq       ' Für die JSON-Verarbeitung
Imports Ollama_Desktop.Form1
Imports Ollama_Desktop.My
Imports Ollama_Desktop.My.Resources
Imports ScintillaNET
Imports SiticoneNetCoreUI
Imports UglyToad.PdfPig
Imports Renci.SshNet
Imports Renci.SshNet.Common
Imports System.Text.Json.Nodes
Imports NAudio.Wave
Imports Whisper.net
Imports Whisper.net.Ggml


Public Class Form1

    ' Datenklasse für Textinhalt (Text, Dateiname, Dateiendung)
    Public Class text_content_def
        Public Property text As String
        Public Property fileName As String
        Public Property fileExtention As String
    End Class

    ' Liste aller importierten Textdateien für den RAG-Kontext
    Public text_contents As New List(Of text_content_def)
    ' Aktueller RAG-Kontext (Textdatei-Inhalt)
    Public rag_content As New text_content_def

    ' Datenklasse für Bildinhalt (Base64-Data, Dateiname, Dateiendung)
    Public Class image_content_def
        Public Property base64String As String
        Public Property fileName As String
        Public Property fileExtension As String
    End Class

    ' Liste aller angehängten Bilder
    Dim image_contents As New List(Of image_content_def)

    ' Datenklasse für Audioinhalt (Base64-Data, Dateiname, Dateiendung)
    Public Class audio_content_def
        Public Property base64String As String
        Public Property fileName As String
        Public Property fileExtension As String
    End Class

    ' Liste aller angehängten Audiodateien
    Dim audio_contents As New List(Of audio_content_def)

    ' Datenklasse für einen Satz mit Trefferanzahl
    Public Class SentenceData
        Public Property Text As String
        Public Property HitCount As Integer
        Public Property SentenceIndex As Integer
        ' Konstruktor: legt einen Satz mit Text, Trefferzähler (0) und Index an.
        Public Sub New(text As String, index As Integer)
            Me.Text = text
            Me.HitCount = 0
            Me.SentenceIndex = index
        End Sub
    End Class

    ' Dokumentenindex für Volltextsuche im Chat-Verlauf
    Private documentIndex As New DocumentIndex()

    ' JSON-String des letzten API-Requests an Ollama
    Public Request_JSON As String = ""
    ' JSON-String der letzten API-Antwort von Ollama
    Public Response_JSON As String = ""
    ' Speicher für Navigation durch vorherige Antworten
    Public Response_json_nav_mem As New List(Of String)
    ' Zeiger auf die aktuelle Position in der Antwort-Navigation
    Public Response_nav_pointer As Integer = -1
    ' Liste mit Modell-Informationen (Namen, Beschreibungen)
    Public model_info As New List(Of String)


    ' Klasse zur Speicherung von Code und Sprache
    Public Class CodeBlock
        Public Property Language As String
        Public Property Code As String
    End Class

    ' Liste aller Code-Blöcke aus der letzten Antwort
    Public CodeBlock_List As New List(Of CodeBlock)

    ' JSON-Darstellung von Code-Blöcken für Tool-Aufrufe
    Public ToolsCodeBlockJson As String = "empty"

    ' Datenklasse für Execute-Befehlswerte (Programm, Argumente, Datei, Endung)
    Public Class Execute_val
        Public Property exe As String
        Public Property arg As String
        Public Property file As String
        Public Property ext As String
    End Class

    ' Gedächtnis-Buffer für den aktuellen Request (Prompt-Geschichte)
    Public request_mem As String = ""
    ' Gedächtnis-Buffer für die aktuelle Antwort
    Public response_mem As String = ""
    ' Gedächtnis-Buffer für Tool-Antworten
    Public tools_Response_mem As String = ""
    ' Extrahierter "Thinking"-Teil aus der Modellantwort
    Public extractedThinking As String = ""
    ' Extrahierter Lizenz-Text aus der Modellantwort
    Public extractedLicense As String = ""
    ' Extrahierte Kontext-Positionen (Zahlen) aus der Modellantwort
    Public extractedContext As New List(Of Integer)

    ' Gesamtlaufzeit der letzten Anfrage in Millisekunden
    Public timing_total_duration As Long
    ' Zeit zum Laden/Initialisieren des Modells in Millisekunden
    Public timing_load_duration As Long
    ' Anzahl der evaluierten Prompt-Tokens
    Public timing_prompt_eval_count As Long
    ' Zeit für Prompt-Generierung in Millisekunden
    Public timing_prompt_eval_duration As Long
    ' Anzahl der generierten Tokens
    Public timing_eval_count As Long
    ' Zeit für Token-Generierung in Millisekunden
    Public timing_eval_duration As Long

    ' CancellationTokenSource zum Abbrechen laufender Anfragen
    Private cancellationTokenSource As CancellationTokenSource

    ' Datenklasse für Modell-Informationen (Hersteller, Beschreibung)
    Public Class ModelInfo
        Public Property manufacturer As String
        Public Property description As String
    End Class
    ' Wörterbuch: Modellname -> Hersteller & Beschreibung
    Public ModelInfo_dic As Dictionary(Of String, ModelInfo)

    ' Datenklasse für Einstellungs-Pfade (Help, Modelle, Code, Tools, etc.)
    Public Class SettingsInfo
        Public Property help_path As String
        Public Property model_path As String
        Public Property code_path As String
        Public Property tools_path As String
        Public Property rag_path As String
        Public Property decision_path As String
        Public Property ssh_path As String
    End Class

    ' Wörterbuch: Sprach-Kürzel -> Pfade für alle Einstellungskategorien
    Public SettingsInfo_dic As Dictionary(Of String, SettingsInfo)

    ' Flag: True solange die App im Startprozess ist
    Public APP_Start = True

    ' Version des verbundenen Ollama-Servers
    Public Ollama_ver As String = My.Settings.serv_ver

    ' Flag: True solange eine API-Anfrage läuft
    Private isRequestRunning As Boolean = False

    ' Der Pfad zu unserer geheimen Log-Datei im Windows-Temp-Ordner
    Private logFilePath As String = IO.Path.Combine(IO.Path.GetTempPath(), "OllamaDesktop_LiveLog.txt")
    Private logLock As New Object() ' Verhindert Abstürze, wenn zwei Threads gleichzeitig loggen wollen

    ' SSH Terminal in WebView2 
    Private _sshClient As SshClient
    Private _shellStream As ShellStream
    ' CancellationTokenSource für SSH-Verbindung
    Private _cts As CancellationTokenSource
    ' Variablen für den SSH LLM-Rückkanal
    Private _llmBuffer As New StringBuilder()
    ' Lock-Objekt für thread-sicheren Zugriff auf den LLM-Buffer
    Private _bufferLock As New Object()

    ' Aktueller mehrzeiliger Fehlertext
    Private currentErrMultiline As String
    ' Aktueller Fehler-Formatstring
    Private currentErrFormat As String
    ' Aktueller "Denied"-Fehlertext
    Private currentErrDenied As String

    ' Mikrofon-Aufnahmecomponente (NAudio)
    Private WithEvents waveIn As WaveInEvent = Nothing
    ' Writer für die WAV-Datei-Aufnahme
    Private waveWriter As WaveFileWriter = Nothing

    ' Flag: True solange eine Audioaufnahme läuft
    Private isRecordingAudio As Boolean = False
    ' Pfad zur temporären WAV-Aufnahmedatei
    Private audioTempPath As String = ""
    ' Index des gewählten Audioeingabegeräts
    Private selectedAudioDeviceIndex As Integer

    ' --- Klassenvariablen für Whisper Live ---
    ' Flag: True solange Whisper Live-Transkription aktiv ist
    Private isListeningWhisper As Boolean = False
    ' Flag: True solange der Stream-Reader-Task noch Restdaten einreiht
    Private isWhisperStreamRunning As Boolean = False
    ' Whisper-Factory zur Initialisierung des Transkriptionsprozesses
    Private whisperFactory As WhisperFactory = Nothing
    ' Whisper-Processor für die eigentliche Sprachtranskription
    Private whisperProcessor As WhisperProcessor = Nothing

    ' NAudio Streamer für Live-Daten
    ' WaveIn-Quelle für Whisper Live-Eingabedaten
    Private whisperWaveIn As WaveInEvent = Nothing
    ' Gebufferter Wave-Stream für Whisper-Eingabedaten
    Private whisperBufferedStream As BufferedWaveProvider = Nothing

    ' Thread-sichere Warteschlange für fertige Audio-Sätze
    Private whisperJobQueue As New System.Collections.Concurrent.ConcurrentQueue(Of Byte())()

    ' Eine Variable, die signalisiert, ob die App mit dem Laden fertig ist
    Private isAppReady As Boolean = False

    ' Kumulierter Markdown-Verlauf für die HTML-Ausgabe bei aktivem Kontext
    Private conversationHistoryMarkdown As New StringBuilder()

    ' Temporäre HTML-Dateien für große WebView2-Inhalte (oberhalb des 2-MB-Limits von NavigateToString)
    Private Const WebView2NavigateToStringSafeCharLimit As Integer = 750000
    Private ReadOnly webViewTempHtmlFiles As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

    ' --- Statusmeldungen im Stream-Modus ---
    ' Gesammelte Statuszeilen des letzten Streams (werden beim Rendern wiederhergestellt)
    Private streamStatusHeader As String = ""
    Private streamStatusFooter As String = ""

    ' Variable zur Verfolgung des aktuellen Navigations-Indexes im Chat-Verlauf
    ' Speichert die Rohdaten eines Chat-Schritts
    Public Class ChatTurn
        Public Property UserPrompt As String
        Public Property RequestJson As String
        Public Property ResponseJson As String
        Public Property API As String
        Public Property Model As String
        Public Property StatusHeader As String
        Public Property StatusFooter As String
    End Class

    ' Die Liste, die alle bisherigen Chat-Schritte speichert
    Private chatHistory As New List(Of ChatTurn)()
    ' Index des aktuell angezeigten Chat-Turns (-1 = letzter)
    Private currentTurnIndex As Integer = -1

    ' Speichert den zuletzt genutzten API-Endpunkt
    Public Current_API As String = ""

    ' Model VRAM Berechnung
    Public Class GpuVramSlice
        Public Property TotalVramGB As Double
        Public Property ModelWeightsGB As Double
        Public Property BaseOverheadGB As Double
        Public Property KvCacheGB As Double
        Public Property TotalUsedGB As Double
        Public Property FreeVramGB As Double
        Public Property OverlapRamGB As Double
    End Class

    Public Class VramCalculationResult
        Public Property TotalVramGB As Double
        Public Property ModelWeightsGB As Double
        Public Property BaseOverheadGB As Double ' <-- NEU: Speichert die dynamische Grundlast
        Public Property KvCacheGB As Double
        Public Property TotalUsedGB As Double
        Public Property FreeVramGB As Double
        Public Property OverlapRamGB As Double
        Public Property MaxTokensInVram As Integer
        Public Property HasSecondGpu As Boolean
        Public Property Gpu1 As GpuVramSlice
        Public Property Gpu2 As GpuVramSlice
    End Class

    ' Ergebnis der letzten VRAM-Berechnung
    Private currentVramResult As VramCalculationResult = Nothing

    ' Flag: True solange Modell-Parameter geladen werden
    Private isLoadingParameters As Boolean = False

    ' Name des geladenen Kontextmodells (leer = kein Kontext)
    Private loadedContextModel As String = ""

    ' Zeitstempel des Starts der aktuellen Anfrage (für Timeout-Berechnung)
    Private requestStartTime As DateTime
    ' Aktueller Timeout-Wert in Sekunden für API-Anfragen
    Private currentTimeoutSeconds As Double = 600

    ' Lade-Event: initialisiert WebView2, Terminal, Optionen, Editor, Modellliste und VRAM-Einstellungen.
    Private Async Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        isAppReady = False

        ' --- Log-Datei bei jedem Programmstart leeren ---
        Try
            Dim startMessage As String = $"--- NEUE OLLAMA SITZUNG: {DateTime.Now:dd.MM.yyyy HH:mm:ss} ---{vbCrLf}"
            IO.File.WriteAllText(logFilePath, startMessage)
        Catch ex As Exception
            ' Falls die Datei noch von einer alten PowerShell blockiert wird, ignorieren wir das
        End Try
        ' -----------------------------------------------------
        Await InitializeWebView2()
        WebView21.CoreWebView2.Settings.IsScriptEnabled = True

        ' WebView2 SSH Terminal initialisieren
        Await InitializeWebViewTerminal()

        ToolTip1.AutoPopDelay = 10000
        SiticoneTextBox_host.Text = My.Settings.ollama_host
        SiticoneTextBox_apikey.Text = My.Settings.ollama_api_key
        SiticoneSplitContainer_runcont.SplitterDistance = 495


        ' Auslesen von Name und Version
        Dim programName As String = My.Application.Info.Title
        Dim programVersion As String = My.Application.Info.Version.ToString()

        ' Zusammenfügen zu einem String
        Dim appInfo As String = programName & ": v" & programVersion & " / Ollama: v" & Ollama_ver
        SiticoneDragForm_Header.Title = appInfo

        ' Option Name Spalte
        Dim optionNameColumn As New DataGridViewTextBoxColumn()
        optionNameColumn.Name = "OptionName"
        optionNameColumn.HeaderText = "Option Name"
        optionNameColumn.Width = 300
        dgv_option.Columns.Add(optionNameColumn)

        ' Use Spalte
        Dim useColumn As New DataGridViewCheckBoxColumn()
        useColumn.Name = "Use"
        useColumn.HeaderText = "Use"
        useColumn.Width = 50
        dgv_option.Columns.Add(useColumn)

        ' Value Typ Spalte
        Dim valueTypeColumn As New DataGridViewComboBoxColumn()
        valueTypeColumn.Name = "ValueType"
        valueTypeColumn.HeaderText = "Value Typ"
        valueTypeColumn.Items.AddRange(New String() {"string", "int", "float", "boolean"})
        valueTypeColumn.Width = 100
        dgv_option.Columns.Add(valueTypeColumn)

        ' Value Spalte
        Dim valueColumn As New DataGridViewTextBoxColumn()
        valueColumn.Name = "Value"
        valueColumn.HeaderText = "Value"
        valueColumn.Width = 300
        dgv_option.Columns.Add(valueColumn)

        ' Befülle die DataGridView mit den Werten aus der StringCollection
        For Each optionString As String In My.Settings.option_list
            Dim values() As String = optionString.Split(New String() {"<|>"}, StringSplitOptions.None)
            dgv_option.Rows.Add(values(0), Boolean.Parse(values(1)), values(2), values(3))
        Next

        SiticoneTextArea_system.Text = My.Settings.system
        SiticoneToggleSwitch_system_use.Checked = My.Settings.system_use
        SiticoneToggleSwitch_format_use.Checked = My.Settings.format_use
        SiticoneToggleSwitch_stream_use.Checked = My.Settings.stream_use
        SiticoneToggleSwitch_last_context.Checked = My.Settings.context_use
        Scintilla_format.Text = My.Settings.format
        SiticoneTextArea_content_prompt.Text = My.Settings.content_prompt

        SiticoneTextArea_Tools_system.Text = My.Settings.tools_system
        Scintilla_Tools_pythoncode.Text = My.Settings.tools_pythoncode

        SiticoneTextArea_Rag_system.Text = My.Settings.rag_system

        Scintilla_Decision_Json.Text = My.Settings.decision_json

        SiticoneTextArea_ssh_system.Text = My.Settings.ssh_system
        SiticoneTextArea_ssh_response.Text = My.Settings.ssh_response
        SiticoneTextBox_ssh_address.Text = My.Settings.ssh_address
        SiticoneTextBox_ssh_user.Text = My.Settings.ssh_user
        SiticoneTextBox_ssh_pw.Text = My.Settings.ssh_pw
        SiticoneTextBox_ssh_regex.Text = My.Settings.ssh_regex
        SiticoneTextBox_ssh_pwrequest.Text = My.Settings.ssh_pwrequest
        SiticoneTextBox_ssh_sudopw.Text = My.Settings.ssh_sudopw
        SiticoneTextBox_ssh_timeout.Text = My.Settings.ssh_timeout
        SiticoneTextBox_ssh_maxi.Text = My.Settings.ssh_maxi
        currentErrMultiline = My.Settings.currentErrMultiline
        currentErrFormat = My.Settings.currentErrFormat
        currentErrDenied = My.Settings.currentErrDenied

        SiticoneNavbar_tab.Visible = My.Settings.show_menue

        ' Execute Language Spalte
        Dim ExecuteLanguageColumn As New DataGridViewTextBoxColumn()
        ExecuteLanguageColumn.Name = "Language"
        ExecuteLanguageColumn.HeaderText = "Language"
        ExecuteLanguageColumn.Width = 300
        dvg_execute.Columns.Add(ExecuteLanguageColumn)

        ' Execute Program Spalte
        Dim ExecuteProgramColumn As New DataGridViewTextBoxColumn()
        ExecuteProgramColumn.Name = "Program"
        ExecuteProgramColumn.HeaderText = "Program"
        ExecuteProgramColumn.Width = 300
        dvg_execute.Columns.Add(ExecuteProgramColumn)

        ' Execute Argument Spalte
        Dim ExecuteArgumentColumn As New DataGridViewTextBoxColumn()
        ExecuteArgumentColumn.Name = "Argument"
        ExecuteArgumentColumn.HeaderText = "Argument"
        ExecuteArgumentColumn.Width = 100
        dvg_execute.Columns.Add(ExecuteArgumentColumn)

        ' Execute Tempfile Spalte
        Dim ExecuteTempfileColumn As New DataGridViewTextBoxColumn()
        ExecuteTempfileColumn.Name = "Tempfile"
        ExecuteTempfileColumn.HeaderText = "Tempfile"
        ExecuteTempfileColumn.Width = 200
        dvg_execute.Columns.Add(ExecuteTempfileColumn)

        ' Execute Extention Spalte
        Dim ExecuteExtentionColumn As New DataGridViewTextBoxColumn()
        ExecuteExtentionColumn.Name = "Extention"
        ExecuteExtentionColumn.HeaderText = "Extention"
        ExecuteExtentionColumn.Width = 100
        dvg_execute.Columns.Add(ExecuteExtentionColumn)

        ' Befülle die DataGridView mit den Werten aus der StringCollection
        For Each executeString As String In My.Settings.run_execute_list
            Dim values() As String = executeString.Split(New String() {"<|>"}, StringSplitOptions.None)
            dvg_execute.Rows.Add(values(0), values(1), values(2), values(3), values(4))
        Next

        LoadModelConfig("settings\models_config.json")
        LoadSettings("settings\settings.json")
        For Each setings_item In SettingsInfo_dic
            SiticoneDropdown_default.Items.Add(setings_item.Key)
        Next

        SetupEditor(Scintilla_model_info_request, "json")
        SetupEditor(Scintilla_model_info, "json")
        SetupEditor(Scintilla_format, "json")
        SetupEditor(Scintilla_Tools_pythoncode, "python")
        SetupEditor(Scintilla_Decision_Json, "json")
        SetupEditor(Scintilla_Request_JSON, "json")
        SetupEditor(Scintilla_Response_JSON, "json")
        SetupEditor(Scintilla_response, "markdown")

        SiticoneTextArea_prompt.ScrollBars = ScrollBars.None
        RegisterStateImages(SiticoneButton_file, My.Resources.Resource_pic.paperclip_32_blau, My.Resources.Resource_pic.paperclip_32_grau)
        RegisterStateImages(SiticoneButton_screenshot, My.Resources.Resource_pic.screenshot_32_blau, My.Resources.Resource_pic.screenshot_32_grau)
        RegisterStateImages(SiticoneButton_timing, My.Resources.Resource_pic.statistics_32_blau, My.Resources.Resource_pic.statistics_32_grau)
        RegisterStateImages(SiticoneButton_show_thinking, My.Resources.Resource_pic.think_32_blau, My.Resources.Resource_pic.think_32_grau)
        RegisterStateImages(SiticoneButton_HTMLtoPDF, My.Resources.Resource_pic.save_32_blau, My.Resources.Resource_pic.save_32_grau)
        RegisterStateImages(SiticoneButton_clear_prompt, My.Resources.Resource_pic.edit_clear_all_blau, My.Resources.Resource_pic.edit_clear_all_grau)
        RegisterStateImages(SiticoneButton_audio, My.Resources.Resource_pic.mic_32_blau, My.Resources.Resource_pic.mic_32_grau)
        RegisterStateImages(SiticoneButton_wisper, My.Resources.Resource_pic.speech_32_blau, My.Resources.Resource_pic.speech_32_grau)

        'öffnet LLM API Setting Menü
        SiticonePanel_llm_setting.Visible = My.Settings.LLM_seting

        'läd die letzte Modell Liste
        If My.Settings.LLM_model_info IsNot Nothing Then
            For Each jsonString As String In My.Settings.LLM_model_info
                Dim modelJson As JObject = JObject.Parse(jsonString)
                Dim displayName As String = modelJson("name").ToString()

                model_info.Add(jsonString)
                SiticoneDropdown_model.Items.Add(displayName)
            Next
        End If
        'Selektiert die letzte Modell Auswahl
        If SiticoneDropdown_model.Items.Count > 0 Then
            SiticoneDropdown_model.SelectedIndex = My.Settings.LLM_model_index
        End If
        APP_Start = False

        SiticoneTabControl_tab.Top -= 51
        SiticoneTabControl_tab.Height += 51

        ' Navbar vorbereiten
        SiticoneNavbar_tab.Items.Clear()

        ' Navbar mit Tabs synchronisieren
        For i As Integer = 0 To SiticoneTabControl_tab.TabPages.Count - 1
            Dim page = SiticoneTabControl_tab.TabPages(i)
            Dim navItem As New NavBarItem()

            With navItem
                .Text = page.Text
                .Tag = i

                Dim resourceName As String = page.Text.Replace(" ", "_")

                Try
                    Dim resObject = My.Resources.Resource_svg.ResourceManager.GetObject(resourceName)

                    If resObject IsNot Nothing Then
                        .Image = DirectCast(resObject, Drawing.Image)
                    End If
                Catch ex As Exception
                    AppLog("[DEBUG-Load] Bild nicht gefunden für: " & resourceName)
                End Try
            End With

            SiticoneNavbar_tab.Items.Add(navItem)
            SiticoneNavbar_tab.SelectedIndex = SiticoneTabControl_tab.SelectedIndex
        Next

        ' Zuletzt gespeicherte Sprache aus der User-Config laden
        Dim savedLang As String = My.Settings.WhisperLanguage
        If String.IsNullOrEmpty(savedLang) Then savedLang = "de"

        Dim itemFound As Boolean = False
        For i As Integer = 0 To SiticoneDropdown_wisperlang.Items.Count - 1
            Dim itemText As String = SiticoneDropdown_wisperlang.Items(i).ToString()

            If itemText.EndsWith(" displays, " & savedLang) OrElse itemText.EndsWith("," & savedLang) Then
                SiticoneDropdown_wisperlang.SelectedIndex = i
                itemFound = True
                Exit For
            End If
        Next

        If Not itemFound AndAlso SiticoneDropdown_wisperlang.Items.Count > 0 Then
            SiticoneDropdown_wisperlang.SelectedIndex = 0
        End If

        selectedAudioDeviceIndex = My.Settings.AudioDevice

        ' Whisper-Modell laden
        InitWhisper()

        ' 1. Speichereinstellung für VRAM laden
        Dim savedVram As String = My.Settings.UserVRAM
        If Not String.IsNullOrWhiteSpace(savedVram) AndAlso SiticoneDropdown_vram.Items.Contains(savedVram) Then
            SiticoneDropdown_vram.SelectedItem = savedVram
        Else
            SiticoneDropdown_vram.SelectedItem = "16 GB" ' Fallback
        End If

        ' 2. Speichereinstellung für VRAM Base laden
        Dim savedVramBase As String = My.Settings.BaseSystemOverheadGB
        If Not String.IsNullOrWhiteSpace(savedVramBase) AndAlso SiticoneDropdown_vram_base.Items.Contains(savedVramBase) Then
            SiticoneDropdown_vram_base.SelectedItem = savedVramBase
        Else
            SiticoneDropdown_vram_base.SelectedItem = "1.6 GB (Standard)" ' Fallback
        End If

        ' 1. Speichereinstellung für VRAM1 laden (zweite Grafikkarte)
        savedVram = My.Settings.UserVRAM1
        If Not String.IsNullOrWhiteSpace(savedVram) AndAlso SiticoneDropdown_vram1.Items.Contains(savedVram) Then
            SiticoneDropdown_vram1.SelectedItem = savedVram
        Else
            SiticoneDropdown_vram1.SelectedItem = "0 GB (no second GPU)" ' Fallback
        End If

        ' 2. Speichereinstellung für VRAM Base1 laden (zweite Grafikkarte)
        savedVramBase = My.Settings.BaseSystemOverheadGB1
        If Not String.IsNullOrWhiteSpace(savedVramBase) AndAlso SiticoneDropdown_vram_base1.Items.Contains(savedVramBase) Then
            SiticoneDropdown_vram_base1.SelectedItem = savedVramBase
        Else
            SiticoneDropdown_vram_base1.SelectedItem = "0.5 GB (Dedicated / Headless)" ' Fallback
        End If

        ' 3. Speichereinstellung für KV-Cache-Typ laden
        Dim savedKvCacheType As String = My.Settings.kv_cache_type
        If Not String.IsNullOrWhiteSpace(savedKvCacheType) AndAlso SiticoneDropdown_kv_cache_type.Items.Contains(savedKvCacheType) Then
            SiticoneDropdown_kv_cache_type.SelectedItem = savedKvCacheType
        Else
            SiticoneDropdown_kv_cache_type.SelectedItem = "f16" ' Fallback (Ollama Standard)
        End If

        ' Speichereinstellung für VRAM-Base sauber über Hilfsmethode synchronisieren
        SyncCalcCtxDropdownFromDgv()
        UpdateVramCalculationUI()

        isAppReady = True

        SiticoneTextArea_prompt.Focus()
    End Sub

    ' Schließe-Event: speichert alle Nutzereingaben und Auswahlzustände in die Einstellungen.
    Private Sub Form1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        My.Settings.ollama_host = SiticoneTextBox_host.Text.Trim()
        My.Settings.ollama_api_key = SiticoneTextBox_apikey.Text.Trim()

        My.Settings.system = SiticoneTextArea_system.Text
        My.Settings.system_use = SiticoneToggleSwitch_system_use.Checked
        My.Settings.format_use = SiticoneToggleSwitch_format_use.Checked
        My.Settings.stream_use = SiticoneToggleSwitch_stream_use.Checked
        My.Settings.context_use = SiticoneToggleSwitch_last_context.Checked
        My.Settings.format = Scintilla_format.Text
        My.Settings.content_prompt = SiticoneTextArea_content_prompt.Text

        My.Settings.tools_system = SiticoneTextArea_Tools_system.Text
        My.Settings.tools_pythoncode = Scintilla_Tools_pythoncode.Text

        My.Settings.rag_system = SiticoneTextArea_Rag_system.Text

        My.Settings.decision_json = Scintilla_Decision_Json.Text

        My.Settings.ssh_system = SiticoneTextArea_ssh_system.Text
        My.Settings.ssh_response = SiticoneTextArea_ssh_response.Text
        My.Settings.ssh_address = SiticoneTextBox_ssh_address.Text
        My.Settings.ssh_user = SiticoneTextBox_ssh_user.Text
        My.Settings.ssh_pw = SiticoneTextBox_ssh_pw.Text
        My.Settings.ssh_regex = SiticoneTextBox_ssh_regex.Text
        My.Settings.ssh_pwrequest = SiticoneTextBox_ssh_pwrequest.Text
        My.Settings.ssh_sudopw = SiticoneTextBox_ssh_sudopw.Text
        My.Settings.ssh_timeout = SiticoneTextBox_ssh_timeout.Text
        My.Settings.ssh_maxi = SiticoneTextBox_ssh_maxi.Text
        My.Settings.currentErrMultiline = currentErrMultiline
        My.Settings.currentErrFormat = currentErrFormat
        My.Settings.currentErrDenied = currentErrDenied

        My.Settings.LLM_seting = SiticonePanel_llm_setting.Visible
        My.Settings.LLM_model_info = New Specialized.StringCollection()
        My.Settings.LLM_model_info.AddRange(model_info.ToArray())
        My.Settings.LLM_model_index = SiticoneDropdown_model.SelectedIndex

        My.Settings.show_menue = SiticoneNavbar_tab.Visible
        If SiticoneDropdown_vram.SelectedItem IsNot Nothing Then
            My.Settings.UserVRAM = SiticoneDropdown_vram.SelectedItem.ToString()
        End If
        If SiticoneDropdown_vram_base.SelectedItem IsNot Nothing Then
            My.Settings.BaseSystemOverheadGB = SiticoneDropdown_vram_base.SelectedItem.ToString()
        End If
        If SiticoneDropdown_vram1.SelectedItem IsNot Nothing Then
            My.Settings.UserVRAM1 = SiticoneDropdown_vram1.SelectedItem.ToString()
        End If
        If SiticoneDropdown_vram_base1.SelectedItem IsNot Nothing Then
            My.Settings.BaseSystemOverheadGB1 = SiticoneDropdown_vram_base1.SelectedItem.ToString()
        End If

        If SiticoneDropdown_kv_cache_type.SelectedItem IsNot Nothing Then
            My.Settings.kv_cache_type = SiticoneDropdown_kv_cache_type.SelectedItem.ToString()
        End If

        My.Settings.serv_ver = Ollama_ver

        ' Temporäre HTML-Renderdateien aus dem Temp-Verzeichnis aufräumen
        For Each tempFile In webViewTempHtmlFiles
            Try
                If File.Exists(tempFile) Then File.Delete(tempFile)
            Catch
            End Try
        Next
        webViewTempHtmlFiles.Clear()
    End Sub

    ' Registriert für einen SiticoneButton getrennte Bilder für aktivierten und deaktivierten Zustand.
    Private Sub RegisterStateImages(btn As SiticoneButton,
                                imgEnabled As Image,
                                imgDisabled As Image)

        Dim updateImage = Sub()
                              If btn.Enabled Then
                                  btn.ButtonImage = imgEnabled
                              Else
                                  btn.ButtonImage = imgDisabled
                              End If
                          End Sub

        AddHandler btn.EnabledChanged, Sub(sender, e) updateImage()
        updateImage()
    End Sub

    ' Key-Down-Handler des Prompt-Felds: Enter startet den Request, Ctrl+V importiert Bilder aus der Zwischenablage.
    Private Sub SiticoneTextArea_prompt_KeyDown(sender As Object, e As KeyEventArgs) Handles SiticoneTextArea_prompt.KeyDown
        If e.KeyCode = Keys.Enter AndAlso Not ModifierKeys.HasFlag(Keys.Shift) Then
            e.SuppressKeyPress = True
            SiticonePlayPauseButton_request.IsPlaying = True
        End If
        If e.Control AndAlso e.KeyCode = Keys.V Then
            If Clipboard.ContainsImage Then
                import_clp_image()
                e.SuppressKeyPress = True
            End If
        End If
    End Sub

    ' Importiert ein Bild aus der Zwischenablage, speichert es temporär und hängt es an die Anfrage.
    Private Sub import_clp_image()
        If Not CheckMediaCapability("vision") Then Exit Sub
        Dim img As Image = Clipboard.GetImage()
        If img Is Nothing Then Return

        Dim tempPath As String = Path.Combine(Path.GetTempPath(), $"Screenshot_{DateTime.Now:HHmmss}.png")
        img.Save(tempPath, System.Drawing.Imaging.ImageFormat.Png)

        Dim imageBytes() As Byte = File.ReadAllBytes(tempPath)

        Dim iContent As New image_content_def With {
            .base64String = Convert.ToBase64String(imageBytes),
            .fileName = Path.GetFileName(tempPath),
            .fileExtension = "png"
        }
        image_contents.Add(iContent)

        AddFileChip(tempPath, "png")
        SiticoneFlowPanel_prompt_filecontent.Visible = True
    End Sub

    ' Erstellt einen Datei-Chip im Prompt-Bereich für den übergebenen Text-Inhalt.
    Private Sub CreateAndAddFileChip(fileName As String, fileExtention As String, content As String)
        Dim text_content As New text_content_def With {
            .text = content,
            .fileName = fileName,
            .fileExtention = fileExtention
        }

        text_contents.Clear()
        text_contents.Add(text_content)

        Dim tempPath = IO.Path.Combine(IO.Path.GetTempPath(), fileName)
        IO.File.WriteAllText(tempPath, content)

        AddFileChip(tempPath, fileExtention)
        SiticoneFlowPanel_prompt_filecontent.Visible = True
    End Sub

    ' StateChanged-Handler des Play/Pause-Buttons: startet oder bricht die Agent-Loop ab.
    Private Async Sub SiticonePlayPauseButton_request_StateChanged(sender As Object, e As EventArgs) Handles SiticonePlayPauseButton_request.StateChanged
        AppLog($"[DEBUG-StateChanged] ---> StateChanged EVENT GEFEUERT! IsPlaying: {SiticonePlayPauseButton_request.IsPlaying}")

        If Not SiticonePlayPauseButton_request.IsPlaying Then
            AppLog("[DEBUG-StateChanged] Button auf Pause. Breche ab.")
            If cancellationTokenSource IsNot Nothing Then cancellationTokenSource.Cancel()
            Exit Sub
        End If

        If isRequestRunning Then
            AppLog("[DEBUG-StateChanged] BLOCKIERT: Request läuft bereits.")
            Exit Sub
        End If

        If SiticoneToggleSwitch_sshbot.Checked Then
            SiticoneToggleSwitch_last_context.Checked = True
        End If

        isRequestRunning = True
        AppLog("[DEBUG-StateChanged] Sperre aktiviert. Starte Agent-Loop...")

        Try
            Dim iterationCount As Integer = 0
            Dim maxIterations As Integer = Val(SiticoneTextBox_ssh_maxi.Text)
            Dim continueLoop As Boolean = True

            Dim originalGoal As String = SiticoneTextArea_prompt.Text.Trim()

            While continueLoop AndAlso SiticonePlayPauseButton_request.IsPlaying
                iterationCount += 1
                AppLog($"[DEBUG-StateChanged] Agent Durchgang #{iterationCount}")

                CodeBlock_List.Clear()

                Dim prompt = SiticoneTextArea_prompt.Text.Trim

                ' Ollama Sonderbefehle
                If iterationCount = 1 AndAlso prompt.StartsWith("ollama") Then
                    AppLog("[DEBUG-StateChanged] Ollama Sonderbefehl erkannt.")
                    Dim apiBaseUrl = $"{GetBaseApiUrl()}/api"
                    Dim parts = prompt.Split(" "c)
                    If parts.Length >= 3 Then
                        Dim command = parts(1).ToLower
                        Dim model = parts(2)
                        Select Case command
                            Case "rm", "delete" : Await OllamaDeleteModel(apiBaseUrl, model)
                            Case "pull", "run" : Await OllamaPullModel(apiBaseUrl, model)
                            Case Else : Scintilla_response.Text = "Unknown ollama command: " & command
                        End Select
                    End If
                    SiticoneTabControl_tab.SelectedTab = TabPage_responsemd
                    Exit While
                End If

                If iterationCount = 1 Then
                    If SiticoneToggleSwitch_tools.Checked Or SiticoneToggleSwitch_ragtools.Checked Or SiticoneToggleSwitch_sshbot.Checked Then
                        extractedContext.Clear()
                        AppLog("[DEBUG-StateChanged] Kontext-Speicher für den Start einer neuen Agenten-Aufgabe geleert.")
                    End If
                End If

                ToolsCodeBlockJson = "empty"

                AppLog($"[DEBUG-StateChanged] Rufe MainAsync (Schritt {iterationCount})...")
                Await MainAsync()

                ' TOOLS / RAG VERARBEITUNG
                If ToolsCodeBlockJson <> "empty" Then
                    AppLog("[DEBUG-StateChanged] Starte Tool/RAG-Verarbeitung...")

                    If SiticoneToggleSwitch_tools.Checked Or SiticoneToggleSwitch_ragtools.Checked Then
                        extractedContext.Clear()
                        tools_Response_mem = python_code_run(Scintilla_Tools_pythoncode.Text, ToolsCodeBlockJson)
                    End If

                    If SiticoneToggleSwitch_ragtools.Checked Then
                        documentIndex.ResetHits()
                        ProcessLLMResponse(ToolsCodeBlockJson, SiticoneDropdown_delta_val.SelectedIndex)
                        tools_Response_mem = ""
                        Dim HITS = documentIndex.GetSentencesWithHits
                        SiticoneLabel_HitCountVal.Text = HITS.Count.ToString
                        For Each HIT In HITS : tools_Response_mem &= HIT.Text & vbCrLf : Next
                    End If

                    ClearFileChips()
                    Try
                        Dim jsonObj = JsonConvert.DeserializeObject(Of Object)(tools_Response_mem)
                        tools_Response_mem = JsonConvert.SerializeObject(jsonObj, Formatting.None)
                        CreateAndAddFileChip("tools_response.json", "json", tools_Response_mem)
                    Catch
                        CreateAndAddFileChip("tools_response.txt", "txt", tools_Response_mem)
                    End Try

                    SiticoneTextArea_prompt_TextChanged(Nothing, Nothing)
                    SiticoneToggleSwitch_tools.Checked = False
                    SiticoneToggleSwitch_ragtools.Checked = False

                    Continue While
                End If

                ' SSH BOT VERARBEITUNG
                If SiticoneToggleSwitch_sshbot.Checked Then
                    Dim sshBlock = CodeBlock_List.FirstOrDefault(Function(cb) cb.Language.ToLower() = "sh" Or cb.Language.ToLower() = "bash")

                    If sshBlock IsNot Nothing Then
                        Dim sshCommand = sshBlock.Code.Trim()
                        AppLog("[DEBUG-StateChanged] SSH Befehl erkannt: " & sshCommand)

                        Dim darfAusgefuehrtWerden As Boolean = True

                        If Not SiticoneToggleSwitch_sshautoexecute.Checked Then
                            Dim msg = "Befehl ausführen?" & vbCrLf & vbCrLf & sshCommand
                            If MessageBox.Show(msg, "SSH Sicherheit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
                                darfAusgefuehrtWerden = False
                            End If
                        End If

                        Dim sshResult As String = ""

                        If sshCommand.Contains(vbLf) Then
                            AppLog("[DEBUG-StateChanged] LLM hat mehrzeiligen Block gesendet. Blockiere Ausführung!")
                            darfAusgefuehrtWerden = False
                            sshResult = If(currentErrMultiline, "")
                        ElseIf darfAusgefuehrtWerden Then
                            sshResult = Await ExecuteCommandAndWaitAsync(sshCommand, Val(SiticoneTextBox_ssh_timeout.Text))
                        Else
                            AppLog("[DEBUG-StateChanged] SSH blockiert.")
                            sshResult = If(currentErrDenied, "")
                        End If

                        Dim cleanResult = If(sshResult, "").Replace(vbCr, "").Replace(vbLf, vbCrLf)

                        SiticoneTextArea_prompt.Text = SiticoneTextArea_ssh_response.Text _
                          .Replace("{original_prompt}", originalGoal) _
                          .Replace("{command}", sshCommand) _
                          .Replace("{response}", cleanResult)

                        If iterationCount >= maxIterations Then
                            AppLog("[DEBUG-StateChanged] Agent Maximum an Schritten erreicht.")
                            continueLoop = False
                        End If

                    ElseIf response_mem.Contains("[ZIEL ERREICHT]") OrElse response_mem.Contains("[GOAL ACHIEVED]") Then
                        AppLog("[DEBUG-StateChanged] Agent meldet [ZIEL ERREICHT]. Aufgabe beendet.")
                        continueLoop = False

                    Else
                        AppLog("[DEBUG-StateChanged] Warnung: Kein bash-Block und kein Abschluss-Flag. Erziehe KI...")

                        Dim fehlerMeldung As String = currentErrFormat

                        SiticoneTextArea_prompt.Text = SiticoneTextArea_ssh_response.Text _
                          .Replace("{original_prompt}", originalGoal) _
                          .Replace("{command}", "[FEHLENDER BEFEHL]") _
                          .Replace("{response}", fehlerMeldung)

                        If iterationCount >= maxIterations Then
                            AppLog("[DEBUG-StateChanged] Agent Maximum an Schritten erreicht (beim Format-Failsafe).")
                            continueLoop = False
                        End If
                    End If
                Else
                    continueLoop = False
                End If

                Await Task.Delay(500)
            End While

        Finally
            AppLog("[DEBUG-StateChanged] <--- FINALLY. Agent-Loop beendet.")
            If SiticonePlayPauseButton_request.IsPlaying Then
                SiticonePlayPauseButton_request.IsPlaying = False
            End If
            isRequestRunning = False
            SiticoneTextArea_prompt.Focus()
        End Try
    End Sub

    ' Löscht ein Modell über die Ollama-/api/delete-Endpunkt-API.
    Private Async Function OllamaDeleteModel(apiBaseUrl As String, model As String) As Task
        Try
            Using client As HttpClient = CreateConfiguredHttpClient(30)
                Dim url As String = $"{apiBaseUrl}/delete"
                Dim payload As New JObject() From {{"model", model}}
                Dim req As New HttpRequestMessage(HttpMethod.Delete, url) With {
                    .Content = New StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/json")
                }

                Dim response = Await client.SendAsync(req)
                Dim result = Await response.Content.ReadAsStringAsync()

                Scintilla_response.Text = "DELETE RESULT: " & result
            End Using
        Catch ex As Exception
            Scintilla_response.Text = "ERROR DELETE: " & ex.Message
        End Try
    End Function

    ' Lädt ein Modell über die Ollama-/api/pull-Endpunkt-API herunter.
    Private Async Function OllamaPullModel(apiBaseUrl As String, model As String) As Task
        Try
            Dim timeoutSecs As Double = Val(SiticoneTextBox_timeout.Text.Trim())
            If timeoutSecs <= 0 Then timeoutSecs = 600
            Using client As HttpClient = CreateConfiguredHttpClient(timeoutSecs)
                Dim url As String = $"{apiBaseUrl}/pull"
                Dim payload As New JObject() From {{"model", model}}
                Dim content As New StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/json")

                Dim response = Await client.PostAsync(url, content)
                Dim result = Await response.Content.ReadAsStringAsync()

                Scintilla_response.Text = "PULL RESULT: " & result
            End Using
        Catch ex As Exception
            Scintilla_response.Text = "ERROR PULL: " & ex.Message
        End Try
    End Function


    ' Klick-Handler: lädt die Modellliste des Servers und die Ollama-Version.
    Private Async Sub SiticoneButton_get_llm_Click(sender As Object, e As EventArgs) Handles SiticoneButton_get_llm.Click
        Await LoadModelsAsync()
        Await GetOllamaVersionAsync()
    End Sub

    ' Hauptlauf: baut die Anfrage aus UI-Werten, ruft das Modell ab und verarbeitet die Antwort.
    Private Async Function MainAsync() As Task
        AppLog("[DEBUG-MainAsync] MainAsync gestartet.")

        ' Erzwingt das Speichern von evtl. noch in Bearbeitung befindlichen Zellen im DataGridView
        dgv_option.EndEdit()

        Try
            cancellationTokenSource = New CancellationTokenSource()
            LLM_progress(True)

            ' --- NEU: Falls zurückgesprungen wurde (currentTurnIndex steht vor dem Ende), 
            ' --- spätere Verlaufsschritte kappen, bevor der neue Request gesendet wird.
            If chatHistory.Count > 0 AndAlso currentTurnIndex >= 0 AndAlso currentTurnIndex < chatHistory.Count - 1 Then
                Dim removeStart As Integer = currentTurnIndex + 1
                Dim removeCount As Integer = chatHistory.Count - removeStart

                chatHistory.RemoveRange(removeStart, removeCount)

                If Response_json_nav_mem.Count > chatHistory.Count Then
                    Response_json_nav_mem.RemoveRange(removeStart, Response_json_nav_mem.Count - removeStart)
                End If

                ' Markdown-Verlauf bis zu diesem Punkt neu aufbauen
                RebuildConversationMarkdownUpToCurrent()
            End If

            Dim model As String = SiticoneDropdown_model.SelectedItem
            Dim prompt As String = SiticoneTextArea_prompt.Text
            Dim system As String = If(SiticoneToggleSwitch_system_use.Checked, SiticoneTextArea_system.Text, "")
            Dim format As String = If(SiticoneToggleSwitch_format_use.Checked, Scintilla_format.Text, "")

            If SiticoneToggleSwitch_tools.Checked Then
                AppLog("[DEBUG-MainAsync] Tools-Modus aktiv: Überschreibe System-Prompt mit 'Tools-System'.")
                system = SiticoneTextArea_Tools_system.Text
            ElseIf SiticoneToggleSwitch_ragtools.Checked Then
                AppLog("[DEBUG-MainAsync] RAG-Modus aktiv: Überschreibe System-Prompt mit 'RAG-System'.")
                system = SiticoneTextArea_Rag_system.Text
            ElseIf SiticoneToggleSwitch_sshbot.Checked Then
                AppLog("[DEBUG-MainAsync] SSH-Bot-Modus aktiv: Überschreibe System-Prompt mit 'SSH-System'.")
                system = SiticoneTextArea_ssh_system.Text
            Else
                AppLog("[DEBUG-MainAsync] Normaler Modus: Nutze Standard-System-Prompt (falls aktiviert).")
            End If

            Dim think As Boolean = SiticoneToggleSwitch_thinking_use.Checked
            Dim think_level As String = If(SiticoneDropdown_thinking_use.SelectedItem IsNot Nothing, SiticoneDropdown_thinking_use.SelectedItem.ToString(), "false")

            ' Kontext nur nutzen, wenn Schalter an ist, Tokens existieren UND das Modell übereinstimmt
            Dim context As Boolean = IsContextUsable()

            If SiticoneToggleSwitch_sshbot.Checked Then
                If SiticoneToggleSwitch_sshreinsert.Checked = False Then
                    If context Then
                        system = ""
                        AppLog("[DEBUG-MainAsync] System Prompt gelöscht")
                    End If
                End If
            Else
                If context Then
                    system = ""
                    AppLog("[DEBUG-MainAsync] System Prompt gelöscht")
                End If
            End If

            If text_contents.Count > 0 Then
                Dim prompt_files_content As String = ""
                For Each text_content In text_contents
                    Dim file_content = My.Settings.context_file _
                    .Replace("{filename}", text_content.fileName) _
                    .Replace("{filextention}", text_content.fileExtention) _
                    .Replace("{text}", text_content.text)
                    prompt_files_content &= file_content & vbCrLf
                Next
                prompt = SiticoneTextArea_content_prompt.Text.Replace("{files}", prompt_files_content).Replace("{prompt}", prompt)
            End If

            prompt = prompt.Replace(vbCr, "")
            request_mem = prompt

            ' Bei aktivem Streaming vorab auf TabPage_responsemd wechseln und Scintilla leeren für die Live-Ausgabe
            If SiticoneToggleSwitch_stream_use IsNot Nothing AndAlso SiticoneToggleSwitch_stream_use.Checked Then
                SiticoneTabControl_tab.SelectedTab = TabPage_responsemd
                Scintilla_response.Text = ""
                TabPage_responsemd.Refresh()
                Scintilla_response.Refresh()
            End If

            ' Statuszeilen des vorherigen Streams zurücksetzen (werden erst im Stream-Modus neu gefüllt)
            streamStatusHeader = ""
            streamStatusFooter = ""

            AppLog("[DEBUG-MainAsync] Warte auf QueryOllamaAsync...")
            Dim response As String = Await QueryOllamaAsync(model, prompt, image_contents, audio_contents, text_contents, My.Settings.option_list, system, format, think, think_level, context, extractedContext, cancellationTokenSource.Token)
            AppLog("[DEBUG-MainAsync] QueryOllamaAsync hat geantwortet!")

            response_mem = response
            SiticoneButton_show_thinking.Enabled = (extractedThinking <> "")

            Try
                Scintilla_Request_JSON.Text = JToken.Parse(Request_JSON).ToString(Formatting.Indented)
            Catch
                Scintilla_Request_JSON.Text = Request_JSON
            End Try

            If Not String.IsNullOrEmpty(response) Then
                If response.StartsWith("Error:") Then
                    Console.Beep(800, 150)
                    Threading.Thread.Sleep(50)
                    Console.Beep(600, 150)
                    Threading.Thread.Sleep(50)
                    Console.Beep(300, 150)
                Else
                    SystemSounds.Asterisk.Play()
                End If

                Response_json_nav_mem.Add(Response_JSON)
                Response_nav_pointer = Response_json_nav_mem.Count - 1

                AppLog("[DEBUG-MainAsync] Rufe render_response() auf...")
                render_response(response, isNewTurn:=True, promptText:=request_mem)

                If SiticoneToggleSwitch_sshbot.Checked AndAlso response.Contains("```bash") Then
                    SiticoneTabControl_tab.SelectedTab = TabPage_sshbot
                Else
                    SiticoneTabControl_tab.SelectedTab = TabPage_responsehtml
                End If

                UpdateMemoryUI()
            Else
                AppLog("[DEBUG-MainAsync] Response war leer, lade leeres HTML.")
                Scintilla_Response_JSON.Text = "empty"
                Scintilla_response.Text = "empty"
                NavigateWebViewHtml(BuildHtml("empty"))
                SiticoneTabControl_tab.SelectedTab = TabPage_responsehtml
            End If

        Finally
            AppLog("[DEBUG-MainAsync] Finally-Block erreicht, stoppe Timer (LLM_progress).")
            LLM_progress(False)
        End Try
    End Function

    ' Rendert einen (neuen) Antwort-Turn in den Verlauf und zeichnet die bisherige Historie neu.
    Sub render_response(response_sub As String, Optional isNewTurn As Boolean = False, Optional promptText As String = "")
        If isNewTurn Then
            Dim currentModel As String = If(SiticoneDropdown_model.SelectedItem IsNot Nothing, SiticoneDropdown_model.SelectedItem.ToString(), "Model")

            Dim newTurn As New ChatTurn With {
                .UserPrompt = promptText,
                .RequestJson = Request_JSON,
                .ResponseJson = Response_JSON,
                .API = Current_API,
                .Model = currentModel,
                .StatusHeader = streamStatusHeader,
                .StatusFooter = streamStatusFooter
            }
            chatHistory.Add(newTurn)
            currentTurnIndex = chatHistory.Count - 1
        End If

        RenderChatHistoryUpTo(currentTurnIndex)
    End Sub

    ' Liest den reinen Antworttext (response bzw. message.content) aus einer Antwort-JSON-Datei aus.
    Private Function GetResponseTextFromJson(jsonString As String) As String
        Try
            Dim json As JObject = JObject.Parse(jsonString)
            If json("response") IsNot Nothing Then
                Return json("response").ToString()
            ElseIf json("message") IsNot Nothing AndAlso json("message")("content") IsNot Nothing Then
                Return json("message")("content").ToString()
            End If
            Return "Kein Inhalt gefunden."
        Catch ex As Exception
            Return "Fehler beim Lesen der Historie: " & ex.Message
        End Try
    End Function

    ' Startet bzw. stoppt den LLM-Timeout-Fortschrittsbalken und die Button-Animation.
    Private Sub LLM_progress(start As Boolean)
        If start Then
            Dim timeoutVal As Double = Val(SiticoneTextBox_timeout.Text.Trim())
            currentTimeoutSeconds = If(timeoutVal > 0, timeoutVal, 600)
            requestStartTime = DateTime.Now

            SiticonehLineProgress_llm_timeout.Minimum = 0
            SiticonehLineProgress_llm_timeout.Maximum = 1000
            SiticonehLineProgress_llm_timeout.Value = 0
            SiticonehLineProgress_llm_timeout.Visible = True
        Else
            SiticonehLineProgress_llm_timeout.Value = 0
            ' Optional: Balken ausblenden, wenn kein Request läuft
            ' SiticonehLineProgress_llm_timeout.Visible = False
        End If

        Timer_LLM_progress.Enabled = start
        SiticonePlayPauseButton_request.ShowProgress = start
    End Sub

    ' Timer-Event: animiert den Play/Pause-Button und aktualisiert den Timeout-Fortschritt.
    Private Sub Timer_LLM_progress_Tick(sender As Object, e As EventArgs) Handles Timer_LLM_progress.Tick
        ' 1. Play/Pause-Button-Animation
        Dim progress_val = SiticonePlayPauseButton_request.PlayProgress
        progress_val += 0.05
        If progress_val >= 1 Then
            progress_val = 0
        End If
        SiticonePlayPauseButton_request.PlayProgress = progress_val

        ' 2. Timeout-Fortschritt berechnen
        If currentTimeoutSeconds > 0 Then
            Dim elapsedSeconds As Double = (DateTime.Now - requestStartTime).TotalSeconds
            Dim ratio As Double = Math.Min(1.0, Math.Max(0.0, elapsedSeconds / currentTimeoutSeconds))
            SiticonehLineProgress_llm_timeout.Value = CInt(ratio * SiticonehLineProgress_llm_timeout.Maximum)
        End If
    End Sub

    ' Klick-Handler: springt einen Chat-Verlaufsschritt zurück.
    Private Sub SiticoneButton_nav_l_Click(sender As Object, e As EventArgs) Handles SiticoneButton_nav_l.Click
        If currentTurnIndex > 0 Then
            RenderChatHistoryUpTo(currentTurnIndex - 1)
        End If
    End Sub

    ' Klick-Handler: springt einen Chat-Verlaufsschritt vor.
    Private Sub SiticoneButton_nav_r_Click(sender As Object, e As EventArgs) Handles SiticoneButton_nav_r.Click
        If chatHistory IsNot Nothing AndAlso currentTurnIndex < chatHistory.Count - 1 Then
            RenderChatHistoryUpTo(currentTurnIndex + 1)
        End If
    End Sub

    ' Stellt die UI auf den angegebenen Verlaufsschritt ein (Prompt, Antwort, JSON, Code, Timing).
    Private Sub RenderChatHistoryUpTo(ByVal maxIndex As Integer)
        If chatHistory Is Nothing OrElse chatHistory.Count = 0 Then
            currentTurnIndex = -1
            extractedContext.Clear()
            loadedContextModel = ""
            extractedThinking = ""
            conversationHistoryMarkdown.Clear()
            Scintilla_response.Text = ""
            Scintilla_Request_JSON.Text = ""
            Scintilla_Response_JSON.Text = ""
            CodeBlock_List.Clear()
            SiticoneDropdown_language.Items.Clear()
            Scintilla_code_block.Text = ""
            SiticoneTextArea_run_output.Text = ""
            NavigateWebViewHtml(BuildHtml("*Context memory and HTML history have been cleared.*"))
            UpdateButtonStates()
            Return
        End If

        If maxIndex < 0 Then maxIndex = 0
        If maxIndex >= chatHistory.Count Then maxIndex = chatHistory.Count - 1

        currentTurnIndex = maxIndex
        Dim turn As ChatTurn = chatHistory(currentTurnIndex)

        ' 1. Variablen für den aktuellen Stand synchronisieren
        Request_JSON = turn.RequestJson
        Response_JSON = turn.ResponseJson
        Current_API = turn.API
        request_mem = turn.UserPrompt

        ' 2. Tokens, Kontext, Thinking und Timing dynamisch aus ResponseJSON extrahieren
        extractedContext.Clear()
        loadedContextModel = ""
        extractedThinking = ""
        timing_total_duration = 0
        timing_load_duration = 0
        timing_prompt_eval_count = 0
        timing_prompt_eval_duration = 0
        timing_eval_count = 0
        timing_eval_duration = 0

        Try
            If Not String.IsNullOrWhiteSpace(turn.ResponseJson) AndAlso turn.ResponseJson <> "empty" Then
                Dim json As JObject = JObject.Parse(turn.ResponseJson)

                ' Kontext-Tokens
                Dim tempItems = json("context")?.ToObject(Of List(Of Integer))()
                If tempItems IsNot Nothing Then
                    extractedContext.AddRange(tempItems)
                End If

                ' Thinking-Prozess
                extractedThinking = json.SelectToken("thinking")?.ToString()

                ' Token-Zähler und Timing-Statistiken
                timing_total_duration = json.SelectToken("total_duration")?.Value(Of Long)
                timing_load_duration = json.SelectToken("load_duration")?.Value(Of Long)
                timing_prompt_eval_count = json.SelectToken("prompt_eval_count")?.Value(Of Long)
                timing_prompt_eval_duration = json.SelectToken("prompt_eval_duration")?.Value(Of Long)
                timing_eval_count = json.SelectToken("eval_count")?.Value(Of Long)
                timing_eval_duration = json.SelectToken("eval_duration")?.Value(Of Long)
            End If
        Catch ex As Exception
            AppLog($"[DEBUG-RenderChatHistoryUpTo] Fehler beim Parsen der Tokens/Timing: {ex.Message}")
        End Try

        SiticoneButton_show_thinking.Enabled = Not String.IsNullOrEmpty(extractedThinking)
        SiticoneButton_timing.Enabled = (timing_total_duration > 0)

        ' 3. Markdown für den selektierten Eintrag ermitteln und in Scintilla setzen
        Dim currentMarkdown As String = GetResponseMarkdown(turn.ResponseJson, turn.RequestJson, turn.API)
        response_mem = currentMarkdown

        ' Statuszeilen des Stream-Modus oberhalb und unterhalb des Antwort-Textes anzeigen
        Dim statusHeader As String = If(turn.StatusHeader, "")
        Dim statusFooter As String = If(turn.StatusFooter, "")
        Scintilla_response.Text = (statusHeader & currentMarkdown & statusFooter).Replace(vbCrLf, vbLf).Replace(vbCr, vbLf).Replace(vbLf, vbCrLf)

        ' 4. Request JSON und Response JSON im Scintilla Viewer formatieren
        Try
            Scintilla_Request_JSON.Text = JToken.Parse(turn.RequestJson).ToString(Formatting.Indented)
        Catch
            Scintilla_Request_JSON.Text = If(turn.RequestJson, "")
        End Try

        Try
            Dim parsedJson As JToken = JToken.Parse(turn.ResponseJson)
            If parsedJson("image") IsNot Nothing Then
                parsedJson("image") = "<... Base64 Image Data Truncated ...>"
            End If
            Scintilla_Response_JSON.Text = parsedJson.ToString(Formatting.Indented)
        Catch
            Scintilla_Response_JSON.Text = If(turn.ResponseJson, "")
        End Try

        ' 5. CodeBlock-Extraktion für den selektierten Eintrag durchführen
        CodeBlock_List.Clear()
        ToolsCodeBlockJson = "empty"
        SiticoneDropdown_language.Items.Clear()
        Scintilla_code_block.Text = ""
        SiticoneTextArea_run_output.Text = ""

        CodeBlock_List = ExtractCodeBlocks(currentMarkdown)
        SiticoneButton_code_run.Enabled = False

        If CodeBlock_List.Count >= 1 Then
            For i As Integer = 0 To CodeBlock_List.Count - 1
                Dim block As CodeBlock = CodeBlock_List(i)
                Dim displayLanguage As String = If(String.IsNullOrWhiteSpace(block.Language), "unknown", block.Language)
                SiticoneDropdown_language.Items.Add($"{i + 1}. {displayLanguage}")
            Next
            SiticoneDropdown_language.SelectedIndex = 0
            change_language()
        End If

        ' 6. HTML Seite für alle gespeicherten Antworten bis zum gerade angewählten Eintrag neu generieren
        RebuildConversationMarkdownUpToCurrent()
        NavigateWebViewHtml(BuildHtml(conversationHistoryMarkdown.ToString()))

        SiticoneButton_HTMLtoPDF.Enabled = True
        UpdateButtonStates()
    End Sub


    ' Baut den kumulierten Markdown-Verlauf bis zum aktuellen Eintrag neu auf.
    Private Sub RebuildConversationMarkdownUpToCurrent()
        conversationHistoryMarkdown.Clear()
        If chatHistory Is Nothing OrElse chatHistory.Count = 0 OrElse currentTurnIndex < 0 Then Return

        For i As Integer = 0 To currentTurnIndex
            Dim turn = chatHistory(i)

            'Dim displayModel As String = GetModelNameFromTurn(turn.ResponseJson, turn.RequestJson)
            Dim displayModel As String = If(Not String.IsNullOrWhiteSpace(turn.Model), turn.Model, GetModelNameFromTurn(turn.ResponseJson, turn.RequestJson))
            Dim turnMarkdownText As String = GetResponseMarkdown(turn.ResponseJson, turn.RequestJson, turn.API)


            Dim promptBodyHtml As String = BuildUserPromptBodyHtml(turn.UserPrompt)

            Dim userBubbleHtml As String = $"<div style=""background-color: #f0f2f5; border-radius: 12px; padding: 12px 16px; margin: 12px 0 20px 0; border: 1px solid #e4e6eb; border-left: 4px solid #0078d4; box-shadow: 0 2px 4px rgba(0,0,0,0.05);"">" &
                                           $"<div style=""font-weight: 600; font-size: 0.95em; color: #1c1e21; margin-bottom: 6px;"">👤 User</div>" &
                                           $"<div style=""color: #050505; line-height: 1.5; font-size: 0.98em;"">{promptBodyHtml}</div>" &
                                           $"</div>"

            Dim turnMarkdown As String = userBubbleHtml & vbCrLf & vbCrLf &
                                         $"### 🤖 {displayModel}{vbCrLf}{turnMarkdownText}{vbCrLf}{vbCrLf}---{vbCrLf}"

            conversationHistoryMarkdown.AppendLine(turnMarkdown)
        Next
    End Sub

    ' Formatiert den User-Prompt für die HTML-Bubble; sehr lange Prompts (z. B. importierte Dateien)
    ' werden mit einer kurzen Vorschau und einem einklappbaren <details>-Bereich dargestellt.
    Private Function BuildUserPromptBodyHtml(rawPrompt As String) As String
        If String.IsNullOrEmpty(rawPrompt) Then Return ""

        Const CollapseCharThreshold As Integer = 1500
        Const CollapseLineThreshold As Integer = 12
        Const PreviewMaxChars As Integer = 400
        Const PreviewMaxLines As Integer = 6

        Dim normalized As String = rawPrompt.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf)
        Dim lineCount As Integer = 1
        For Each ch As Char In normalized
            If ch = CChar(vbLf) Then
                lineCount += 1
                If lineCount > CollapseLineThreshold Then Exit For
            End If
        Next

        Dim encodedFull As String = System.Web.HttpUtility.HtmlEncode(normalized).Replace(vbLf, "<br>")

        If normalized.Length <= CollapseCharThreshold AndAlso lineCount <= CollapseLineThreshold Then
            Return encodedFull
        End If

        ' Kurze Vorschau erstellen (maximal PreviewMaxLines Zeilen und PreviewMaxChars Zeichen)
        Dim previewBuilder As New StringBuilder()
        Dim previewLines As String() = normalized.Split(CChar(vbLf))
        Dim maxLinesToTake As Integer = Math.Min(previewLines.Length, PreviewMaxLines)
        For idx As Integer = 0 To maxLinesToTake - 1
            If idx > 0 Then previewBuilder.Append(vbLf)
            previewBuilder.Append(previewLines(idx))
            If previewBuilder.Length >= PreviewMaxChars Then Exit For
        Next

        Dim previewText As String = previewBuilder.ToString()
        If previewText.Length > PreviewMaxChars Then
            previewText = previewText.Substring(0, PreviewMaxChars).TrimEnd()
        End If
        previewText &= " ..."

        Dim encodedPreview As String = System.Web.HttpUtility.HtmlEncode(previewText).Replace(vbLf, "<br>")

        Dim byteCount As Integer = System.Text.Encoding.UTF8.GetByteCount(rawPrompt)
        Dim sizeLabel As String
        If byteCount >= 1024 * 1024 Then
            sizeLabel = $"{(byteCount / (1024.0 * 1024.0)):0.00} MB"
        ElseIf byteCount >= 1024 Then
            sizeLabel = $"{(byteCount / 1024.0):0.0} KB"
        Else
            sizeLabel = $"{byteCount} Bytes"
        End If

        'Dim summaryText As String = System.Web.HttpUtility.HtmlEncode($"Vollständigen Prompt ein-/ausklappen ({rawPrompt.Length:N0} Zeichen, {sizeLabel})")
        Dim summaryText As String = System.Web.HttpUtility.HtmlEncode($"Expand/collapse full prompt ({rawPrompt.Length:N0} characters, {sizeLabel})")

        Return $"<div>{encodedPreview}</div>" &
               $"<details style=""margin-top: 8px;"">" &
               $"<summary style=""cursor: pointer; color: #0078d4; font-weight: 600; user-select: none;"">{summaryText}</summary>" &
               $"<div style=""margin-top: 8px; max-height: 500px; overflow: auto; background-color: #ffffff; border: 1px solid #d0d7de; border-radius: 8px; padding: 10px 12px; font-family: Consolas, 'Courier New', monospace; font-size: 0.9em; line-height: 1.45; word-break: break-word;"">{encodedFull}</div>" &
               $"</details>"
    End Function


    ' Liefert den HTML-Kopf (Styles/Head) für die generierte Antwortsicht.
    Private Function GetHtmlHeader() As String
        Return "<html><head><meta charset='utf-8'>" &
           "<style>" &
           "  body { font-family: 'Segoe UI', sans-serif; background-color: #1e1e1e; color: #dcdcdc; margin: 10px; padding: 0; }" &
           "  .chat-turn { margin-bottom: 20px; border-bottom: 1px solid #333; padding-bottom: 10px; }" &
           "  .user-message { background-color: #2d2d2d; padding: 10px; border-radius: 6px; margin-bottom: 8px; font-weight: bold; }" &
           "  .assistant-message { background-color: #252526; padding: 10px; border-radius: 6px; }" &
           "</style></head><body>"
    End Function

    ' Liefert den HTML-Fuß (Scroll-Script + Body-Schluss) für die generierte Antwortsicht.
    Private Function GetHtmlFooter() As String
        Return "<script>window.scrollTo(0, document.body.scrollHeight);</script></body></html>"
    End Function

    ' Aktualisiert die Aktivität der Zurück-/Vor-Buttons je nach Verlaufslänge.
    Private Sub UpdateButtonStates()
        Dim hasHistory As Boolean = (chatHistory IsNot Nothing AndAlso chatHistory.Count > 0)

        ' Zurück-Button ist aktiv, sobald wir mehr als 1 Eintrag haben und nicht beim ersten stehen
        SiticoneButton_nav_l.Enabled = hasHistory AndAlso (currentTurnIndex > 0)

        ' Vor-Button ist aktiv, wenn wir zurückgesprungen sind
        SiticoneButton_nav_r.Enabled = hasHistory AndAlso (currentTurnIndex < chatHistory.Count - 1)

        UpdateMemoryUI()
    End Sub

    ' Klick-Handler: löscht den gesamten Chat-Verlauf und den Kontext-Speicher.
    Private Sub SiticoneButton_nav_clear_Click(sender As Object, e As EventArgs) Handles SiticoneButton_nav_clear.Click
        AppLog("[DEBUG-nav_clear_Click] User hat Navigation und Context gelöscht.")

        chatHistory.Clear()
        currentTurnIndex = -1

        Response_nav_pointer = -1
        Response_json_nav_mem.Clear()
        extractedContext.Clear()
        loadedContextModel = ""
        extractedThinking = ""
        conversationHistoryMarkdown.Clear()

        Scintilla_response.Text = ""
        Scintilla_Request_JSON.Text = ""
        Scintilla_Response_JSON.Text = ""
        CodeBlock_List.Clear()
        SiticoneDropdown_language.Items.Clear()
        Scintilla_code_block.Text = ""
        SiticoneTextArea_run_output.Text = ""

        NavigateWebViewHtml(BuildHtml("*Context memory and HTML history have been cleared.*"))

        UpdateButtonStates()
    End Sub

    ' Lädt HTML-Inhalte sicher in WebView21. Bei großen Inhalten (WebView2 NavigateToString-Limit liegt bei 2 MB)
    ' wird automatisch auf eine temporäre Datei über den virtuellen Host https://ollama.local/ ausgewichen.
    Private Sub NavigateWebViewHtml(htmlContent As String)
        If WebView21 Is Nothing OrElse WebView21.CoreWebView2 Is Nothing Then Return
        If htmlContent Is Nothing Then htmlContent = ""

        If htmlContent.Length <= WebView2NavigateToStringSafeCharLimit Then
            Try
                WebView21.NavigateToString(htmlContent)
                Return
            Catch ex As ArgumentException
                AppLog($"[DEBUG-WebView2] NavigateToString fehlgeschlagen ({htmlContent.Length} Zeichen), weiche auf Temp-Datei aus: {ex.Message}")
            End Try
        Else
            AppLog($"[DEBUG-WebView2] HTML-Inhalt zu groß für NavigateToString ({htmlContent.Length} Zeichen), nutze Temp-Datei über ollama.local.")
        End If

        Dim tempDir As String = IO.Path.GetTempPath()
        Dim fileName As String = $"ollama_desktop_chat_{Environment.ProcessId}.html"
        Dim tempFilePath As String = IO.Path.Combine(tempDir, fileName)
        Dim utf8NoBom As New System.Text.UTF8Encoding(False)

        Try
            File.WriteAllText(tempFilePath, htmlContent, utf8NoBom)
        Catch ex As IOException
            fileName = $"ollama_desktop_chat_{Environment.ProcessId}_{Guid.NewGuid():N}.html"
            tempFilePath = IO.Path.Combine(tempDir, fileName)
            File.WriteAllText(tempFilePath, htmlContent, utf8NoBom)
        End Try

        webViewTempHtmlFiles.Add(tempFilePath)
        Dim virtualUrl As String = $"https://ollama.local/{Uri.EscapeDataString(fileName)}?v={DateTime.UtcNow.Ticks}"
        WebView21.CoreWebView2.Navigate(virtualUrl)
    End Sub

    ' Aktualisiert die Seitenzähler-Anzeige und die "Use Last Context"-Information.
    Private Sub UpdateMemoryUI()
        Dim currentPage As Integer = currentTurnIndex + 1
        Dim totalPages As Integer = If(chatHistory IsNot Nothing, chatHistory.Count, 0)
        Dim ctxCount As Integer = extractedContext.Count

        SiticoneButton_nav_clear.Text = $"{currentPage}/{totalPages} ({ctxCount})"

        Dim contextUsable As Boolean = IsContextUsable()

        If contextUsable Then
            ' Ja: Kontext ist aktiv und passt zum gewählten Modell
            SiticoneButton_nav_clear.ButtonBackColor = Color.FromArgb(0, 128, 0)
            SiticoneLabel_last_context.Text = $"Use Last Context ({ctxCount} Tokens)"
        Else
            ' Nein: Kontext deaktiviert, leer oder Modell stimmt nicht überein
            SiticoneButton_nav_clear.ButtonBackColor = Color.FromArgb(128, 84, 84)

            If SiticoneToggleSwitch_last_context.Checked AndAlso ctxCount > 0 AndAlso chatHistory IsNot Nothing AndAlso currentTurnIndex >= 0 AndAlso currentTurnIndex < chatHistory.Count Then
                Dim turnModel As String = chatHistory(currentTurnIndex).Model
                SiticoneLabel_last_context.Text = $"Use Last Context ({ctxCount} Tokens - inactive for current model)"
            Else
                SiticoneLabel_last_context.Text = $"Use Last Context ({ctxCount} Tokens)"
            End If
        End If
    End Sub

    ' Wandelt Markdown in HTML um (inkl. Mathe, Sprache-Tags und Thinking-Blöcken) und fügt die Vorlage ein.
    Private Function BuildHtml(markDownStr As String) As String
        Dim pipeline = New MarkdownPipelineBuilder() _
        .UseAdvancedExtensions() _
        .UseMathematics() _
        .UseEmojiAndSmiley() _
        .Build()

        markDownStr = markDownStr.Replace("\[", "$$")
        markDownStr = markDownStr.Replace("\]", "$$")
        markDownStr = markDownStr.Replace("\(", "$")
        markDownStr = markDownStr.Replace("\)", "$")
        markDownStr = markDownStr.Replace("\begin{equation}", "$$")
        markDownStr = markDownStr.Replace("\end{equation}", "$$")
        markDownStr = AddLanguageTag(markDownStr)
        markDownStr = ConvertThinkBlocks(markDownStr)

        If SiticoneToggleSwitch_test.Checked = True Then
            Clipboard.SetText(markDownStr)
        End If
        Dim htmlContent As String = Markdig.Markdown.ToHtml(markDownStr, pipeline)

        Dim fullHtml = Replace(My.Settings.html_def, "{htmlContent}", htmlContent)

        Return fullHtml
    End Function

    ' Ergänzt <lang>-Tags vor Code-Block-Sprachebezeichnungen im Markdown.
    Function AddLanguageTag(markdown As String) As String
        Dim lines As String() = markdown.Split({vbCrLf, vbCr, vbLf}, StringSplitOptions.None)
        Dim result As New System.Text.StringBuilder()

        For Each line As String In lines
            If line.Trim().StartsWith("```") And (line.Trim().Length > 3) Then
                Dim language As String = Mid(line.Trim(), 4).Trim()
                Dim leadingSpaces As Integer = line.Length - line.TrimStart().Length
                result.AppendLine(Space(leadingSpaces) & "<lang>" & language & "</lang>")
                result.AppendLine(line)

            Else
                result.AppendLine(line)
            End If
        Next
        Return result.ToString()
    End Function

    ' Wandelt </think>-Blöcke in zitierte "think:"-Abschnitte um.
    Public Function ConvertThinkBlocks(markdown As String) As String
        Dim pattern As String = "<think>(.*?)</think>"

        Dim evaluator As MatchEvaluator = Function(m As Match)
                                              Dim content As String = m.Groups(1).Value.Trim()
                                              Dim lines As String() = Regex.Split(content, "\r?\n")
                                              For i As Integer = 0 To lines.Length - 1
                                                  lines(i) = "> " & lines(i)
                                              Next
                                              Dim newContent As String = "> **think:**" & Environment.NewLine & String.Join(Environment.NewLine, lines)
                                              Return newContent
                                          End Function

        Dim result As String = Regex.Replace(markdown, pattern, evaluator, RegexOptions.Singleline)
        Return result
    End Function

    ' --- Statusmeldungen für den Stream-Modus ---
    ' Baut eine Statuszeile im Format "[Status: ...]" für die Live-Ausgabe.
    Private Function StreamStatusText(key As String) As String
        Dim msg As String
        Select Case key
            Case "request"
                msg = "Request sent - model may be loading..."
            Case "loading"
                msg = "Loading model..."
            Case "prefill"
                msg = "Evaluating prompt (prefill)..."
            Case "thinking"
                msg = "Model is thinking..."
            Case "generating"
                msg = "Generating response..."
            Case "done"
                msg = "Done"
            Case "cancelled"
                msg = "Cancelled"
            Case "error"
                msg = "Error"
            Case Else
                msg = key
        End Select

        Return "[Status: " & msg & "]"
    End Function

    ' Liest einen numerischen Wert (als Long) aus einem JSON-Token; 0 falls nicht vorhanden/kein Zahl.
    Private Function JsonLong(token As JToken) As Long
        If token Is Nothing Then Return 0
        Try
            Return token.Value(Of Long)
        Catch
            Return 0
        End Try
    End Function

    ' Prüft über /api/ps, ob das angeforderte Modell aktuell im Server-Speicher geladen ist.
    ' Damit kann die Statusmeldung "Modell wird geladen" nur ausgegeben werden, wenn
    ' tatsächlich ein Ladevorgang stattfindet.
    Private Async Function IsModelLoadedAsync(model As String, baseUrl As String) As Task(Of Boolean)
        Try
            Using psClient As HttpClient = CreateConfiguredHttpClient(3)
                Dim psUrl As String = $"{baseUrl}/api/ps"
                Dim psBody As String = Await psClient.GetStringAsync(psUrl)

                Dim psJson As JObject = JObject.Parse(psBody)
                Dim psModels As JArray = psJson("models")
                If psModels Is Nothing Then Return False

                Dim wanted As String = NormalizeModelName(model)

                For Each psModel As JToken In psModels
                    Dim psName As String = psModel("name")?.ToString()
                    If String.IsNullOrEmpty(psName) Then Continue For

                    If NormalizeModelName(psName) = wanted Then
                        Return True
                    End If
                Next

                Return False
            End Using
        Catch ex As Exception
            ' Bei Servern ohne /api/ps (z.B. Cloud-APIs) keine Lade-Meldung ausgeben
            AppLog($"[DEBUG-Stream] Modell-Ladecheck nicht möglich: {ex.Message}")
            Return True
        End Try
    End Function

    ' Normalisiert einen Modellnamen für den Vergleich (ohne ":latest"-Suffix, Kleinschreibung).
    Private Function NormalizeModelName(model As String) As String
        If String.IsNullOrWhiteSpace(model) Then Return ""
        Dim name As String = model.Trim().ToLowerInvariant()
        If name.EndsWith(":latest") Then
            name = name.Substring(0, name.Length - ":latest".Length)
        End If
        Return name
    End Function

    ' Baut die Abschluss-Statuszeile inkl. Grund und Metriken aus dem finalen Chunk.
    Private Function BuildStreamDoneStatus(lastChunk As JObject) As String
        Dim reason As String = lastChunk?.SelectToken("done_reason")?.ToString()
        If String.IsNullOrWhiteSpace(reason) Then
            reason = "unknown"
        End If

        Dim loadMs As Double = JsonLong(lastChunk?.SelectToken("load_duration")) / 1e6
        Dim promptMs As Double = JsonLong(lastChunk?.SelectToken("prompt_eval_duration")) / 1e6
        Dim totalS As Double = JsonLong(lastChunk?.SelectToken("total_duration")) / 1e9
        Dim evalCount As Long = JsonLong(lastChunk?.SelectToken("eval_count"))
        Dim evalDur As Double = JsonLong(lastChunk?.SelectToken("eval_duration")) / 1e9

        Dim tps As Double = If(evalDur > 0, evalCount / evalDur, 0.0)

        Dim parts As New List(Of String)()
        parts.Add(StreamStatusText("done"))
        parts.Add($"Reason: {reason}")
        parts.Add($"Load: {loadMs:F0} ms")
        If promptMs > 0 Then
            parts.Add($"Prefill: {promptMs:F0} ms")
        End If
        parts.Add($"Total: {totalS:F2} s")
        parts.Add($"Speed: {tps:F1} Tokens/s")

        Return String.Join(" | ", parts)
    End Function

    ' Baut die Ollama-Request-Nutzlast, sendet sie und wertet die Antwort (Text, Bild, TTS) aus.
    Private Async Function QueryOllamaAsync(model As String,
                                            prompt As String,
                                            image_list As List(Of image_content_def),
                                            audio_list As List(Of audio_content_def),
                                            text_list As List(Of text_content_def),
                                            option_list As System.Collections.Specialized.StringCollection,
                                            Optional system As String = "",
                                            Optional format As String = "",
                                            Optional think As Boolean = False,
                                            Optional think_level As String = "false",
                                            Optional context As Boolean = False,
                                            Optional last_context As List(Of Integer) = Nothing,
                                            Optional ct As CancellationToken = Nothing) As Task(Of String)

        AppLog($"[DEBUG-QueryOllama] ---> QueryOllamaAsync gestartet. Model: '{model}'")

        ' Prüfen, ob die Speech-API (/v1/audio/speech) über den Switch aktiviert ist
        Dim isSpeechMode As Boolean = (SiticoneToggleSwitch_speech_api_use IsNot Nothing AndAlso SiticoneToggleSwitch_speech_api_use.Checked)
        ' Streaming-Modus prüfen (nur für normale Generierung, nicht für Speech oder DecisionTools)
        Dim isStreamMode As Boolean = (SiticoneToggleSwitch_stream_use IsNot Nothing AndAlso SiticoneToggleSwitch_stream_use.Checked AndAlso Not isSpeechMode AndAlso Not SiticoneToggleSwitch_decisiontools.Checked)
        ' Gewählte Stimme aus dem Dropdown ermitteln (Fallback auf "default")
        Dim selectedVoice As String = If(SiticoneDropdown_voice.SelectedItem IsNot Nothing, SiticoneDropdown_voice.SelectedItem.ToString().Trim(), "default")

        ' 1. Basis-URL ermitteln (lokal http:// oder Cloud https://) und API-Endpunkt wählen
        Dim baseUrl As String = GetBaseApiUrl()
        Dim apiUrl As String

        If isSpeechMode Then
            apiUrl = $"{baseUrl}/v1/audio/speech"
            Current_API = "/v1/audio/speech"
        ElseIf SiticoneToggleSwitch_decisiontools.Checked Then
            apiUrl = $"{baseUrl}/v1/systemone"
            Current_API = "/v1/systemone"
        Else
            apiUrl = $"{baseUrl}/api/generate"
            Current_API = "/api/generate"
        End If

        Dim requestBody As String = ""

        If image_list IsNot Nothing AndAlso image_list.Count > 0 AndAlso prompt = "" Then
            prompt = "Analyse Image"
        End If

        If audio_list IsNot Nothing AndAlso audio_list.Count > 0 AndAlso prompt = "" Then
            prompt = "Analyse Audio"
        End If

        ' Options-Dictionary vorbereiten
        Dim options As Dictionary(Of String, Object) = BuildConfiguredOptions()

        ' 2. PAYLOAD GENERIERUNG
        If isSpeechMode Then
            AppLog($"[DEBUG-QueryOllama] Modus: Speech / Text-to-Audio ({apiUrl})")

            ' Bereinigung des Textes vor der Sprachgenerierung
            Dim cleanText As String = Regex.Replace(prompt, "<think>.*?</think>", "", RegexOptions.Singleline)
            cleanText = Regex.Replace(cleanText, "```.*?```", "", RegexOptions.Singleline)
            cleanText = Regex.Replace(cleanText, "[#*`_>\[\]]", "").Trim()

            If SiticoneDropdown_voice.SelectedItem IsNot Nothing Then
                selectedVoice = SiticoneDropdown_voice.SelectedItem.ToString().Trim()
            End If

            Dim payload As New JObject()
            payload("model") = model
            payload("input") = If(String.IsNullOrWhiteSpace(cleanText), prompt, cleanText)
            payload("voice") = selectedVoice

            requestBody = payload.ToString(Newtonsoft.Json.Formatting.None)
            AppLog($"[DEBUG-QueryOllama] Speech Payload erstellt mit Stimme: '{selectedVoice}'")

        ElseIf SiticoneToggleSwitch_decisiontools.Checked Then
            AppLog($"[DEBUG-QueryOllama] Modus: Decision Tools ({apiUrl})")

            Dim payload As New JObject()
            payload("model") = model
            payload("state") = prompt

            ' Bilder für Decision-Modelle hinzufügen
            If image_list.Count > 0 Then
                AppLog($"[DEBUG-QueryOllama] Füge {image_list.Count} Bild(er) zum Decision-Payload hinzu.")
                Dim base64Images As New List(Of String)
                For Each imgObj In image_list
                    base64Images.Add(imgObj.base64String)
                Next
                payload("images") = JArray.FromObject(base64Images)
            End If

            ' Questions-Objekt verarbeiten
            Dim rawQuestions As String = Scintilla_Decision_Json.Text.Trim()
            Try
                If Not String.IsNullOrEmpty(rawQuestions) Then
                    Dim parsedJson As JToken = JToken.Parse(rawQuestions)
                    If parsedJson.Type = JTokenType.Object AndAlso parsedJson("questions") IsNot Nothing Then
                        payload("questions") = parsedJson("questions")
                    Else
                        payload("questions") = parsedJson
                    End If
                Else
                    payload("questions") = New JObject()
                End If
            Catch ex As Exception
                AppLog($"[DEBUG-QueryOllama] FEHLER beim Parsen von Scintilla_Decision_Json: {ex.Message}")
                payload("questions") = New JObject()
            End Try

            requestBody = payload.ToString(Newtonsoft.Json.Formatting.None)

        Else
            AppLog($"[DEBUG-QueryOllama] Modus: Normal ({apiUrl}) - Streaming: {isStreamMode}")

            Dim payload As New Dictionary(Of String, Object) From {
                {"model", model},
                {"prompt", prompt},
                {"stream", isStreamMode}
            }

            If Not String.IsNullOrEmpty(format) Then
                Dim raw = format.Trim()
                Try
                    payload("format") = JToken.Parse(raw)
                Catch ex As Exception
                    payload("format") = raw
                End Try
            End If

            ' Multimodale Binärdaten (Bilder UND Audio) zusammen in das "images"-Array legen
            If image_list.Count > 0 OrElse audio_list.Count > 0 Then
                Dim base64Media As New List(Of String)

                For Each imgObj In image_list
                    base64Media.Add(imgObj.base64String)
                Next

                For Each audObj In audio_list
                    base64Media.Add(audObj.base64String)
                Next

                payload("images") = base64Media
                AppLog($"[DEBUG-QueryOllama] Multimodale Nutzlast: {image_list.Count} Bild(er) und {audio_list.Count} Audio-Datei(en) an 'images' übergeben.")
            End If

            If Not String.IsNullOrEmpty(system) Then
                payload("system") = system
            End If

            If think Then
                Dim normalizedThink As String = If(think_level, "").Trim()
                Select Case normalizedThink.ToLowerInvariant()
                    Case "false", "" : payload("think") = False
                    Case "true" : payload("think") = True
                    Case Else : payload("think") = normalizedThink
                End Select
            End If

            If context AndAlso last_context IsNot Nothing AndAlso last_context.Count <> 0 Then
                payload("context") = last_context
            End If

            If options.Count > 0 Then
                payload("options") = options
            End If

            requestBody = JsonConvert.SerializeObject(payload)
        End If

        ' 3. UI Request_JSON vorbereiten (Große Mediendaten für Log/Anzeige einkürzen)
        Try
            Dim jsonObj As JObject = JObject.Parse(requestBody)
            If jsonObj("images") IsNot Nothing Then
                jsonObj("images") = JArray.Parse("[""<... Base64 Media Data Truncated ...>""]")
            End If
            Request_JSON = jsonObj.ToString()
            AppLog("[DEBUG-QueryOllama] JSON für UI erfolgreich generiert.")
        Catch ex As Exception
            AppLog($"[DEBUG-QueryOllama] FEHLER beim Parsen des Request-JSONs für das UI: {ex.Message}")
            Request_JSON = requestBody.Substring(0, Math.Min(requestBody.Length, 5000))
        End Try

        AppLog($"[DEBUG-QueryOllama] Payload-Generierung beendet. URL: {apiUrl}")

        ' 4. HTTP REQUEST AUSFÜHREN
        If SiticoneToggleSwitch_test.Checked = False Then

            Response_JSON = ""

            Dim timeoutSecs As Double = Val(SiticoneTextBox_timeout.Text.Trim())
            If timeoutSecs <= 0 Then
                AppLog("[DEBUG-QueryOllama] WARNUNG: Timeout war <= 0 oder ungültig. Setze Fallback auf 600 Sekunden.")
                timeoutSecs = 600
            End If

            ' Nutzt die konfigurierte Factory (inkl. Proxy und Bearer-Auth für Cloud-Dienste)
            Using client As HttpClient = CreateConfiguredHttpClient(timeoutSecs)
                AppLog($"[DEBUG-QueryOllama] HttpClient Timeout gesetzt auf: {timeoutSecs} Sekunden.")

                Dim content As New StringContent(requestBody, Encoding.UTF8, "application/json")
                Dim sbHeader As New StringBuilder()

                Try
                    AppLog("[DEBUG-QueryOllama] Sende POST Request an Ollama...")
                    requestStartTime = DateTime.Now
                    Dim requestMsg As New HttpRequestMessage(HttpMethod.Post, apiUrl) With {
                        .Content = content
                    }

                    ' Statusmeldungen des Stream-Modus VOR dem Request ausgeben.
                    ' Wichtig: SendAsync blockiert, bis der Server die HTTP-Header sendet - und Ollama
                    ' liefert diese erst NACH dem Modell-Laden. Die Statuszeilen müssen deshalb
                    ' schon vor dem Request in die Anzeige geschrieben werden.
                    Dim chunkProgress As Progress(Of String) = Nothing
                    Dim headerLock As New Object()

                    If isStreamMode Then
                        chunkProgress = New Progress(Of String)(
                            Sub(chunk As String)
                                If Not String.IsNullOrEmpty(chunk) Then
                                    Scintilla_response.AppendText(chunk)
                                    Scintilla_response.GotoPosition(Scintilla_response.TextLength)
                                    Scintilla_response.ScrollCaret()
                                End If
                            End Sub
                        )

                        ' Kopf-Statuszeilen (Anfrage / Modell-Laden) ausgeben.
                        ' Das Modell wird nur dann als "wird geladen" gemeldet, wenn es laut
                        ' /api/ps noch nicht im Server-Speicher liegt.
                        ' Diese Ausgabe laeuft direkt auf dem UI-Thread, daher wird synchron
                        ' in das Scintilla-Control geschrieben - so ist die Zeile SOFORT sichtbar.
                        Dim emitHeader = Sub(key As String)
                            Dim statusLine As String = StreamStatusText(key) & vbCrLf
                            SyncLock headerLock
                                sbHeader.Append(statusLine)
                            End SyncLock
                            Scintilla_response.AppendText(statusLine)
                            Scintilla_response.GotoPosition(Scintilla_response.TextLength)
                            Scintilla_response.ScrollCaret()
                        End Sub

                        ' Erste Meldung sofort anzeigen - noch vor jedem Server-Call.
                        emitHeader("request")

                        ' Pruefung, ob das Modell bereits geladen ist (lokaler, schneller Server-Call)
                        Dim modelAlreadyLoaded As Boolean = Await IsModelLoadedAsync(model, baseUrl)
                        If Not modelAlreadyLoaded Then
                            emitHeader("loading")
                        End If
                    End If

                    Dim response As HttpResponseMessage = Await client.SendAsync(requestMsg, HttpCompletionOption.ResponseHeadersRead, ct)
                    AppLog($"[DEBUG-QueryOllama] Antwort erhalten. StatusCode: {response.StatusCode}")

                    If response.IsSuccessStatusCode Then

                        ' --- Fall 1: Sprachgenerierung (/v1/audio/speech liefert einen binären WAV-Stream) ---
                        If isSpeechMode Then
                            Dim audioBytes As Byte() = Await response.Content.ReadAsByteArrayAsync()
                            Dim fileName As String = $"ollama_speech_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString().Substring(0, 5)}.wav"
                            Dim tempFilePath As String = IO.Path.Combine(IO.Path.GetTempPath(), fileName)

                            IO.File.WriteAllBytes(tempFilePath, audioBytes)
                            AppLog($"[DEBUG-QueryOllama] Speech-WAV empfangen und gespeichert: {tempFilePath} ({audioBytes.Length} Bytes)")

                            ' HTML5-Audio-Player mit Autoplay für WebView2 vorbereiten (inklusive Modell und Stimme)
                            Dim virtualUrl As String = $"https://ollama.local/{Uri.EscapeDataString(fileName)}"
                            Dim safeModel As String = HttpUtility.HtmlEncode(model)
                            Dim safeVoice As String = HttpUtility.HtmlEncode(selectedVoice)
                            Dim safePrompt As String = HttpUtility.HtmlEncode(prompt)
                            Dim audioPlayerHtml As String = $"<div style='margin: 15px 0; padding: 12px; background-color: #252526; border-radius: 8px; border: 1px solid #3e3e42;'>" &
                                                            $"<div style='font-size: 0.9em; font-weight: bold; color: #569cd6; margin-bottom: 8px;'>🔊 Generated speech output ({safeModel} | Voice: {safeVoice}):</div>" &
                                                            $"<div style='font-style: italic; color: #cccccc; margin-bottom: 10px;'>""{safePrompt}""</div>" &
                                                            $"<audio controls autoplay src='{virtualUrl}' style='width: 100%; height: 35px;'></audio>" &
                                                            $"</div>"

                            Dim speechRespJson As New JObject() From {
                                {"model", model},
                                {"voice", selectedVoice},
                                {"status", "audio_generated"},
                                {"bytes", audioBytes.Length},
                                {"file", fileName}
                            }
                            Response_JSON = speechRespJson.ToString(Formatting.None)
                            AppLog("[DEBUG-QueryOllama] <--- Speech-Generierung erfolgreich abgeschlossen.")
                            Return audioPlayerHtml
                        End If

                        ' --- Fall 2: Live-Streaming (/api/generate mit stream = True) ---
                        If isStreamMode Then
                            AppLog("[DEBUG-QueryOllama] Starte Stream-Lesevorgang im Hintergrund...")

                            ' Statusmeldungen werden als eigene Zeilen ausgegeben, der Antwort-Text
                            ' läuft davon getrennt weiter (Reihenfolge im Scintilla: Status, Text, Status).
                            ' Der Progress-Handler und die Kopf-Statuszeilen wurden bereits VOR dem
                            ' HTTP-Request ausgegeben (siehe Block oberhalb von SendAsync).
                            ' Das Lesen und Parsen der Chunks läuft vollständig im Hintergrund-Task, damit der UI-Thread und Timer frei bleiben
                            Dim streamData = Await Task.Run(
                                Async Function() As Task(Of Tuple(Of String, String, String, String, String))
                                    Dim sbResponse As New StringBuilder()
                                    Dim sbThinking As New StringBuilder()
                                    Dim lastLine As String = Nothing
                                    Dim gotDone As Boolean = False
                                    Dim streamError As Boolean = False
                                    Dim seenThinking As Boolean = False
                                    Dim seenGenerating As Boolean = False

                                    ' Statusmeldung genau einmal ausgeben (gehört zur Kopf-Gruppe vor dem Text).
                                    ' Der Hintergrund-Task schreibt in sbHeader - daher mit Lock.
                                    Dim emitOnce = Sub(key As String)
                                        Dim statusLine As String = StreamStatusText(key) & vbCrLf
                                        SyncLock headerLock
                                            sbHeader.Append(statusLine)
                                        End SyncLock
                                        CType(chunkProgress, IProgress(Of String)).Report(statusLine)
                                    End Sub

                                    ' Sobald die Verbindung steht, beginnt Ollama mit der Prompt-Evaluierung
                                    emitOnce("prefill")

                                    Using responseStream As Stream = Await response.Content.ReadAsStreamAsync().ConfigureAwait(False)
                                        Using reader As New StreamReader(responseStream, Encoding.UTF8)
                                            While True
                                                If ct.IsCancellationRequested Then
                                                    Exit While
                                                End If

                                                Dim line As String = Nothing
                                                Try
                                                    line = Await reader.ReadLineAsync(ct).ConfigureAwait(False)
                                                Catch ex As OperationCanceledException
                                                    Exit While
                                                End Try

                                                If line Is Nothing Then Exit While
                                                If String.IsNullOrWhiteSpace(line) Then Continue While

                                                Try
                                                    Dim chunkJson As JObject = JObject.Parse(line)
                                                    lastLine = line

                                                    ' Fehler im Stream-Chunk abfangen (HTTP-Status bleibt dabei 200)
                                                    If chunkJson("error") IsNot Nothing Then
                                                        Dim errText = chunkJson("error").ToString()
                                                        Dim errMsg = vbCrLf & "Error: " & errText
                                                        sbResponse.Append(errMsg)
                                                        CType(chunkProgress, IProgress(Of String)).Report(errMsg)
                                                        streamError = True
                                                        Exit While
                                                    End If

                                                    ' Thinking-Tokens sammeln und live via Progress an UI melden -> Phase "thinking"
                                                    Dim chunkThinking As String = chunkJson.SelectToken("thinking")?.ToString()
                                                    If Not String.IsNullOrEmpty(chunkThinking) Then
                                                        sbThinking.Append(chunkThinking)
                                                        If Not seenThinking Then
                                                            seenThinking = True
                                                            emitOnce("thinking")
                                                        End If
                                                        If Not seenGenerating Then
                                                            SyncLock headerLock
                                                                sbHeader.Append(chunkThinking)
                                                            End SyncLock
                                                        End If
                                                        CType(chunkProgress, IProgress(Of String)).Report(chunkThinking)
                                                    End If

                                                    ' Response-Token sammeln und via Progress an UI melden -> Phase "generating"
                                                    Dim chunkText As String = chunkJson.SelectToken("response")?.ToString()
                                                    If Not String.IsNullOrEmpty(chunkText) Then
                                                        sbResponse.Append(chunkText)
                                                        If Not seenGenerating Then
                                                            seenGenerating = True
                                                            If seenThinking Then
                                                                Dim thinkingSep As String = If(sbThinking.Length > 0 AndAlso (sbThinking(sbThinking.Length - 1) = ControlChars.Lf OrElse sbThinking(sbThinking.Length - 1) = ControlChars.Cr), vbCrLf, vbCrLf & vbCrLf)
                                                                SyncLock headerLock
                                                                    sbHeader.Append(thinkingSep)
                                                                End SyncLock
                                                                CType(chunkProgress, IProgress(Of String)).Report(thinkingSep)
                                                            End If
                                                            emitOnce("generating")
                                                        End If
                                                        CType(chunkProgress, IProgress(Of String)).Report(chunkText)
                                                    End If

                                                    ' Abschluss-Chunk erkennen
                                                    If chunkJson.SelectToken("done")?.Value(Of Boolean) = True Then
                                                        gotDone = True
                                                        Exit While
                                                    End If

                                                Catch ex As Exception
                                                    AppLog($"[DEBUG-QueryOllama] Fehler beim Parsen eines Stream-Chunks: {ex.Message}")
                                                End Try
                                            End While
                                        End Using
                                    End Using

                                    ' Abschluss-Statuszeile aus dem finalen Chunk bauen (Metriken + Grund)
                                    Dim doneChunk As JObject = Nothing
                                    If Not String.IsNullOrEmpty(lastLine) Then
                                        Try
                                            doneChunk = JObject.Parse(lastLine)
                                        Catch
                                        End Try
                                    End If

                                    ' Die Abschlusszeile beginnt mit einem Zeilenumbruch, damit sie
                                    ' immer in einer eigenen Zeile steht (auch direkt nach dem letzten Token).
                                    Dim finalLine As String
                                    If gotDone Then
                                        finalLine = vbCrLf & BuildStreamDoneStatus(doneChunk) & vbCrLf
                                    ElseIf streamError Then
                                        finalLine = vbCrLf & StreamStatusText("error") & vbCrLf
                                    Else
                                        finalLine = vbCrLf & StreamStatusText("cancelled") & vbCrLf
                                    End If
                                    CType(chunkProgress, IProgress(Of String)).Report(finalLine)

                                    Return Tuple.Create(sbResponse.ToString(), sbThinking.ToString(), lastLine,
                                                        sbHeader.ToString(), finalLine)
                                End Function
                            )

                            Dim streamExtractedResponse As String = streamData.Item1
                            Dim fullThinkingText As String = streamData.Item2
                            Dim lastChunkObj As JObject = If(Not String.IsNullOrEmpty(streamData.Item3), JObject.Parse(streamData.Item3), Nothing)

                            ' Statuszeilen (Kopf = Phasen vor dem Text, Fuß = Abschluss) für die spätere Anzeige merken
                            streamStatusHeader = streamData.Item4
                            streamStatusFooter = streamData.Item5

                            ' Generiertes Bild aus letztem Chunk verarbeiten (falls vorhanden)
                            If lastChunkObj IsNot Nothing Then
                                Dim streamImageBase64 As String = lastChunkObj.SelectToken("image")?.ToString()
                                If Not String.IsNullOrEmpty(streamImageBase64) Then
                                    AppLog("[DEBUG-QueryOllama] Bild in Antwort gefunden. Starte Speicherung...")
                                    Try
                                        Dim imageBytes As Byte() = Convert.FromBase64String(streamImageBase64)
                                        Dim fileExtension As String = ".png"

                                        If imageBytes.Length > 1 Then
                                            If imageBytes(0) = &HFF AndAlso imageBytes(1) = &HD8 Then
                                                fileExtension = ".jpg"
                                            ElseIf imageBytes(0) = &H89 AndAlso imageBytes(1) = &H50 Then
                                                fileExtension = ".png"
                                            ElseIf imageBytes(0) = &H47 AndAlso imageBytes(1) = &H49 Then
                                                fileExtension = ".gif"
                                            ElseIf imageBytes(0) = &H42 AndAlso imageBytes(1) = &H4D Then
                                                fileExtension = ".bmp"
                                            End If
                                        End If

                                        Dim fileName As String = $"ollama_img_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString().Substring(0, 5)}{fileExtension}"
                                        Dim tempFilePath As String = IO.Path.Combine(IO.Path.GetTempPath(), fileName)

                                        IO.File.WriteAllBytes(tempFilePath, imageBytes)
                                        AppLog($"[DEBUG-QueryOllama] Bild gespeichert unter: {tempFilePath}")

                                        Dim fileNameOnly As String = IO.Path.GetFileName(tempFilePath)
                                        Dim virtualUrl As String = $"https://ollama.local/{fileNameOnly}"
                                        Dim markdownImage As String = $"![Generiertes Bild]({virtualUrl})"

                                        If String.IsNullOrEmpty(streamExtractedResponse) Then
                                            streamExtractedResponse = markdownImage
                                        Else
                                            streamExtractedResponse &= vbCrLf & vbCrLf & markdownImage
                                        End If
                                    Catch ex As Exception
                                        AppLog($"[DEBUG-QueryOllama] FEHLER beim Speichern des Bildes: {ex.Message}")
                                        streamExtractedResponse &= vbCrLf & $"[ERROR_SAVING_IMAGE: {ex.Message}]"
                                    End Try
                                End If

                                If fullThinkingText.Length > 0 Then
                                    lastChunkObj("thinking") = fullThinkingText
                                    extractedThinking = fullThinkingText
                                Else
                                    extractedThinking = lastChunkObj.SelectToken("thinking")?.ToString()
                                End If

                                lastChunkObj("response") = streamExtractedResponse
                                Response_JSON = lastChunkObj.ToString(Formatting.None)

                                Try
                                    extractedContext.Clear()
                                    loadedContextModel = ""

                                    Dim tempItems = lastChunkObj("context")?.ToObject(Of List(Of Integer))()
                                    If tempItems IsNot Nothing Then
                                        extractedContext.AddRange(tempItems)
                                    End If

                                    timing_total_duration = lastChunkObj.SelectToken("total_duration")?.Value(Of Long)
                                    timing_load_duration = lastChunkObj.SelectToken("load_duration")?.Value(Of Long)
                                    timing_prompt_eval_count = lastChunkObj.SelectToken("prompt_eval_count")?.Value(Of Long)
                                    timing_prompt_eval_duration = lastChunkObj.SelectToken("prompt_eval_duration")?.Value(Of Long)
                                    timing_eval_count = lastChunkObj.SelectToken("eval_count")?.Value(Of Long)
                                    timing_eval_duration = lastChunkObj.SelectToken("eval_duration")?.Value(Of Long)
                                    SiticoneButton_timing.Enabled = True
                                    AppLog("[DEBUG-QueryOllama] Stream Timing und Context erfolgreich geparst.")
                                Catch ex As Exception
                                    AppLog($"[DEBUG-QueryOllama] FEHLER beim Parsen von Timing/Context aus Stream: {ex.Message}")
                                    SiticoneButton_timing.Enabled = False
                                End Try
                            Else
                                Dim fallbackJson As New JObject()
                                fallbackJson("response") = streamExtractedResponse
                                Response_JSON = fallbackJson.ToString(Formatting.None)
                            End If

                            AppLog("[DEBUG-QueryOllama] <--- Stream erfolgreich beendet.")
                            Return streamExtractedResponse
                        End If

                        ' --- Fall 3: Standard-Antwort (JSON aus /api/generate oder /v1/systemone ohne Streaming) ---
                        Dim responseBody As String = Await response.Content.ReadAsStringAsync()

                        If My.Settings.test_response <> "" Then
                            AppLog("[DEBUG-QueryOllama] Überschreibe Antwort mit Test-Response aus Settings.")
                            responseBody = My.Settings.test_response
                        End If

                        Response_JSON = responseBody
                        Dim json As JObject = JObject.Parse(responseBody)
                        Dim extractedResponse As String = json.SelectToken("response")?.ToString()

                        ' Fallback für Decision-Modelle ohne "response"-Feld
                        If String.IsNullOrEmpty(extractedResponse) Then
                            extractedResponse = responseBody
                        End If

                        ' Generiertes Bild aus /api/generate verarbeiten
                        Dim imageBase64 As String = json.SelectToken("image")?.ToString()
                        If Not String.IsNullOrEmpty(imageBase64) Then
                            AppLog("[DEBUG-QueryOllama] Bild in Antwort gefunden. Starte Speicherung...")
                            Try
                                Dim imageBytes As Byte() = Convert.FromBase64String(imageBase64)
                                Dim fileExtension As String = ".png"

                                If imageBytes.Length > 1 Then
                                    If imageBytes(0) = &HFF AndAlso imageBytes(1) = &HD8 Then
                                        fileExtension = ".jpg"
                                    ElseIf imageBytes(0) = &H89 AndAlso imageBytes(1) = &H50 Then
                                        fileExtension = ".png"
                                    ElseIf imageBytes(0) = &H47 AndAlso imageBytes(1) = &H49 Then
                                        fileExtension = ".gif"
                                    ElseIf imageBytes(0) = &H42 AndAlso imageBytes(1) = &H4D Then
                                        fileExtension = ".bmp"
                                    End If
                                End If

                                Dim fileName As String = $"ollama_img_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString().Substring(0, 5)}{fileExtension}"
                                Dim tempFilePath As String = IO.Path.Combine(IO.Path.GetTempPath(), fileName)

                                IO.File.WriteAllBytes(tempFilePath, imageBytes)
                                AppLog($"[DEBUG-QueryOllama] Bild gespeichert unter: {tempFilePath}")

                                Dim fileNameOnly As String = IO.Path.GetFileName(tempFilePath)
                                Dim virtualUrl As String = $"https://ollama.local/{fileNameOnly}"
                                Dim markdownImage As String = $"![Generiertes Bild]({virtualUrl})"

                                If String.IsNullOrEmpty(extractedResponse) Then
                                    extractedResponse = markdownImage
                                Else
                                    extractedResponse &= vbCrLf & vbCrLf & markdownImage
                                End If
                            Catch ex As Exception
                                AppLog($"[DEBUG-QueryOllama] FEHLER beim Speichern des Bildes: {ex.Message}")
                                extractedResponse &= vbCrLf & $"[ERROR_SAVING_IMAGE: {ex.Message}]"
                            End Try
                        End If

                        Try
                            extractedContext.Clear()
                            loadedContextModel = ""
                            extractedThinking = json.SelectToken("thinking")?.ToString()

                            Dim tempItems = json("context")?.ToObject(Of List(Of Integer))()
                            If tempItems IsNot Nothing Then
                                extractedContext.AddRange(tempItems)
                            End If

                            timing_total_duration = json.SelectToken("total_duration")?.Value(Of Long)
                            timing_load_duration = json.SelectToken("load_duration")?.Value(Of Long)
                            timing_prompt_eval_count = json.SelectToken("prompt_eval_count")?.Value(Of Long)
                            timing_prompt_eval_duration = json.SelectToken("prompt_eval_duration")?.Value(Of Long)
                            timing_eval_count = json.SelectToken("eval_count")?.Value(Of Long)
                            timing_eval_duration = json.SelectToken("eval_duration")?.Value(Of Long)
                            SiticoneButton_timing.Enabled = True
                            AppLog("[DEBUG-QueryOllama] Timing und Context erfolgreich geparst.")
                        Catch ex As Exception
                            AppLog($"[DEBUG-QueryOllama] FEHLER beim Parsen von Timing/Context: {ex.Message}")
                            SiticoneButton_timing.Enabled = False
                        End Try

                        AppLog("[DEBUG-QueryOllama] <--- QueryOllamaAsync erfolgreich beendet.")
                        Return extractedResponse
                    Else
                        Dim errInfo = Await ReadHttpErrorDetailsAsync(response)
                        Dim rawErrorBody As String = errInfo.Item1
                        Dim errorDetail As String = errInfo.Item2
                        Dim statusText As String = $"{CInt(response.StatusCode)} {response.StatusCode} ({response.ReasonPhrase})"
                        Dim fullErrorText As String = If(String.IsNullOrWhiteSpace(errorDetail),
                                                         $"Error: {statusText}",
                                                         $"Error: {statusText} - {errorDetail}")

                        If Not String.IsNullOrWhiteSpace(rawErrorBody) Then
                            Try
                                Dim errJson As JObject = JObject.Parse(rawErrorBody)
                                If errJson("error") Is Nothing Then
                                    errJson("error") = $"{statusText} - {errorDetail}"
                                End If
                                Response_JSON = errJson.ToString(Formatting.None)
                            Catch
                                Response_JSON = New JObject() From {{"error", $"{statusText} - {errorDetail}"}}.ToString(Formatting.None)
                            End Try
                        Else
                            Response_JSON = New JObject() From {{"error", statusText}}.ToString(Formatting.None)
                        End If

                        If isStreamMode Then
                            streamStatusHeader = sbHeader.ToString()
                            streamStatusFooter = vbCrLf & StreamStatusText("error") & vbCrLf
                            Scintilla_response.AppendText(vbCrLf & fullErrorText & streamStatusFooter)
                            Scintilla_response.GotoPosition(Scintilla_response.TextLength)
                            Scintilla_response.ScrollCaret()
                        End If

                        AppLog($"[DEBUG-QueryOllama] <--- HTTP FEHLER: {statusText} | Details: {errorDetail}")
                        Return fullErrorText
                    End If

                Catch ex As TaskCanceledException
                    If ct.IsCancellationRequested Then
                        Dim cancelMsg As String = "Request cancelled by UI (User pressed stop)."
                        Response_JSON = New JObject() From {{"error", cancelMsg}}.ToString(Formatting.None)
                        If isStreamMode Then
                            streamStatusHeader = sbHeader.ToString()
                            streamStatusFooter = vbCrLf & StreamStatusText("cancelled") & vbCrLf
                        End If
                        AppLog("[DEBUG-QueryOllama] <--- ABBRUCH: Request wurde durch User/UI storniert (CancellationToken).")
                        Return $"Error: {cancelMsg}"
                    Else
                        Dim timeoutMsg As String = $"Request timed out by HttpClient nach {client.Timeout.TotalSeconds} Sekunden!"
                        Response_JSON = New JObject() From {{"error", timeoutMsg}}.ToString(Formatting.None)
                        If isStreamMode Then
                            streamStatusHeader = sbHeader.ToString()
                            streamStatusFooter = vbCrLf & StreamStatusText("error") & vbCrLf
                        End If
                        AppLog($"[DEBUG-QueryOllama] <--- TIMEOUT: {timeoutMsg}")
                        Return $"Error: {timeoutMsg}"
                    End If
                Catch ex As Exception
                    Response_JSON = New JObject() From {{"error", ex.Message}}.ToString(Formatting.None)
                    If isStreamMode Then
                        streamStatusHeader = sbHeader.ToString()
                        streamStatusFooter = vbCrLf & StreamStatusText("error") & vbCrLf
                    End If
                    AppLog($"[DEBUG-QueryOllama] <--- AUSNAHME: {ex.Message}")
                    Return $"Error: {ex.Message}"
                End Try
            End Using
        Else
            AppLog("[DEBUG-QueryOllama] <--- Test-Modus aktiv. Gebe vorhandenen Scintilla Text zurück.")
            Response_JSON = "empty"
            Return Scintilla_response.Text
        End If

    End Function

    ' Initialisiert WebView2 und öffnet die Hilfe-HTML-Datei (optional mit Anker-Scroll).
    Private Async Function InitializeWebView2(Optional ByVal anchor As String = "") As Task
        Try
            If WebView21.CoreWebView2 Is Nothing Then
                Dim userDataFolder As String = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Ollama_Desktop",
                "WebView2_Data"
            )

                If Not Directory.Exists(userDataFolder) Then Directory.CreateDirectory(userDataFolder)

                Dim env = Await CoreWebView2Environment.CreateAsync(Nothing, userDataFolder)

                Await WebView21.EnsureCoreWebView2Async(env)

                WebView21.CoreWebView2.SetVirtualHostNameToFolderMapping(
                    "ollama.local",
                    IO.Path.GetTempPath(),
                    Microsoft.Web.WebView2.Core.CoreWebView2HostResourceAccessKind.Allow
                )
            End If

            Dim appPath As String = AppContext.BaseDirectory
            Dim helpFilePath As String = Path.Combine(appPath, My.Settings.help_path)

            If File.Exists(helpFilePath) Then
                SiticoneTabControl_tab.SelectedTab = TabPage_responsehtml

                Dim fileUri As String = New Uri(helpFilePath).AbsoluteUri

                If WebView21.Source IsNot Nothing AndAlso WebView21.Source.AbsoluteUri = fileUri Then
                    Await ScrollToAnchor(anchor)
                Else
                    Dim handler As EventHandler(Of Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs) = Nothing
                    handler = Async Sub(sender, e)
                                  RemoveHandler WebView21.NavigationCompleted, handler
                                  If e.IsSuccess Then
                                      Await ScrollToAnchor(anchor)
                                  End If
                              End Sub

                    AddHandler WebView21.NavigationCompleted, handler
                    WebView21.CoreWebView2.Navigate(fileUri)
                End If
            Else
                NavigateWebViewHtml($"<html><body><h2 style='color:red;'>Datei nicht gefunden!</h2><p>Gesuchter Pfad:<br><code>{helpFilePath}</code></p></body></html>")
            End If

        Catch ex As Exception
            MessageBox.Show("Fehler: " & ex.Message)
        End Try
    End Function

    ' Initialisiert das WebView2-Terminal und lädt die terminal.html.
    Private Async Function InitializeWebViewTerminal() As Task
        Dim userDataFolder As String = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Ollama_Desktop",
            "WebView2_Terminal"
        )
        If Not Directory.Exists(userDataFolder) Then Directory.CreateDirectory(userDataFolder)
        Dim env = Await CoreWebView2Environment.CreateAsync(Nothing, userDataFolder)
        Await WebViewTerminal.EnsureCoreWebView2Async(env)
        Dim htmlPath As String = Path.Combine(AppContext.BaseDirectory, "terminal.html")
        WebViewTerminal.CoreWebView2.Navigate(htmlPath)
    End Function

    ' Scrollt im WebView2 sanft zu einem HTML-Element mit der übergebenen ID.
    Private Async Function ScrollToAnchor(anchor As String) As Task
        If Not String.IsNullOrEmpty(anchor) Then
            Await Task.Delay(250)
            Dim script As String = $"document.getElementById('{anchor}')?.scrollIntoView({{behavior: 'smooth', block: 'start'}});"
            Await WebView21.ExecuteScriptAsync(script)
        End If
    End Function

    ' Lädt die Modellliste vom Server und füllt das Dropdown sowie die Modell-Metadaten.
    Private Async Function LoadModelsAsync() As Task
        Me.Cursor = Cursors.WaitCursor
        Scintilla_model_info_request.Text = "" ' Alte Metadaten vorab leeren

        Try
            'Dim apiUrl As String = "http://" & SiticoneTextBox_host.Text & "/api/tags"
            Dim apiUrl As String = $"{GetBaseApiUrl()}/api/tags"
            Using client As HttpClient = CreateConfiguredHttpClient(15)
                Dim response As HttpResponseMessage = Await client.GetAsync(apiUrl)
                If response.IsSuccessStatusCode Then

                    Dim responseBody As String = Await response.Content.ReadAsStringAsync()

                    Dim json As JObject = JObject.Parse(responseBody)
                    Dim modelsArray As JArray = json("models")

                    Dim sortedModels = modelsArray.OrderBy(Function(m) m("name").ToString()).ToList()

                    ' Wichtig: Temporär das Event-Handling oder unerwünschte Trigger entkoppeln,
                    ' indem wir die Liste erst füllen, wenn sie komplett bereit ist.
                    Dim tempDropdownItems As New List(Of String)()
                    Dim tempModelInfoList As New List(Of String)()

                    For Each model In sortedModels
                        Dim modelName As String = model("name").ToString()
                        tempDropdownItems.Add(modelName)
                        tempModelInfoList.Add(model.ToString())
                    Next

                    ' Dropdown und Listen in einem Rutsch aktualisieren
                    SiticoneDropdown_model.Items.Clear()
                    model_info.Clear()

                    For i As Integer = 0 To tempDropdownItems.Count - 1
                        SiticoneDropdown_model.Items.Add(tempDropdownItems(i))
                        model_info.Add(tempModelInfoList(i))
                    Next

                    ' Erst ganz am Ende den Index sauber setzen (löst genau einmal das Event kontrolliert aus)
                    If SiticoneDropdown_model.Items.Count > 0 Then
                        SiticoneDropdown_model.SelectedIndex = 0
                    Else
                        ' Falls keine Modelle vorhanden sind, UI-Felder leeren
                        Scintilla_model_info.Text = ""
                        SiticoneLabel1_model_info_description.Text = "No models available"
                    End If
                Else
                    Dim errInfo = Await ReadHttpErrorDetailsAsync(response)
                    Dim errMsg As String = If(String.IsNullOrWhiteSpace(errInfo.Item2), response.ReasonPhrase, $"{response.ReasonPhrase}{vbCrLf}{errInfo.Item2}")
                    MessageBox.Show("Error loading models: " & errMsg)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error retrieving models: " & ex.Message)
        End Try

        UpdateMemoryUI()
        UpdateVramCalculationUI()
        Me.Cursor = Cursors.Default
    End Function

    ' Ermittelt die Version des Ollama-Servers und aktualisiert die Titelleiste.
    Private Async Function GetOllamaVersionAsync() As Task
        Dim version As String = "Unknown Version"

        Try
            Dim apiUrl As String = $"{GetBaseApiUrl()}/api/version"
            Using client As HttpClient = CreateConfiguredHttpClient(5)
                Dim response As HttpResponseMessage = Await client.GetAsync(apiUrl)

                If response.IsSuccessStatusCode Then
                    Dim responseBody As String = Await response.Content.ReadAsStringAsync()

                    Dim json As JObject = JObject.Parse(responseBody)
                    version = json("version").ToString()
                Else
                    version = "Error: " & response.StatusCode.ToString()
                End If
            End Using

        Catch ex As Exception
            version = "Offline / Error"
        End Try

        Ollama_ver = version
        Dim programName As String = My.Application.Info.Title
        Dim programVersion As String = My.Application.Info.Version.ToString()

        Dim appInfo As String = programName & ": v" & programVersion & " / Ollama: v" & Ollama_ver
        SiticoneDragForm_Header.Title = appInfo

    End Function

    ' Klick-Handler: öffnet Dateidialog für Dateiimport (Bild, Audio, Text, PDF, JSON).
    Private Sub SiticoneButton_file_Click(sender As Object, e As EventArgs) Handles SiticoneButton_file.Click
        Dim openFileDialog As New OpenFileDialog
        openFileDialog.Filter = "Text Dateien (*.txt)|*.txt|PDF Datei (*.pdf)|*.pdf|JSON Datei (*.json)|*.json|Audio Dateien (*.wav;*.mp3)|*.wav;*.mp3|Bild (*.jpg)|*.jpg|Bild (*.png)|*.png|Alle Dateien (*.*)|*.*"
        openFileDialog.Multiselect = True

        If openFileDialog.ShowDialog = DialogResult.OK Then
            For Each filePath In openFileDialog.FileNames
                Dim fileExtension = Mid(LCase(Path.GetExtension(filePath)), 2)
                Dim fileName = Path.GetFileName(filePath)

                Try
                    Select Case fileExtension
                        Case "jpg", "png"
                            If Not CheckMediaCapability("vision") Then Continue For
                            Dim imageBytes = File.ReadAllBytes(filePath)
                            Dim iContent As New image_content_def With {
                                .base64String = Convert.ToBase64String(imageBytes),
                                .fileName = fileName,
                                .fileExtension = fileExtension
                            }
                            image_contents.Add(iContent)

                        Case "wav", "mp3"
                            If Not CheckMediaCapability("audio") Then Continue For
                            Dim audioBytes = File.ReadAllBytes(filePath)
                            Dim aContent As New audio_content_def With {
                                .base64String = Convert.ToBase64String(audioBytes),
                                .fileName = fileName,
                                .fileExtension = fileExtension
                            }
                            audio_contents.Add(aContent)

                        Case "txt"
                            Dim file_content = File.ReadAllText(filePath)
                            Dim tContent As New text_content_def With {
                                .text = file_content,
                                .fileName = fileName,
                                .fileExtention = fileExtension
                            }
                            text_contents.Add(tContent)

                        Case "pdf"
                            Dim sb As New Text.StringBuilder()
                            Using Pdfdoc = UglyToad.PdfPig.PdfDocument.Open(filePath)
                                For Each page In Pdfdoc.GetPages()
                                    sb.AppendLine(page.Text & vbLf)
                                Next
                            End Using
                            Dim tContent As New text_content_def With {
                                .text = sb.ToString(),
                                .fileName = fileName,
                                .fileExtention = fileExtension
                            }
                            text_contents.Add(tContent)

                        Case "json"
                            Dim file_content = File.ReadAllText(filePath)
                            Try
                                Dim jsonObj = JsonConvert.DeserializeObject(Of Object)(file_content)
                                file_content = JsonConvert.SerializeObject(jsonObj, Formatting.None)
                            Catch
                            End Try
                            Dim tContent As New text_content_def With {
                                .text = file_content,
                                .fileName = fileName,
                                .fileExtention = fileExtension
                            }
                            text_contents.Add(tContent)

                        Case Else
                            Dim file_content = File.ReadAllText(filePath)
                            Dim tContent As New text_content_def With {
                                .text = file_content,
                                .fileName = fileName,
                                .fileExtention = fileExtension
                            }
                            text_contents.Add(tContent)
                    End Select

                    AddFileChip(filePath, fileExtension)

                Catch ex As Exception
                    MessageBox.Show("Fehler beim Laden der Datei '" & fileName & "': " & ex.Message)
                End Try
            Next

            SiticoneFlowPanel_prompt_filecontent.Visible = True
            SiticoneTextArea_prompt_TextChanged(Nothing, Nothing)
        End If
    End Sub

    ' Entfernt alle Datei-Chips und geleerte Medien-/Text-Inhalte.
    Private Sub ClearFileChips()
        text_contents.Clear()
        image_contents.Clear()
        audio_contents.Clear()
        SiticoneFlowPanel_prompt_filecontent.Controls.Clear()
        SiticoneFlowPanel_prompt_filecontent.Visible = False
        SiticoneTextArea_prompt_TextChanged(Nothing, Nothing)
    End Sub


    ' Erzeugt einen visuellen Datei-Chip mit Icon, Name und Lösch-Button im Prompt-Panel.
    Private Sub AddFileChip(filePath As String, ext As String)
        Dim chip As New SiticonePanel()
        With chip
            .Size = New Size(210, 64)
            .FillColor = Color.FromArgb(235, 237, 240)
            .BorderThickness = 0
            .ShowBorder = False
            .Margin = New Padding(5)
            .Tag = filePath
        End With

        Dim picIcon As New SiticonePictureBox()
        With picIcon
            .Size = New Size(48, 48)
            .Location = New Point(8, 8)
            .SizeMode = PictureBoxSizeMode.Zoom
            .BackColor = Color.Transparent
            Select Case ext.ToLower()
                Case "txt" : .Image = Resource_pic.icon_txt
                Case "pdf" : .Image = Resource_pic.icon_pdf
                Case "json" : .Image = Resource_pic.icon_json
                Case "wav" : .Image = Resource_pic.icon_wav
                Case "jpg", "png", "jpeg"
                    Try
                        Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read)
                            .Image = New Bitmap(Image.FromStream(fs).GetThumbnailImage(48, 48, Nothing, IntPtr.Zero))
                        End Using
                    Catch
                        .Image = Resource_pic.icon_generic
                    End Try
                Case Else : .Image = Resource_pic.icon_generic
            End Select
        End With

        Dim lblName As New Label()
        With lblName
            .Text = Path.GetFileName(filePath)
            .AutoSize = False
            .Location = New Point(62, 12)
            .Size = New Size(115, 40)
            .Font = New Font("Segoe UI Semibold", 8.5)
            .TextAlign = ContentAlignment.MiddleLeft
            .BackColor = Color.Transparent
        End With

        Dim btnDelete As New SiticoneButton()
        With btnDelete
            .Size = New Size(24, 24)
            .Location = New Point(180, 5)
            .Text = "x"
            .ButtonBackColor = Color.Transparent
            .TextColor = Color.Gray
            .Font = New Font("Arial", 12, FontStyle.Bold)
            .BorderWidth = 0
            .HoverBackColor = Color.FromArgb(255, 200, 200)
            .HoverTextColor = Color.Red
            .CornerRadiusTopLeft = 12
            .CornerRadiusTopRight = 12
            .CornerRadiusBottomLeft = 12
            .CornerRadiusBottomRight = 12
            .Cursor = Cursors.Hand
        End With

        AddHandler btnDelete.Click, Sub(s, ev)
                                        Dim deletedFilePath As String = filePath
                                        Dim deletedFileName As String = Path.GetFileName(deletedFilePath)

                                        SiticoneFlowPanel_prompt_filecontent.Controls.Remove(chip)

                                        Dim imageToRemove = image_contents.FirstOrDefault(Function(i) i.fileName = deletedFileName)
                                        If imageToRemove IsNot Nothing Then
                                            image_contents.Remove(imageToRemove)
                                        End If

                                        Dim audioToRemove = audio_contents.FirstOrDefault(Function(a) a.fileName = deletedFileName)
                                        If audioToRemove IsNot Nothing Then
                                            audio_contents.Remove(audioToRemove)
                                        End If

                                        Dim textToRemove = text_contents.FirstOrDefault(Function(t) t.fileName = deletedFileName)
                                        If textToRemove IsNot Nothing Then
                                            text_contents.Remove(textToRemove)
                                        End If

                                        If deletedFilePath.StartsWith(Path.GetTempPath(), StringComparison.OrdinalIgnoreCase) Then
                                            Try
                                                If File.Exists(deletedFilePath) Then
                                                    File.Delete(deletedFilePath)
                                                End If
                                            Catch ex As Exception
                                                AppLog("[DEBUG-AddFileChip] Konnte temporäre Datei nicht löschen: " & ex.Message)
                                            End Try
                                        End If

                                        If SiticoneFlowPanel_prompt_filecontent.Controls.Count = 0 Then
                                            SiticoneFlowPanel_prompt_filecontent.Visible = False
                                        End If

                                        UpdatePromptLayout()
                                        SiticoneTextArea_prompt_TextChanged(Nothing, Nothing)
                                    End Sub

        chip.Controls.Add(picIcon)
        chip.Controls.Add(lblName)
        chip.Controls.Add(btnDelete)

        SiticoneFlowPanel_prompt_filecontent.Controls.Add(chip)

        If SiticoneFlowPanel_prompt_filecontent.Controls.Count > 0 Then
            SiticoneFlowPanel_prompt_filecontent.Visible = True
        End If

        UpdatePromptLayout()
    End Sub

    ' Modell-Änderungs-Handler: aktualisiert Chips, /api/show, Stimmen, Kontext und VRAM-Berechnung.
    Private Async Sub SiticoneDropdown_model_SelectedIndexChanged(sender As Object, e As EventArgs) Handles SiticoneDropdown_model.SelectedIndexChanged
        Dim rawSelectedModelJson As String = model_info.Item(SiticoneDropdown_model.SelectedIndex)
        Scintilla_model_info.Text = rawSelectedModelJson

        If APP_Start = False Then
            SiticoneTabControl_tab.SelectedTab = TabPage_modelinfo
        End If

        Dim model_name = SiticoneDropdown_model.SelectedItem.ToString()
        'SiticoneLabel_show_LLM.Text = model_name

        ' 1. Alle Chips standardmäßig erst einmal zurücksetzen
        SiticoneChip_model_info_Completion.IsSelected = False
        SiticoneChip_model_info_Vision.IsSelected = False
        SiticoneChip_model_info_Diffusion.IsSelected = False
        SiticoneChip_model_info_Speech.IsSelected = False
        SiticoneChip_model_info_Audio.IsSelected = False
        SiticoneChip_model_info_Tools.IsSelected = False
        SiticoneChip_model_info_Thinking.IsSelected = False
        SiticoneChip_model_info_Embedding.IsSelected = False
        SiticoneChip_model_info_Rerank.IsSelected = False
        SiticoneChip_model_info_Decision.IsSelected = False
        SiticoneChip_model_info_insert.IsSelected = False
        SiticoneChip_model_info_Context.IsSelected = False
        SiticoneChip_model_info_Context.Text = "context: ?"
        SiticoneChip_model_info_Context.Refresh()

        ' 2. Beschreibung aus models_config.json holen (falls vorhanden)
        Dim model_info_get As ModelInfo = GetModelInfo(model_name)


        Dim baseModelName As String = If(Not String.IsNullOrEmpty(model_name), model_name.Split(":"c)(0), "")

        If model_info_get IsNot Nothing Then
            Dim manufacturer As String = If(Not String.IsNullOrWhiteSpace(model_info_get.manufacturer), model_info_get.manufacturer, "unknown")
            Dim description As String = If(Not String.IsNullOrWhiteSpace(model_info_get.description), model_info_get.description, "No description available")

            SiticoneLabel1_model_info_description.Text = $"{baseModelName} - {manufacturer} - {description}"
        Else
            ' Fallback, falls das Modell nicht in der models_config.json gefunden wurde
            SiticoneLabel1_model_info_description.Text = $"{baseModelName} - unknown"
        End If

        ' 3. Versuchen, Capabilities & Context direkt aus model_info.Item(...) zu lesen
        Dim capabilitiesSet As Boolean = False
        Dim contextSet As Boolean = False
        Try
            Dim tagsJsonObj As JObject = JObject.Parse(rawSelectedModelJson)
            capabilitiesSet = TryApplyCapabilitiesFromJson(tagsJsonObj)
            contextSet = TryApplyContextLengthFromJson(tagsJsonObj)
        Catch
        End Try

        ' 4. /api/show abfragen (enthält "capabilities", "model_info" mit context_length, "thinking.values" & Lizenz)
        Dim showJsonObj As JObject = Nothing
        Try
            Dim apiUrl As String = $"{GetBaseApiUrl()}/api/show"
            Using client As HttpClient = CreateConfiguredHttpClient(15)
                Dim requestBody As String = "{ ""model"": """ & model_name & """}"
                Dim content As New StringContent(requestBody, Encoding.UTF8, "application/json")
                Dim response As HttpResponseMessage = Await client.PostAsync(apiUrl, content)

                If response.IsSuccessStatusCode Then
                    Dim minifiedJson As String = Await response.Content.ReadAsStringAsync()
                    showJsonObj = JObject.Parse(minifiedJson)
                    Dim prettyJson As String = showJsonObj.ToString(Formatting.Indented)

                    Scintilla_model_info_request.Text = prettyJson
                    extractedLicense = showJsonObj.SelectToken("license")?.ToString()
                    SiticoneButton_preload.Enabled = True

                    ' Stimmen in SiticoneDropdown_voice laden
                    Dim currentVoice As String = If(SiticoneDropdown_voice.SelectedItem IsNot Nothing, SiticoneDropdown_voice.SelectedItem.ToString(), "default")
                    SiticoneDropdown_voice.Items.Clear()

                    Dim voicesToken As JToken = showJsonObj.SelectToken("voices")
                    If voicesToken IsNot Nothing AndAlso voicesToken.Type = JTokenType.Array AndAlso voicesToken.HasValues Then
                        For Each v In voicesToken
                            SiticoneDropdown_voice.Items.Add(v.ToString())
                        Next

                        ' Zuvor gewählte Stimme wiederherstellen, andernfalls "default" oder erstes Element wählen
                        If SiticoneDropdown_voice.Items.Contains(currentVoice) Then
                            SiticoneDropdown_voice.SelectedItem = currentVoice
                        ElseIf SiticoneDropdown_voice.Items.Contains("default") Then
                            SiticoneDropdown_voice.SelectedItem = "default"
                        ElseIf SiticoneDropdown_voice.Items.Count > 0 Then
                            SiticoneDropdown_voice.SelectedIndex = 0
                        End If

                        SiticoneDropdown_voice.Enabled = True
                    Else
                        ' Fallback für Modelle ohne deklarierte Stimmen
                        SiticoneDropdown_voice.Items.Add("default")
                        SiticoneDropdown_voice.SelectedIndex = 0
                        SiticoneDropdown_voice.Enabled = False
                    End If

                    ' Falls noch nicht gesetzt, jetzt aus /api/show übernehmen
                    If Not capabilitiesSet Then
                        capabilitiesSet = TryApplyCapabilitiesFromJson(showJsonObj)
                    End If
                    If Not contextSet Then
                        contextSet = TryApplyContextLengthFromJson(showJsonObj)
                    End If
                Else
                    Dim errInfo = Await ReadHttpErrorDetailsAsync(response)
                    Dim errMsg As String = If(String.IsNullOrWhiteSpace(errInfo.Item2), response.ReasonPhrase, $"{response.ReasonPhrase}{vbCrLf}{errInfo.Item2}")
                    MessageBox.Show("Error loading model information: " & errMsg)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading model information: " & ex.Message)
        End Try

        ' Thinking-Parameter in SiticoneDropdown_thinking_use anhand von /api/show aktualisieren
        UpdateThinkingDropdownFromShowJson(showJsonObj)

        ' Speech-API-Switch anhand der Modell-Capability vorauswählen
        If SiticoneToggleSwitch_speech_api_use IsNot Nothing Then
            isLoadingParameters = True
            Try
                SiticoneToggleSwitch_speech_api_use.Checked = SiticoneChip_model_info_Speech.IsSelected
            Finally
                isLoadingParameters = False
            End Try
        End If

        UpdateMemoryUI()
        CheckActiveSwitchesAgainstModelCapabilities()
        UpdateVramCalculationUI()
    End Sub

    ' Extrahiert alle Code-Blöcke (Sprache + Code) aus dem Markdown-Text.
    Public Function ExtractCodeBlocks(markdownContent As String) As List(Of CodeBlock)
        Dim codeBlocks As New List(Of CodeBlock)()
        Dim lines As String() = markdownContent.Split({vbCrLf, vbCr, vbLf}, StringSplitOptions.None)
        Dim inCodeBlock As Boolean = False
        Dim currentLanguage As String = ""
        Dim currentCode As New List(Of String)()
        ToolsCodeBlockJson = "empty"

        For Each line As String In lines
            If line.Trim().StartsWith("```") Then
                If inCodeBlock Then
                    codeBlocks.Add(New CodeBlock With {
                        .Language = currentLanguage,
                        .Code = DeleteSpaces(String.Join(Environment.NewLine, currentCode))
                    })
                    If currentLanguage = "json" And (DeleteSpaces(String.Join(Environment.NewLine, currentCode)).Contains("""name"":") Or DeleteSpaces(String.Join(Environment.NewLine, currentCode)).Contains("""tool"":")) And (SiticoneToggleSwitch_tools.Checked = True Or SiticoneToggleSwitch_ragtools.Checked = True) Then
                        ToolsCodeBlockJson = DeleteSpaces(String.Join(Environment.NewLine, currentCode))
                        Dim parsedJson As JObject = JObject.Parse(ToolsCodeBlockJson)
                        ToolsCodeBlockJson = JsonConvert.SerializeObject(parsedJson, Formatting.None)
                    End If
                    currentCode.Clear()
                    inCodeBlock = False
                Else
                    inCodeBlock = True
                    Dim codeLine As String = line.Trim()
                    currentLanguage = If(codeLine.Length > 3, codeLine.Substring(3).Trim(), "")
                End If
            ElseIf inCodeBlock Then
                currentCode.Add(line)
            End If
        Next

        If inCodeBlock AndAlso currentCode.Count > 0 Then
            codeBlocks.Add(New CodeBlock With {
                .Language = currentLanguage,
                .Code = DeleteSpaces(String.Join(Environment.NewLine, currentCode))
            })
            If currentLanguage = "json" And (DeleteSpaces(String.Join(Environment.NewLine, currentCode)).Contains("""name"":") Or DeleteSpaces(String.Join(Environment.NewLine, currentCode)).Contains("""tool"":")) And (SiticoneToggleSwitch_tools.Checked = True Or SiticoneToggleSwitch_ragtools.Checked = True) Then
                ToolsCodeBlockJson = DeleteSpaces(String.Join(Environment.NewLine, currentCode))
                Dim parsedJson As JObject = JObject.Parse(ToolsCodeBlockJson)
                ToolsCodeBlockJson = JsonConvert.SerializeObject(parsedJson, Formatting.None)
            End If
        End If

        Return codeBlocks
    End Function

    ' Entfernt die gemeinsame Mindest-Einrückung aus allen Zeilen eines Code-Snippets.
    Function DeleteSpaces(ByVal code As String) As String
        Dim zeilen As String() = code.Split({vbCrLf, vbLf}, StringSplitOptions.None)
        Dim minIndent As Integer = Integer.MaxValue

        For Each zeile In zeilen
            Dim trimZeile As String = zeile.TrimStart()
            If trimZeile.Length > 0 Then
                Dim indent As Integer = zeile.Length - trimZeile.Length
                minIndent = Math.Min(minIndent, indent)
            End If
        Next

        If minIndent = Integer.MaxValue Then Return code

        Dim result As New Text.StringBuilder()
        For Each zeile In zeilen
            If zeile.Length >= minIndent Then
                result.AppendLine(zeile.Substring(minIndent))
            Else
                result.AppendLine(zeile)
            End If
        Next

        Return result.ToString().TrimEnd()
    End Function

    ' Code-Sprache-Änderung: ruft change_language() auf.
    Private Sub SiticoneDropdown_language_SelectedIndexChanged(sender As Object, e As EventArgs) Handles SiticoneDropdown_language.SelectedIndexChanged
        change_language()
    End Sub

    ' Stellt den Code-Editor auf die gewählte Sprache ein und aktiviert Run-/Save-Buttons.
    Private Sub change_language()
        SiticoneTextArea_run_output.Text = ""
        SetupEditor(Scintilla_code_block, SiticoneDropdown_language.SelectedItem)
        Scintilla_code_block.Text = CodeBlock_List.Item(SiticoneDropdown_language.SelectedIndex).Code
        If execute_check(CodeBlock_List.Item(SiticoneDropdown_language.SelectedIndex).Language).exe <> "" Then
            SiticoneButton_code_run.Enabled = True
        Else
            SiticoneButton_code_run.Enabled = False
        End If
        If execute_check(CodeBlock_List.Item(SiticoneDropdown_language.SelectedIndex).Language).ext <> "" Then
            SiticoneButton_code_save.Enabled = True
        Else
            SiticoneButton_code_save.Enabled = False
        End If

    End Sub

    ' Klick-Handler: führt den gewählten Code-Block über das zugeordnete Programm aus.
    Private Sub SiticoneButton_code_run_Click(sender As Object, e As EventArgs) Handles SiticoneButton_code_run.Click
        Dim run_parameter = execute_check(CodeBlock_List.Item(SiticoneDropdown_language.SelectedIndex).Language)
        If run_parameter.exe <> "" Then
            Dim pythonCode As String = Scintilla_code_block.Text

            Dim tempFilePath As String = Path.Combine(Path.GetTempPath(), run_parameter.file)
            SiticoneLabel_runpath.Text = "path: " & tempFilePath
            File.WriteAllText(tempFilePath, pythonCode)

            Dim psi As New ProcessStartInfo()
            psi.FileName = run_parameter.exe
            If run_parameter.arg = "" Then
                psi.Arguments = """" & tempFilePath & """"
            Else
                psi.Arguments = run_parameter.arg & " " & """" & tempFilePath & """"
            End If

            psi.RedirectStandardOutput = Not (SiticoneToggleSwitch_UseShellExecute.Checked)
            psi.RedirectStandardError = Not (SiticoneToggleSwitch_UseShellExecute.Checked)
            psi.UseShellExecute = SiticoneToggleSwitch_UseShellExecute.Checked
            psi.CreateNoWindow = True

            Dim process As New Process()
            process.StartInfo = psi

            Try
                process.Start()
                Dim output As String = ""
                Dim errors As String = ""
                SiticoneTextArea_run_output.Text = ""

                If SiticoneToggleSwitch_UseShellExecute.Checked = False Then
                    Dim outputTask As Task(Of String) = Task.Run(Function() process.StandardOutput.ReadToEnd())
                    Dim errorTask As Task(Of String) = Task.Run(Function() process.StandardError.ReadToEnd())

                    Dim timeout As Integer = 10000

                    If process.WaitForExit(timeout) Then
                        output = outputTask.Result
                        errors = errorTask.Result
                    Else
                        process.Kill()
                        output = outputTask.Result
                        errors = errorTask.Result & vbCrLf & "The process was terminated due to a timeout error."
                    End If
                Else
                    process.WaitForExit()
                End If

                SiticoneTextArea_run_output.Text = "Execute:" & vbCrLf & psi.FileName & " " & psi.Arguments & vbCrLf & "Output:" & vbCrLf & output & vbCrLf & "Errors:" & vbCrLf & errors
            Catch ex As Exception
                MessageBox.Show("Error executing the script: " & ex.Message)
            End Try

        Else
            MessageBox.Show("No execution program was specified in ""run_execute_list"" for this script type! ")
        End If
    End Sub

    ' Führt ein Python-Skript mit JSON-Argument in einem temporären File aus und liefert die Ausgabe.
    Private Function python_code_run(script As String, jsonArgument As String) As String
        Dim tempFilePath As String = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() & ".py")
        Try
            File.WriteAllText(tempFilePath, script)

            Dim escapedJson As String = jsonArgument.Replace("""", "\""")

            Dim psi As New ProcessStartInfo()
            psi.FileName = "python"
            psi.Arguments = $"""{tempFilePath}"" ""{escapedJson}"""
            psi.UseShellExecute = False
            psi.RedirectStandardOutput = True
            psi.RedirectStandardError = True
            psi.CreateNoWindow = True
            Using process As Process = Process.Start(psi)
                Dim errorTask As Task(Of String) = process.StandardError.ReadToEndAsync()
                Dim output As String = process.StandardOutput.ReadToEnd()
                process.WaitForExit()
                Dim errorOutput As String = errorTask.GetAwaiter().GetResult()

                If Not String.IsNullOrEmpty(errorOutput) Then
                    Return $"Error executing the script:{Environment.NewLine}{errorOutput}"
                End If

                Return output
            End Using
        Catch ex As Exception
            Return $"Exception when running the script: {ex.Message}"
        Finally
            Try
                If File.Exists(tempFilePath) Then File.Delete(tempFilePath)
            Catch
            End Try
        End Try
    End Function

    ' Klick-Handler: speichert den aktuellen Code-Block als Datei (Dateidialog).
    Private Sub SiticoneButton_code_save_Click(sender As Object, e As EventArgs) Handles SiticoneButton_code_save.Click
        Dim idx As Integer = SiticoneDropdown_language.SelectedIndex
        If idx < 0 OrElse idx >= CodeBlock_List.Count Then Return
        Dim Extention As String = execute_check(CodeBlock_List.Item(idx).Language).ext
        If Extention <> "" Then
            Dim saveFileDialog As New SaveFileDialog()
            saveFileDialog.Filter = "Code Files (*." & Extention & ")|*." & Extention
            saveFileDialog.DefaultExt = Extention
            saveFileDialog.AddExtension = True

            If saveFileDialog.ShowDialog() = DialogResult.OK Then
                System.IO.File.WriteAllText(saveFileDialog.FileName, Scintilla_code_block.Text)
            End If
        End If
    End Sub

    ' Ermittelt die Ausführungswerte (Programm, Argumente, Datei, Endung) für eine Code-Sprache.
    Private Function execute_check(check_str As String) As Execute_val
        Dim ret_str As New Execute_val
        ret_str.exe = ""
        ret_str.arg = ""
        ret_str.file = ""
        For Each run_execute In My.Settings.run_execute_list
            Dim run_execute_par() = Split(run_execute, "<|>")
            If run_execute_par.Count = 5 Then
                If LCase(check_str) = LCase(run_execute_par(0)) Then
                    ret_str.exe = run_execute_par(1)
                    ret_str.arg = run_execute_par(2)
                    ret_str.file = run_execute_par(3)
                    ret_str.ext = run_execute_par(4)
                End If
            End If
        Next
        Return ret_str
    End Function

    ' Prüft, ob ein String gültiges JSON ist (Objekt oder Array).
    Public Function IsValidJsonCore(ByVal strInput As String) As Boolean
        If String.IsNullOrWhiteSpace(strInput) Then
            Return False
        End If

        strInput = strInput.Trim()
        If Not ((strInput.StartsWith("{") AndAlso strInput.EndsWith("}")) _
         OrElse (strInput.StartsWith("[") AndAlso strInput.EndsWith("]"))) Then
            Return False
        End If

        Try
            Using JsonDocument.Parse(strInput)
            End Using
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    ' Navigation-Event: scrollt bei erfolgreicher Navigation automatisch ans Ende der Seite.
    Private Async Sub WebView21_NavigationCompleted(sender As Object, e As CoreWebView2NavigationCompletedEventArgs) Handles WebView21.NavigationCompleted
        If e.IsSuccess Then
            ' Immer direkt ans Ende der generierten HTML-Seite scrollen
            Await WebView21.ExecuteScriptAsync("window.scrollTo({ top: document.body.scrollHeight, behavior: 'instant' });")
        End If
    End Sub

    ' Klick-Handler: exportiert die Ansicht als PDF, HTML oder Markdown.
    Private Async Sub SiticoneButton_HTMLtoPDF_Click(sender As Object, e As EventArgs) Handles SiticoneButton_HTMLtoPDF.Click
        Using saveFileDialog As New SaveFileDialog
            saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf|Markdown files (*.md)|*.md|HTML files (*.html)|*.html"
            saveFileDialog.Title = "Save as PDF, Markdown or HTML"
            saveFileDialog.FileName = "output.pdf"

            If saveFileDialog.ShowDialog = DialogResult.OK Then
                Dim filePath = saveFileDialog.FileName
                Dim ext = Path.GetExtension(filePath).ToLower

                Select Case ext
                    Case ".pdf"
                        Dim printSettings = WebView21.CoreWebView2.Environment.CreatePrintSettings
                        printSettings.ShouldPrintBackgrounds = True
                        printSettings.ColorMode = CoreWebView2PrintColorMode.Color
                        Await WebView21.CoreWebView2.PrintToPdfAsync(filePath, printSettings)
                    Case ".html"
                        Dim result = Await WebView21.CoreWebView2.ExecuteScriptAsync("document.documentElement.outerHTML;")
                        Dim htmlContent = ""
                        Using doc = JsonDocument.Parse(result)
                            htmlContent = doc.RootElement.GetString
                        End Using
                        File.WriteAllText(saveFileDialog.FileName, htmlContent)
                    Case ".md"
                        File.WriteAllText(filePath, Scintilla_response.Text)
                    Case Else
                End Select
            End If
        End Using
    End Sub

    ' TextChanged-Handler: aktualisiert die Prompt-Höhe und aktiviert/deaktiviert den Start-Button.
    Private Sub SiticoneTextArea_prompt_TextChanged(sender As Object, e As EventArgs) Handles SiticoneTextArea_prompt.TextChanged
        Me.BeginInvoke(Sub() UpdatePromptLayout())

        If SiticoneTextArea_prompt.TextLength > 0 OrElse image_contents.Count > 0 OrElse audio_contents.Count > 0 Then
            SiticonePlayPauseButton_request.Enabled = True
        Else
            SiticonePlayPauseButton_request.Enabled = False
        End If
    End Sub

    ' Berechnet und setzt die dynamische Höhe des Prompt-Textfelds und des Panels.
    Private Sub UpdatePromptLayout()
        Dim minTextBoxHeight = 36
        Dim maxTextBoxHeight = 200
        Dim paddingAroundControls = 20

        Dim textSize = TextRenderer.MeasureText(SiticoneTextArea_prompt.Text,
                                            SiticoneTextArea_prompt.Font,
                                            New Size(SiticoneTextArea_prompt.Width - 10, Integer.MaxValue),
                                            TextFormatFlags.WordBreak)
        Dim calculatedHeight = textSize.Height + 15

        If calculatedHeight > maxTextBoxHeight Then
            SiticoneTextArea_prompt.Height = maxTextBoxHeight
            SiticoneTextArea_prompt.ScrollBars = ScrollBars.Vertical
        ElseIf calculatedHeight < minTextBoxHeight Then
            SiticoneTextArea_prompt.Height = minTextBoxHeight
            SiticoneTextArea_prompt.ScrollBars = ScrollBars.None
        Else
            SiticoneTextArea_prompt.Height = calculatedHeight
            SiticoneTextArea_prompt.ScrollBars = ScrollBars.None
        End If

        Dim currentFileHeight = 0
        If SiticoneFlowPanel_prompt_filecontent.Visible Then
            Dim preferredSize As Size = SiticoneFlowPanel_prompt_filecontent.GetPreferredSize(New Size(SiticoneFlowPanel_prompt_filecontent.Width, 0))
            currentFileHeight = preferredSize.Height
        End If

        SiticonePanel_prompt.Height = currentFileHeight +
                                  SiticoneTextArea_prompt.Height +
                                  SiticonePanel_prompt_action.Height +
                                  paddingAroundControls

        SiticonePanel_prompt.PerformLayout()
        Me.PerformLayout()
    End Sub

    ' Zelländerung in dgv_option: aktualisiert die Option-Liste und speichert sie in den Einstellungen.
    Private Sub dgv_option_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_option.CellValueChanged
        Dim dgv = CType(sender, DataGridView)

        Dim newOptionList As New Specialized.StringCollection
        For Each row As DataGridViewRow In dgv.Rows
            If Not row.IsNewRow Then
                Try
                    Dim optionName = If(row.Cells("OptionName").Value?.ToString, String.Empty)
                    Dim use = If(row.Cells("Use").Value IsNot Nothing, CType(row.Cells("Use").Value, Boolean), False)
                    Dim valueType = If(row.Cells("ValueType").Value?.ToString, String.Empty)
                    Dim value = If(row.Cells("Value").Value?.ToString, String.Empty)
                    Dim optionString = $"{optionName}<|>{use}<|>{valueType}<|>{value}"
                    newOptionList.Add(optionString)
                Catch ex As Exception
                End Try
            End If
        Next

        My.Settings.option_list = newOptionList
        My.Settings.Save()
    End Sub

    ' Zeilentilgung in dgv_option: aktualisiert die Option-Liste und speichert sie in den Einstellungen.
    Private Sub dgv_option_RowsRemoved(sender As Object, e As DataGridViewRowsRemovedEventArgs) Handles dgv_option.RowsRemoved
        Dim dgv = CType(sender, DataGridView)

        Dim newOptionList As New Specialized.StringCollection
        For Each row As DataGridViewRow In dgv.Rows
            If Not row.IsNewRow Then
                Try
                    Dim optionName = If(row.Cells("OptionName").Value?.ToString, String.Empty)
                    Dim use = If(row.Cells("Use").Value IsNot Nothing, CType(row.Cells("Use").Value, Boolean), False)
                    Dim valueType = If(row.Cells("ValueType").Value?.ToString, String.Empty)
                    Dim value = If(row.Cells("Value").Value?.ToString, String.Empty)
                    Dim optionString = $"{optionName}<|>{use}<|>{valueType}<|>{value}"
                    newOptionList.Add(optionString)
                Catch ex As Exception
                End Try
            End If
        Next

        My.Settings.option_list = newOptionList
        My.Settings.Save()
    End Sub

    ' Zelländerung in dvg_execute: aktualisiert die Execute-Liste und speichert sie in den Einstellungen.
    Private Sub dvg_execute_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles dvg_execute.CellValueChanged
        Dim dgv = CType(sender, DataGridView)

        Dim newExecuteList As New Specialized.StringCollection
        For Each row As DataGridViewRow In dgv.Rows
            If Not row.IsNewRow Then
                Try
                    Dim Language = If(row.Cells("Language").Value?.ToString, String.Empty)
                    Dim Program = If(row.Cells("Program").Value?.ToString, String.Empty)
                    Dim Argument = If(row.Cells("Argument").Value?.ToString, String.Empty)
                    Dim Tempfile = If(row.Cells("Tempfile").Value?.ToString, String.Empty)
                    Dim Extention = If(row.Cells("Extention").Value?.ToString, String.Empty)
                    Dim ExecuteString = $"{Language}<|>{Program}<|>{Argument}<|>{Tempfile}<|>{Extention}"
                    newExecuteList.Add(ExecuteString)
                Catch ex As Exception
                End Try
            End If
        Next

        My.Settings.run_execute_list = newExecuteList
        My.Settings.Save()
    End Sub

    ' Zeilentilgung in dvg_execute: aktualisiert die Execute-Liste und speichert sie in den Einstellungen.
    Private Sub dvg_execute_RowsRemoved(sender As Object, e As DataGridViewRowsRemovedEventArgs) Handles dvg_execute.RowsRemoved
        Dim dgv = CType(sender, DataGridView)

        Dim newExecuteList As New Specialized.StringCollection
        For Each row As DataGridViewRow In dgv.Rows
            If Not row.IsNewRow Then
                Try
                    Dim Language = If(row.Cells("Language").Value?.ToString, String.Empty)
                    Dim Program = If(row.Cells("Program").Value?.ToString, String.Empty)
                    Dim Argument = If(row.Cells("Argument").Value?.ToString, String.Empty)
                    Dim Tempfile = If(row.Cells("Tempfile").Value?.ToString, String.Empty)
                    Dim Extention = If(row.Cells("Extention").Value?.ToString, String.Empty)
                    Dim ExecuteString = $"{Language}<|>{Program}<|>{Argument}<|>{Tempfile}<|>{Extention}"
                    newExecuteList.Add(ExecuteString)
                Catch ex As Exception
                End Try
            End If
        Next

        My.Settings.run_execute_list = newExecuteList
        My.Settings.Save()
    End Sub

    ' Klick-Handler: speichert die Modell-Parameter als JSON-Datei (*.model.json).
    Private Sub SiticoneButton_save_parameter_Click(sender As Object, e As EventArgs) Handles SiticoneButton_save_parameter.Click
        Dim saveFileDialog As New SaveFileDialog
        saveFileDialog.Filter = "JSON files (*.model.json)|*.model.json|All files (*.*)|*.*"
        saveFileDialog.Title = "Save Model Parameter to JSON File"

        If saveFileDialog.ShowDialog = DialogResult.OK Then
            Dim textAreaContent = SiticoneTextArea_system.Text
            Dim dataGridViewContent As New List(Of Dictionary(Of String, Object))

            For Each row As DataGridViewRow In dgv_option.Rows
                If Not row.IsNewRow Then
                    Dim rowData As New Dictionary(Of String, Object)
                    For Each cell As DataGridViewCell In row.Cells
                        rowData.Add(dgv_option.Columns(cell.ColumnIndex).Name, cell.Value)
                    Next
                    dataGridViewContent.Add(rowData)
                End If
            Next

            Dim data As New Dictionary(Of String, Object) From {
                {"system_prompt", textAreaContent},
                {"option_parameter", dataGridViewContent},
                {"output_system_use", SiticoneToggleSwitch_system_use.Checked},
                {"output_format_use", SiticoneToggleSwitch_format_use.Checked},
                {"output_format", Scintilla_format.Text},
                {"timeout", SiticoneTextBox_timeout.Text},
                {"thinking_use", SiticoneToggleSwitch_thinking_use.Checked},
                {"thinking_parameter", SiticoneDropdown_thinking_use.SelectedItem},
                {"context_use", SiticoneToggleSwitch_last_context.Checked},
                {"content_prompt", SiticoneTextArea_content_prompt.Text},
                {"stream_use", If(SiticoneToggleSwitch_stream_use IsNot Nothing, SiticoneToggleSwitch_stream_use.Checked, False)}
            }

            Dim json = JsonConvert.SerializeObject(data, Formatting.Indented)
            File.WriteAllText(saveFileDialog.FileName, json)
        End If
    End Sub

    ' Klick-Handler: lädt die Modell-Parameter aus einer JSON-Datei (*.model.json).
    Private Sub SiticoneButton_load_parameter_Click(sender As Object, e As EventArgs) Handles SiticoneButton_load_parameter.Click
        Dim openFileDialog As New OpenFileDialog
        openFileDialog.Filter = "JSON files (*.model.json)|*.model.json|All files (*.*)|*.*"
        openFileDialog.Title = "Load Model Parameter from JSON File"

        If openFileDialog.ShowDialog = DialogResult.OK Then
            load_model(openFileDialog.FileName)
        End If
    End Sub

    ' Lädt die Modell-Parameter (System-Prompt, Optionen, Format, Timeout, etc.) aus der angegebenen JSON-Datei.
    Private Sub load_model(setting_path As String)
        If File.Exists(setting_path) Then
            Dim json = File.ReadAllText(setting_path)
            Dim data = JObject.Parse(json)

            Try
                SiticoneTextArea_system.Text = data("system_prompt").ToString

                dgv_option.Rows.Clear()
                Dim dataGridViewContent = CType(data("option_parameter"), JArray)
                For Each rowData As JObject In dataGridViewContent
                    Dim rowIndex = dgv_option.Rows.Add
                    For Each key In rowData.Properties.Select(Function(p) p.Name)
                        dgv_option.Rows(rowIndex).Cells(key).Value = rowData(key).ToObject(Of Object)
                    Next
                Next
                SiticoneToggleSwitch_system_use.Checked = data("output_system_use")
                SiticoneToggleSwitch_format_use.Checked = data("output_format_use")
                Scintilla_format.Text = data("output_format").ToString
                SiticoneTextBox_timeout.Text = data("timeout").ToString
                SiticoneToggleSwitch_thinking_use.Checked = data("thinking_use")
                Dim savedThinkParam As String = If(data("thinking_parameter") IsNot Nothing, data("thinking_parameter").ToString().Trim(), "")
                SelectThinkingDropdownValue(savedThinkParam)
                SiticoneToggleSwitch_last_context.Checked = data("context_use")
                SiticoneTextArea_content_prompt.Text = data("content_prompt")
                If data.ContainsKey("stream_use") AndAlso SiticoneToggleSwitch_stream_use IsNot Nothing Then
                    SiticoneToggleSwitch_stream_use.Checked = CBool(data("stream_use"))
                End If

                ' Synchronisiert Switch, Dropdown und VRAM-Balken mit dem geladenen Profil:
                SyncCalcCtxDropdownFromDgv()
                UpdateVramCalculationUI()
            Catch ex As Exception
                MessageBox.Show("Error loading parameters: " & ex.Message)
            End Try
        End If
    End Sub

    ' Klick-Handler: speichert die Execute-Parameter als JSON-Datei (*.code.json).
    Private Sub SiticoneButton_save_execute_Click(sender As Object, e As EventArgs) Handles SiticoneButton_save_execute.Click
        Dim saveFileDialog As New SaveFileDialog
        saveFileDialog.Filter = "JSON files (*.code.json)|*.code.json|All files (*.*)|*.*"
        saveFileDialog.Title = "Save Execute Parameter to JSON File"

        If saveFileDialog.ShowDialog = DialogResult.OK Then
            Dim dataGridViewContent As New List(Of Dictionary(Of String, Object))

            For Each row As DataGridViewRow In dvg_execute.Rows
                If Not row.IsNewRow Then
                    Dim rowData As New Dictionary(Of String, Object)
                    For Each cell As DataGridViewCell In row.Cells
                        rowData.Add(dvg_execute.Columns(cell.ColumnIndex).Name, cell.Value)
                    Next
                    dataGridViewContent.Add(rowData)
                End If
            Next

            Dim data As New Dictionary(Of String, Object) From {
                {"execute_parameter", dataGridViewContent}
            }

            Dim json = JsonConvert.SerializeObject(data, Formatting.Indented)
            File.WriteAllText(saveFileDialog.FileName, json)
        End If
    End Sub

    ' Klick-Handler: lädt die Execute-Parameter aus einer JSON-Datei (*.code.json).
    Private Sub SiticoneButton_load_execute_Click(sender As Object, e As EventArgs) Handles SiticoneButton_load_execute.Click
        Dim openFileDialog As New OpenFileDialog
        openFileDialog.Filter = "JSON files (*.code.json)|*.code.json|All files (*.*)|*.*"
        openFileDialog.Title = "Load Execute Parameter from JSON File"

        If openFileDialog.ShowDialog = DialogResult.OK Then
            load_execute(openFileDialog.FileName)
        End If
    End Sub

    ' Lädt die Execute-Parameter (Sprache, Programm, Argumente, etc.) aus der angegebenen JSON-Datei.
    Private Sub load_execute(setting_path As String)
        If File.Exists(setting_path) Then
            Dim json = File.ReadAllText(setting_path)
            Dim data = JObject.Parse(json)

            Try
                dvg_execute.Rows.Clear()
                Dim dataGridViewContent = CType(data("execute_parameter"), JArray)
                For Each rowData As JObject In dataGridViewContent
                    Dim rowIndex = dvg_execute.Rows.Add
                    For Each key In rowData.Properties.Select(Function(p) p.Name)
                        dvg_execute.Rows(rowIndex).Cells(key).Value = rowData(key).ToObject(Of Object)
                    Next
                Next
            Catch ex As Exception
                MessageBox.Show("Error loading parameters: " & ex.Message)
            End Try
        End If
    End Sub

    ' Klick-Handler: speichert die Tools-Parameter als JSON-Datei (*.tools.json).
    Private Sub SiticoneButton_save_tools_Click(sender As Object, e As EventArgs) Handles SiticoneButton_save_tools.Click
        Dim saveFileDialog As New SaveFileDialog
        saveFileDialog.Filter = "JSON files (*.tools.json)|*.tools.json|All files (*.*)|*.*"
        saveFileDialog.Title = "Save Tools Parameter to JSON File"

        If saveFileDialog.ShowDialog = DialogResult.OK Then
            Dim textAreaContent = SiticoneTextArea_system.Text
            Dim dataGridViewContent As New List(Of Dictionary(Of String, Object))

            Dim data As New Dictionary(Of String, Object) From {
                {"tools_use", SiticoneToggleSwitch_tools.Checked},
                {"tools_system_prompt", SiticoneTextArea_Tools_system.Text},
                {"tools_python_code", Scintilla_Tools_pythoncode.Text}
            }

            Dim json = JsonConvert.SerializeObject(data, Formatting.Indented)
            File.WriteAllText(saveFileDialog.FileName, json)
        End If
    End Sub

    ' Klick-Handler: lädt die Tools-Parameter aus einer JSON-Datei (*.tools.json).
    Private Sub SiticoneButton_load_tools_Click(sender As Object, e As EventArgs) Handles SiticoneButton_load_tools.Click
        Dim openFileDialog As New OpenFileDialog
        openFileDialog.Filter = "JSON files (*.tools.json)|*.tools.json|All files (*.*)|*.*"
        openFileDialog.Title = "Load Tools Parameter from JSON File"

        If openFileDialog.ShowDialog = DialogResult.OK Then
            load_tools(openFileDialog.FileName)
        End If
    End Sub

    ' Lädt die Tools-Parameter (System-Prompt, JSON, Python-Code) aus der angegebenen JSON-Datei.
    Private Sub load_tools(setting_path As String)
        If File.Exists(setting_path) Then
            Try
                Dim json = File.ReadAllText(setting_path)
                Dim data = JObject.Parse(json)

                If data.ContainsKey("tools_use") Then
                    SiticoneToggleSwitch_tools.Checked = Convert.ToBoolean(data("tools_use"))
                End If

                If data.ContainsKey("tools_system_prompt") Then
                    SiticoneTextArea_Tools_system.Text = data("tools_system_prompt").ToString()
                End If

                If data.ContainsKey("tools_python_code") Then
                    Scintilla_Tools_pythoncode.Text = data("tools_python_code").ToString()
                End If

            Catch ex As Exception
                MessageBox.Show("Fehler beim Laden der Tool-Parameter: " & ex.Message, "Ladefehler", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Klick-Handler: speichert die RAG-Parameter als JSON-Datei (*.rag.json).
    Private Sub SiticoneButton_save_rag_Click(sender As Object, e As EventArgs) Handles SiticoneButton_save_rag.Click
        Dim saveFileDialog As New SaveFileDialog
        saveFileDialog.Filter = "JSON files (*.rag.json)|*.rag.json|All files (*.*)|*.*"
        saveFileDialog.Title = "Save RAG Parameter to JSON File"

        If saveFileDialog.ShowDialog = DialogResult.OK Then
            Dim textAreaContent = SiticoneTextArea_system.Text
            Dim dataGridViewContent As New List(Of Dictionary(Of String, Object))

            Dim data As New Dictionary(Of String, Object) From {
                {"rag_use", SiticoneToggleSwitch_ragtools.Checked},
                {"rag_system_prompt", SiticoneTextArea_Rag_system.Text}
            }

            Dim json = JsonConvert.SerializeObject(data, Formatting.Indented)
            File.WriteAllText(saveFileDialog.FileName, json)
        End If
    End Sub

    ' Klick-Handler: lädt die RAG-Parameter aus einer JSON-Datei (*.rag.json).
    Private Sub SiticoneButton_load_rag_Click(sender As Object, e As EventArgs) Handles SiticoneButton_load_rag.Click
        Dim openFileDialog As New OpenFileDialog
        openFileDialog.Filter = "JSON files (*.rag.json)|*.rag.json|All files (*.*)|*.*"
        openFileDialog.Title = "Load RAG Parameter from JSON File"

        If openFileDialog.ShowDialog = DialogResult.OK Then
            load_rag(openFileDialog.FileName)
        End If
    End Sub

    ' Lädt die RAG-Parameter (System-Prompt, JSON) aus der angegebenen JSON-Datei.
    Private Sub load_rag(setting_path As String)
        If File.Exists(setting_path) Then
            Try
                Dim json = File.ReadAllText(setting_path)
                Dim data = JObject.Parse(json)

                If data.ContainsKey("rag_use") Then
                    SiticoneToggleSwitch_ragtools.Checked = Convert.ToBoolean(data("rag_use"))
                End If

                If data.ContainsKey("rag_system_prompt") Then
                    SiticoneTextArea_Rag_system.Text = data("rag_system_prompt").ToString()
                End If

            Catch ex As Exception
                MessageBox.Show("Fehler beim Laden der RAG-Parameter: " & ex.Message, "Ladefehler", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Klick-Handler: speichert die Decision-Parameter als JSON-Datei (*.decision.json).
    Private Sub SiticoneButton_save_decision_Click(sender As Object, e As EventArgs) Handles SiticoneButton_save_decision.Click
        Dim saveFileDialog As New SaveFileDialog
        saveFileDialog.Filter = "JSON files (*.decision.json)|*.decision.json|All files (*.*)|*.*"
        saveFileDialog.Title = "Save Decision Parameter to JSON File"

        If saveFileDialog.ShowDialog = DialogResult.OK Then
            Dim textAreaContent = SiticoneTextArea_system.Text
            Dim dataGridViewContent As New List(Of Dictionary(Of String, Object))

            Dim data As New Dictionary(Of String, Object) From {
                {"decision_use", SiticoneToggleSwitch_decisiontools.Checked},
                {"decision_json", Scintilla_Decision_Json.Text}
            }

            Dim json = JsonConvert.SerializeObject(data, Formatting.Indented)
            File.WriteAllText(saveFileDialog.FileName, json)
        End If
    End Sub

    ' Klick-Handler: lädt die Decision-Parameter aus einer JSON-Datei (*.decision.json).
    Private Sub SiticoneButton_load_decision_Click(sender As Object, e As EventArgs) Handles SiticoneButton_load_decision.Click
        Dim openFileDialog As New OpenFileDialog
        openFileDialog.Filter = "JSON files (*.decision.json)|*.decision.json|All files (*.*)|*.*"
        openFileDialog.Title = "Load Decision Parameter from JSON File"

        If openFileDialog.ShowDialog = DialogResult.OK Then
            load_decision(openFileDialog.FileName)
        End If
    End Sub

    ' Lädt die Decision-Parameter (JSON) aus der angegebenen JSON-Datei.
    Private Sub load_decision(setting_path As String)
        If File.Exists(setting_path) Then
            Try
                Dim json = File.ReadAllText(setting_path)
                Dim data = JObject.Parse(json)

                If data.ContainsKey("decision_use") Then
                    SiticoneToggleSwitch_decisiontools.Checked = Convert.ToBoolean(data("decision_use"))
                End If

                If data.ContainsKey("decision_json") Then
                    Scintilla_Decision_Json.Text = data("decision_json").ToString()
                End If

            Catch ex As Exception
                MessageBox.Show("Fehler beim Laden der Decision-Parameter: " & ex.Message, "Ladefehler", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Klick-Handler: speichert die SSH-Parameter als JSON-Datei (*.ssh.json).
    Private Sub SiticoneButton_save_ssh_Click(sender As Object, e As EventArgs) Handles SiticoneButton_save_ssh.Click
        Dim saveFileDialog As New SaveFileDialog
        saveFileDialog.Filter = "JSON files (*.ssh.json)|*.ssh.json|All files (*.*)|*.*"
        saveFileDialog.Title = "Save SSH Parameter to JSON File"

        If saveFileDialog.ShowDialog = DialogResult.OK Then
            Dim textAreaContent = SiticoneTextArea_system.Text
            Dim dataGridViewContent As New List(Of Dictionary(Of String, Object))

            Dim data As New Dictionary(Of String, Object) From {
                {"ssh_system", SiticoneTextArea_ssh_system.Text},
                {"ssh_response", SiticoneTextArea_ssh_response.Text},
                {"ssh_address", SiticoneTextBox_ssh_address.Text},
                {"ssh_user", SiticoneTextBox_ssh_user.Text},
                {"ssh_pw", SiticoneTextBox_ssh_pw.Text},
                {"ssh_regex", SiticoneTextBox_ssh_regex.Text},
                {"ssh_pwrequest", SiticoneTextBox_ssh_pwrequest.Text},
                {"ssh_sudopw", SiticoneTextBox_ssh_sudopw.Text},
                {"ssh_timeout", SiticoneTextBox_ssh_timeout.Text},
                {"ssh_maxi", SiticoneTextBox_ssh_maxi.Text},
                {"ssh_err_multiline", currentErrMultiline},
                {"ssh_err_format", currentErrFormat},
                {"ssh_err_denied", currentErrDenied}
            }

            Dim json = JsonConvert.SerializeObject(data, Formatting.Indented)
            File.WriteAllText(saveFileDialog.FileName, json)
        End If
    End Sub

    ' Klick-Handler: lädt die SSH-Parameter aus einer JSON-Datei (*.ssh.json).
    Private Sub SiticoneButton_load_ssh_Click(sender As Object, e As EventArgs) Handles SiticoneButton_load_ssh.Click
        Dim openFileDialog As New OpenFileDialog
        openFileDialog.Filter = "JSON files (*.ssh.json)|*.ssh.json|All files (*.*)|*.*"
        openFileDialog.Title = "Load SSH Parameter from JSON File"

        If openFileDialog.ShowDialog = DialogResult.OK Then
            load_ssh(openFileDialog.FileName)
        End If
    End Sub

    ' Lädt die SSH-Parameter (System-Prompt, Verbindung, Fehlermeldungen) aus der angegebenen JSON-Datei.
    Private Sub load_ssh(setting_path As String)
        If File.Exists(setting_path) Then
            Try
                Dim json = File.ReadAllText(setting_path)
                Dim data = JObject.Parse(json)

                If data.ContainsKey("ssh_system") Then SiticoneTextArea_ssh_system.Text = data("ssh_system").ToString()
                If data.ContainsKey("ssh_response") Then SiticoneTextArea_ssh_response.Text = data("ssh_response").ToString()

                If data.ContainsKey("ssh_address") Then SiticoneTextBox_ssh_address.Text = data("ssh_address").ToString()
                If data.ContainsKey("ssh_user") Then SiticoneTextBox_ssh_user.Text = data("ssh_user").ToString()
                If data.ContainsKey("ssh_pw") Then SiticoneTextBox_ssh_pw.Text = data("ssh_pw").ToString()
                If data.ContainsKey("ssh_regex") Then SiticoneTextBox_ssh_regex.Text = data("ssh_regex").ToString()
                If data.ContainsKey("ssh_pwrequest") Then SiticoneTextBox_ssh_pwrequest.Text = data("ssh_pwrequest").ToString()
                If data.ContainsKey("ssh_sudopw") Then SiticoneTextBox_ssh_sudopw.Text = data("ssh_sudopw").ToString()
                If data.ContainsKey("ssh_timeout") Then SiticoneTextBox_ssh_timeout.Text = data("ssh_timeout").ToString()
                If data.ContainsKey("ssh_maxi") Then SiticoneTextBox_ssh_maxi.Text = data("ssh_maxi").ToString()

                If data.ContainsKey("ssh_err_multiline") Then currentErrMultiline = data("ssh_err_multiline").ToString()
                If data.ContainsKey("ssh_err_format") Then currentErrFormat = data("ssh_err_format").ToString()
                If data.ContainsKey("ssh_err_denied") Then currentErrDenied = data("ssh_err_denied").ToString()

            Catch ex As Exception
                MessageBox.Show("Fehler beim Laden der SSH-Parameter: " & ex.Message, "Ladefehler", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Klick-Handler: kopiert die Tool-Antwort in die Zwischenablage.
    Private Sub SiticoneButton_resp_clp_Click(sender As Object, e As EventArgs) Handles SiticoneButton_resp_clp.Click
        Clipboard.SetText(tools_Response_mem)
    End Sub

    ' Öffnet das Windows-Screenshot-Tool (ms-screenclip) über den URI-Protokollhandler.
    Public Sub OpenSnipToolByUri()
        Dim psi As New ProcessStartInfo("ms-screenclip:") With {
            .UseShellExecute = True
        }
        Process.Start(psi)
    End Sub

    ' Wartet bis ein Bild in der Zwischenablage verfügbar ist (Timeout-basiert).
    Public Async Function WaitForClipboardImageAsync(timeout As TimeSpan, Optional pollInterval As TimeSpan = Nothing, Optional ct As CancellationToken = Nothing) As Task(Of Image)
        If pollInterval = Nothing OrElse pollInterval <= TimeSpan.Zero Then
            pollInterval = TimeSpan.FromMilliseconds(100)
        End If

        Dim sw = Stopwatch.StartNew()

        While sw.Elapsed < timeout AndAlso Not ct.IsCancellationRequested
            Try
                If Clipboard.ContainsImage() Then
                    Return Clipboard.GetImage()
                End If
            Catch
            End Try

            Await Task.Delay(pollInterval, ct)
        End While

        Return Nothing
    End Function

    ' Klick-Handler: minimiert die App, öffnet das Screenshot-Tool und importiert das Bild.
    Private Async Sub SiticoneButton_screenshot_Click(sender As Object, e As EventArgs) Handles SiticoneButton_screenshot.Click
        If Not CheckMediaCapability("vision") Then Exit Sub
        WindowState = FormWindowState.Minimized
        Try
            Clipboard.Clear()
        Catch
        End Try

        OpenSnipToolByUri()

        Dim img = Await WaitForClipboardImageAsync(TimeSpan.FromSeconds(45))

        If img IsNot Nothing Then
            import_clp_image()
        Else
            MessageBox.Show("No screenshot found in the clipboard.")
        End If
        WindowState = FormWindowState.Normal
        Activate()
        BringToFront()
        Application.DoEvents()
        UpdatePromptLayout()
    End Sub

    ' Klick-Handler: löscht den Prompt-Text und alle angehängten Datei-Chips.
    Private Sub SiticoneButton_clear_prompt_Click(sender As Object, e As EventArgs) Handles SiticoneButton_clear_prompt.Click
        SiticoneTextArea_prompt.Clear()
        ClearFileChips()
    End Sub

    ' Lädt die Modelle-Konfiguration (Hersteller & Beschreibung) aus einer JSON-Datei.
    Public Sub LoadModelConfig(filePath As String)
        If Not File.Exists(filePath) Then
            Throw New FileNotFoundException("Model config file not found: " & filePath)
        End If

        Dim json As String = File.ReadAllText(filePath)
        ModelInfo_dic = JsonConvert.DeserializeObject(Of Dictionary(Of String, ModelInfo))(json)
    End Sub

    ' Lädt die Sprach-Pfad-Einstellungen aus einer JSON-Datei.
    Public Sub LoadSettings(filePath As String)
        If Not File.Exists(filePath) Then
            Throw New FileNotFoundException("Settings file not found: " & filePath)
        End If

        Dim json As String = File.ReadAllText(filePath)
        SettingsInfo_dic = JsonConvert.DeserializeObject(Of Dictionary(Of String, SettingsInfo))(json)
        AppLog("[DEBUG-LoadSettings]")
    End Sub

    ' Ermittelt Hersteller und Beschreibung eines Modells aus der Konfigurations-Dictionary.
    Public Function GetModelInfo(model_name As String) As ModelInfo
        Dim key As String = model_name.Split(":"c)(0).Trim().ToLower()

        If ModelInfo_dic.ContainsKey(key) Then
            Return ModelInfo_dic(key)
        Else
            Return Nothing
        End If
    End Function

    ' Klick-Handler: öffnet Dateidialog zum Laden einer RAG-Kontext-Datei (Text/PDF).
    Private Sub SiticoneButton_ragpath_Click(sender As Object, e As EventArgs) Handles SiticoneButton_ragpath.Click
        Dim openFileDialog As New OpenFileDialog
        openFileDialog.Filter = "Text files (*.txt)|*.txt|PDF files (*.pdf)|*.pdf|All files (*.*)|*.*"
        openFileDialog.Multiselect = False

        If openFileDialog.ShowDialog = DialogResult.OK Then
            Dim filePath = openFileDialog.FileName
            Dim fileExtension = Mid(LCase(Path.GetExtension(filePath)), 2)
            Dim fileName = Path.GetFileName(filePath)
            Dim file_content = ""

            Select Case fileExtension
                Case "txt"
                    file_content = File.ReadAllText(filePath)

                Case "pdf"
                    Dim sb As New StringBuilder
                    Using Pdfdoc = PdfDocument.Open(filePath)
                        For Each page In Pdfdoc.GetPages
                            sb.AppendLine(page.Text & vbLf)
                        Next
                    End Using
                    file_content = sb.ToString

                Case Else
                    file_content = File.ReadAllText(filePath)
            End Select

            rag_content.text = file_content
            rag_content.fileName = fileName
            rag_content.fileExtention = fileExtension
            SiticoneTextBox_ragpath.Text = filePath

            documentIndex.IndexDocument(file_content)
            Dim sentenece_n = documentIndex.GetAllSentences
            SiticoneLabel_SentencesCountVal.Text = sentenece_n.Count.ToString

        End If
    End Sub

    ' Verarbeitet die LLM-Antwort für RAG: sucht nach Keywords und erhöht Trefferzähler.
    Private Sub ProcessLLMResponse(jsonResponse As String, Optional delta As Integer = 0)
        Try
            Dim jsonObj As JObject = JObject.Parse(jsonResponse)
            Dim wordsToken As JToken = jsonObj("arguments")("words")

            If wordsToken IsNot Nothing AndAlso wordsToken.Type = JTokenType.Array Then
                Dim wordsArray As JArray = DirectCast(wordsToken, JArray)

                For Each wordToken In wordsArray
                    Dim searchWord As String = wordToken.ToString()
                    Dim results = documentIndex.SearchAndIncrementHits(searchWord, delta)
                Next
            End If

        Catch ex As Exception
            MessageBox.Show("Error parsing the JSON: " & ex.Message)
        End Try
    End Sub

    ' Klick-Handler: kopiert die RAG-Tool-Antwort in die Zwischenablage.
    Private Sub SiticoneButton_resp_clp_rag_Click(sender As Object, e As EventArgs) Handles SiticoneButton_resp_clp_rag.Click
        Clipboard.SetText(tools_Response_mem)
    End Sub

    ' Klick-Handler: zeigt den "Thinking"-Block des Modells in einem Dialog an.
    Private Sub SiticoneButton_show_thinking_Click(sender As Object, e As EventArgs) Handles SiticoneButton_show_thinking.Click
        Dim btnOk = TaskDialogButton.OK
        Dim btnCopy As New TaskDialogButton("Copy to Clipboard")

        AddHandler btnCopy.Click, Sub(s, args)
                                      If Not String.IsNullOrEmpty(extractedThinking) Then
                                          Clipboard.SetText(extractedThinking)
                                      End If
                                  End Sub

        Dim page As New TaskDialogPage With {
        .Caption = "Ollama Desktop",
        .Heading = "Thinking Response",
        .Text = "The model's thought process (thinking block):",
        .Expander = New TaskDialogExpander With {
            .Text = extractedThinking,
            .Expanded = True
        }
    }

        page.Buttons.Add(btnOk)
        page.Buttons.Add(btnCopy)

        TaskDialog.ShowDialog(page)
    End Sub

    ' Klick-Handler: zeigt die Lizenzinformation des gewählten Modells in einem skalierbaren Dialog an.
    Private Sub SiticoneButton_show_licence_Click(sender As Object, e As EventArgs) Handles SiticoneButton_show_licence.Click
        Dim modelName As String = If(SiticoneDropdown_model.SelectedItem?.ToString(), "Unknown Model")
        Dim rawLicense As String = If(String.IsNullOrWhiteSpace(extractedLicense), "No license information available.", extractedLicense)
        Dim normalizedLicense As String = rawLicense.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf).Replace(vbLf, vbCrLf)

        Using dlg As New Form()
            dlg.Text = $"License - {modelName}"
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.FormBorderStyle = FormBorderStyle.Sizable
            dlg.MinimizeBox = False
            dlg.MaximizeBox = True
            dlg.ShowInTaskbar = False
            dlg.Size = New Size(700, 520)
            dlg.MinimumSize = New Size(420, 300)
            dlg.Padding = New Padding(12)

            Dim lblHeader As New Label() With {
                .Text = $"Model: {modelName}",
                .Dock = DockStyle.Top,
                .AutoSize = False,
                .Height = 26,
                .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
                .TextAlign = ContentAlignment.MiddleLeft
            }

            Dim txtLicense As New System.Windows.Forms.TextBox() With {
                .Dock = DockStyle.Fill,
                .Multiline = True,
                .ReadOnly = True,
                .WordWrap = True,
                .ScrollBars = ScrollBars.Vertical,
                .Font = New Font("Segoe UI", 9.5F, FontStyle.Regular),
                .BackColor = SystemColors.Window,
                .ForeColor = SystemColors.WindowText,
                .Text = normalizedLicense
            }

            Dim bottomPanel As New Panel() With {
                .Dock = DockStyle.Bottom,
                .Height = 42,
                .Padding = New Padding(0, 10, 0, 0)
            }

            Dim btnCopy As New System.Windows.Forms.Button() With {
                .Text = "Copy",
                .Size = New Size(90, 30),
                .Location = New Point(0, 10)
            }
            AddHandler btnCopy.Click, Sub()
                                          Clipboard.SetText(normalizedLicense)
                                      End Sub

            Dim btnOk As New System.Windows.Forms.Button() With {
                .Text = "OK",
                .DialogResult = DialogResult.OK,
                .Size = New Size(90, 30),
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                .Location = New Point(bottomPanel.ClientSize.Width - 90, 10)
            }

            bottomPanel.Controls.Add(btnCopy)
            bottomPanel.Controls.Add(btnOk)

            ' Reihenfolge wichtig für Dock-Layout: Fill zuerst, Top/Bottom danach
            dlg.Controls.Add(txtLicense)
            dlg.Controls.Add(lblHeader)
            dlg.Controls.Add(bottomPanel)

            dlg.AcceptButton = btnOk
            dlg.CancelButton = btnOk

            AddHandler dlg.Shown, Sub()
                                      txtLicense.SelectionStart = 0
                                      txtLicense.SelectionLength = 0
                                      btnOk.Focus()
                                  End Sub

            dlg.ShowDialog(Me)
        End Using
    End Sub

    ' Klick-Handler: lädt Kontext-Token aus einer .cnt-Datei.
    Private Sub SiticoneButton_load_context_Click(sender As Object, e As EventArgs) Handles SiticoneButton_load_context.Click
        Dim modelName = SiticoneDropdown_model.SelectedItem?.ToString
        Dim safeModelName = GetSafeFilename(modelName)

        Using ofd As New OpenFileDialog
            ofd.Filter = $"Context File (*.{safeModelName}.cnt)|*.{safeModelName}.cnt"
            ofd.Title = "Ollama Context load"

            If ofd.ShowDialog = DialogResult.OK Then
                Try
                    Using reader As New BinaryReader(File.Open(ofd.FileName, FileMode.Open))
                        Dim count = reader.ReadInt32

                        extractedContext.Clear
                        For i = 0 To count - 1
                            extractedContext.Add(reader.ReadInt32)
                        Next
                    End Using

                    MessageBox.Show($"Successful {extractedContext.Count} Context-Token loaded.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    loadedContextModel = modelName
                    UpdateMemoryUI
                Catch ex As Exception
                    MessageBox.Show("Error loading: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub

    ' Klick-Handler: speichert die aktuellen Kontext-Tokens in eine .cnt-Datei.
    Private Sub SiticoneButton_save_context_Click(sender As Object, e As EventArgs) Handles SiticoneButton_save_context.Click
        If extractedContext Is Nothing OrElse extractedContext.Count = 0 Then
            MessageBox.Show("No context available for saving.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim modelName = SiticoneDropdown_model.SelectedItem?.ToString
        Dim safeModelName = GetSafeFilename(modelName)

        Using sfd As New SaveFileDialog
            sfd.Filter = $"Context File (*.{safeModelName}.cnt)|*.{safeModelName}.cnt"
            sfd.Title = "Ollama Context save"
            sfd.FileName = Date.Now.ToString("yyyy-MM-dd_HH-mm-ss")

            If sfd.ShowDialog = DialogResult.OK Then
                Try
                    Using writer As New BinaryWriter(File.Open(sfd.FileName, FileMode.Create))
                        writer.Write(extractedContext.Count)
                        For Each id In extractedContext
                            writer.Write(id)
                        Next
                    End Using
                Catch ex As Exception
                    MessageBox.Show("Error saving: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub

    ' Ersetzt ungültige Dateinamen-Zeichen durch Unterstriche.
    Private Function GetSafeFilename(input As String) As String
        If String.IsNullOrEmpty(input) Then Return "default"
        Dim invalidChars As String = New String(Path.GetInvalidFileNameChars())
        Return Regex.Replace(input, "[" & Regex.Escape(invalidChars) & "]", "_")
    End Function

    ' Klick-Handler: öffnet das Timing-Statistik-Fenster (FrmTimingStats).
    Private Sub SiticoneButton_timing_Click(sender As Object, e As EventArgs) Handles SiticoneButton_timing.Click
        If timing_total_duration = 0 Then
            MessageBox.Show("No timing data available yet. Please run a query first.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using frm As New FrmTimingStats(
            timing_total_duration,
            timing_load_duration,
            timing_prompt_eval_count,
            timing_prompt_eval_duration,
            timing_eval_count,
            timing_eval_duration)


            frm.ShowDialog()
        End Using
    End Sub

    ' Dropdown-Änderung: lädt alle Einstellungskategorien aus den zugeordneten JSON-Profilen.
    Private Async Sub SiticoneDropdown_default_SelectedIndexChanged(sender As Object, e As EventArgs) Handles SiticoneDropdown_default.SelectedIndexChanged
        Cursor = Cursors.WaitCursor
        Application.DoEvents()
        Dim key = SiticoneDropdown_default.SelectedItem
        Dim val = SettingsInfo_dic(key)
        Dim appPath = AppContext.BaseDirectory
        Settings.help_path = val.help_path
        Await InitializeWebView2()
        load_model(Path.Combine(appPath, val.model_path))
        load_execute(Path.Combine(appPath, val.code_path))
        load_tools(Path.Combine(appPath, val.tools_path))
        load_rag(Path.Combine(appPath, val.rag_path))
        load_decision(Path.Combine(appPath, val.decision_path))
        load_ssh(Path.Combine(appPath, val.ssh_path))
        Cursor = Cursors.Default
    End Sub

    ' Klick-Handler: öffnet die Hilfe-Sektion "Optionen & Parameter".
    Private Async Sub SiticoneButton_link_options_parameter_Click(sender As Object, e As EventArgs) Handles SiticoneButton_link_options_parameter.Click
        Await InitializeWebView2("link_options_parameter")
    End Sub

    ' Klick-Handler: öffnet die Hilfe-Sektion "System-Prompt".
    Private Async Sub SiticoneButton_link_system_prompt_Click(sender As Object, e As EventArgs) Handles SiticoneButton_link_system_prompt.Click
        Await InitializeWebView2("link_system_prompt")
    End Sub

    ' Klick-Handler: öffnet die Hilfe-Sektion "Output-Format".
    Private Async Sub SiticoneButton_link_output_format_Click(sender As Object, e As EventArgs) Handles SiticoneButton_link_output_format.Click
        Await InitializeWebView2("link_output_format")
    End Sub

    ' Klick-Handler: öffnet die Hilfe-Sektion "Tools System-Prompt".
    Private Async Sub SiticoneButton_link_tool_system_prompt_Click(sender As Object, e As EventArgs) Handles SiticoneButton_link_tool_system_prompt.Click
        Await InitializeWebView2("link_tool_system_prompt")
    End Sub

    ' Klick-Handler: öffnet die Hilfe-Sektion "Tools JSON".
    Private Async Sub SiticoneButton_link_tool_json_Click(sender As Object, e As EventArgs)
        Await InitializeWebView2("link_tool_json")
    End Sub

    ' Klick-Handler: öffnet die Hilfe-Sektion "Tools Python-Code".
    Private Async Sub SiticoneButton_link_tool_python_code_Click(sender As Object, e As EventArgs) Handles SiticoneButton_link_tool_python_code.Click
        Await InitializeWebView2("link_tool_python_code")
    End Sub

    ' Klick-Handler: öffnet die Hilfe-Sektion "Content-Prompt".
    Private Async Sub SiticoneButton_link_content_prompt_Click(sender As Object, e As EventArgs) Handles SiticoneButton_link_content_prompt.Click
        Await InitializeWebView2("link_content_prompt")
    End Sub

    ' Klick-Handler: öffnet die Hilfe-Sektion "RAG Tools System-Prompt".
    Private Async Sub SiticoneButton_link_rag_tool_system_prompt_Click(sender As Object, e As EventArgs) Handles SiticoneButton_link_rag_tool_system_prompt.Click
        Await InitializeWebView2("link_rag_tool_system_prompt")
    End Sub

    ' Klick-Handler: öffnet die Hilfe-Sektion "Decision Tools".
    Private Async Sub SiticoneButton_link_decision_tool_Click(sender As Object, e As EventArgs) Handles SiticoneButton_link_decition_tool.Click
        Await InitializeWebView2("link_decision_tool_json")
    End Sub

    ' Klick-Handler: öffnet die Hilfe-Sektion "RAG Tools JSON".
    Private Async Sub SiticoneButton_link_rag_tool_json_Click(sender As Object, e As EventArgs)
        Await InitializeWebView2("link_rag_tool_json")
    End Sub

    ' Klick-Handler: öffnet die Hilfe-Sektion "Execute-Liste".
    Private Async Sub SiticoneButton_link_execute_list_Click(sender As Object, e As EventArgs) Handles SiticoneButton_link_execute_list.Click
        Await InitializeWebView2("link_execute_list")
    End Sub

    ' Klick-Handler: öffnet die Hilfe-Sektion "Execute & Run".
    Private Async Sub SiticoneButton_execute_run_Click(sender As Object, e As EventArgs) Handles SiticoneButton_execute_run.Click
        Await InitializeWebView2("link_execute_run")
    End Sub

    ' Klick-Handler: öffnet die Hilfe-Sektion "SSH System-Prompt".
    Private Async Sub SiticoneButton_ssh_system_Click(sender As Object, e As EventArgs) Handles SiticoneButton_ssh_system.Click
        Await InitializeWebView2("link_ssh_system")
    End Sub

    ' Klick-Handler: öffnet die Hilfe-Sektion "SSH Response-Prompt".
    Private Async Sub SiticoneButton_ssh_response_Click(sender As Object, e As EventArgs) Handles SiticoneButton_ssh_response.Click
        Await InitializeWebView2("link_ssh_response")
    End Sub

    ' Klick-Handler: öffnet die Hilfe-Sektion "SSH Parameter".
    Private Async Sub SiticoneButton_ssh_par_Click(sender As Object, e As EventArgs) Handles SiticoneButton_ssh_par.Click
        Await InitializeWebView2("link_ssh_par")
    End Sub

    ' Konfiguriert den Scintilla-Editor (Schriftart, Farben, Syntax-Highlighting) für die angegebene Sprache.
    Private Sub SetupEditor(editor As ScintillaNET.Scintilla, langType As String)
        editor.StyleResetDefault()
        editor.Styles(ScintillaNET.Style.Default).Font = "Consolas"
        editor.Styles(ScintillaNET.Style.Default).Size = 10
        editor.Styles(ScintillaNET.Style.Default).BackColor = Color.White
        editor.Styles(ScintillaNET.Style.Default).ForeColor = Color.Black
        editor.StyleClearAll()

        editor.BorderStyle = BorderStyle.None
        editor.Margins(0).Width = 35
        editor.Margins(1).Width = 8

        editor.Styles(ScintillaNET.Style.LineNumber).BackColor = Color.FromArgb(250, 250, 250)
        editor.Styles(ScintillaNET.Style.LineNumber).ForeColor = Color.DarkGray
        editor.CaretLineBackColor = Color.FromArgb(255, 245, 248, 255)

        editor.SetKeywords(0, "")
        editor.SetKeywords(1, "")

        editor.LexerLanguage = ScintillaNET.Lexer.SCLEX_NULL

        Dim lang As String = langType.ToLower().Trim()

        Select Case lang
            Case "python", "py"
                editor.LexerLanguage = ScintillaNET.Lexer.SCLEX_PYTHON

                Dim pyKeys As String = "and as assert break class continue def del elif else except exec finally for from global if import in is lambda nonlocal not or pass print raise return try while with yield True False None"
                editor.SetKeywords(0, pyKeys)

                editor.Styles(ScintillaNET.Style.Python.Word).ForeColor = Color.Blue
                editor.Styles(ScintillaNET.Style.Python.String).ForeColor = Color.Maroon
                editor.Styles(ScintillaNET.Style.Python.CommentLine).ForeColor = Color.Green
                editor.Styles(ScintillaNET.Style.Python.Number).ForeColor = Color.DarkCyan
                editor.Styles(ScintillaNET.Style.Python.ClassName).ForeColor = Color.Purple
                editor.Styles(ScintillaNET.Style.Python.DefName).ForeColor = Color.DarkBlue
                editor.Styles(ScintillaNET.Style.Python.Decorator).ForeColor = Color.Gray

            Case "json"
                editor.LexerLanguage = ScintillaNET.Lexer.SCLEX_JSON

                editor.Styles(ScintillaNET.Style.Json.PropertyName).ForeColor = Color.DarkBlue
                editor.Styles(ScintillaNET.Style.Json.String).ForeColor = Color.Maroon
                editor.Styles(ScintillaNET.Style.Json.Number).ForeColor = Color.DarkGreen
                editor.Styles(ScintillaNET.Style.Json.Operator).ForeColor = Color.Black
                editor.Styles(ScintillaNET.Style.Json.BlockComment).ForeColor = Color.Green

            Case "markdown", "md"
                editor.LexerLanguage = ScintillaNET.Lexer.SCLEX_MARKDOWN

                editor.WrapMode = ScintillaNET.WrapMode.Word
                editor.Styles(2).ForeColor = Color.DarkBlue
                editor.Styles(2).Bold = True
                editor.Styles(3).ForeColor = Color.RoyalBlue
                editor.Styles(3).Bold = True
                editor.Styles(9).ForeColor = Color.OrangeRed
                editor.Styles(14).ForeColor = Color.Blue
                editor.Styles(14).Underline = True
                editor.Styles(15).ForeColor = Color.DarkOliveGreen

            Case "html", "xml"
                editor.LexerLanguage = ScintillaNET.Lexer.SCLEX_HTML

                editor.Styles(ScintillaNET.Style.Html.Tag).ForeColor = Color.DarkBlue
                editor.Styles(ScintillaNET.Style.Html.Attribute).ForeColor = Color.Red
                editor.Styles(ScintillaNET.Style.Html.Value).ForeColor = Color.Blue
                editor.Styles(ScintillaNET.Style.Html.Comment).ForeColor = Color.Green

            Case "javascript", "js"
                editor.LexerLanguage = ScintillaNET.Lexer.SCLEX_JAVA

                Dim jsKeys As String = "abstract await boolean break case catch class const continue debugger default delete do double else enum export extends false final finally float for function if import in instanceof int interface let long native new null package private protected public return short static super switch synchronized this throw throws transient true try typeof var void volatile while with yield"
                editor.SetKeywords(0, jsKeys)

                editor.Styles(ScintillaNET.Style.Cpp.Word).ForeColor = Color.Blue
                editor.Styles(ScintillaNET.Style.Cpp.String).ForeColor = Color.Maroon
                editor.Styles(ScintillaNET.Style.Cpp.CommentLine).ForeColor = Color.Green

            Case "powershell", "ps1"
                editor.LexerLanguage = ScintillaNET.Lexer.SCLEX_POWERSHELL

                Dim psKeys As String = "if else elseif switch while do for foreach in return break continue throw trap param function filter begin process end"
                editor.SetKeywords(0, psKeys)
                editor.Styles(ScintillaNET.Style.PowerShell.Keyword).ForeColor = Color.Blue
                editor.Styles(ScintillaNET.Style.PowerShell.Variable).ForeColor = Color.OrangeRed

            Case "batch", "bat", "cmd"
                editor.LexerLanguage = ScintillaNET.Lexer.SCLEX_BATCH
                editor.Styles(ScintillaNET.Style.Batch.Command).ForeColor = Color.Blue

            Case Else

        End Select
    End Sub

    ' Klick-Handler: preloadet das gewählte Modell per leerem Request an /api/generate.
    Private Async Sub SiticoneButton_preload_Click(sender As Object, e As EventArgs) Handles SiticoneButton_preload.Click
        If SiticoneDropdown_model.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a model first.")
            Return
        End If

        Dim modelName As String = SiticoneDropdown_model.SelectedItem.ToString()

        Me.Cursor = Cursors.WaitCursor
        SiticoneButton_preload.Enabled = False

        Try
            Dim apiUrl As String = GetBaseApiUrl() & "/api/generate"

            ' Options aus den gespeicherten Einstellungen übernehmen (z. B. num_ctx),
            ' damit das Modell mit dem korrekten Kontextfenster geladen wird.
            Dim optionsObj As JObject = JObject.FromObject(BuildConfiguredOptions())

            Dim jsonPayload As New JObject()
            jsonPayload("model") = modelName
            jsonPayload("prompt") = ""
            jsonPayload("stream") = False

            If optionsObj.Count > 0 Then
                jsonPayload("options") = optionsObj
            End If

            Dim content As New StringContent(jsonPayload.ToString(), Encoding.UTF8, "application/json")

            Using client As New HttpClient()
                client.Timeout = TimeSpan.FromMinutes(2)

                Dim response As HttpResponseMessage = Await client.PostAsync(apiUrl, content)

                If response.IsSuccessStatusCode Then
                    MessageBox.Show($"The model '{modelName}' was successfully preloaded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    Dim errInfo = Await ReadHttpErrorDetailsAsync(response)
                    Dim errMsg As String = If(String.IsNullOrWhiteSpace(errInfo.Item2), response.ReasonPhrase, $"{response.ReasonPhrase}{vbCrLf}{errInfo.Item2}")
                    AppLog($"[DEBUG-Preload] <--- HTTP FEHLER: {response.StatusCode} - {response.ReasonPhrase} | Details: {errInfo.Item2}")
                    MessageBox.Show("Preloading error: " & errMsg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Connection error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.Cursor = Cursors.Default
            SiticoneButton_preload.Enabled = True
        End Try
    End Sub

    ' Navbar-Selektionsänderung: synchronisiert die gewählte Navbar mit dem TabControl.
    Private Sub SiticoneNavbar_tab_SelectedItemChanged(sender As Object, e As SiticoneNavbar.NavBarSelectionEventArgs) Handles SiticoneNavbar_tab.SelectedItemChanged
        SiticoneTabControl_tab.SelectedIndex = SiticoneNavbar_tab.SelectedIndex
        SiticoneTextArea_prompt.Focus()
    End Sub

    ' TabControl-Änderung: synchronisiert die gewählte TabPage mit der Navbar.
    Private Sub SiticoneTabControl_tab_SelectedIndexChanged(sender As Object, e As EventArgs) Handles SiticoneTabControl_tab.SelectedIndexChanged
        SiticoneNavbar_tab.SelectedIndex = SiticoneTabControl_tab.SelectedIndex
        SiticoneTextArea_prompt.Focus()
    End Sub

    ' Klick-Handler: schließt das Fenster.
    Private Sub SiticoneButton4_close1_Click(sender As Object, e As EventArgs) Handles SiticoneButton4_close1.Click
        Close()
    End Sub

    ' Klick-Handler: wechselt zwischen normaler und maximierter Fenstergröße.
    Private Sub SiticoneButton_max1_Click(sender As Object, e As EventArgs) Handles SiticoneButton_max1.Click
        If WindowState = FormWindowState.Normal Then
            WindowState = FormWindowState.Maximized
            SiticoneButton_max1.Text = "❐"
        Else
            WindowState = FormWindowState.Normal
            SiticoneButton_max1.Text = "☐"
        End If
    End Sub

    ' Klick-Handler: minimiert das Fenster.
    Private Sub SiticoneButton_min1_Click(sender As Object, e As EventArgs) Handles SiticoneButton_min1.Click
        WindowState = FormWindowState.Minimized
    End Sub

    ' Klick-Handler: blendet die Sidebar-Navbar ein bzw. aus.
    Private Sub SiticoneButton_hamburg_Click(sender As Object, e As EventArgs) Handles SiticoneButton_hamburg.Click
        SiticoneNavbar_tab.Visible = Not SiticoneNavbar_tab.Visible
    End Sub

    ' Klick-Handler: blendet das LLM-API-Einstellungs-Panel ein bzw. aus.
    Private Sub SiticoneButton_LLM_Click(sender As Object, e As EventArgs) Handles SiticoneButton_LLM.Click
        SiticonePanel_llm_setting.Visible = Not SiticonePanel_llm_setting.Visible
    End Sub

    ' Window-Messager-Override: implementiert manuelle Fenstergrößenänderung an den Rändern.
    Protected Overrides Sub WndProc(ByRef m As System.Windows.Forms.Message)
        Const WM_NCHITTEST As Integer = &H84

        Const HTCLIENT As Integer = 1
        Const HTLEFT As Integer = 10
        Const HTRIGHT As Integer = 11
        Const HTTOP As Integer = 12
        Const HTTOPLEFT As Integer = 13
        Const HTTOPRIGHT As Integer = 14
        Const HTBOTTOM As Integer = 15
        Const HTBOTTOMLEFT As Integer = 16
        Const HTBOTTOMRIGHT As Integer = 17

        If m.Msg <> WM_NCHITTEST Then
            MyBase.WndProc(m)
            Return
        End If

        Dim screenPoint As Point = Cursor.Position
        Dim clientPoint As Point = Me.PointToClient(screenPoint)
        Dim resizeArea As Integer = 40

        m.Result = New IntPtr(HTCLIENT)

        If clientPoint.Y <= resizeArea Then
            If clientPoint.X <= resizeArea Then
                m.Result = New IntPtr(HTTOPLEFT)
            ElseIf clientPoint.X >= (Me.Size.Width - resizeArea) Then
                m.Result = New IntPtr(HTTOPRIGHT)
            Else
                m.Result = New IntPtr(HTTOP)
            End If
        ElseIf clientPoint.Y >= (Me.Size.Height - resizeArea) Then
            If clientPoint.X <= resizeArea Then
                m.Result = New IntPtr(HTBOTTOMLEFT)
            ElseIf clientPoint.X >= (Me.Size.Width - resizeArea) Then
                m.Result = New IntPtr(HTBOTTOMRIGHT)
            Else
                m.Result = New IntPtr(HTBOTTOM)
            End If
        Else
            If clientPoint.X <= resizeArea Then
                m.Result = New IntPtr(HTLEFT)
            ElseIf clientPoint.X >= (Me.Size.Width - resizeArea) Then
                m.Result = New IntPtr(HTRIGHT)
            Else
                MyBase.WndProc(m)
            End If
        End If
    End Sub

    ' Key-Down-Handler der Form: Shift+F12 startet PowerShell-Log-Monitor, Shift+F11 zeigt Test-Elemente.
    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Debug.WriteLine($"[DEBUG-HOTKEY] Taste gedrückt: {e.KeyCode} | Shift: {e.Shift} | Control: {e.Control}")

        If e.Shift AndAlso e.KeyCode = Keys.F12 Then
            Debug.WriteLine("[DEBUG-HOTKEY] BINGO! Shift + F12 wurde erkannt! Versuche PowerShell zu starten...")
            Try
                If Not IO.File.Exists(logFilePath) Then
                    Debug.WriteLine($"[DEBUG-HOTKEY] Log-Datei existiert noch nicht. Erstelle sie unter: {logFilePath}")
                    IO.File.WriteAllText(logFilePath, "--- OLLAMA DESKTOP LIVE DEBUG LOG START ---" & vbCrLf)
                Else
                    Debug.WriteLine($"[DEBUG-HOTKEY] Log-Datei gefunden unter: {logFilePath}")
                End If

                Dim psCommand As String = $"-NoProfile -Command ""Get-Content '{logFilePath}' -Wait -Tail 20 -Encoding UTF8"""
                Debug.WriteLine($"[DEBUG-HOTKEY] Führe aus: powershell.exe {psCommand}")

                Process.Start("powershell.exe", psCommand)

                AppLog("[DEBUG-KeyDown] PowerShell Live-Monitor wurde vom User über Shift+F12 gestartet.")
                Debug.WriteLine("[DEBUG-HOTKEY] PowerShell wurde erfolgreich gestartet!")
            Catch ex As Exception
                Debug.WriteLine($"[DEBUG-HOTKEY] FEHLER beim Starten der PowerShell: {ex.Message}")
                MessageBox.Show("Fehler beim Starten der PowerShell: " & ex.Message)
            End Try
        End If
        If e.Shift AndAlso e.KeyCode = Keys.F11 Then
            SiticoneLabel_test.Visible = Not SiticoneLabel_test.Visible
            SiticoneToggleSwitch_test.Visible = Not SiticoneToggleSwitch_test.Visible
        End If
    End Sub

    ' Schreibt eine zeitgestempelte Log-Nachricht in die Debug-Log-Datei.
    Public Sub AppLog(message As String)
        Dim logLine As String = $"[{DateTime.Now:HH:mm:ss.fff}] {message}"

        System.Diagnostics.Debug.WriteLine(logLine)

        Try
            SyncLock logLock
                IO.File.AppendAllText(logFilePath, logLine & vbCrLf)
            End SyncLock
        Catch
        End Try
    End Sub

    ' SSH Terminal in WebView2
    Private Async Sub SiticoneButton_connectssh_Click(sender As Object, e As EventArgs) Handles SiticoneButton_connectssh.Click
        SiticoneButton_connectssh.Enabled = False
        _sshClient = New SshClient(SiticoneTextBox_ssh_address.Text, SiticoneTextBox_ssh_user.Text, SiticoneTextBox_ssh_pw.Text)
        Try
            Await Task.Run(Sub() _sshClient.Connect())

            _shellStream = _sshClient.CreateShellStream("xterm-256color", 80, 24, 800, 600, 1024)

            If WebViewTerminal IsNot Nothing AndAlso WebViewTerminal.CoreWebView2 IsNot Nothing Then
                Await WebViewTerminal.CoreWebView2.ExecuteScriptAsync("if (typeof updateTerminalSize === 'function') updateTerminalSize();")
            End If

            _cts = New CancellationTokenSource()
            StartReadingLoop(_cts.Token)

        Catch ex As SshAuthenticationException
            MessageBox.Show("Access denied! Please check your username and password.",
                            "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)

        Catch ex As Net.Sockets.SocketException
            MessageBox.Show("The server is unreachable. Please verify the IP address or hostname.",
                            "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred while connecting: " & ex.Message,
                            "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            SiticoneButton_connectssh.Enabled = True
        End Try
    End Sub

    ' Startet einen Hintergrund-Thread, der SSH-Ausgabetext liest und im WebView2-Terminal anzeigt.
    Private Sub StartReadingLoop(token As CancellationToken)
        Task.Run(Async Function() As Task
                     Dim buffer(4096) As Byte
                     Try
                         While _sshClient IsNot Nothing AndAlso _sshClient.IsConnected AndAlso
                               _shellStream IsNot Nothing AndAlso Not token.IsCancellationRequested
                             If _shellStream.DataAvailable Then
                                 Dim count = _shellStream.Read(buffer, 0, buffer.Length)
                                 If count > 0 Then
                                     Dim text = Encoding.UTF8.GetString(buffer, 0, count)
                                     Dim base64Str = Convert.ToBase64String(buffer, 0, count)

                                     If Not Me.IsDisposed Then
                                         Me.BeginInvoke(Sub()
                                                            If Not Me.IsDisposed AndAlso WebViewTerminal IsNot Nothing AndAlso WebViewTerminal.CoreWebView2 IsNot Nothing Then
                                                                Dim ignore = WebViewTerminal.CoreWebView2.ExecuteScriptAsync($"window.writeFromDotNet('{base64Str}');")
                                                            End If
                                                        End Sub)
                                     End If

                                     SyncLock _bufferLock
                                         _llmBuffer.Append(text)
                                         AppLog($"[DEBUG-StartReadingLoop] Append _llmBuffer {text.Length} Zeichen hinzu...")
                                         If _llmBuffer.Length > 10000 Then
                                             _llmBuffer.Remove(0, _llmBuffer.Length - 10000)
                                         End If
                                     End SyncLock
                                 End If
                             Else
                                 Await Task.Delay(15, token).ConfigureAwait(False)
                             End If
                         End While
                     Catch ex As OperationCanceledException
                     Catch ex As Exception
                     End Try
                 End Function, token)
    End Sub

    ' WebMessage-Handler: verarbeitet Resize- und Input-Nachrichten aus dem WebView2-Terminal.
    Private Sub WebViewTerminal_WebMessageReceived(sender As Object, e As CoreWebView2WebMessageReceivedEventArgs) Handles WebViewTerminal.WebMessageReceived
        Dim msg As String = e.TryGetWebMessageAsString()

        Try
            Dim parsedJson = JsonNode.Parse(msg)
            Dim msgType = parsedJson("type")?.ToString()

            If msgType = "resize" Then
                If _shellStream IsNot Nothing Then
                    Dim cols As UInteger = parsedJson("cols").GetValue(Of UInteger)()
                    Dim rows As UInteger = parsedJson("rows").GetValue(Of UInteger)()

                    _shellStream.ChangeWindowSize(cols, rows, 0, 0)
                End If

            ElseIf msgType = "input" Then
                If _shellStream IsNot Nothing AndAlso _shellStream.CanWrite Then
                    Dim data As String = parsedJson("data")?.ToString()
                    Dim bytes = Encoding.UTF8.GetBytes(data)
                    _shellStream.Write(bytes, 0, bytes.Length)
                    _shellStream.Flush()
                End If
            End If

        Catch ex As Exception
            Debug.WriteLine("JSON Parse Error: " & ex.Message)
        End Try
    End Sub

    ' Schreibt einen LLM-Command in den SSH-Shell-Stream.
    Public Sub ExecuteLlmCommand(llmCommand As String)
        If _shellStream IsNot Nothing AndAlso _shellStream.CanWrite Then
            Dim bytes = Encoding.UTF8.GetBytes(llmCommand & vbLf)
            _shellStream.Write(bytes, 0, bytes.Length)
            _shellStream.Flush()
        End If
    End Sub

    ' Klick-Handler: testet die SSH-Verbindung mit einem Beispiel-Befehl (sudo ls -al).
    Private Async Sub SiticoneButton_test_Click(sender As Object, e As EventArgs) Handles SiticoneButton_test.Click
        SiticoneButton_test.Enabled = False

        Dim ergebnis = Await ExecuteCommandAndWaitAsync("sudo ls -al", Val(SiticoneTextBox_ssh_timeout.Text))

        AppLog("[DEBUG-test_Click] SSH Response: " & ergebnis)

        SiticoneButton_test.Enabled = True
    End Sub

    ' Liefert den aktuellen SSH-Terminal-Buffer und leert ihn anschließend.
    Public Function GetTerminalContextForLlm() As String
        SyncLock _bufferLock
            Dim output = _llmBuffer.ToString()
            _llmBuffer.Clear()
            AppLog($"[DEBUG-GetTerminalContextForLlm] Clear _llmBuffer...")
            Return output
        End SyncLock
    End Function

    ' Führt einen SSH-Befehl aus und wartet bis zur Abschluss-Regex oder Timeout, inkl. Sudo-Passwort-Handling.
    Public Async Function ExecuteCommandAndWaitAsync(command As String, maxWaitTimeSeconds As Integer) As Task(Of String)
        If _shellStream Is Nothing OrElse Not _shellStream.CanWrite Then
            AppLog("[DEBUG-ExecuteCommandAndWaitAsync] Keine aktive SSH-Verbindung (_shellStream ist Nothing oder nicht beschreibbar).")
            Return "[SYSTEM: Keine aktive SSH-Verbindung.]"
        End If

        SyncLock _bufferLock
            _llmBuffer.Clear()
            AppLog("[DEBUG-ExecuteCommandAndWaitAsync] Clear _llmBuffer...")
        End SyncLock

        Dim safeCommand As String = command.Trim()

        Dim botEnvVars As String = "PAGER=cat SYSTEMD_PAGER=cat DEBIAN_FRONTEND=noninteractive "

        If safeCommand.Contains("sudo ") Then
            safeCommand = safeCommand.Replace("sudo ", "sudo " & botEnvVars)
        Else
            safeCommand = botEnvVars & safeCommand
        End If

        ExecuteLlmCommand(safeCommand)
        AppLog("[DEBUG-ExecuteCommandAndWaitAsync] SSH Command: " & safeCommand)

        Dim promptRegex As Regex
        Try
            promptRegex = New Regex(SiticoneTextBox_ssh_regex.Text, RegexOptions.Multiline)
        Catch ex As ArgumentException
            AppLog($"[DEBUG-ExecuteCommandAndWaitAsync] Ungültige SSH-Regex '{SiticoneTextBox_ssh_regex.Text}': {ex.Message}")
            Return $"[SYSTEM: Ungültiger SSH-Regex-Ausdruck: {ex.Message}]"
        End Try
        Dim passwordRequest As String = SiticoneTextBox_ssh_pwrequest.Text
        Dim sudoPassword As String = SiticoneTextBox_ssh_sudopw.Text

        Dim ansiStripRegex As New Regex("\x1B(?:[@-Z\\-_]|\[[0-?]*[ -/]*[@-~])")

        Dim startTime As DateTime = DateTime.Now
        Dim currentOutput As String = ""
        Dim cleanOutput As String = ""
        Dim isFinished As Boolean = False
        Dim passwordSent As Boolean = False

        AppLog("[DEBUG-ExecuteCommandAndWaitAsync] SSH Wait for RegEx or Password Request...")

        While (DateTime.Now - startTime).TotalSeconds < maxWaitTimeSeconds
            Await Task.Delay(200)

            SyncLock _bufferLock
                currentOutput = _llmBuffer.ToString()
            End SyncLock

            cleanOutput = ansiStripRegex.Replace(currentOutput, "")
            cleanOutput = cleanOutput.Replace(vbCr, "").Replace(vbLf, vbCrLf)

            If Not passwordSent AndAlso Not String.IsNullOrEmpty(passwordRequest) AndAlso cleanOutput.Contains(passwordRequest) Then
                AppLog("[DEBUG-ExecuteCommandAndWaitAsync] SSH Sudo password requested. Sending password...")

                Dim pwBytes = Encoding.UTF8.GetBytes(sudoPassword & vbLf)
                _shellStream.Write(pwBytes, 0, pwBytes.Length)
                _shellStream.Flush()

                passwordSent = True
                startTime = DateTime.Now
            End If

            If promptRegex.IsMatch(cleanOutput) Then
                isFinished = True
                Exit While
            End If
        End While

        SyncLock _bufferLock
            _llmBuffer.Clear()
            AppLog($"[DEBUG-ExecuteCommandAndWaitAsync] Clear _llmBuffer...")
        End SyncLock

        If Not isFinished Then
            cleanOutput &= vbCrLf & "[SYSTEM: Timeout reached. Command might still be running or Sudo failed.]"
            AppLog("[DEBUG-ExecuteCommandAndWaitAsync] SSH SYSTEM: Timeout reached.")
        End If

        Dim cmdIndex As Integer = cleanOutput.IndexOf(safeCommand)
        If cmdIndex >= 0 Then
            cleanOutput = cleanOutput.Substring(cmdIndex + safeCommand.Length)
        End If

        cleanOutput = Regex.Replace(cleanOutput, "\]?0;[^\x07]+\x07", "")

        cleanOutput = promptRegex.Replace(cleanOutput, "")

        Dim lines As String() = cleanOutput.Split(vbLf)
        For i As Integer = 0 To lines.Length - 1
            Dim currentLine As String = lines(i)
            If currentLine.EndsWith(vbCr) Then
                currentLine = currentLine.Substring(0, currentLine.Length - 1)
            End If
            If currentLine.Contains(vbCr) Then
                lines(i) = currentLine.Split(vbCr).Last()
            Else
                lines(i) = currentLine
            End If
        Next
        cleanOutput = String.Join(vbLf, lines)

        cleanOutput = Regex.Replace(cleanOutput, "\d+%\s*\[[^\]]+\][ \t]*", "")
        cleanOutput = Regex.Replace(cleanOutput, "\[[^\]]+%\][ \t]*", "")
        cleanOutput = Regex.Replace(cleanOutput, "(?:\d+%\s*)?\[(?:Working|Connecting|Waiting)[^\]]*\][ \t]*", "")
        cleanOutput = Regex.Replace(cleanOutput, "(?:\d+%\s*)?\[[^\]]+\][ \t]{5,}", "")

        cleanOutput = Regex.Replace(cleanOutput, "(?m)^[ \t]+(Hit:|Get:|Ign:|Err:|Unpacking|Setting up|Preparing|Progress:)", "$1")

        cleanOutput = Regex.Replace(cleanOutput, "[ \t]*(Reading package lists|Building dependency tree|Reading state information|Calculating upgrade)[ \.\d%]*", "")

        cleanOutput = Regex.Replace(cleanOutput, "\x1B[78]?", "")

        cleanOutput = Regex.Replace(cleanOutput, "\(?Reading database \.\.\.[ \d%]*\)?", "")
        cleanOutput = Regex.Replace(cleanOutput, ".*files and directories currently installed\.\)", "")

        cleanOutput = Regex.Replace(cleanOutput, "Progress:\s*\[[^\]]*\]\s*", "")

        cleanOutput = cleanOutput.Trim()
        cleanOutput = Regex.Replace(cleanOutput, "\n{3,}", vbLf & vbLf)

        If String.IsNullOrWhiteSpace(cleanOutput) Then
            cleanOutput = "[Keine Textausgabe - Befehl wurde erfolgreich ohne Fehler ausgeführt]"
        End If

        Return cleanOutput.Replace(vbLf, vbCrLf)
    End Function

    ' Klick-Handler: startet/stoppt die Audioaufnahme (Mikrofon) und hängt die Datei an die Anfrage.
    Private Sub SiticoneButton_audio_Click(sender As Object, e As EventArgs) Handles SiticoneButton_audio.Click
        Dim mouseEv As MouseEventArgs = TryCast(e, MouseEventArgs)
        If mouseEv IsNot Nothing AndAlso mouseEv.Button = MouseButtons.Right Then Exit Sub

        If Not isRecordingAudio Then
            If Not CheckMediaCapability("audio") Then Exit Sub
            Try
                audioTempPath = Path.Combine(Path.GetTempPath(), $"Voice_{DateTime.Now:yyyyMMdd_HHmmss}.wav")

                If selectedAudioDeviceIndex >= WaveInEvent.DeviceCount Then
                    AppLog($"[AUDIO] Warnung: Gespeichertes Gerät (Index {selectedAudioDeviceIndex}) nicht mehr verfügbar. Fallback auf Windows-Standard (0).")
                    selectedAudioDeviceIndex = 0
                End If

                waveIn = New WaveInEvent()
                waveIn.DeviceNumber = selectedAudioDeviceIndex
                waveIn.WaveFormat = New WaveFormat(16000, 16, 1)

                waveWriter = New WaveFileWriter(audioTempPath, waveIn.WaveFormat)

                AddHandler waveIn.DataAvailable, Sub(s, waveArgs)
                                                     waveWriter?.Write(waveArgs.Buffer, 0, waveArgs.BytesRecorded)
                                                 End Sub

                AddHandler waveIn.RecordingStopped, Sub(s, waveArgs)
                                                        waveWriter?.Dispose()
                                                        waveWriter = Nothing
                                                        waveIn?.Dispose()
                                                        waveIn = Nothing

                                                        Me.BeginInvoke(Sub()
                                                                           Try
                                                                               If File.Exists(audioTempPath) Then
                                                                                   Dim audioBytes() As Byte = File.ReadAllBytes(audioTempPath)
                                                                                   Dim aContent As New audio_content_def With {
                                                                                       .base64String = Convert.ToBase64String(audioBytes),
                                                                                       .fileName = Path.GetFileName(audioTempPath),
                                                                                       .fileExtension = "wav"
                                                                                   }
                                                                                   audio_contents.Add(aContent)
                                                                                   AppLog("[AUDIO] Datei erfolgreich geladen und Base64 generiert.")
                                                                               End If

                                                                               AddFileChip(audioTempPath, "wav")
                                                                               SiticoneFlowPanel_prompt_filecontent.Visible = True
                                                                               UpdatePromptLayout()
                                                                               SiticoneTextArea_prompt_TextChanged(Nothing, Nothing)

                                                                           Catch ex As Exception
                                                                               MessageBox.Show("Fehler beim Verarbeiten der Audiodatei: " & ex.Message, "Audio Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                                                           End Try
                                                                       End Sub)
                                                    End Sub

                waveIn.StartRecording()
                isRecordingAudio = True

                Dim recordColor As Color = Color.FromArgb(239, 83, 80)
                SiticoneButton_audio.ButtonBackColor = recordColor
                SiticoneButton_audio.HoverBackColor = recordColor

                AppLog($"[AUDIO] Aufnahme gestartet mit Gerät Index: {selectedAudioDeviceIndex}")
            Catch ex As Exception
                MessageBox.Show("Fehler beim Starten der NAudio-Aufnahme: " & ex.Message, "Audio Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            Try
                isRecordingAudio = False

                SiticoneButton_audio.ButtonBackColor = Color.Transparent
                SiticoneButton_audio.HoverBackColor = Color.FromArgb(240, 240, 240)

                waveIn?.StopRecording()

                AppLog("[AUDIO] Stop-Signal gesendet, warte auf Dateifreigabe...")
            Catch ex As Exception
                MessageBox.Show("Fehler beim Stoppen der Audioaufnahme: " & ex.Message, "Audio Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Rechtsklick-Handler: zeigt ein Kontextmenü zur Auswahl des Audioeingabegeräts.
    Private Sub SiticoneAudioButtons_MouseClick(sender As Object, e As MouseEventArgs) Handles SiticoneButton_audio.MouseClick, SiticoneButton_wisper.MouseClick
        If e.Button <> MouseButtons.Right Then Exit Sub
        If isRecordingAudio OrElse isListeningWhisper Then Exit Sub

        Dim targetButton As Control = CType(sender, Control)
        Dim audioMenu As New ContextMenuStrip()

        Try
            Dim deviceCount As Integer = WaveInEvent.DeviceCount

            If deviceCount = 0 Then
                audioMenu.Items.Add("Keine Mikrofone gefunden").Enabled = False
            Else
                For i As Integer = 0 To deviceCount - 1
                    Dim capabilities = WaveInEvent.GetCapabilities(i)
                    Dim itemName As String = capabilities.ProductName

                    Dim menuItem As New ToolStripMenuItem(itemName)
                    menuItem.Tag = i

                    If i = selectedAudioDeviceIndex Then
                        menuItem.Checked = True
                    End If

                    AddHandler menuItem.Click, Sub(menuSender As Object, menuE As EventArgs)
                                                   Dim clickedItem = CType(menuSender, ToolStripMenuItem)
                                                   selectedAudioDeviceIndex = CType(clickedItem.Tag, Integer)

                                                   My.Settings.AudioDevice = selectedAudioDeviceIndex
                                                   My.Settings.Save()

                                                   AppLog($"[AUDIO/WHISPER] Eingabegerät geändert auf: {clickedItem.Text} (Index: {selectedAudioDeviceIndex})")
                                               End Sub

                    audioMenu.Items.Add(menuItem)
                Next
            End If
        Catch ex As Exception
            audioMenu.Items.Add($"Fehler beim Laden: {ex.Message}").Enabled = False
        End Try

        audioMenu.Show(targetButton, e.Location)
    End Sub

    ' Initialisiert das Whisper-Modell (ggml-base.bin) und setzt die zuletzt gespeicherte Sprache.
    Private Sub InitWhisper()
        Try
            Dim modelPath As String = Path.Combine(System.Windows.Forms.Application.StartupPath, "ggml-base.bin")

            If File.Exists(modelPath) Then
                whisperFactory = WhisperFactory.FromPath(modelPath)

                Dim savedLang As String = My.Settings.WhisperLanguage
                If String.IsNullOrEmpty(savedLang) Then savedLang = "de"

                Dim builder = whisperFactory.CreateBuilder()

                If savedLang <> "auto" Then
                    builder.WithLanguage(savedLang)
                End If

                whisperProcessor = builder.Build()
                AppLog($"[WHISPER] Modell erfolgreich geladen (Sprache: {savedLang}).")
            Else
                AppLog("[WHISPER] Warnung: Modelldatei 'ggml-base.bin' nicht gefunden!")
            End If
        Catch ex As Exception
            AppLog($"[WHISPER] Fehler bei Initialisierung: {ex.Message}")
        End Try
    End Sub

    ' Ändert die Whisper-Transkriptionssprache und speichert sie in den Einstellungen.
    Private Sub ChangeWhisperLanguage(ByVal newLangCode As String)
        Try
            My.Settings.WhisperLanguage = newLangCode
            My.Settings.Save()

            If whisperFactory Is Nothing Then
                AppLog("[WHISPER] Warnung: Whisper-Modell ist nicht geladen, Sprachwechsel wird nur gespeichert.")
                Exit Sub
            End If

            whisperProcessor?.Dispose()

            Dim builder = whisperFactory.CreateBuilder()
            If newLangCode <> "auto" Then
                builder.WithLanguage(newLangCode)
            End If

            whisperProcessor = builder.Build()
            AppLog($"[WHISPER] Sprache erfolgreich umgestellt auf: {newLangCode}")
        Catch ex As Exception
            AppLog($"[WHISPER] Fehler beim Sprachwechsel: {ex.Message}")
        End Try
    End Sub

    ' Klick-Handler: startet/stoppt die Whisper Live-Sprachtranskription.
    Private Sub SiticoneButton_wisper_Click(sender As Object, e As EventArgs) Handles SiticoneButton_wisper.Click
        Dim mouseEv As MouseEventArgs = TryCast(e, MouseEventArgs)
        If mouseEv IsNot Nothing AndAlso mouseEv.Button = MouseButtons.Right Then Exit Sub

        If whisperProcessor Is Nothing Then
            MessageBox.Show("Whisper-Modell ist nicht geladen oder initialisiert.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not isListeningWhisper Then
            Try
                isListeningWhisper = True
                isWhisperStreamRunning = True

                Dim waitGreen As Color = Color.FromArgb(46, 204, 113)
                SiticoneButton_wisper.ButtonBackColor = waitGreen
                SiticoneButton_wisper.HoverBackColor = waitGreen

                whisperWaveIn = New WaveInEvent()
                whisperWaveIn.DeviceNumber = selectedAudioDeviceIndex
                whisperWaveIn.WaveFormat = New WaveFormat(16000, 16, 1)

                whisperBufferedStream = New BufferedWaveProvider(whisperWaveIn.WaveFormat)
                whisperBufferedStream.DiscardOnBufferOverflow = True

                AddHandler whisperWaveIn.DataAvailable, Sub(s, waveArgs)
                                                            whisperBufferedStream.AddSamples(waveArgs.Buffer, 0, waveArgs.BytesRecorded)
                                                        End Sub

                whisperWaveIn.StartRecording()
                AppLog("[WHISPER] Live-Zuhören gestartet...")

                Task.Run(AddressOf ProcessWhisperStreamAsync)
                Task.Run(AddressOf ProcessWhisperQueueAsync)

            Catch ex As Exception
                isListeningWhisper = False
                isWhisperStreamRunning = False
                MessageBox.Show("Fehler beim Starten des Transkripts: " & ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error)
                ResetWhisperUI()
            End Try
        Else
            isListeningWhisper = False
            ResetWhisperUI()

            Try
                whisperWaveIn?.StopRecording()

                AppLog("[WHISPER] Live-Zuhören beendet. Verarbeite Restdaten...")

                SiticoneTextArea_prompt.Focus()
                SiticoneTextArea_prompt.SelectionStart = SiticoneTextArea_prompt.TextLength
            Catch ex As Exception
                AppLog($"[WHISPER] Fehler beim Stoppen: {ex.Message}")
            End Try
        End If
    End Sub

    ' Setzt die Whisper-Button-Farbgebung auf den neutralen Standard zurück.
    Private Sub ResetWhisperUI()
        SiticoneButton_wisper.ButtonBackColor = Color.Transparent
        SiticoneButton_wisper.HoverBackColor = Color.FromArgb(240, 240, 240)
    End Sub

    ' Verarbeitet den Live-Audio-Stream: erkennt Sprache/Silence und queueut Sätze zur Transkription.
    Private Async Function ProcessWhisperStreamAsync() As Task
        Dim chunkSize As Integer = 16000 * 2 * 0.2
        Dim chunkBuffer(chunkSize - 1) As Byte
        Dim phraseBuffer As New List(Of Byte)()

        Dim preRollBuffer As New List(Of Byte())()
        Dim maxPreRollChunks As Integer = 2

        Dim isRecordingPhrase As Boolean = False
        Dim silenceDurationMs As Integer = 0
        Dim silenceThreshold As Single = 0.004F
        Dim maxSilenceMs As Integer = 800

        While isListeningWhisper OrElse (whisperBufferedStream IsNot Nothing AndAlso whisperBufferedStream.BufferedBytes > 0)
            Dim hasProcessed As Boolean = False

            While whisperBufferedStream IsNot Nothing AndAlso whisperBufferedStream.BufferedBytes >= If(isListeningWhisper, chunkSize, 1)
                hasProcessed = True
                Dim currentAvailable As Integer = whisperBufferedStream.BufferedBytes
                Dim currentChunkSize As Integer = If(isListeningWhisper, chunkSize, currentAvailable)

                Dim localBuffer(currentChunkSize - 1) As Byte
                Dim bytesRead As Integer = whisperBufferedStream.Read(localBuffer, 0, currentChunkSize)

                If bytesRead >= 2 Then
                    If isListeningWhisper Then
                        Dim floatSamples(bytesRead \ 2 - 1) As Single
                        Dim rmsSum As Double = 0
                        For i As Integer = 0 To floatSamples.Length - 1
                            Dim sample As Short = BitConverter.ToInt16(localBuffer, i * 2)
                            Dim fSample As Single = sample / 32768.0F
                            floatSamples(i) = fSample
                            rmsSum += fSample * fSample
                        Next
                        Dim rms As Double = Math.Sqrt(rmsSum / floatSamples.Length)
                        Dim isSpeech As Boolean = (rms >= silenceThreshold)

                        If Not isRecordingPhrase Then
                            If isSpeech Then
                                isRecordingPhrase = True

                                SetWhisperButtonColor(Color.FromArgb(231, 76, 60))

                                silenceDurationMs = 0
                                phraseBuffer.Clear()

                                For Each preChunk In preRollBuffer
                                    phraseBuffer.AddRange(preChunk)
                                Next
                                preRollBuffer.Clear()

                                Dim actualChunk(bytesRead - 1) As Byte
                                Array.Copy(localBuffer, actualChunk, bytesRead)
                                phraseBuffer.AddRange(actualChunk)
                            Else
                                Dim actualChunk(bytesRead - 1) As Byte
                                Array.Copy(localBuffer, actualChunk, bytesRead)
                                preRollBuffer.Add(actualChunk)
                                If preRollBuffer.Count > maxPreRollChunks Then preRollBuffer.RemoveAt(0)
                            End If
                        Else
                            Dim actualChunk(bytesRead - 1) As Byte
                            Array.Copy(localBuffer, actualChunk, bytesRead)
                            phraseBuffer.AddRange(actualChunk)

                            If Not isSpeech Then silenceDurationMs += 200 Else silenceDurationMs = 0
                            Dim phraseDurationSeconds As Double = phraseBuffer.Count / (16000 * 2)

                            If silenceDurationMs >= maxSilenceMs OrElse phraseDurationSeconds > 12.0 Then
                                Dim bytesToKeep As Integer = phraseBuffer.Count
                                If silenceDurationMs >= maxSilenceMs Then
                                    Dim bytesToTrim As Integer = CInt((silenceDurationMs - 200) * 16000 * 2 / 1000)
                                    bytesToKeep = phraseBuffer.Count - bytesToTrim
                                End If

                                If bytesToKeep > 0 Then
                                    Dim trimmedPhrase(bytesToKeep - 1) As Byte
                                    phraseBuffer.CopyTo(0, trimmedPhrase, 0, bytesToKeep)
                                    whisperJobQueue.Enqueue(trimmedPhrase)
                                End If

                                phraseBuffer.Clear()
                                isRecordingPhrase = False

                                SetWhisperButtonColor(Color.FromArgb(46, 204, 113))

                                silenceDurationMs = 0
                                preRollBuffer.Clear()
                            End If
                        End If
                    Else
                        phraseBuffer.AddRange(localBuffer)
                        If phraseBuffer.Count > 0 Then
                            whisperJobQueue.Enqueue(phraseBuffer.ToArray())
                            phraseBuffer.Clear()
                        End If
                    End If
                End If
            End While

            If Not hasProcessed Then Await Task.Delay(40)
        End While

        If phraseBuffer.Count > 0 Then
            whisperJobQueue.Enqueue(phraseBuffer.ToArray())
            phraseBuffer.Clear()
        End If

        isWhisperStreamRunning = False

        Try
            whisperWaveIn?.Dispose()
            whisperWaveIn = Nothing
            whisperBufferedStream = Nothing
            AppLog("[WHISPER] Ressourcen erfolgreich freigegeben.")
        Catch ex As Exception
        End Try
    End Function

    ' Arbeits-Loop: nimmt Audio-Sätze aus der Warteschlange und transkribiert sie sequenziell.
    Private Async Function ProcessWhisperQueueAsync() As Task
        While isListeningWhisper OrElse isWhisperStreamRunning OrElse Not whisperJobQueue.IsEmpty
            Dim nextAudioChunk() As Byte = Nothing

            If whisperJobQueue.TryDequeue(nextAudioChunk) Then
                Await TranscribeAudioChunkAsync(nextAudioChunk)
            Else
                Await Task.Delay(100)
            End If
        End While
        AppLog("[WHISPER] Warteschlange vollständig abgearbeitet.")
    End Function

    ' Transkribiert ein Audio-Chunk über Whisper und hängt den Text in den Prompt ein.
    Private Async Function TranscribeAudioChunkAsync(ByVal audioBytes() As Byte) As Task
        If audioBytes Is Nothing OrElse audioBytes.Length < 2 Then Return
        Dim whisperSamples(audioBytes.Length \ 2 - 1) As Single

        For i As Integer = 0 To whisperSamples.Length - 1
            Dim sample As Short = BitConverter.ToInt16(audioBytes, i * 2)
            whisperSamples(i) = sample / 32768.0F
        Next

        Try
            Dim asyncEnumerable = whisperProcessor.ProcessAsync(whisperSamples)
            Dim enumerator = asyncEnumerable.GetAsyncEnumerator()
            Dim processingDone As Boolean = False

            While Not processingDone
                Dim hasNext As Boolean = Await enumerator.MoveNextAsync()
                If hasNext Then
                    Dim segment = enumerator.Current
                    Dim textResult As String = segment.Text

                    If Not String.IsNullOrWhiteSpace(textResult) Then
                        AppendTranscribedText(textResult.Trim())
                    End If
                Else
                    processingDone = True
                End If
            End While

            Await enumerator.DisposeAsync()
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"[WHISPER] Fehler bei Segment-Verarbeitung: {ex.Message}")
        End Try
    End Function

    ' Fügt transkribierten Text (bereinigt) ans Ende des Prompt-Felds an.
    Private Sub AppendTranscribedText(ByVal text As String)
        If SiticoneTextArea_prompt.InvokeRequired Then
            Me.BeginInvoke(Sub() AppendTranscribedText(text))
            Exit Sub
        End If

        Dim cleanedText As String = text

        cleanedText = System.Text.RegularExpressions.Regex.Replace(cleanedText, "\[.*?\]", "")
        cleanedText = System.Text.RegularExpressions.Regex.Replace(cleanedText, "\*.*?\*", "")

        cleanedText = cleanedText.Trim()

        If String.IsNullOrWhiteSpace(cleanedText) Then Exit Sub

        If SiticoneTextArea_prompt.TextLength > 0 AndAlso Not SiticoneTextArea_prompt.Text.EndsWith(" ") Then
            SiticoneTextArea_prompt.AppendText(" ")
        End If

        SiticoneTextArea_prompt.AppendText(cleanedText)

        SiticoneTextArea_prompt_TextChanged(Nothing, Nothing)
    End Sub

    ' Setzt die Button-Hintergrundfarbe des Whisper-Buttons (thread-safe).
    Private Sub SetWhisperButtonColor(ByVal targetColor As Color)
        If SiticoneButton_wisper.InvokeRequired Then
            Me.BeginInvoke(Sub() SetWhisperButtonColor(targetColor))
            Exit Sub
        End If

        SiticoneButton_wisper.ButtonBackColor = targetColor
        SiticoneButton_wisper.HoverBackColor = targetColor
    End Sub

    ' Dropdown-Änderung: wechselt die Whisper-Sprache, falls sich die Auswahl geändert hat.
    Private Sub SiticoneDropdown_wisperlang_SelectedIndexChanged(sender As Object, e As EventArgs) Handles SiticoneDropdown_wisperlang.SelectedIndexChanged
        If SiticoneDropdown_wisperlang.SelectedItem IsNot Nothing Then
            Dim selectedItem As String = SiticoneDropdown_wisperlang.SelectedItem.ToString()

            Dim parts() As String = selectedItem.Split(","c)

            If parts.Length = 2 Then
                Dim langCode As String = parts(1).Trim()

                If langCode <> My.Settings.WhisperLanguage Then
                    ChangeWhisperLanguage(langCode)
                End If
            End If
        End If
    End Sub

    ' CheckedChanged-Handler für exklusive Modi (SSH-Bot, Tools, RAG, Decision): stellt sicher dass nur einer aktiv ist.
    Private Sub ExclusiveToggleSwitches_CheckedChanged(sender As Object, e As EventArgs) Handles _
        SiticoneToggleSwitch_sshbot.CheckedChanged,
        SiticoneToggleSwitch_tools.CheckedChanged,
        SiticoneToggleSwitch_ragtools.CheckedChanged,
        SiticoneToggleSwitch_decisiontools.CheckedChanged

        Dim activeSwitch = TryCast(sender, SiticoneToggleSwitch)

        ' Wenn der Schalter ausgeschaltet wurde, müssen die anderen nicht angefasst werden
        If activeSwitch Is Nothing OrElse Not activeSwitch.Checked Then Exit Sub

        ' --- Modell-Capabilities prüfen (nur wenn App fertig geladen und kein Profil-Import läuft) ---
        If isAppReady AndAlso Not isLoadingParameters Then
            Dim modelName As String = If(SiticoneDropdown_model.SelectedItem?.ToString(), "Unknown")
            Dim warningMsg As String = ""

            If activeSwitch Is SiticoneToggleSwitch_tools AndAlso Not SiticoneChip_model_info_Tools.IsSelected Then
                warningMsg = $"The model '{modelName}' does not support tool calling ('tools' flag missing)." & vbCrLf &
                             "Enabling Tools with this model might not work as expected."

            ElseIf activeSwitch Is SiticoneToggleSwitch_ragtools AndAlso Not SiticoneChip_model_info_Tools.IsSelected Then
                warningMsg = $"The model '{modelName}' does not support tool calling ('tools' flag missing)." & vbCrLf &
                             "Since local RAG search relies on tool calls, it might not work with this model."

            ElseIf activeSwitch Is SiticoneToggleSwitch_decisiontools AndAlso Not SiticoneChip_model_info_Decision.IsSelected Then
                warningMsg = $"The model '{modelName}' does not have the 'decision' flag (SystemOne API)." & vbCrLf &
                             "Enabling Decision Tools on standard models will likely result in errors."

            ElseIf activeSwitch Is SiticoneToggleSwitch_sshbot Then
                If Not SiticoneChip_model_info_Completion.IsSelected OrElse
                   SiticoneChip_model_info_Embedding.IsSelected OrElse
                   SiticoneChip_model_info_Rerank.IsSelected OrElse
                   SiticoneChip_model_info_Diffusion.IsSelected Then

                    warningMsg = $"The model '{modelName}' does not appear to be a standard text/chat model ('completion' flag missing, or it is an Embedding, Rerank, or Diffusion model)." & vbCrLf &
                                 "The SSH Bot requires a model capable of generating Bash commands."
                End If
            End If

            ' Wenn eine Warnung vorliegt, User auf Englisch fragen
            If Not String.IsNullOrEmpty(warningMsg) Then
                Dim res = MessageBox.Show(
                    warningMsg & vbCrLf & vbCrLf & "Do you want to enable this feature anyway?",
                    "Model Compatibility Warning",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning)

                If res = DialogResult.No Then
                    activeSwitch.Checked = False
                    Exit Sub
                End If
            End If
        End If

        ' Alle anderen exklusiven Schalter ausschalten
        If activeSwitch IsNot SiticoneToggleSwitch_sshbot Then SiticoneToggleSwitch_sshbot.Checked = False
        If activeSwitch IsNot SiticoneToggleSwitch_tools Then SiticoneToggleSwitch_tools.Checked = False
        If activeSwitch IsNot SiticoneToggleSwitch_ragtools Then SiticoneToggleSwitch_ragtools.Checked = False
        If activeSwitch IsNot SiticoneToggleSwitch_decisiontools Then SiticoneToggleSwitch_decisiontools.Checked = False
    End Sub

    ' Extrahiert die gewählte VRAM-Größe in GB aus dem Dropdown (z. B. "16 GB" -> 16.0).
    Private Function GetSelectedVramGb() As Double
        If SiticoneDropdown_vram.SelectedItem Is Nothing Then Return 16.0 ' Fallback
        Dim selectedStr As String = SiticoneDropdown_vram.SelectedItem.ToString()
        Dim match = System.Text.RegularExpressions.Regex.Match(selectedStr, "(\d+)")
        If match.Success Then
            Dim val As Double
            If Double.TryParse(match.Groups(1).Value, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, val) Then Return val
        End If
        Return 16.0
    End Function

    ' Extrahiert die gewählte VRAM-Größe in GB für GPU 2 (0.0 wenn "0 GB (...)" gewählt ist).
    Private Function GetSelectedVram1Gb() As Double
        If SiticoneDropdown_vram1 Is Nothing OrElse SiticoneDropdown_vram1.SelectedItem Is Nothing Then Return 0.0
        Dim selectedStr As String = SiticoneDropdown_vram1.SelectedItem.ToString()
        Dim match = System.Text.RegularExpressions.Regex.Match(selectedStr, "(\d+)")
        If match.Success Then
            Dim val As Double
            If Double.TryParse(match.Groups(1).Value, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, val) Then Return val
        End If
        Return 0.0
    End Function

    ' Extrahiert die Ziel-Kontextgröße in Tokens aus dem Dropdown (z. B. "8192" -> 8192).
    Private Function GetSelectedCtxTokens() As Integer
        If SiticoneDropdown_calc_ctx.SelectedItem Is Nothing Then Return 8192 ' Fallback
        Dim selectedStr As String = SiticoneDropdown_calc_ctx.SelectedItem.ToString()
        Dim val As Integer
        If Integer.TryParse(selectedStr, val) Then Return val
        Return 8192
    End Function

    ' Liest den gewählten KV-Cache-Typ aus dem Dropdown (q4_0, q8_0, f16; Fallback: f16).
    Private Function GetSelectedKvCacheType() As String
        If SiticoneDropdown_kv_cache_type Is Nothing OrElse SiticoneDropdown_kv_cache_type.SelectedItem Is Nothing Then
            Return "f16"
        End If
        Dim val As String = SiticoneDropdown_kv_cache_type.SelectedItem.ToString().Trim().ToLowerInvariant()
        If val = "q4_0" OrElse val = "q8_0" OrElse val = "f16" Then
            Return val
        End If
        Return "f16"
    End Function

    ' Berechnet die Belegung neu und löst das Neuzeichnen des Panels aus.
    Public Sub UpdateVramCalculationUI()
        If SiticoneDropdown_model Is Nothing OrElse SiticoneDropdown_model.SelectedIndex < 0 OrElse model_info Is Nothing OrElse model_info.Count <= SiticoneDropdown_model.SelectedIndex Then
            currentVramResult = Nothing
            PictureBox_vram_bar.Invalidate()
            Return
        End If

        Try
            ' 1. Kurz-JSON aus /api/tags (für Dateigröße & Parameter-String)
            Dim rawTagsJson As String = model_info(SiticoneDropdown_model.SelectedIndex)
            Dim jObj As JObject = JObject.Parse(rawTagsJson)

            Dim fileSize As Long = jObj.SelectToken("size")?.Value(Of Long)()
            Dim paramSize As String = jObj.SelectToken("details.parameter_size")?.ToString()

            ' 2. Tiefes Metadaten-JSON aus /api/show (falls bereits geladen in Scintilla_model_info_request)
            Dim rawShowJson As String = ""
            If Scintilla_model_info_request IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(Scintilla_model_info_request.Text) Then
                rawShowJson = Scintilla_model_info_request.Text
            End If

            ' Falls /api/show vorhanden ist, dieses für die Architektur-Metadaten nutzen, sonst /api/tags
            Dim metadataJson As String = If(Not String.IsNullOrWhiteSpace(rawShowJson), rawShowJson, rawTagsJson)

            ' 3. Werte aus den Dropdowns abrufen
            Dim userVramGB As Double = GetSelectedVramGb()
            Dim targetCtx As Integer = GetSelectedCtxTokens()
            Dim baseOverheadGB As Double = GetSelectedBaseOverheadGb()
            Dim userVram1GB As Double = GetSelectedVram1Gb()
            Dim baseOverhead1GB As Double = GetSelectedBaseOverhead1Gb()
            Dim kvCacheType As String = GetSelectedKvCacheType()

            AppLog($"[VRAM-CALC-TRACE] Werte ermittelt -> FileSize: {fileSize} Bytes, Param: {paramSize}, GPU1: {userVramGB}GB (Base {baseOverheadGB}GB), GPU2: {userVram1GB}GB (Base {baseOverhead1GB}GB), Ctx: {targetCtx}, KV-Type: {kvCacheType}, ShowJsonLoaded: {Not String.IsNullOrWhiteSpace(rawShowJson)}")

            ' 4. Berechnen
            currentVramResult = VramCalculator.CalculateVram(fileSize, paramSize, metadataJson, targetCtx, userVramGB, baseOverheadGB, AddressOf AppLog, userVram1GB, baseOverhead1GB, kvCacheType)

            ' 5. Neu zeichnen
            PictureBox_vram_bar.Invalidate()

        Catch ex As Exception
            AppLog("[VRAM-CALC] Fehler bei der Berechnungs-Vorbereitung: " & ex.Message)
        End Try
    End Sub

    ' Zeichnet einen einzelnen VRAM-Balken (Segmente + Text-Overlay + Rahmen) in das übergebene Rechteck.
    Private Sub DrawVramBar(g As System.Drawing.Graphics,
                            barRect As Rectangle,
                            labelPrefix As String,
                            totalVram As Double,
                            baseOverheadGB As Double,
                            modelWeightsGB As Double,
                            kvCacheGB As Double,
                            freeVramGB As Double,
                            overlapRamGB As Double,
                            fontSize As Single)

        Dim totalPx As Integer = barRect.Width
        Dim modelBaseGB As Double = modelWeightsGB + baseOverheadGB
        Dim totalUsedGB As Double = modelBaseGB + kvCacheGB

        ' Farbpalette
        Dim colorBase As Color = Color.FromArgb(241, 196, 15)           ' Gelb (Base-System-Overhead)
        Dim colorModel As Color = Color.FromArgb(0, 122, 204)           ' Blau (Modell-Gewichte)
        Dim colorKvNormal As Color = Color.FromArgb(46, 204, 113)       ' Grün (CTX ok)
        Dim colorWarningRed As Color = Color.FromArgb(231, 76, 60)      ' Rot (CTX-Überlauf)
        Dim colorModelOverflow As Color = Color.FromArgb(192, 57, 43)   ' Dunkelrot (Modell zu groß)
        Dim colorFreeSpace As Color = Color.FromArgb(50, 50, 52)        ' Dunkelgrau (Freier VRAM)

        If totalVram <= 0 OrElse modelBaseGB > totalVram Then
            Using b As New SolidBrush(colorModelOverflow)
                g.FillRectangle(b, barRect)
            End Using

        ElseIf totalUsedGB > totalVram Then
            Dim basePct As Double = Math.Min(1.0, baseOverheadGB / totalVram)
            Dim baseWidth As Integer = CInt(totalPx * basePct)

            Dim modelPct As Double = Math.Min(1.0 - basePct, modelWeightsGB / totalVram)
            Dim modelWidth As Integer = CInt(totalPx * modelPct)

            If baseWidth > 0 Then
                Using b As New SolidBrush(colorBase)
                    g.FillRectangle(b, barRect.X, barRect.Y, baseWidth, barRect.Height)
                End Using
            End If

            If modelWidth > 0 Then
                Using b As New SolidBrush(colorModel)
                    g.FillRectangle(b, barRect.X + baseWidth, barRect.Y, modelWidth, barRect.Height)
                End Using
            End If

            Dim kvWidth As Integer = totalPx - baseWidth - modelWidth
            If kvWidth > 0 Then
                Using b As New SolidBrush(colorWarningRed)
                    g.FillRectangle(b, barRect.X + baseWidth + modelWidth, barRect.Y, kvWidth, barRect.Height)
                End Using
            End If

        Else
            Dim basePct As Double = baseOverheadGB / totalVram
            Dim modelPct As Double = modelWeightsGB / totalVram
            Dim ctxPct As Double = kvCacheGB / totalVram

            Dim baseWidth As Integer = CInt(totalPx * basePct)
            Dim modelWidth As Integer = CInt(totalPx * modelPct)
            Dim ctxWidth As Integer = CInt(totalPx * ctxPct)
            Dim freeWidth As Integer = totalPx - baseWidth - modelWidth - ctxWidth
            If freeWidth < 0 Then freeWidth = 0

            If baseWidth > 0 Then
                Using b As New SolidBrush(colorBase)
                    g.FillRectangle(b, barRect.X, barRect.Y, baseWidth, barRect.Height)
                End Using
            End If

            If modelWidth > 0 Then
                Using b As New SolidBrush(colorModel)
                    g.FillRectangle(b, barRect.X + baseWidth, barRect.Y, modelWidth, barRect.Height)
                End Using
            End If

            If ctxWidth > 0 Then
                Using b As New SolidBrush(colorKvNormal)
                    g.FillRectangle(b, barRect.X + baseWidth + modelWidth, barRect.Y, ctxWidth, barRect.Height)
                End Using
            End If

            If freeWidth > 0 Then
                Using b As New SolidBrush(colorFreeSpace)
                    g.FillRectangle(b, barRect.X + baseWidth + modelWidth + ctxWidth, barRect.Y, freeWidth, barRect.Height)
                End Using
            End If
        End If

        ' --- TEXT-OVERLAY ---
        Dim statusText As String
        If modelWeightsGB <= 0 AndAlso kvCacheGB <= 0 Then
            statusText = $"{labelPrefix}Idle | Base: {baseOverheadGB:F1} GB | Free VRAM: {freeVramGB:F1} GB / {totalVram:F0} GB"
        ElseIf modelBaseGB > totalVram Then
            statusText = $"{labelPrefix}⚠️ Modell zu groß! Base: {baseOverheadGB:F1} GB | Model: {modelWeightsGB:F1} GB | System RAM Offload: +{overlapRamGB:F1} GB"
        ElseIf overlapRamGB > 0 Then
            statusText = $"{labelPrefix}Base: {baseOverheadGB:F1} GB | Model: {modelWeightsGB:F1} GB | KV Cache: {kvCacheGB:F1} GB | ⚠️ System RAM Offload: +{overlapRamGB:F1} GB"
        Else
            statusText = $"{labelPrefix}Base: {baseOverheadGB:F1} GB | Model: {modelWeightsGB:F1} GB | KV Cache: {kvCacheGB:F1} GB | Free VRAM: {freeVramGB:F1} GB / {totalVram:F0} GB"
        End If

        Using font As New Font("Segoe UI", fontSize, FontStyle.Bold)
            Using sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                Using shadowBrush As New SolidBrush(Color.FromArgb(200, 0, 0, 0))
                    g.DrawString(statusText, font, shadowBrush, New Rectangle(barRect.X + 1, barRect.Y + 1, barRect.Width, barRect.Height), sf)
                End Using
                Using textBrush As New SolidBrush(Color.White)
                    g.DrawString(statusText, font, textBrush, barRect, sf)
                End Using
            End Using
        End Using

        Using p As New Pen(Color.FromArgb(70, 70, 75), 1)
            g.DrawRectangle(p, barRect.X, barRect.Y, barRect.Width - 1, barRect.Height - 1)
        End Using
    End Sub

    ' Zeichnet die VRAM-Verteilung grafisch mit Beschriftung im PictureBox_vram_bar (1 oder 2 GPUs).
    Private Sub PictureBox_vram_bar_Paint(sender As Object, e As PaintEventArgs) Handles PictureBox_vram_bar.Paint
        Dim g As System.Drawing.Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim rect As Rectangle = PictureBox_vram_bar.ClientRectangle
        g.Clear(Color.FromArgb(28, 28, 30))

        If currentVramResult Is Nothing OrElse currentVramResult.TotalVramGB <= 0 Then
            Using sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                Using font As New Font("Segoe UI", 9, FontStyle.Italic)
                    Using brush As New SolidBrush(Color.Gray)
                        g.DrawString("Keine Modell- oder VRAM-Daten verfügbar", font, brush, rect, sf)
                    End Using
                End Using
            End Using
            Return
        End If

        If currentVramResult.HasSecondGpu AndAlso currentVramResult.Gpu1 IsNot Nothing AndAlso currentVramResult.Gpu2 IsNot Nothing Then
            Dim barGap As Integer = 3
            Dim barHeight As Integer = Math.Max(16, (rect.Height - barGap) \ 2)
            Dim rectGpu1 As New Rectangle(0, 0, rect.Width, barHeight)
            Dim rectGpu2 As New Rectangle(0, barHeight + barGap, rect.Width, Math.Max(16, rect.Height - barHeight - barGap))

            Dim g1 = currentVramResult.Gpu1
            Dim g2 = currentVramResult.Gpu2

            DrawVramBar(g, rectGpu1, "GPU 1: ", g1.TotalVramGB, g1.BaseOverheadGB, g1.ModelWeightsGB, g1.KvCacheGB, g1.FreeVramGB, g1.OverlapRamGB, 8.5F)
            DrawVramBar(g, rectGpu2, "GPU 2: ", g2.TotalVramGB, g2.BaseOverheadGB, g2.ModelWeightsGB, g2.KvCacheGB, g2.FreeVramGB, g2.OverlapRamGB, 8.5F)
        Else
            DrawVramBar(g, rect, "", currentVramResult.TotalVramGB, currentVramResult.BaseOverheadGB, currentVramResult.ModelWeightsGB, currentVramResult.KvCacheGB, currentVramResult.FreeVramGB, currentVramResult.OverlapRamGB, 9.0F)
        End If
    End Sub

    ' Liest den in dgv_option hinterlegten 'num_ctx'-Wert aus und synchronisiert ihn mit dem Dropdown.
    Public Sub SyncCalcCtxDropdownFromDgv()
        If dgv_option Is Nothing OrElse dgv_option.Rows.Count = 0 Then Return

        Dim found As Boolean = False

        For Each row As DataGridViewRow In dgv_option.Rows
            If Not row.IsNewRow AndAlso row.Cells("OptionName").Value IsNot Nothing Then
                Dim paramName As String = row.Cells("OptionName").Value.ToString().Trim()

                If String.Equals(paramName, "num_ctx", StringComparison.OrdinalIgnoreCase) Then
                    found = True

                    ' 1. Use-Status für den ToggleSwitch setzen
                    Dim isUsed As Boolean = False
                    If row.Cells("Use").Value IsNot Nothing Then
                        Boolean.TryParse(row.Cells("Use").Value.ToString(), isUsed)
                    End If
                    SiticoneToggleSwitch_use_num_ctx.Checked = isUsed

                    ' 2. Wert für das Dropdown setzen
                    If row.Cells("Value").Value IsNot Nothing Then
                        Dim ctxValueStr As String = row.Cells("Value").Value.ToString().Trim()
                        If SiticoneDropdown_calc_ctx.Items.Contains(ctxValueStr) Then
                            SiticoneDropdown_calc_ctx.SelectedItem = ctxValueStr
                        End If
                    End If
                    Exit For
                End If
            End If
        Next

        If Not found Then
            SiticoneToggleSwitch_use_num_ctx.Checked = False
        End If
    End Sub

    ' Liest den gewählten Base-System-Overhead als Double aus dem Dropdown SiticoneDropdown_vram_base aus.
    Private Function GetSelectedBaseOverheadGb() As Double
        Return ParseBaseOverheadDropdown(SiticoneDropdown_vram_base, 1.6)
    End Function

    ' Liest den gewählten Base-System-Overhead für GPU 2 aus dem Dropdown SiticoneDropdown_vram_base1 aus.
    Private Function GetSelectedBaseOverhead1Gb() As Double
        Return ParseBaseOverheadDropdown(SiticoneDropdown_vram_base1, 0.5)
    End Function

    Private Function ParseBaseOverheadDropdown(dd As SiticoneDropdown, fallbackGb As Double) As Double
        If dd Is Nothing OrElse dd.SelectedItem Is Nothing Then
            Return fallbackGb
        End If

        Dim selectedStr As String = dd.SelectedItem.ToString()
        Dim match As System.Text.RegularExpressions.Match = System.Text.RegularExpressions.Regex.Match(selectedStr, "([\d\.]+)\s*GB", System.Text.RegularExpressions.RegexOptions.IgnoreCase)

        If match.Success Then
            Dim val As Double
            If Double.TryParse(match.Groups(1).Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, val) Then
                Return val
            End If
        End If

        Return fallbackGb
    End Function

    ' Dropdown-Änderung: speichert die gewählte VRAM-Größe (GPU 1) und triggert die VRAM-Berechnung.
    Private Sub SiticoneDropdown_vram_SelectedIndexChanged(sender As Object, e As EventArgs) Handles SiticoneDropdown_vram.SelectedIndexChanged
        If isAppReady AndAlso SiticoneDropdown_vram.SelectedItem IsNot Nothing Then
            My.Settings.UserVRAM = SiticoneDropdown_vram.SelectedItem.ToString()
            My.Settings.Save()
        End If
        UpdateVramCalculationUI()
    End Sub

    ' Dropdown-Änderung: speichert den Base-System-Overhead (GPU 1) und triggert die VRAM-Berechnung.
    Private Sub SiticoneDropdown_vram_base_SelectedIndexChanged(sender As Object, e As EventArgs) Handles SiticoneDropdown_vram_base.SelectedIndexChanged
        If isAppReady AndAlso SiticoneDropdown_vram_base.SelectedItem IsNot Nothing Then
            Try
                My.Settings.BaseSystemOverheadGB = SiticoneDropdown_vram_base.SelectedItem.ToString()
                My.Settings.Save()
            Catch ex As Exception
                AppLog("[SETTINGS] Fehler beim Speichern von BaseSystemOverheadGB: " & ex.Message)
            End Try
        End If

        UpdateVramCalculationUI()
    End Sub

    ' Dropdown-Änderung: speichert die gewählte VRAM-Größe (GPU 2) und triggert die VRAM-Berechnung.
    Private Sub SiticoneDropdown_vram1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles SiticoneDropdown_vram1.SelectedIndexChanged
        If isAppReady AndAlso SiticoneDropdown_vram1.SelectedItem IsNot Nothing Then
            My.Settings.UserVRAM1 = SiticoneDropdown_vram1.SelectedItem.ToString()
            My.Settings.Save()
        End If
        UpdateVramCalculationUI()
    End Sub

    ' Dropdown-Änderung: speichert den Base-System-Overhead (GPU 2) und triggert die VRAM-Berechnung.
    Private Sub SiticoneDropdown_vram_base1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles SiticoneDropdown_vram_base1.SelectedIndexChanged
        If isAppReady AndAlso SiticoneDropdown_vram_base1.SelectedItem IsNot Nothing Then
            Try
                My.Settings.BaseSystemOverheadGB1 = SiticoneDropdown_vram_base1.SelectedItem.ToString()
                My.Settings.Save()
            Catch ex As Exception
                AppLog("[SETTINGS] Fehler beim Speichern von BaseSystemOverheadGB1: " & ex.Message)
            End Try
        End If

        UpdateVramCalculationUI()
    End Sub

    ' Dropdown-Änderung: speichert den gewählten KV-Cache-Typ und triggert die VRAM-Berechnung.
    Private Sub SiticoneDropdown_kv_cache_type_SelectedIndexChanged(sender As Object, e As EventArgs) Handles SiticoneDropdown_kv_cache_type.SelectedIndexChanged
        If isAppReady AndAlso SiticoneDropdown_kv_cache_type.SelectedItem IsNot Nothing Then
            Try
                My.Settings.kv_cache_type = SiticoneDropdown_kv_cache_type.SelectedItem.ToString()
                My.Settings.Save()
            Catch ex As Exception
                AppLog("[SETTINGS] Fehler beim Speichern von kv_cache_type: " & ex.Message)
            End Try
        End If

        UpdateVramCalculationUI()
    End Sub

    ' Dropdown-Änderung: aktualisiert den num_ctx-Wert in dgv_option und triggert die VRAM-Berechnung.
    Private Sub SiticoneDropdown_calc_ctx_SelectedIndexChanged(sender As Object, e As EventArgs) Handles SiticoneDropdown_calc_ctx.SelectedIndexChanged
        If isAppReady AndAlso Not isLoadingParameters AndAlso SiticoneToggleSwitch_use_num_ctx.Checked Then
            Dim selectedCtx As String = SiticoneDropdown_calc_ctx.SelectedItem?.ToString().Trim()

            If Not String.IsNullOrEmpty(selectedCtx) Then
                For Each row As DataGridViewRow In dgv_option.Rows
                    If Not row.IsNewRow AndAlso row.Cells("OptionName").Value IsNot Nothing Then
                        If String.Equals(row.Cells("OptionName").Value.ToString().Trim(), "num_ctx", StringComparison.OrdinalIgnoreCase) Then
                            row.Cells("Value").Value = selectedCtx
                            SaveDgvOptionsToSettings()
                            Exit For
                        End If
                    End If
                Next
            End If
        End If

        UpdateVramCalculationUI()
    End Sub

    ' ToggleSwitch-Handler: aktiviert/deaktiviert die num_ctx-Zeile in dgv_option und speichert die Einstellungen.
    Private Sub SiticoneToggleSwitch_use_num_ctx_CheckedChanged(sender As Object, e As EventArgs) Handles SiticoneToggleSwitch_use_num_ctx.CheckedChanged
        If Not isAppReady OrElse isLoadingParameters Then Exit Sub

        Dim isChecked As Boolean = SiticoneToggleSwitch_use_num_ctx.Checked
        Dim selectedCtx As String = If(SiticoneDropdown_calc_ctx.SelectedItem IsNot Nothing, SiticoneDropdown_calc_ctx.SelectedItem.ToString().Trim(), "8192")
        Dim found As Boolean = False

        For Each row As DataGridViewRow In dgv_option.Rows
            If Not row.IsNewRow AndAlso row.Cells("OptionName").Value IsNot Nothing Then
                Dim paramName As String = row.Cells("OptionName").Value.ToString().Trim()

                If String.Equals(paramName, "num_ctx", StringComparison.OrdinalIgnoreCase) Then
                    found = True
                    row.Cells("Use").Value = isChecked
                    If isChecked Then
                        row.Cells("ValueType").Value = "int"
                        row.Cells("Value").Value = selectedCtx
                    End If
                    Exit For
                End If
            End If
        Next

        ' Falls die Zeile noch gar nicht existiert und eingeschaltet wird, neu anlegen
        If Not found AndAlso isChecked Then
            dgv_option.Rows.Add("num_ctx", True, "int", selectedCtx)
        End If

        SaveDgvOptionsToSettings()
        UpdateVramCalculationUI()
    End Sub

    ' Schreibt die aktuellen Zeilen von dgv_option in My.Settings.option_list.
    Private Sub SaveDgvOptionsToSettings()
        Dim newOptionList As New Specialized.StringCollection()
        For Each row As DataGridViewRow In dgv_option.Rows
            If Not row.IsNewRow Then
                Try
                    Dim optionName = If(row.Cells("OptionName").Value?.ToString(), String.Empty)
                    Dim use = If(row.Cells("Use").Value IsNot Nothing, CType(row.Cells("Use").Value, Boolean), False)
                    Dim valueType = If(row.Cells("ValueType").Value?.ToString(), String.Empty)
                    Dim value = If(row.Cells("Value").Value?.ToString(), String.Empty)
                    Dim optionString = $"{optionName}<|>{use}<|>{valueType}<|>{value}"
                    newOptionList.Add(optionString)
                Catch ex As Exception
                End Try
            End If
        Next

        My.Settings.option_list = newOptionList
        My.Settings.Save()
    End Sub

    ' Liest das "capabilities"-Array aus dem JSON und setzt die Modell-Chips entsprechend.
    Private Function TryApplyCapabilitiesFromJson(jsonObj As JObject) As Boolean
        If jsonObj Is Nothing OrElse jsonObj("capabilities") Is Nothing OrElse jsonObj("capabilities").Type <> JTokenType.Array Then
            Return False
        End If

        Dim caps As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each cap In CType(jsonObj("capabilities"), JArray)
            caps.Add(cap.ToString().Trim())
        Next

        ' Capabilities auf UI-Chips übertragen
        SiticoneChip_model_info_Completion.IsSelected = caps.Contains("completion")
        SiticoneChip_model_info_Vision.IsSelected = caps.Contains("vision")
        SiticoneChip_model_info_Diffusion.IsSelected = caps.Contains("diffusion") OrElse caps.Contains("image")
        SiticoneChip_model_info_Audio.IsSelected = caps.Contains("audio")
        SiticoneChip_model_info_Speech.IsSelected = caps.Contains("speech")    ' <-- NEU
        SiticoneChip_model_info_Tools.IsSelected = caps.Contains("tools")
        SiticoneChip_model_info_Thinking.IsSelected = caps.Contains("thinking")
        SiticoneChip_model_info_Embedding.IsSelected = caps.Contains("embedding")
        SiticoneChip_model_info_Rerank.IsSelected = caps.Contains("rerank")
        SiticoneChip_model_info_Decision.IsSelected = caps.Contains("decision")
        SiticoneChip_model_info_insert.IsSelected = caps.Contains("insert")

        Return True
    End Function

    ' Liest die context_length aus dem JSON und aktualisiert den Context-Chip.
    Private Function TryApplyContextLengthFromJson(jsonObj As JObject) As Boolean
        If jsonObj Is Nothing Then Return False

        ' Falls "model_info" als Unterobjekt existiert (wie bei /api/show), darin suchen, sonst im Hauptobjekt
        Dim modelInfoObj As JObject = TryCast(jsonObj("model_info"), JObject)
        If modelInfoObj Is Nothing Then modelInfoObj = jsonObj

        For Each prop As JProperty In modelInfoObj.Properties()
            Dim propNameLower As String = prop.Name.ToLower()

            ' Vision/Audio-Submodule ignorieren, wir wollen das Haupt-LLM
            If propNameLower.Contains(".vision.") OrElse propNameLower.Contains(".audio.") OrElse propNameLower.Contains(".indexer.") OrElse propNameLower.Contains("projector") Then
                Continue For
            End If

            If propNameLower.EndsWith(".context_length") OrElse propNameLower = "context_length" Then
                Dim ctxTokens As Long = 0
                If Long.TryParse(prop.Value.ToString(), ctxTokens) AndAlso ctxTokens > 0 Then
                    ' Umrechnung in "k" (z.B. 131072 -> 128k, 8192 -> 8k)
                    Dim ctxK As Integer = CInt(Math.Round(ctxTokens / 1024.0))
                    If ctxK <= 0 Then ctxK = 1

                    SiticoneChip_model_info_Context.IsSelected = True
                    SiticoneChip_model_info_Context.Text = "context: " & ctxK.ToString() & "k"
                    SiticoneChip_model_info_Context.Refresh()
                    Return True
                End If
            End If
        Next

        Return False
    End Function

    ' Aktualisiert die verfügbaren Thinking-Parameter in SiticoneDropdown_thinking_use anhand von /api/show.
    Private Sub UpdateThinkingDropdownFromShowJson(showJsonObj As JObject)
        If SiticoneDropdown_thinking_use Is Nothing Then Exit Sub

        Dim currentThink As String = If(SiticoneDropdown_thinking_use.SelectedItem IsNot Nothing, SiticoneDropdown_thinking_use.SelectedItem.ToString().Trim(), "")
        SiticoneDropdown_thinking_use.Items.Clear()

        Dim thinkingValuesToken As JToken = showJsonObj?.SelectToken("thinking.values")
        Dim thinkingDefaultToken As JToken = showJsonObj?.SelectToken("thinking.default")
        Dim defaultThink As String = FormatThinkingTokenValue(thinkingDefaultToken)

        If thinkingValuesToken IsNot Nothing AndAlso thinkingValuesToken.Type = JTokenType.Array AndAlso thinkingValuesToken.HasValues Then
            For Each v As JToken In thinkingValuesToken
                Dim valStr As String = FormatThinkingTokenValue(v)
                If Not String.IsNullOrEmpty(valStr) AndAlso Not SiticoneDropdown_thinking_use.Items.Contains(valStr) Then
                    SiticoneDropdown_thinking_use.Items.Add(valStr)
                End If
            Next

            If SiticoneDropdown_thinking_use.Items.Count > 0 Then
                SelectThinkingDropdownValue(currentThink, defaultThink)
                SiticoneDropdown_thinking_use.Enabled = True
                Exit Sub
            End If
        End If

        ' Fallback, falls /api/show kein "thinking.values"-Array liefert
        If SiticoneChip_model_info_Thinking.IsSelected Then
            ' Modell unterstützt Thinking laut Capabilities, liefert aber keine explizite Werte-Liste
            SiticoneDropdown_thinking_use.Items.AddRange(New String() {"false", "true", "low", "medium", "high"})
            SelectThinkingDropdownValue(currentThink, defaultThink)
            SiticoneDropdown_thinking_use.Enabled = True
        Else
            ' Modell unterstützt kein Thinking
            SiticoneDropdown_thinking_use.Items.Add("false")
            SiticoneDropdown_thinking_use.SelectedIndex = 0
            SiticoneDropdown_thinking_use.Enabled = False
        End If
    End Sub

    ' Formatiert einen JSON-Wert aus thinking.values / thinking.default (Booleans kleingeschrieben).
    Private Function FormatThinkingTokenValue(token As JToken) As String
        If token Is Nothing OrElse token.Type = JTokenType.Null Then Return ""
        If token.Type = JTokenType.Boolean Then
            Return token.ToObject(Of Boolean)().ToString().ToLowerInvariant()
        End If
        Return token.ToString().Trim()
    End Function

    ' Wählt im Thinking-Dropdown bevorzugt den bisherigen Wert, sonst Default, sonst "false" bzw. erstes Element.
    Private Sub SelectThinkingDropdownValue(preferredValue As String, Optional fallbackDefault As String = "")
        If SiticoneDropdown_thinking_use Is Nothing OrElse SiticoneDropdown_thinking_use.Items.Count = 0 Then Exit Sub

        If Not String.IsNullOrEmpty(preferredValue) Then
            For Each item In SiticoneDropdown_thinking_use.Items
                If String.Equals(item.ToString(), preferredValue, StringComparison.OrdinalIgnoreCase) Then
                    SiticoneDropdown_thinking_use.SelectedItem = item
                    Exit Sub
                End If
            Next
        End If

        If Not String.IsNullOrEmpty(fallbackDefault) Then
            For Each item In SiticoneDropdown_thinking_use.Items
                If String.Equals(item.ToString(), fallbackDefault, StringComparison.OrdinalIgnoreCase) Then
                    SiticoneDropdown_thinking_use.SelectedItem = item
                    Exit Sub
                End If
            Next
        End If

        If SiticoneDropdown_thinking_use.Items.Contains("false") Then
            SiticoneDropdown_thinking_use.SelectedItem = "false"
        Else
            SiticoneDropdown_thinking_use.SelectedIndex = 0
        End If
    End Sub

    ' Klick-Handler: öffnet das Ollama-Prozess-Fenster (FrmOllamaPs).
    Private Sub SiticoneButton_show_ollama_ps_Click(sender As Object, e As EventArgs) Handles SiticoneButton_show_ollama_ps.Click
        Dim psForm As New FrmOllamaPs(GetBaseApiUrl(), SiticoneTextBox_apikey.Text.Trim())
        psForm.Show(Me) ' Öffnet das Fenster nicht-mortal (blockiert Hauptform nicht)
    End Sub

    ' Klick-Handler: öffnet den Ollama-Server-Manager (FrmServerManager).
    Private Async Sub SiticoneButton_manage_servers_Click(sender As Object, e As EventArgs) Handles SiticoneButton_manage_servers.Click
        Using serverForm As New FrmServerManager(SiticoneTextBox_host.Text.Trim(), SiticoneTextBox_apikey.Text.Trim())
            If serverForm.ShowDialog(Me) = DialogResult.OK AndAlso serverForm.ApplyRequested Then
                Dim oldHost As String = SiticoneTextBox_host.Text.Trim()
                Dim oldApiKey As String = SiticoneTextBox_apikey.Text.Trim()

                SiticoneTextBox_host.Text = serverForm.SelectedHost
                SiticoneTextBox_apikey.Text = serverForm.SelectedApiKey
                My.Settings.ollama_host = serverForm.SelectedHost
                My.Settings.ollama_api_key = serverForm.SelectedApiKey
                My.Settings.Save()

                ' Falls sich Host oder API-Key geändert haben, Modelle und Version neu abrufen
                If oldHost <> serverForm.SelectedHost OrElse oldApiKey <> serverForm.SelectedApiKey Then
                    Await LoadModelsAsync()
                    Await GetOllamaVersionAsync()
                End If
            End If
        End Using
    End Sub

    ' ToggleSwitch-Handler: warnt, falls das gewählte Modell die "thinking"-Fähigkeit nicht unterstützt.
    Private Sub SiticoneToggleSwitch_thinking_use_CheckedChanged(sender As Object, e As EventArgs) Handles SiticoneToggleSwitch_thinking_use.CheckedChanged
        If Not isAppReady OrElse isLoadingParameters Then Exit Sub

        If SiticoneToggleSwitch_thinking_use.Checked Then
            If Not SiticoneChip_model_info_Thinking.IsSelected Then
                Dim res = MessageBox.Show(
                    $"The selected model '{SiticoneDropdown_model.SelectedItem}' does not support the 'thinking' capability according to its metadata." & vbCrLf & vbCrLf &
                    "Enabling 'Use Thinking' with this model may cause an API error or have no effect." & vbCrLf & vbCrLf &
                    "Do you want to keep it enabled anyway?",
                    "Unsupported Capability: Thinking",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning)

                If res = DialogResult.No Then
                    SiticoneToggleSwitch_thinking_use.Checked = False
                End If
            End If
        End If
    End Sub

    ' ToggleSwitch-Handler: warnt, falls das gewählte Modell die "speech"-Fähigkeit nicht unterstützt.
    Private Sub SiticoneToggleSwitch_speech_api_use_CheckedChanged(sender As Object, e As EventArgs) Handles SiticoneToggleSwitch_speech_api_use.CheckedChanged
        If Not isAppReady OrElse isLoadingParameters Then Exit Sub

        If SiticoneToggleSwitch_speech_api_use.Checked Then
            If Not SiticoneChip_model_info_Speech.IsSelected Then
                Dim modelName As String = If(SiticoneDropdown_model.SelectedItem?.ToString(), "Unknown")
                Dim res = MessageBox.Show(
                    $"The selected model '{modelName}' does not report the 'speech' capability (/v1/audio/speech)." & vbCrLf & vbCrLf &
                    "Enabling the Speech API with this model might not work as expected or may cause an error." & vbCrLf & vbCrLf &
                    "Do you want to enable this feature anyway?",
                    "Model Compatibility Warning",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning)

                If res = DialogResult.No Then
                    SiticoneToggleSwitch_speech_api_use.Checked = False
                End If
            End If
        End If
    End Sub

    ' Prüft alle aktiven Feature-Schalter gegen die Modell-Capabilities und deaktiviert ggf. inkompatible.
    Private Sub CheckActiveSwitchesAgainstModelCapabilities()
        If Not isAppReady OrElse APP_Start Then Exit Sub

        Dim modelName As String = If(SiticoneDropdown_model.SelectedItem?.ToString(), "Unknown")
        Dim unsupportedList As New List(Of String)()

        ' 1. Reine Embedding- oder Rerank-Modelle abfangen
        If SiticoneChip_model_info_Embedding.IsSelected OrElse SiticoneChip_model_info_Rerank.IsSelected Then
            MessageBox.Show(
                $"Note: '{modelName}' is a dedicated Embedding or Rerank model and does not support standard text generation ('completion').",
                "Specialized Model Selected",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)
        End If

        ' 2. Aktive Schalter gegen die neuen Modell-Flags prüfen
        If SiticoneToggleSwitch_thinking_use.Checked AndAlso Not SiticoneChip_model_info_Thinking.IsSelected Then
            unsupportedList.Add("• Use Thinking ('thinking' flag missing)")
        End If

        If SiticoneToggleSwitch_tools.Checked AndAlso Not SiticoneChip_model_info_Tools.IsSelected Then
            unsupportedList.Add("• Use Tools ('tools' flag missing)")
        End If

        If SiticoneToggleSwitch_ragtools.Checked AndAlso Not SiticoneChip_model_info_Tools.IsSelected Then
            unsupportedList.Add("• Use RAG Tools ('tools' flag missing)")
        End If

        If SiticoneToggleSwitch_decisiontools.Checked AndAlso Not SiticoneChip_model_info_Decision.IsSelected Then
            unsupportedList.Add("• Decision Tools ('decision' flag missing)")
        End If

        If SiticoneToggleSwitch_sshbot.Checked AndAlso (Not SiticoneChip_model_info_Completion.IsSelected OrElse SiticoneChip_model_info_Embedding.IsSelected OrElse SiticoneChip_model_info_Rerank.IsSelected OrElse SiticoneChip_model_info_Diffusion.IsSelected) Then
            unsupportedList.Add("• SSH Bot ('completion' flag missing)")
        End If

        ' 3. Bereits angehängte Bilder/Audios im Prompt-Panel prüfen
        If image_contents.Count > 0 AndAlso Not SiticoneChip_model_info_Vision.IsSelected Then
            unsupportedList.Add("• Attached Images ('vision' flag missing)")
        End If

        If audio_contents.Count > 0 AndAlso Not SiticoneChip_model_info_Audio.IsSelected Then
            unsupportedList.Add("• Attached Audio Files ('audio' flag missing)")
        End If

        ' Wenn Inkompatibilitäten gefunden wurden -> fragen, ob Schalter deaktiviert werden sollen
        If unsupportedList.Count > 0 Then
            Dim msg As String = $"The newly selected model '{modelName}' does not support the following currently active features:" & vbCrLf & vbCrLf &
                                String.Join(vbCrLf, unsupportedList) & vbCrLf & vbCrLf &
                                "Would you like to automatically disable the unsupported switches?"

            If MessageBox.Show(msg, "Incompatible Settings Detected", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                isLoadingParameters = True
                Try
                    If SiticoneToggleSwitch_thinking_use.Checked AndAlso Not SiticoneChip_model_info_Thinking.IsSelected Then
                        SiticoneToggleSwitch_thinking_use.Checked = False
                    End If
                    If SiticoneToggleSwitch_tools.Checked AndAlso Not SiticoneChip_model_info_Tools.IsSelected Then
                        SiticoneToggleSwitch_tools.Checked = False
                    End If
                    If SiticoneToggleSwitch_ragtools.Checked AndAlso Not SiticoneChip_model_info_Tools.IsSelected Then
                        SiticoneToggleSwitch_ragtools.Checked = False
                    End If
                    If SiticoneToggleSwitch_decisiontools.Checked AndAlso Not SiticoneChip_model_info_Decision.IsSelected Then
                        SiticoneToggleSwitch_decisiontools.Checked = False
                    End If
                    If SiticoneToggleSwitch_sshbot.Checked AndAlso (Not SiticoneChip_model_info_Completion.IsSelected OrElse SiticoneChip_model_info_Embedding.IsSelected OrElse SiticoneChip_model_info_Rerank.IsSelected OrElse SiticoneChip_model_info_Diffusion.IsSelected) Then
                        SiticoneToggleSwitch_sshbot.Checked = False
                    End If
                Finally
                    isLoadingParameters = False
                End Try
            End If
        End If
    End Sub

    ' Prüft ob das gewählte Modell die geforderte Medienfähigkeit (Vision/Audio) unterstützt.
    Private Function CheckMediaCapability(requiredCap As String) As Boolean
        Dim modelName As String = If(SiticoneDropdown_model.SelectedItem?.ToString(), "Unknown")

        If requiredCap.ToLower() = "vision" AndAlso Not SiticoneChip_model_info_Vision.IsSelected Then
            Dim res = MessageBox.Show(
                $"The current model '{modelName}' does not have the 'vision' flag and may not be able to process images." & vbCrLf & vbCrLf &
                "Do you want to add the image anyway?",
                "Unsupported Capability: Vision",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)
            Return (res = DialogResult.Yes)

        ElseIf requiredCap.ToLower() = "audio" AndAlso Not SiticoneChip_model_info_Audio.IsSelected Then
            Dim res = MessageBox.Show(
                $"The current model '{modelName}' does not have the 'audio' flag and may not be able to process audio files directly (consider using the Whisper button for Speech-to-Text instead)." & vbCrLf & vbCrLf &
                "Do you want to proceed anyway?",
                "Unsupported Capability: Audio",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)
            Return (res = DialogResult.Yes)
        End If

        Return True
    End Function

    ''' <summary>
    ''' Ermittelt den Markdown-Antworttext dynamisch aus der ResponseJSON (unterstützt generate, chat, speech und JSON-Modi).
    ''' </summary>
    Private Function GetResponseMarkdown(responseJson As String, requestJson As String, api As String) As String
        If String.IsNullOrWhiteSpace(responseJson) Then Return ""
        If responseJson = "empty" Then Return "empty"

        ' 1. Fall: Sprachgenerierung (TTS)
        If Not String.IsNullOrEmpty(api) AndAlso (api.Contains("/audio/speech") OrElse api = "speech") Then
            Try
                Dim jObj As JObject = JObject.Parse(responseJson)
                Dim fileName As String = jObj.SelectToken("file")?.ToString()
                Dim modelName As String = jObj.SelectToken("model")?.ToString()
                Dim voiceName As String = jObj.SelectToken("voice")?.ToString()

                Dim promptText As String = ""
                If Not String.IsNullOrWhiteSpace(requestJson) Then
                    Try
                        Dim reqObj As JObject = JObject.Parse(requestJson)
                        promptText = reqObj.SelectToken("input")?.ToString()
                    Catch
                    End Try
                End If

                If Not String.IsNullOrEmpty(fileName) Then
                    Dim virtualUrl As String = $"https://ollama.local/{fileName}"
                    Return $"<div style='margin: 15px 0; padding: 12px; background-color: #252526; border-radius: 8px; border: 1px solid #3e3e42;'>" &
                           $"<div style='font-size: 0.9em; font-weight: bold; color: #569cd6; margin-bottom: 8px;'>🔊 Generated speech output ({modelName} | Voice: {voiceName}):</div>" &
                           $"<div style='font-style: italic; color: #cccccc; margin-bottom: 10px;'>""{promptText}""</div>" &
                           $"<audio controls autoplay src='{virtualUrl}' style='width: 100%; height: 35px;'></audio>" &
                           $"</div>"
                End If
            Catch ex As Exception
                AppLog($"[DEBUG-GetResponseMarkdown] TTS Parse-Fehler: {ex.Message}")
            End Try
        End If

        ' 2. Fall: Standard Ollama JSON Response
        Try
            Dim jObj As JObject = JObject.Parse(responseJson)
            Dim markdownText As String = ""

            If jObj("response") IsNot Nothing Then
                markdownText = jObj("response").ToString()
            ElseIf jObj.SelectToken("message.content") IsNot Nothing Then
                markdownText = jObj.SelectToken("message.content").ToString()
            ElseIf jObj("error") IsNot Nothing Then
                markdownText = "Error: " & jObj("error").ToString()
            Else
                markdownText = responseJson
            End If

            ' Generiertes Bild berücksichtigen, falls Base64 im JSON vorhanden ist
            Dim imageBase64 As String = jObj.SelectToken("image")?.ToString()
            If Not String.IsNullOrEmpty(imageBase64) AndAlso Not imageBase64.Contains("Truncated") Then
                Try
                    Dim imageBytes As Byte() = Convert.FromBase64String(imageBase64)
                    Dim fileExtension As String = ".png"
                    If imageBytes.Length > 1 Then
                        If imageBytes(0) = &HFF AndAlso imageBytes(1) = &HD8 Then fileExtension = ".jpg"
                        If imageBytes(0) = &H89 AndAlso imageBytes(1) = &H50 Then fileExtension = ".png"
                        If imageBytes(0) = &H47 AndAlso imageBytes(1) = &H49 Then fileExtension = ".gif"
                        If imageBytes(0) = &H42 AndAlso imageBytes(1) = &H4D Then fileExtension = ".bmp"
                    End If

                    Dim fileNameOnly As String = $"ollama_img_nav_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString().Substring(0, 5)}{fileExtension}"
                    Dim tempFilePath As String = IO.Path.Combine(IO.Path.GetTempPath(), fileNameOnly)

                    If Not IO.File.Exists(tempFilePath) Then
                        IO.File.WriteAllBytes(tempFilePath, imageBytes)
                    End If

                    Dim virtualUrl As String = $"https://ollama.local/{fileNameOnly}"
                    Dim markdownImage As String = $"![Generiertes Bild]({virtualUrl})"

                    If String.IsNullOrEmpty(markdownText) Then
                        markdownText = markdownImage
                    ElseIf Not markdownText.Contains(virtualUrl) Then
                        markdownText &= vbCrLf & vbCrLf & markdownImage
                    End If
                Catch ex As Exception
                    AppLog($"[DEBUG-GetResponseMarkdown] Fehler beim Wiederherstellen des Bildes: {ex.Message}")
                End Try
            End If

            ' Pretty-Printing, falls Antwort reines JSON ist
            If IsValidJsonCore(markdownText) Then
                Try
                    Dim parsedJson As JToken = JToken.Parse(markdownText)
                    markdownText = parsedJson.ToString(Newtonsoft.Json.Formatting.Indented)
                Catch
                End Try
                markdownText = "```json" & vbLf & markdownText & vbLf & "```"
            End If

            Dim backtickCount As Integer = Regex.Matches(markdownText, "```").Count
            If backtickCount Mod 2 <> 0 Then
                markdownText &= vbLf & "```"
            End If

            Return markdownText
        Catch ex As Exception
            Return responseJson
        End Try
    End Function

    ''' <summary>
    ''' Liest den Modellnamen aus der ResponseJSON bzw. RequestJSON aus.
    ''' </summary>
    Private Function GetModelNameFromTurn(responseJson As String, requestJson As String) As String
        Try
            If Not String.IsNullOrWhiteSpace(responseJson) AndAlso responseJson <> "empty" Then
                Dim rObj As JObject = JObject.Parse(responseJson)
                Dim m As String = rObj.SelectToken("model")?.ToString()
                If Not String.IsNullOrWhiteSpace(m) Then Return m
            End If
        Catch
        End Try

        Try
            If Not String.IsNullOrWhiteSpace(requestJson) Then
                Dim reqObj As JObject = JObject.Parse(requestJson)
                Dim m As String = reqObj.SelectToken("model")?.ToString()
                If Not String.IsNullOrWhiteSpace(m) Then Return m
            End If
        Catch
        End Try

        Return If(SiticoneDropdown_model.SelectedItem IsNot Nothing, SiticoneDropdown_model.SelectedItem.ToString(), "Model")
    End Function

    ' Klick-Handler: speichert den kompletten Chat-Verlauf in eine *.chat.json-Datei.
    Private Sub SiticoneButton_chat_save_Click(sender As Object, e As EventArgs) Handles SiticoneButton_chat_save.Click
        If chatHistory Is Nothing OrElse chatHistory.Count = 0 Then
            MessageBox.Show("There is no chat history available to save.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using sfd As New SaveFileDialog()
            sfd.Filter = "Chat Files (*.chat.json)|*.chat.json|All files (*.*)|*.*"
            sfd.Title = "Save Chat History to JSON File"
            sfd.DefaultExt = "chat.json"
            sfd.AddExtension = True
            sfd.FileName = $"Chat_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.chat.json"

            If sfd.ShowDialog() = DialogResult.OK Then
                Try
                    Dim json As String = JsonConvert.SerializeObject(chatHistory, Formatting.Indented)
                    File.WriteAllText(sfd.FileName, json, Encoding.UTF8)
                    AppLog($"[CHAT] History successfully saved to: {sfd.FileName} ({chatHistory.Count} turns)")
                Catch ex As Exception
                    MessageBox.Show("Error saving chat history: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub

    ' Klick-Handler: lädt einen Chat-Verlauf aus einer *.chat.json-Datei und stellt die UI neu auf.
    Private Sub SiticoneButton_chat_load_Click(sender As Object, e As EventArgs) Handles SiticoneButton_chat_load.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Chat Files (*.chat.json)|*.chat.json|All files (*.*)|*.*"
            ofd.Title = "Load Chat History from JSON File"
            ofd.Multiselect = False

            If ofd.ShowDialog() = DialogResult.OK Then
                Try
                    Dim jsonContent As String = File.ReadAllText(ofd.FileName, Encoding.UTF8)
                    Dim loadedHistory As List(Of ChatTurn) = JsonConvert.DeserializeObject(Of List(Of ChatTurn))(jsonContent)

                    If loadedHistory Is Nothing OrElse loadedHistory.Count = 0 Then
                        MessageBox.Show("The selected file does not contain a valid chat history.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If

                    ' Bestehenden Verlauf ersetzen
                    chatHistory.Clear()
                    chatHistory.AddRange(loadedHistory)

                    ' Hilfs-Puffer synchron halten
                    Response_json_nav_mem.Clear()
                    For Each turn In chatHistory
                        Response_json_nav_mem.Add(turn.ResponseJson)
                    Next
                    Response_nav_pointer = Response_json_nav_mem.Count - 1

                    ' Auf den letzten Eintrag springen und den gesamten UI-Zustand neu aufbauen
                    currentTurnIndex = chatHistory.Count - 1
                    RenderChatHistoryUpTo(currentTurnIndex)

                    AppLog($"[CHAT] History successfully loaded from: {ofd.FileName} ({chatHistory.Count} turns)")
                Catch ex As Exception
                    MessageBox.Show("Error loading chat history: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub

    ' Prüft ob der gespeicherte Kontext zum aktuell gewählten Modell passt und nutzbar ist.
    Private Function IsContextUsable() As Boolean
        If Not SiticoneToggleSwitch_last_context.Checked Then Return False
        If extractedContext Is Nothing OrElse extractedContext.Count = 0 Then Return False

        Dim currentModel As String = SiticoneDropdown_model.SelectedItem?.ToString().Trim()
        If String.IsNullOrEmpty(currentModel) Then Return False

        ' 1. Fall: Context wurde manuell aus einer .cnt-Datei geladen (funktioniert auch bei 0/0)
        If Not String.IsNullOrEmpty(loadedContextModel) Then
            Return String.Equals(currentModel, loadedContextModel.Trim(), StringComparison.OrdinalIgnoreCase)
        End If

        ' 2. Fall: Context stammt aus dem laufenden Chat-Verlauf
        If chatHistory Is Nothing OrElse currentTurnIndex < 0 OrElse currentTurnIndex >= chatHistory.Count Then Return False

        Dim turnModel As String = chatHistory(currentTurnIndex).Model?.Trim()

        ' Falls bei älteren *.chat.json Dateien kein Model-Feld vorhanden war, aus den JSON-Daten ableiten
        If String.IsNullOrEmpty(turnModel) Then
            turnModel = GetModelNameFromTurn(chatHistory(currentTurnIndex).ResponseJson, chatHistory(currentTurnIndex).RequestJson).Trim()
            chatHistory(currentTurnIndex).Model = turnModel
        End If

        Return String.Equals(currentModel, turnModel, StringComparison.OrdinalIgnoreCase)
    End Function

    ' ToggleSwitch-Handler: aktualisiert die Kontext-Anzeige bei Ein-/Ausschalten.
    Private Sub SiticoneToggleSwitch_last_context_CheckedChanged(sender As Object, e As EventArgs) Handles SiticoneToggleSwitch_last_context.CheckedChanged
        UpdateMemoryUI
    End Sub

    ''' <summary>
    ''' Ermittelt die Basis-URL und stellt sicher, dass http:// oder https:// korrekt gesetzt ist.
    ''' </summary>
    Private Function GetBaseApiUrl() As String
        Dim rawHost As String = SiticoneTextBox_host.Text.Trim()

        If String.IsNullOrWhiteSpace(rawHost) Then
            Return "http://localhost:11434"
        End If

        ' Falls der User bereits https:// oder http:// eingegeben hat, dieses beibehalten
        If Not rawHost.StartsWith("http://", StringComparison.OrdinalIgnoreCase) AndAlso
           Not rawHost.StartsWith("https://", StringComparison.OrdinalIgnoreCase) Then

            ' Erkennt automatisch Cloud-Domains ohne Port oder Ports 443 als HTTPS
            If rawHost.Contains(".com") OrElse rawHost.Contains(".cloud") OrElse rawHost.Contains(".io") OrElse rawHost.EndsWith(":443") Then
                rawHost = "https://" & rawHost
            Else
                rawHost = "http://" & rawHost
            End If
        End If

        Return rawHost.TrimEnd("/"c)
    End Function

    ''' <summary>
    ''' Erzeugt einen vorkonfigurierten HttpClient inklusive Proxy und Bearer API-Key (falls hinterlegt).
    ''' </summary>
    Private Function CreateConfiguredHttpClient(Optional timeoutSeconds As Double = 0) As HttpClient
        Dim handler As New HttpClientHandler()
        handler.UseProxy = My.Settings.use_proxy

        Dim client As New HttpClient(handler)

        If timeoutSeconds > 0 Then
            client.Timeout = TimeSpan.FromSeconds(timeoutSeconds)
        End If

        ' Bearer Token hinzufügen, wenn ein API-Key hinterlegt ist
        Dim apiKey As String = SiticoneTextBox_apikey.Text.Trim()
        If Not String.IsNullOrEmpty(apiKey) Then
            client.DefaultRequestHeaders.Authorization = New System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey)
        End If

        Return client
    End Function

    ''' <summary>
    ''' Liest den Fehler-Body einer fehlgeschlagenen HTTP-Antwort aus und extrahiert (falls vorhanden) das Ollama-"error"-Feld.
    ''' </summary>
    Private Async Function ReadHttpErrorDetailsAsync(response As HttpResponseMessage) As Task(Of Tuple(Of String, String))
        Dim rawBody As String = ""
        Try
            If response IsNot Nothing AndAlso response.Content IsNot Nothing Then
                rawBody = Await response.Content.ReadAsStringAsync()
            End If
        Catch
        End Try

        Dim detail As String = ""
        If Not String.IsNullOrWhiteSpace(rawBody) Then
            Try
                Dim jObj As JObject = JObject.Parse(rawBody)
                Dim errToken As JToken = jObj("error")
                If errToken IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(errToken.ToString()) Then
                    detail = errToken.ToString().Trim()
                End If
            Catch
            End Try

            If String.IsNullOrWhiteSpace(detail) Then
                detail = rawBody.Trim()
            End If
        End If

        Return Tuple.Create(rawBody, detail)
    End Function

    ''' <summary>
    ''' Parst die aktivierten Modell-Optionen aus My.Settings.option_list kulturunabhängig.
    ''' </summary>
    Private Function BuildConfiguredOptions() As Dictionary(Of String, Object)
        Dim options As New Dictionary(Of String, Object)()
        If My.Settings.option_list Is Nothing Then Return options

        For Each optionString As String In My.Settings.option_list
            If String.IsNullOrEmpty(optionString) Then Continue For
            Dim values() As String = optionString.Split(New String() {"<|>"}, StringSplitOptions.None)
            If values.Length < 4 OrElse Not String.Equals(values(1).Trim(), "true", StringComparison.OrdinalIgnoreCase) Then Continue For

            Dim optKey As String = values(0).Trim()
            Dim optType As String = values(2).Trim().ToLowerInvariant()
            Dim optVal As String = values(3).Trim()

            Select Case optType
                Case "string"
                    options(optKey) = values(3)
                Case "int"
                    Dim intVal As Integer
                    If Integer.TryParse(optVal, Globalization.NumberStyles.Integer, Globalization.CultureInfo.InvariantCulture, intVal) Then
                        options(optKey) = intVal
                    End If
                Case "float"
                    Dim dblVal As Double
                    Dim normalized As String = optVal.Replace(","c, "."c)
                    If Double.TryParse(normalized, Globalization.NumberStyles.Float, Globalization.CultureInfo.InvariantCulture, dblVal) Then
                        options(optKey) = dblVal
                    End If
                Case "boolean"
                    Dim boolVal As Boolean
                    If Boolean.TryParse(optVal, boolVal) Then
                        options(optKey) = boolVal
                    End If
            End Select
        Next

        Return options
    End Function

End Class

Public Class DocumentIndex
    Private wordToSentences As New Dictionary(Of String, List(Of Integer))(StringComparer.OrdinalIgnoreCase)

    Private sentences As New List(Of SentenceData)

    ' Indiziert einen Text: zerlegt in Sätze, extrahiert Wörter und speichert die Zuordnung Wort->Satz-Index.
    Public Sub IndexDocument(content As String)
        wordToSentences.Clear()
        sentences.Clear()

        Dim sentenceArray = SplitIntoSentences(content)

        For i As Integer = 0 To sentenceArray.Length - 1
            Dim sentence As String = sentenceArray(i).Trim()
            If String.IsNullOrWhiteSpace(sentence) Then Continue For

            Dim sentData As New SentenceData(sentence, i)
            sentences.Add(sentData)

            Dim words = ExtractWords(sentence)
            For Each word In words
                If Not wordToSentences.ContainsKey(word) Then
                    wordToSentences(word) = New List(Of Integer)()
                End If
                If Not wordToSentences(word).Contains(i) Then
                    wordToSentences(word).Add(i)
                End If
            Next
        Next
    End Sub

    ' Sucht Sätze nach einem Wort und erhöht deren Trefferzähler (inkl. optionaler Nachbar-Sätze).
    Public Function SearchAndIncrementHits(searchWord As String, Optional delta As Integer = 0) As List(Of SentenceData)
        Dim results As New List(Of SentenceData)()

        If wordToSentences.ContainsKey(searchWord) Then
            Dim affectedIndices As New HashSet(Of Integer)()

            For Each sentenceIdx In wordToSentences(searchWord)
                affectedIndices.Add(sentenceIdx)

                If delta > 0 Then
                    For offset As Integer = -delta To delta
                        Dim targetIdx As Integer = sentenceIdx + offset
                        If targetIdx >= 0 AndAlso targetIdx < sentences.Count Then
                            affectedIndices.Add(targetIdx)
                        End If
                    Next
                End If
            Next

            For Each idx In affectedIndices
                sentences(idx).HitCount += 1
                results.Add(sentences(idx))
            Next

            results = results.OrderBy(Function(s) s.SentenceIndex).ToList()
        End If

        Return results
    End Function

    ' Liefert alle Sätze mit Trefferzahl > 0, sortiert nach Häufigkeit absteigend.
    Public Function GetSentencesWithHits() As List(Of SentenceData)
        Return sentences.Where(Function(s) s.HitCount > 0).OrderByDescending(Function(s) s.HitCount).ToList()
    End Function

    ' Liefert die komplette Liste aller indexierten Sätze.
    Public Function GetAllSentences() As List(Of SentenceData)
        Return sentences
    End Function

    ' Setzt die Trefferzähler aller indexierten Sätze auf 0.
    Public Sub ResetHits()
        For Each sent In sentences
            sent.HitCount = 0
        Next
    End Sub

    ' Zerlegt einen Text in einzelne Sätze (Zeilen -> Punkt-Splittung).
    Private Function SplitIntoSentences(text As String) As String()
        Dim sentences As New List(Of String)()

        Dim lines As String() = text.Split({vbCrLf, vbLf, vbCr}, StringSplitOptions.None)

        For Each line In lines
            If String.IsNullOrWhiteSpace(line) Then
                Continue For
            End If

            Dim lineSentences = SplitByPunctuation(line.Trim())

            For Each sent In lineSentences
                If Not String.IsNullOrWhiteSpace(sent) Then
                    sentences.Add(sent.Trim())
                End If
            Next
        Next

        Return sentences.ToArray()
    End Function

    ' Zerlegt eine Zeile an Satzzeichen (., !, ?) mit Ausnahmen für Abkürzungen und Zahlen.
    Private Function SplitByPunctuation(text As String) As List(Of String)
        Dim result As New List(Of String)()

        Dim pattern As String = "(?<!\d|\b[A-ZÄÖÜ]|[IVXivx]{1,4})[.!?](?=\s)"

        Dim parts = System.Text.RegularExpressions.Regex.Split(text, pattern)

        For Each Partn In parts
            Dim trimmed As String = Partn.Trim()
            If Not String.IsNullOrWhiteSpace(trimmed) Then
                result.Add(trimmed)
            End If
        Next

        Return result
    End Function

    ' Extrahiert alle Wörter (Case-Insensitive) aus einem Satz als HashSet.
    Private Function ExtractWords(sentence As String) As HashSet(Of String)
        Dim words As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim pattern As String = "\b[\w]+\b"
        Dim matches = System.Text.RegularExpressions.Regex.Matches(sentence, pattern)

        For Each match As System.Text.RegularExpressions.Match In matches
            words.Add(match.Value)
        Next

        Return words
    End Function

End Class

Public Module VramCalculator

    ''' <summary>
    ''' Berechnet den VRAM-Bedarf universell anhand der echten GGUF-Metadaten aus /api/show
    ''' (inkl. SWA-Layer-Arrays für Gemma 4 sowie SSM/Recurrent-Intervallen für Qwen 3.5).
    ''' </summary>
    Public Function CalculateVram(fileSizeBytes As Long,
                             parameterSizeStr As String,
                             rawModelInfoJson As String,
                             targetCtxTokens As Integer,
                             userVramGB As Double,
                             Optional baseSystemOverheadGB As Double = 1.6,
                             Optional logCallback As Action(Of String) = Nothing,
                             Optional userVram1GB As Double = 0.0,
                             Optional baseSystemOverhead1GB As Double = 0.5,
                             Optional kvCacheType As String = "f16") As VramCalculationResult

        Dim res As New VramCalculationResult()
        Dim hasSecondGpu As Boolean = (userVram1GB > 0.0)
        res.HasSecondGpu = hasSecondGpu
        res.TotalVramGB = If(hasSecondGpu, userVramGB + userVram1GB, userVramGB)

        ' 1. Modellgewichte in GB (inkl. Abzug CPU/mmap-ausgelagerter PLE/N-Gram-Tabellen wie bei Qwen 4 / qwen4exp)
        Dim rawModelGB As Double = fileSizeBytes / (1024.0 * 1024.0 * 1024.0)
        Dim parsedMetadataObj As JObject = Nothing
        If Not String.IsNullOrEmpty(rawModelInfoJson) Then
            Try
                parsedMetadataObj = JObject.Parse(rawModelInfoJson)
            Catch ex As Exception
                If logCallback IsNot Nothing Then logCallback($"[VRAM-CALC] JSON-Parse-Fehler: {ex.Message}")
            End Try
        End If

        Dim offloadedPleGB As Double = 0.0
        If parsedMetadataObj IsNot Nothing Then
            offloadedPleGB = CalculateOffloadedPleGB(parsedMetadataObj, rawModelGB, logCallback)
        End If

        Dim gpuModelGB As Double = Math.Max(0.1, rawModelGB - offloadedPleGB)
        res.ModelWeightsGB = gpuModelGB

        ' 2. Feste Grundlast (System/Display-Base + 3% CUDA-Model-Init auf Basis der echten GPU-Gewichte)
        Dim cudaInitGB As Double = gpuModelGB * 0.03
        Dim totalBaseOverheadGB As Double = If(hasSecondGpu, baseSystemOverheadGB + baseSystemOverhead1GB + cudaInitGB, baseSystemOverheadGB + cudaInitGB)
        res.BaseOverheadGB = totalBaseOverheadGB

        ' 3. KV-Cache & Compute-Graph-Puffer berechnen -> Grüner Balken
        Dim normalizedKvType As String = NormalizeKvCacheType(kvCacheType)
        Dim kvBytesPerElement As Double = GetKvCacheBytesPerElement(normalizedKvType)
        Dim totalKvCacheMB As Double = 0
        Dim usedMetadata As Boolean = False

        If parsedMetadataObj IsNot Nothing Then
            Try
                totalKvCacheMB = CalculateKvCacheFromMetadata(parsedMetadataObj, targetCtxTokens, gpuModelGB, normalizedKvType, kvBytesPerElement, logCallback)
                If totalKvCacheMB > 0 Then usedMetadata = True
            Catch ex As Exception
                If logCallback IsNot Nothing Then logCallback($"[VRAM-CALC] Metadaten-Berechnungsfehler: {ex.Message}")
            End Try
        End If

        ' 4. Fallback, falls /api/show noch nicht geladen ist (z. B. Offline-Start)
        If Not usedMetadata Then
            Dim paramBillions As Double = ParseParameterSize(parameterSizeStr)
            Dim factorPer1B As Double = 4.5
            Dim fixedContextOverheadMB As Double = 0

            If Not String.IsNullOrEmpty(rawModelInfoJson) Then
                Dim jsonLower As String = rawModelInfoJson.ToLower()
                If jsonLower.Contains("ministral") OrElse jsonLower.Contains("mistral") OrElse jsonLower.Contains("mixtral") Then
                    factorPer1B = 17.5
                ElseIf jsonLower.Contains("qwen35") OrElse jsonLower.Contains("qwen3.5") OrElse jsonLower.Contains("qwen4") Then
                    ' Qwen 3.5 / Qwen 4 Hybrid (nur 25% Full-Attention Layer)
                    fixedContextOverheadMB = 650.0
                    factorPer1B = 3.5
                ElseIf jsonLower.Contains("gemma4") OrElse jsonLower.Contains("gemma3") Then
                    fixedContextOverheadMB = 1100.0
                    factorPer1B = 2.4
                ElseIf jsonLower.Contains("gemma") OrElse jsonLower.Contains("qwen") Then
                    factorPer1B = 3.2
                End If
            End If

            Dim kvTypeScale As Double = kvBytesPerElement / 2.0
            totalKvCacheMB = fixedContextOverheadMB + ((targetCtxTokens / 1000.0) * (paramBillions * factorPer1B) * kvTypeScale)
            If logCallback IsNot Nothing Then
                logCallback($"[VRAM-CALC] Fallback aktiv ({paramBillions:F1}B x {factorPer1B} MB/1k, KV-Type: {normalizedKvType}) -> Context: {totalKvCacheMB / 1024.0:F2} GB")
            End If
        End If

        ' Gesamter Kontextbedarf (KV-Cache + Compute-Graph-Puffer) in KvCacheGB speichern
        res.KvCacheGB = totalKvCacheMB / 1024.0
        res.TotalUsedGB = res.ModelWeightsGB + res.BaseOverheadGB + res.KvCacheGB

        ' 5. VRAM-Grenzen und RAM-Offload berechnen
        ' Regel für Dual-GPU (wie Ollama): Passt das Modell inkl. KV-Cache komplett auf eine einzelne GPU,
        ' wird nur die GPU mit dem größten freien VRAM genutzt; erst danach erfolgt ein proportionaler Split.
        If hasSecondGpu Then
            Dim avail1 As Double = Math.Max(0.0, userVramGB - baseSystemOverheadGB)
            Dim avail2 As Double = Math.Max(0.0, userVram1GB - baseSystemOverhead1GB)
            Dim totalAvail As Double = avail1 + avail2
            Dim modelTotalNeedGB As Double = gpuModelGB + cudaInitGB + res.KvCacheGB

            Dim ratio1 As Double
            Dim ratio2 As Double
            If modelTotalNeedGB <= Math.Max(avail1, avail2) Then
                ' Passt auf eine einzelne GPU -> GPU mit dem größten freien Platz wählen
                If avail1 >= avail2 Then
                    ratio1 = 1.0
                    ratio2 = 0.0
                Else
                    ratio1 = 0.0
                    ratio2 = 1.0
                End If
            ElseIf totalAvail > 0.0 Then
                ' Modell braucht beide GPUs -> proportional nach freiem VRAM aufteilen
                ratio1 = avail1 / totalAvail
                ratio2 = avail2 / totalAvail
            Else
                ratio1 = userVramGB / Math.Max(0.001, userVramGB + userVram1GB)
                ratio2 = 1.0 - ratio1
            End If

            Dim g1 As New GpuVramSlice() With {
                .TotalVramGB = userVramGB,
                .BaseOverheadGB = baseSystemOverheadGB + (cudaInitGB * ratio1),
                .ModelWeightsGB = gpuModelGB * ratio1,
                .KvCacheGB = res.KvCacheGB * ratio1
            }
            g1.TotalUsedGB = g1.BaseOverheadGB + g1.ModelWeightsGB + g1.KvCacheGB
            If ratio1 = 0.0 Then
                g1.FreeVramGB = Math.Max(0.0, g1.TotalVramGB - g1.BaseOverheadGB)
                g1.OverlapRamGB = 0
            ElseIf g1.TotalUsedGB <= g1.TotalVramGB Then
                g1.FreeVramGB = g1.TotalVramGB - g1.TotalUsedGB
                g1.OverlapRamGB = 0
            Else
                g1.FreeVramGB = 0
                g1.OverlapRamGB = g1.TotalUsedGB - g1.TotalVramGB
            End If

            Dim g2 As New GpuVramSlice() With {
                .TotalVramGB = userVram1GB,
                .BaseOverheadGB = baseSystemOverhead1GB + (cudaInitGB * ratio2),
                .ModelWeightsGB = gpuModelGB * ratio2,
                .KvCacheGB = res.KvCacheGB * ratio2
            }
            g2.TotalUsedGB = g2.BaseOverheadGB + g2.ModelWeightsGB + g2.KvCacheGB
            If ratio2 = 0.0 Then
                g2.FreeVramGB = Math.Max(0.0, g2.TotalVramGB - g2.BaseOverheadGB)
                g2.OverlapRamGB = 0
            ElseIf g2.TotalUsedGB <= g2.TotalVramGB Then
                g2.FreeVramGB = g2.TotalVramGB - g2.TotalUsedGB
                g2.OverlapRamGB = 0
            Else
                g2.FreeVramGB = 0
                g2.OverlapRamGB = g2.TotalUsedGB - g2.TotalVramGB
            End If

            res.Gpu1 = g1
            res.Gpu2 = g2
            res.FreeVramGB = g1.FreeVramGB + g2.FreeVramGB
            res.OverlapRamGB = g1.OverlapRamGB + g2.OverlapRamGB
        Else
            If res.TotalUsedGB <= userVramGB Then
                res.FreeVramGB = userVramGB - res.TotalUsedGB
                res.OverlapRamGB = 0
            Else
                res.FreeVramGB = 0
                res.OverlapRamGB = res.TotalUsedGB - userVramGB
            End If
        End If

        ' 6. Maximale Tokens im freien VRAM abschätzen
        Dim availableForCtxGB As Double = res.TotalVramGB - (res.ModelWeightsGB + res.BaseOverheadGB)
        If availableForCtxGB > 0 AndAlso res.KvCacheGB > 0 Then
            Dim gbPerToken As Double = res.KvCacheGB / Math.Max(1, targetCtxTokens)
            res.MaxTokensInVram = CInt(Math.Floor(availableForCtxGB / gbPerToken))
        Else
            res.MaxTokensInVram = 0
        End If

        If logCallback IsNot Nothing Then
            If hasSecondGpu Then
                logCallback($"[VRAM-CALC] Dual-GPU -> GPU1: {res.Gpu1.TotalUsedGB:F2}/{res.Gpu1.TotalVramGB:F0}GB | GPU2: {res.Gpu2.TotalUsedGB:F2}/{res.Gpu2.TotalVramGB:F0}GB | Total Free: {res.FreeVramGB:F2}GB | Offload: {res.OverlapRamGB:F2}GB")
            Else
                logCallback($"[VRAM-CALC] Gesamt -> Model: {res.ModelWeightsGB:F2}GB | Base: {res.BaseOverheadGB:F2}GB | Context (KV+Graph): {res.KvCacheGB:F2}GB | Total: {res.TotalUsedGB:F2}GB | Free: {res.FreeVramGB:F2}GB | Offload: {res.OverlapRamGB:F2}GB")
            End If
        End If

        Return res
    End Function

    ' Normalisiert den KV-Cache-Typ (q4_0, q8_0, f16; Fallback: f16).
    Private Function NormalizeKvCacheType(kvCacheType As String) As String
        Dim val As String = If(kvCacheType, "f16").Trim().ToLowerInvariant()
        If val = "q4_0" OrElse val = "q8_0" OrElse val = "f16" Then
            Return val
        End If
        Return "f16"
    End Function

    ' Gibt die Bytes pro KV-Cache-Element gemäß GGML-Blockformat zurück (inkl. FP16-Block-Skalierungsfaktor).
    ' f16: 2.0 B/Elem | q8_0: 34/32 = 1.0625 B/Elem | q4_0: 18/32 = 0.5625 B/Elem
    Private Function GetKvCacheBytesPerElement(kvCacheType As String) As Double
        Select Case NormalizeKvCacheType(kvCacheType)
            Case "q4_0"
                Return 18.0 / 32.0
            Case "q8_0"
                Return 34.0 / 32.0
            Case Else
                Return 2.0
        End Select
    End Function

    ''' <summary>
    ''' Berechnet den Anteil großer CPU/mmap-ausgelagerter Per-Layer-Embedding / N-Gram-Lookup-Tabellen
    ''' (z. B. Qwen 4 / qwen4exp mit ple.head_vocab_sizes und embedding_length_per_layer_input),
    ''' die von llama.cpp/Ollama nicht in den GPU-VRAM geladen werden.
    ''' </summary>
    Private Function CalculateOffloadedPleGB(jObj As JObject, rawModelGB As Double, logCallback As Action(Of String)) As Double
        If jObj Is Nothing OrElse rawModelGB <= 0 Then Return 0.0

        Dim modelInfoObj As JObject = TryCast(jObj("model_info"), JObject)
        If modelInfoObj Is Nothing Then modelInfoObj = jObj

        Dim pleVocabSizes As List(Of Double) = GetMetadataDoubleArray(modelInfoObj, "head_vocab_sizes")
        Dim pleEmbedLen As Double = GetMetadataDouble(modelInfoObj, "embedding_length_per_layer_input")
        Dim totalParams As Double = GetMetadataDouble(modelInfoObj, "parameter_count")

        If pleVocabSizes.Count = 0 OrElse pleEmbedLen <= 0 OrElse totalParams <= 0 Then
            Return 0.0
        End If

        Dim pleVocabSum As Double = 0.0
        For Each v As Double In pleVocabSizes
            If v > 0 Then pleVocabSum += v
        Next
        If pleVocabSum <= 0 Then Return 0.0

        Dim pleLayers As List(Of Double) = GetMetadataDoubleArray(modelInfoObj, "ple.layers")
        Dim pleLayerCount As Integer = If(pleLayers.Count > 0, pleLayers.Count, 1)
        Dim pleParams As Double = pleVocabSum * pleEmbedLen * pleLayerCount

        ' Optionalen Vision-Projektor (falls in der Gesamtdateigröße enthalten) in den Nenner einbeziehen
        Dim projectorParams As Double = 0.0
        Dim projectorInfoObj As JObject = TryCast(jObj("projector_info"), JObject)
        If projectorInfoObj IsNot Nothing Then
            projectorParams = GetMetadataDouble(projectorInfoObj, "parameter_count")
        End If

        Dim denomParams As Double = totalParams + Math.Max(0.0, projectorParams)
        If pleParams <= 0 OrElse pleParams >= denomParams * 0.9 Then
            Return 0.0
        End If

        Dim pleRatio As Double = pleParams / denomParams
        Dim offloadedGB As Double = rawModelGB * pleRatio

        If logCallback IsNot Nothing Then
            logCallback($"[VRAM-CALC] CPU/mmap PLE/N-Gram-Tabelle erkannt ({pleParams / 1000000000.0:F2}B / {denomParams / 1000000000.0:F2}B = {pleRatio * 100.0:F1}%) -> -{offloadedGB:F2} GB aus VRAM abgezogen (GPU-Gewichte: {rawModelGB - offloadedGB:F2} GB)")
        End If

        Return offloadedGB
    End Function

    ''' <summary>
    ''' Berechnet den exakten KV-Cache Layer für Layer (inkl. SWA-Layern, Recurrent/SSM-Layern, QSA-Kompression, KV-Quantisierung und Compute-Graph).
    ''' </summary>
    Private Function CalculateKvCacheFromMetadata(jObj As JObject, targetCtxTokens As Integer, rawModelGB As Double, kvCacheType As String, kvBytesPerElement As Double, logCallback As Action(Of String)) As Double
        Dim modelInfoObj As JObject = TryCast(jObj("model_info"), JObject)
        If modelInfoObj Is Nothing Then modelInfoObj = jObj

        Dim blockCount As Double = GetMetadataDouble(modelInfoObj, "block_count")
        If blockCount <= 0 Then
            If logCallback IsNot Nothing Then logCallback("[VRAM-CALC] 'block_count' nicht im JSON enthalten.")
            Return 0
        End If

        Dim arch As String = GetMetadataString(modelInfoObj, "architecture").ToLower()
        Dim totalLayers As Integer = CInt(blockCount)

        ' Geteilte KV-Layer abziehen (z. B. Gemma 4 E2B/E4B)
        Dim sharedKvLayers As Integer = CInt(GetMetadataDouble(modelInfoObj, "shared_kv_layers"))
        Dim activeKvLayers As Integer = Math.Max(1, totalLayers - sharedKvLayers)

        Dim headCount As Double = GetMetadataDouble(modelInfoObj, "head_count")
        Dim headCountKvFallback As Double = GetMetadataDouble(modelInfoObj, "head_count_kv")
        Dim embedLen As Double = GetMetadataDouble(modelInfoObj, "embedding_length")

        ' Globale Key/Value-Dimensionen
        Dim keyLenGlobal As Double = GetMetadataDouble(modelInfoObj, "key_length")
        Dim valLenGlobal As Double = GetMetadataDouble(modelInfoObj, "value_length")

        If keyLenGlobal <= 0 AndAlso headCount > 0 AndAlso embedLen > 0 Then
            keyLenGlobal = Math.Round(embedLen / headCount)
        End If
        If keyLenGlobal <= 0 Then keyLenGlobal = 128
        If valLenGlobal <= 0 Then valLenGlobal = keyLenGlobal
        If headCountKvFallback <= 0 Then headCountKvFallback = If(headCount > 0, headCount, 8)

        ' Spezifische Sliding-Window Key/Value-Dimensionen (z. B. Gemma 4)
        Dim keyLenSwa As Double = GetMetadataDouble(modelInfoObj, "key_length_swa")
        Dim valLenSwa As Double = GetMetadataDouble(modelInfoObj, "value_length_swa")
        If keyLenSwa <= 0 Then keyLenSwa = keyLenGlobal
        If valLenSwa <= 0 Then valLenSwa = valLenGlobal

        Dim slidingWindow As Double = GetMetadataDouble(modelInfoObj, "sliding_window")

        ' Recurrent / Linear-Attention / SSM Parameter (z. B. Qwen 3.5: full_attention_interval = 4)
        Dim fullAttnInterval As Integer = CInt(GetMetadataDouble(modelInfoObj, "full_attention_interval"))
        Dim ssmStateSize As Double = GetMetadataDouble(modelInfoObj, "state_size")

        ' Layer-Arrays auslesen
        Dim kvHeadsArray As List(Of Double) = GetMetadataDoubleArray(modelInfoObj, "head_count_kv")
        Dim swaPatternArray As List(Of Boolean) = GetMetadataBoolArray(modelInfoObj, "sliding_window_pattern")
        Dim recurrentArray As List(Of Boolean) = GetMetadataBoolArray(modelInfoObj, "recurrent_layers")
        Dim compressRatiosArray As List(Of Double) = GetMetadataDoubleArray(modelInfoObj, "compress_ratios")

        Dim totalKvBytes As Double = 0
        Dim swaLayerCount As Integer = 0
        Dim globalLayerCount As Integer = 0
        Dim recurrentLayerCount As Integer = 0

        For i As Integer = 0 To activeKvLayers - 1
            ' 1. Prüfen, ob dieser Layer ein rekurrenter SSM / Linear-Attention Layer ist (wie bei Qwen 3.5 / Qwen 4)
            Dim isRecurrentLayer As Boolean = False
            If recurrentArray.Count > i Then
                isRecurrentLayer = recurrentArray(i)
            ElseIf fullAttnInterval > 1 Then
                ' Nur jeder N-te Layer (z. B. 4., 8., 12. ...) ist Full-Attention, alle anderen sind Recurrent/GDN
                isRecurrentLayer = ((i + 1) Mod fullAttnInterval <> 0)
            ElseIf arch.Contains("qwen35") OrElse arch.Contains("qwen3.5") OrElse arch.Contains("qwen4") Then
                ' Sicherheits-Fallback für Qwen 3.5 / Qwen 4: 3 von 4 Layern sind GDN (Linear Attention)
                isRecurrentLayer = ((i + 1) Mod 4 <> 0)
            End If

            If isRecurrentLayer Then
                recurrentLayerCount += 1
                ' Rekurrente SSM/GDN-Layer haben keinen mit num_ctx wachsenden KV-Cache,
                ' sondern nur einen festen State-Puffer (~1.5 MB pro Layer für Conv1D + SSM-State)
                totalKvBytes += 1.5 * 1024.0 * 1024.0
                Continue For
            End If

            ' 2. Prüfen, ob dieser Layer ein lokaler Sliding-Window-Layer (SWA) ist
            Dim isSwaLayer As Boolean = False
            If swaPatternArray.Count > i Then
                isSwaLayer = swaPatternArray(i)
            ElseIf arch.Contains("gemma3") OrElse arch.Contains("gemma4") Then
                isSwaLayer = ((i + 1) Mod 6 <> 0)
                If slidingWindow <= 0 Then slidingWindow = 1024
            ElseIf arch.Contains("gemma2") AndAlso slidingWindow > 0 Then
                isSwaLayer = (i Mod 2 = 0)
            End If

            ' 3. KV-Heads für genau diesen Layer ermitteln
            Dim layerKvHeads As Double = headCountKvFallback
            If kvHeadsArray.Count > i Then
                layerKvHeads = kvHeadsArray(i)
            ElseIf kvHeadsArray.Count > 0 Then
                layerKvHeads = kvHeadsArray(0)
            End If

            ' 4. Key/Value-Länge, Zellanzahl und ggf. QSA-Kompressionsfaktor für diesen Layer bestimmen
            Dim layerKeyLen As Double
            Dim layerValLen As Double
            Dim layerCells As Double

            If isSwaLayer AndAlso slidingWindow > 0 Then
                swaLayerCount += 1
                layerKeyLen = keyLenSwa
                layerValLen = valLenSwa
                layerCells = Math.Min(CDbl(targetCtxTokens), slidingWindow * 2.0)
            Else
                globalLayerCount += 1
                layerKeyLen = keyLenGlobal
                layerValLen = valLenGlobal
                layerCells = CDbl(targetCtxTokens)
            End If

            Dim layerCompressRatio As Double = 1.0
            If compressRatiosArray.Count > i AndAlso compressRatiosArray(i) > 1.0 Then
                layerCompressRatio = compressRatiosArray(i)
            End If

            ' KV-Cache für diesen Layer: KV-Heads * (KeyLen + ValLen) * Bytes/Element (f16/q8_0/q4_0) * (Cells / CompressRatio)
            totalKvBytes += layerKvHeads * (layerKeyLen + layerValLen) * kvBytesPerElement * (layerCells / layerCompressRatio)
        Next

        Dim rawKvCacheMB As Double = totalKvBytes / (1024.0 * 1024.0)

        ' 5. llama.cpp Compute-Buffer (sched_reserve) + CUDA-Workspace
        ' Bei Hybrid-SSM-Modellen (recurrentLayerCount > 0) fällt der Attention-Compute-Graph deutlich kompakter aus
        Dim computeGraphMB As Double
        If recurrentLayerCount > 0 Then
            computeGraphMB = 300.0 + (rawModelGB * 45.0) + ((targetCtxTokens / 1000.0) * 2.5)
        Else
            computeGraphMB = 450.0 + (rawModelGB * 80.0) + ((targetCtxTokens / 1000.0) * 5.0)
        End If

        Dim totalContextMB As Double = rawKvCacheMB + computeGraphMB

        If logCallback IsNot Nothing Then
            logCallback($"[VRAM-CALC] Exakte Metadaten ({arch}, KV-Type: {kvCacheType}) -> Layer: {activeKvLayers} (Global: {globalLayerCount}, SWA: {swaLayerCount}, Recurrent/SSM: {recurrentLayerCount}), Key/Val: {keyLenGlobal}/{valLenGlobal} -> KV: {rawKvCacheMB / 1024.0:F2} GB + Compute: {computeGraphMB / 1024.0:F2} GB = {totalContextMB / 1024.0:F2} GB")
        End If

        Return totalContextMB
    End Function

    ' Liest einen numerischen Metadaten-Wert (Double) aus dem Modell-JSON anhand des Namensuffixs.
    Private Function GetMetadataDouble(containerObj As JObject, keySuffix As String) As Double
        If containerObj Is Nothing Then Return 0
        For Each prop As JProperty In containerObj.Properties()
            Dim propNameLower As String = prop.Name.ToLower()

            If propNameLower.Contains(".vision.") OrElse propNameLower.Contains(".audio.") OrElse propNameLower.Contains(".indexer.") OrElse propNameLower.Contains("projector") Then
                Continue For
            End If

            If propNameLower.EndsWith("." & keySuffix.ToLower()) OrElse propNameLower = keySuffix.ToLower() Then
                If prop.Value.Type = JTokenType.Integer OrElse prop.Value.Type = JTokenType.Float Then
                    Return CDbl(prop.Value)
                ElseIf prop.Value.Type = JTokenType.Array Then
                    Dim arr As JArray = CType(prop.Value, JArray)
                    If arr.Count > 0 Then
                        Dim sum As Double = 0
                        Dim validCount As Integer = 0
                        For Each item As JToken In arr
                            Dim d As Double
                            If Double.TryParse(item.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, d) AndAlso d > 0 Then
                                sum += d
                                validCount += 1
                            End If
                        Next
                        If validCount > 0 Then Return sum / validCount
                    End If
                Else
                    Dim val As Double
                    If Double.TryParse(prop.Value.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, val) Then
                        Return val
                    End If
                End If
            End If

            If prop.Value.Type = JTokenType.Object Then
                Dim subVal As Long = CLng(GetMetadataDouble(CType(prop.Value, JObject), keySuffix))
                If subVal > 0 Then Return subVal
            End If
        Next
        Return 0
    End Function

    ' Liest ein numerisches Array (Liste von Doubles) aus dem Modell-JSON anhand des Namensuffixs.
    Private Function GetMetadataDoubleArray(containerObj As JObject, keySuffix As String) As List(Of Double)
        Dim result As New List(Of Double)()
        If containerObj Is Nothing Then Return result

        For Each prop As JProperty In containerObj.Properties()
            Dim propNameLower As String = prop.Name.ToLower()
            If propNameLower.Contains(".vision.") OrElse propNameLower.Contains(".audio.") OrElse propNameLower.Contains(".indexer.") OrElse propNameLower.Contains("projector") Then
                Continue For
            End If

            If propNameLower.EndsWith("." & keySuffix.ToLower()) OrElse propNameLower = keySuffix.ToLower() Then
                If prop.Value.Type = JTokenType.Array Then
                    For Each item As JToken In CType(prop.Value, JArray)
                        Dim d As Double
                        If Double.TryParse(item.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, d) Then
                            result.Add(d)
                        End If
                    Next
                    Return result
                Else
                    Dim d As Double
                    If Double.TryParse(prop.Value.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, d) Then
                        result.Add(d)
                        Return result
                    End If
                End If
            End If
        Next
        Return result
    End Function

    ' Liest ein Bool-Array (Liste von Booleans) aus dem Modell-JSON anhand des Namensuffixs.
    Private Function GetMetadataBoolArray(containerObj As JObject, keySuffix As String) As List(Of Boolean)
        Dim result As New List(Of Boolean)()
        If containerObj Is Nothing Then Return result

        For Each prop As JProperty In containerObj.Properties()
            Dim propNameLower As String = prop.Name.ToLower()
            If propNameLower.Contains(".vision.") OrElse propNameLower.Contains(".audio.") OrElse propNameLower.Contains(".indexer.") OrElse propNameLower.Contains("projector") Then
                Continue For
            End If

            If propNameLower.EndsWith("." & keySuffix.ToLower()) OrElse propNameLower = keySuffix.ToLower() Then
                If prop.Value.Type = JTokenType.Array Then
                    For Each item As JToken In CType(prop.Value, JArray)
                        Dim b As Boolean
                        If Boolean.TryParse(item.ToString(), b) Then
                            result.Add(b)
                        End If
                    Next
                    Return result
                End If
            End If
        Next
        Return result
    End Function

    ' Liest einen String-Metadatenwert aus dem Modell-JSON anhand des Namensuffixs.
    Private Function GetMetadataString(containerObj As JObject, keySuffix As String) As String
        If containerObj Is Nothing Then Return ""
        For Each prop As JProperty In containerObj.Properties()
            If prop.Name.EndsWith("." & keySuffix, StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(prop.Name, keySuffix, StringComparison.OrdinalIgnoreCase) Then
                Return prop.Value.ToString()
            End If
        Next
        Return ""
    End Function

    ' Parst eine Parameter-Größenangabe (z. B. "7.5 B") in eine Milliarden-Zahl.
    Private Function ParseParameterSize(paramStr As String) As Double
        If String.IsNullOrWhiteSpace(paramStr) Then Return 8.0
        Dim match = System.Text.RegularExpressions.Regex.Match(paramStr, "([\d\.]+)\s*B", System.Text.RegularExpressions.RegexOptions.IgnoreCase)
        If match.Success Then
            Dim val As Double
            If Double.TryParse(match.Groups(1).Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, val) Then
                Return val
            End If
        End If
        Return 8.0
    End Function
End Module
