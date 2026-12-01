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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Dim LayoutState2 As SiticoneNetCoreUI.SiticoneFlowPanel.LayoutState = New SiticoneNetCoreUI.SiticoneFlowPanel.LayoutState()
        Dim NavBarItem2 As SiticoneNetCoreUI.NavBarItem = New SiticoneNetCoreUI.NavBarItem()
        WebView21 = New Microsoft.Web.WebView2.WinForms.WebView2()
        SiticoneTextBox_host = New SiticoneNetCoreUI.SiticoneTextBox()
        SiticoneDropdown_model = New SiticoneNetCoreUI.SiticoneDropdown()
        SiticoneButton_get_llm = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneTextArea_prompt = New SiticoneNetCoreUI.SiticoneTextArea()
        SiticoneButton_file = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneTabControl_tab = New SiticoneNetCoreUI.SiticoneTabControl()
        TabPage_modelinfo = New TabPage()
        SiticoneAuraGroupBox_vram_calc = New SiticoneNetCoreUI.SiticoneAuraGroupBox()
        SiticoneLabel_kv_cache_type = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneDropdown_kv_cache_type = New SiticoneNetCoreUI.SiticoneDropdown()
        SiticoneLabel_vram1 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneDropdown_vram1 = New SiticoneNetCoreUI.SiticoneDropdown()
        SiticoneDropdown_vram_base1 = New SiticoneNetCoreUI.SiticoneDropdown()
        SiticoneLabel_vram_base1 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneLabel_vram = New SiticoneNetCoreUI.SiticoneLabel()
        PictureBox_vram_bar = New PictureBox()
        SiticoneDropdown_vram = New SiticoneNetCoreUI.SiticoneDropdown()
        SiticoneDropdown_calc_ctx = New SiticoneNetCoreUI.SiticoneDropdown()
        SiticoneLabel_num_ctx = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneDropdown_vram_base = New SiticoneNetCoreUI.SiticoneDropdown()
        SiticoneFlatPanel4 = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneLabel28 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneToggleSwitch_use_num_ctx = New SiticoneNetCoreUI.SiticoneToggleSwitch()
        SiticoneLabel_vram_base = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneAuraGroupBox_chip_model_out = New SiticoneNetCoreUI.SiticoneAuraGroupBox()
        SiticoneChip_model_info_Speech = New SiticoneNetCoreUI.SiticoneChip()
        SiticoneChip_model_info_Diffusion = New SiticoneNetCoreUI.SiticoneChip()
        SiticoneAuraGroupBox_chip_model_in = New SiticoneNetCoreUI.SiticoneAuraGroupBox()
        SiticoneChip_model_info_Vision = New SiticoneNetCoreUI.SiticoneChip()
        SiticoneChip_model_info_Audio = New SiticoneNetCoreUI.SiticoneChip()
        SiticoneAuraGroupBox_chip_model = New SiticoneNetCoreUI.SiticoneAuraGroupBox()
        SiticoneChip_model_info_Completion = New SiticoneNetCoreUI.SiticoneChip()
        SiticoneChip_model_info_Tools = New SiticoneNetCoreUI.SiticoneChip()
        SiticoneChip_model_info_Thinking = New SiticoneNetCoreUI.SiticoneChip()
        SiticoneChip_model_info_Embedding = New SiticoneNetCoreUI.SiticoneChip()
        SiticoneChip_model_info_insert = New SiticoneNetCoreUI.SiticoneChip()
        SiticoneChip_model_info_Decision = New SiticoneNetCoreUI.SiticoneChip()
        SiticoneChip_model_info_Rerank = New SiticoneNetCoreUI.SiticoneChip()
        SiticoneChip_model_info_Context = New SiticoneNetCoreUI.SiticoneChip()
        SplitContainer_model_info = New SplitContainer()
        SiticoneLabel_model_info_tags = New SiticoneNetCoreUI.SiticoneLabel()
        Scintilla_model_info = New ScintillaNET.Scintilla()
        SiticoneLabel_model_info_show = New SiticoneNetCoreUI.SiticoneLabel()
        Scintilla_model_info_request = New ScintillaNET.Scintilla()
        SiticoneButton_show_licence = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneLabel1_model_info_description = New SiticoneNetCoreUI.SiticoneLabel()
        TabPage_modelparameter = New TabPage()
        SiticoneFlatPanel6 = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneLabel7 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneToggleSwitch_speech_api_use = New SiticoneNetCoreUI.SiticoneToggleSwitch()
        SiticoneFlatPanel_trenn4 = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneFlatPanel5 = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneLabel10 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneToggleSwitch_stream_use = New SiticoneNetCoreUI.SiticoneToggleSwitch()
        SiticoneLabel27 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneDropdown_voice = New SiticoneNetCoreUI.SiticoneDropdown()
        SiticoneFlatPanel_trenn3 = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneFlatPanel_thinking_use = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneLabel_thinking_use = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneToggleSwitch_thinking_use = New SiticoneNetCoreUI.SiticoneToggleSwitch()
        SiticoneDropdown_thinking_use = New SiticoneNetCoreUI.SiticoneDropdown()
        SiticoneFlatPanel_trenn2 = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneLabel5 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneTextBox_timeout = New SiticoneNetCoreUI.SiticoneTextBox()
        SiticoneFlatPanel_trenn1 = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneFlatPanel_last_context = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneLabel_last_context = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneToggleSwitch_last_context = New SiticoneNetCoreUI.SiticoneToggleSwitch()
        SiticoneButton_save_context = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_load_context = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneFlatPanel_format_use = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneLabel_format_use = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneToggleSwitch_format_use = New SiticoneNetCoreUI.SiticoneToggleSwitch()
        SiticoneFlatPanel_system_use = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneLabel_system_use = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneToggleSwitch_system_use = New SiticoneNetCoreUI.SiticoneToggleSwitch()
        Scintilla_format = New ScintillaNET.Scintilla()
        SiticoneButton_link_content_prompt = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneTextArea_content_prompt = New SiticoneNetCoreUI.SiticoneTextArea()
        SiticoneLabel13 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneButton_link_output_format = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_link_system_prompt = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_link_options_parameter = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneLabel6 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneButton_load_parameter = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_save_parameter = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneLabel1 = New SiticoneNetCoreUI.SiticoneLabel()
        dgv_option = New DataGridView()
        SiticoneLabel4 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneTextArea_system = New SiticoneNetCoreUI.SiticoneTextArea()
        TabPage_tool = New TabPage()
        SiticoneFlatPanel_tools = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneLabel_tools = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneToggleSwitch_tools = New SiticoneNetCoreUI.SiticoneToggleSwitch()
        Scintilla_Tools_pythoncode = New ScintillaNET.Scintilla()
        SiticoneButton_link_tool_python_code = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_link_tool_system_prompt = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_resp_clp = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_load_tools = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_save_tools = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneTextArea_Tools_system = New SiticoneNetCoreUI.SiticoneTextArea()
        SiticoneLabel9 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneLabel8 = New SiticoneNetCoreUI.SiticoneLabel()
        TabPage_ragtool = New TabPage()
        SiticoneFlatPanel_ragtools = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneLabel_ragtools = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneToggleSwitch_ragtools = New SiticoneNetCoreUI.SiticoneToggleSwitch()
        SiticoneButton_link_rag_tool_system_prompt = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_load_rag = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_save_rag = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneTextArea_Rag_system = New SiticoneNetCoreUI.SiticoneTextArea()
        SiticoneLabel11 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneDropdown_delta_val = New SiticoneNetCoreUI.SiticoneDropdown()
        SiticoneLabel1_delta = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneButton_resp_clp_rag = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneLabel_HitCountVal = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneLabel_HitCount = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneLabel_SentencesCountVal = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneLabel_SentencesCount = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneButton_ragpath = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneLabel1_ragpath = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneTextBox_ragpath = New SiticoneNetCoreUI.SiticoneTextBox()
        TabPage_decision = New TabPage()
        SiticoneButton_load_decision = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_save_decision = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_link_decition_tool = New SiticoneNetCoreUI.SiticoneButton()
        Scintilla_Decision_Json = New ScintillaNET.Scintilla()
        SiticoneLabel26 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneFlatPanel_decisiontools = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneLabel_decisiontools = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneToggleSwitch_decisiontools = New SiticoneNetCoreUI.SiticoneToggleSwitch()
        TabPage_requestjson = New TabPage()
        Scintilla_Request_JSON = New ScintillaNET.Scintilla()
        TabPage_responsejson = New TabPage()
        Scintilla_Response_JSON = New ScintillaNET.Scintilla()
        TabPage_responsemd = New TabPage()
        Scintilla_response = New ScintillaNET.Scintilla()
        TabPage_responsehtml = New TabPage()
        TabPage_codeparameter = New TabPage()
        SiticoneButton_link_execute_list = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_load_execute = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_save_execute = New SiticoneNetCoreUI.SiticoneButton()
        dvg_execute = New DataGridView()
        SiticoneLabel2 = New SiticoneNetCoreUI.SiticoneLabel()
        TabPage_codeblock = New TabPage()
        SiticoneFlatPanel_UseShellExecute = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneLabel_UseShellExecute = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneToggleSwitch_UseShellExecute = New SiticoneNetCoreUI.SiticoneToggleSwitch()
        SiticoneButton_execute_run = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_code_save = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneLabel_runpath = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneSplitContainer_runcont = New SiticoneNetCoreUI.SiticoneSplitContainer()
        Scintilla_code_block = New ScintillaNET.Scintilla()
        SiticoneTextArea_run_output = New SiticoneNetCoreUI.SiticoneTextArea()
        SiticoneButton_code_run = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneDropdown_language = New SiticoneNetCoreUI.SiticoneDropdown()
        TabPage_sshbot = New TabPage()
        SiticoneButton_load_ssh = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_save_ssh = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_ssh_par = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneLabel25 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneLabel24 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneLabel23 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneLabel22 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneLabel21 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneLabel20 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneLabel19 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneLabel18 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneTextArea_ssh_response = New SiticoneNetCoreUI.SiticoneTextArea()
        SiticoneButton_ssh_response = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneLabel17 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneFlatPanel3 = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneLabel16 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneToggleSwitch_sshreinsert = New SiticoneNetCoreUI.SiticoneToggleSwitch()
        SiticoneTextBox_ssh_maxi = New SiticoneNetCoreUI.SiticoneTextBox()
        SiticoneFlatPanel2 = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneLabel14 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneToggleSwitch_sshautoexecute = New SiticoneNetCoreUI.SiticoneToggleSwitch()
        SiticoneTextBox_ssh_timeout = New SiticoneNetCoreUI.SiticoneTextBox()
        SiticoneTextBox_ssh_pwrequest = New SiticoneNetCoreUI.SiticoneTextBox()
        SiticoneTextBox_ssh_sudopw = New SiticoneNetCoreUI.SiticoneTextBox()
        SiticoneTextBox_ssh_regex = New SiticoneNetCoreUI.SiticoneTextBox()
        SiticoneButton_test = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneTextBox_ssh_pw = New SiticoneNetCoreUI.SiticoneTextBox()
        SiticoneTextBox_ssh_user = New SiticoneNetCoreUI.SiticoneTextBox()
        SiticoneTextBox_ssh_address = New SiticoneNetCoreUI.SiticoneTextBox()
        SiticoneButton_connectssh = New SiticoneNetCoreUI.SiticoneButton()
        WebViewTerminal = New Microsoft.Web.WebView2.WinForms.WebView2()
        SiticoneFlatPanel1 = New SiticoneNetCoreUI.SiticoneFlatPanel()
        SiticoneLabel15 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneToggleSwitch_sshbot = New SiticoneNetCoreUI.SiticoneToggleSwitch()
        SiticoneButton_ssh_system = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneLabel3 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneTextArea_ssh_system = New SiticoneNetCoreUI.SiticoneTextArea()
        ToolTip1 = New ToolTip(components)
        SiticoneDropdown_default = New SiticoneNetCoreUI.SiticoneDropdown()
        SiticoneButton_preload = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneToggleSwitch_test = New SiticoneNetCoreUI.SiticoneToggleSwitch()
        SiticoneDropdown_wisperlang = New SiticoneNetCoreUI.SiticoneDropdown()
        SiticoneTextBox_apikey = New SiticoneNetCoreUI.SiticoneTextBox()
        SiticoneButton_manage_servers = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneLabel_host = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneButton_HTMLtoPDF = New SiticoneNetCoreUI.SiticoneButton()
        SiticonePanel_prompt = New SiticoneNetCoreUI.SiticonePanel()
        SiticonePanel_prompt_action = New SiticoneNetCoreUI.SiticonePanel()
        SiticonehLineProgress_llm_timeout = New SiticoneNetCoreUI.SiticoneHLineProgress()
        SiticoneButton_wisper = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_audio = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_clear_prompt = New SiticoneNetCoreUI.SiticoneButton()
        SiticonePlayPauseButton_request = New SiticoneNetCoreUI.SiticonePlayPauseButton()
        SiticoneButton_screenshot = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_timing = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_show_thinking = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneFlowPanel_prompt_filecontent = New SiticoneNetCoreUI.SiticoneFlowPanel()
        MySiticoneLicenseSettings1 = New SiticoneNetCoreUI.MySiticoneLicenseSettings()
        SiticoneLabel_default = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneLabel_test = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneNavbar_tab = New SiticoneNetCoreUI.SiticoneNavbar()
        SiticonePanel_dock = New SiticoneNetCoreUI.SiticonePanel()
        SiticonePanel_dockright = New SiticoneNetCoreUI.SiticonePanel()
        SiticonePanel_Header = New SiticoneNetCoreUI.SiticonePanel()
        SiticoneButton_chat_save = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_chat_load = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_nav_clear = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_LLM = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_nav_r = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_nav_l = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_hamburg = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton4_close1 = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_max1 = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneButton_min1 = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneDragForm_Header = New SiticoneNetCoreUI.SiticoneDragForm()
        SiticoneBorderlessForm1 = New SiticoneNetCoreUI.SiticoneBorderlessForm(components)
        SiticonePanel_llm_setting = New SiticoneNetCoreUI.SiticonePanel()
        SiticoneLabel29 = New SiticoneNetCoreUI.SiticoneLabel()
        SiticoneButton_show_ollama_ps = New SiticoneNetCoreUI.SiticoneButton()
        SiticoneLabel_whisperlang = New SiticoneNetCoreUI.SiticoneLabel()
        Timer_LLM_progress = New Timer(components)
        CType(WebView21, ComponentModel.ISupportInitialize).BeginInit()
        SiticoneTabControl_tab.SuspendLayout()
        TabPage_modelinfo.SuspendLayout()
        SiticoneAuraGroupBox_vram_calc.SuspendLayout()
        CType(PictureBox_vram_bar, ComponentModel.ISupportInitialize).BeginInit()
        SiticoneFlatPanel4.SuspendLayout()
        SiticoneAuraGroupBox_chip_model_out.SuspendLayout()
        SiticoneAuraGroupBox_chip_model_in.SuspendLayout()
        SiticoneAuraGroupBox_chip_model.SuspendLayout()
        CType(SplitContainer_model_info, ComponentModel.ISupportInitialize).BeginInit()
        SplitContainer_model_info.Panel1.SuspendLayout()
        SplitContainer_model_info.Panel2.SuspendLayout()
        SplitContainer_model_info.SuspendLayout()
        TabPage_modelparameter.SuspendLayout()
        SiticoneFlatPanel6.SuspendLayout()
        SiticoneFlatPanel_trenn4.SuspendLayout()
        SiticoneFlatPanel5.SuspendLayout()
        SiticoneFlatPanel_trenn3.SuspendLayout()
        SiticoneFlatPanel_thinking_use.SuspendLayout()
        SiticoneFlatPanel_trenn2.SuspendLayout()
        SiticoneFlatPanel_trenn1.SuspendLayout()
        SiticoneFlatPanel_last_context.SuspendLayout()
        SiticoneFlatPanel_format_use.SuspendLayout()
        SiticoneFlatPanel_system_use.SuspendLayout()
        CType(dgv_option, ComponentModel.ISupportInitialize).BeginInit()
        TabPage_tool.SuspendLayout()
        SiticoneFlatPanel_tools.SuspendLayout()
        TabPage_ragtool.SuspendLayout()
        SiticoneFlatPanel_ragtools.SuspendLayout()
        TabPage_decision.SuspendLayout()
        SiticoneFlatPanel_decisiontools.SuspendLayout()
        TabPage_requestjson.SuspendLayout()
        TabPage_responsejson.SuspendLayout()
        TabPage_responsemd.SuspendLayout()
        TabPage_responsehtml.SuspendLayout()
        TabPage_codeparameter.SuspendLayout()
        CType(dvg_execute, ComponentModel.ISupportInitialize).BeginInit()
        TabPage_codeblock.SuspendLayout()
        SiticoneFlatPanel_UseShellExecute.SuspendLayout()
        CType(SiticoneSplitContainer_runcont, ComponentModel.ISupportInitialize).BeginInit()
        SiticoneSplitContainer_runcont.Panel1.SuspendLayout()
        SiticoneSplitContainer_runcont.Panel2.SuspendLayout()
        SiticoneSplitContainer_runcont.SuspendLayout()
        TabPage_sshbot.SuspendLayout()
        SiticoneFlatPanel3.SuspendLayout()
        SiticoneFlatPanel2.SuspendLayout()
        CType(WebViewTerminal, ComponentModel.ISupportInitialize).BeginInit()
        SiticoneFlatPanel1.SuspendLayout()
        SiticonePanel_prompt.SuspendLayout()
        SiticonePanel_prompt_action.SuspendLayout()
        SiticonePanel_dock.SuspendLayout()
        SiticonePanel_dockright.SuspendLayout()
        SiticonePanel_Header.SuspendLayout()
        SiticonePanel_llm_setting.SuspendLayout()
        SuspendLayout()
        ' 
        ' WebView21
        ' 
        WebView21.AllowExternalDrop = True
        WebView21.CreationProperties = Nothing
        WebView21.DefaultBackgroundColor = Color.White
        WebView21.Dock = DockStyle.Fill
        WebView21.Location = New Point(3, 3)
        WebView21.Name = "WebView21"
        WebView21.Size = New Size(1449, 638)
        WebView21.TabIndex = 0
        WebView21.ZoomFactor = 1.1R
        ' 
        ' SiticoneTextBox_host
        ' 
        SiticoneTextBox_host.AccessibleDescription = "A customizable text input field."
        SiticoneTextBox_host.AccessibleName = "Text Box"
        SiticoneTextBox_host.AccessibleRole = AccessibleRole.Text
        SiticoneTextBox_host.BackColor = Color.Transparent
        SiticoneTextBox_host.BlinkCount = 3
        SiticoneTextBox_host.BlinkShadow = False
        SiticoneTextBox_host.BorderColor1 = Color.LightSlateGray
        SiticoneTextBox_host.BorderColor2 = Color.LightSlateGray
        SiticoneTextBox_host.BorderFocusColor1 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_host.BorderFocusColor2 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_host.CanShake = True
        SiticoneTextBox_host.ContinuousBlink = False
        SiticoneTextBox_host.CornerRadiusBottomLeft = 8
        SiticoneTextBox_host.CornerRadiusBottomRight = 8
        SiticoneTextBox_host.CornerRadiusTopLeft = 8
        SiticoneTextBox_host.CornerRadiusTopRight = 8
        SiticoneTextBox_host.CursorBlinkRate = 500
        SiticoneTextBox_host.CursorColor = Color.Black
        SiticoneTextBox_host.CursorHeight = 26
        SiticoneTextBox_host.CursorOffset = 0
        SiticoneTextBox_host.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid
        SiticoneTextBox_host.CursorWidth = 1
        SiticoneTextBox_host.DisabledBackColor = Color.WhiteSmoke
        SiticoneTextBox_host.DisabledBorderColor = Color.LightGray
        SiticoneTextBox_host.DisabledTextColor = Color.Gray
        SiticoneTextBox_host.EnableDropShadow = False
        SiticoneTextBox_host.FillColor1 = Color.AliceBlue
        SiticoneTextBox_host.FillColor2 = Color.AliceBlue
        SiticoneTextBox_host.Font = New Font("Segoe UI", 9.5F)
        SiticoneTextBox_host.ForeColor = Color.DimGray
        SiticoneTextBox_host.HoverBorderColor1 = Color.Gray
        SiticoneTextBox_host.HoverBorderColor2 = Color.Gray
        SiticoneTextBox_host.IsEnabled = True
        SiticoneTextBox_host.Location = New Point(15, 24)
        SiticoneTextBox_host.Name = "SiticoneTextBox_host"
        SiticoneTextBox_host.PlaceholderColor = Color.Gray
        SiticoneTextBox_host.PlaceholderText = "Enter Ollama Address:"
        SiticoneTextBox_host.ReadOnlyBorderColor1 = Color.LightGray
        SiticoneTextBox_host.ReadOnlyBorderColor2 = Color.LightGray
        SiticoneTextBox_host.ReadOnlyFillColor1 = Color.WhiteSmoke
        SiticoneTextBox_host.ReadOnlyFillColor2 = Color.WhiteSmoke
        SiticoneTextBox_host.ReadOnlyPlaceholderColor = Color.DarkGray
        SiticoneTextBox_host.SelectionBackColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_host.ShadowAnimationDuration = 1
        SiticoneTextBox_host.ShadowBlur = 10
        SiticoneTextBox_host.ShadowColor = Color.FromArgb(CByte(15), CByte(0), CByte(0), CByte(0))
        SiticoneTextBox_host.Size = New Size(259, 30)
        SiticoneTextBox_host.SolidBorderColor = Color.LightSlateGray
        SiticoneTextBox_host.SolidBorderFocusColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_host.SolidBorderHoverColor = Color.Gray
        SiticoneTextBox_host.SolidFillColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneTextBox_host.TabIndex = 14
        SiticoneTextBox_host.Text = "localhost:11434"
        SiticoneTextBox_host.TextPadding = New Padding(16, 0, 6, 0)
        ToolTip1.SetToolTip(SiticoneTextBox_host, "Specifies the host address and port of the Ollama server (e.g., localhost:11434 or 192.168.1.100:11434).")
        SiticoneTextBox_host.ValidationErrorMessage = "Invalid input."
        SiticoneTextBox_host.ValidationFunction = Nothing
        ' 
        ' SiticoneDropdown_model
        ' 
        SiticoneDropdown_model.AllowMultipleSelection = False
        SiticoneDropdown_model.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        SiticoneDropdown_model.BackColor = Color.LightGray
        SiticoneDropdown_model.BorderColor = Color.Gray
        SiticoneDropdown_model.CanBeep = False
        SiticoneDropdown_model.CanShake = True
        SiticoneDropdown_model.CornerRadius = 10
        SiticoneDropdown_model.DataSource = Nothing
        SiticoneDropdown_model.DisplayMember = Nothing
        SiticoneDropdown_model.DropdownBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        SiticoneDropdown_model.DropdownWidth = 0
        SiticoneDropdown_model.DropShadowEnabled = False
        SiticoneDropdown_model.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        SiticoneDropdown_model.ForeColor = Color.FromArgb(CByte(30), CByte(30), CByte(30))
        SiticoneDropdown_model.HoveredItemBackColor = Color.FromArgb(CByte(210), CByte(210), CByte(210))
        SiticoneDropdown_model.HoveredItemTextColor = Color.Black
        SiticoneDropdown_model.IsReadonly = False
        SiticoneDropdown_model.ItemHeight = 30
        SiticoneDropdown_model.Location = New Point(184, 0)
        SiticoneDropdown_model.MaxDropDownItems = 15
        SiticoneDropdown_model.Name = "SiticoneDropdown_model"
        SiticoneDropdown_model.NotFoundBackColor = Color.Transparent
        SiticoneDropdown_model.NotFoundFont = Nothing
        SiticoneDropdown_model.NotFoundTextColor = Color.Gray
        SiticoneDropdown_model.PlaceholderColor = Color.FromArgb(CByte(140), CByte(140), CByte(140))
        SiticoneDropdown_model.PlaceholderDisappearsOnFocus = False
        SiticoneDropdown_model.PlaceholderText = "Select a model"
        SiticoneDropdown_model.SearchTextColor = Color.Black
        SiticoneDropdown_model.SearchTextFont = Nothing
        SiticoneDropdown_model.SelectedIndex = -1
        SiticoneDropdown_model.SelectedItem = Nothing
        SiticoneDropdown_model.SelectedItemBackColor = Color.FromArgb(CByte(50), CByte(50), CByte(50))
        SiticoneDropdown_model.SelectedItemTextColor = Color.White
        SiticoneDropdown_model.SelectedValue = Nothing
        SiticoneDropdown_model.Size = New Size(1163, 35)
        SiticoneDropdown_model.TabIndex = 15
        ToolTip1.SetToolTip(SiticoneDropdown_model, "Selects which LLM (Large Language Model) to use for your prompts and conversations.")
        SiticoneDropdown_model.UnselectedItemTextColor = Color.FromArgb(CByte(30), CByte(30), CByte(30))
        SiticoneDropdown_model.ValueMember = Nothing
        ' 
        ' SiticoneButton_get_llm
        ' 
        SiticoneButton_get_llm.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_get_llm.AccessibleName = "Get LLM List"
        SiticoneButton_get_llm.AutoSizeBasedOnText = False
        SiticoneButton_get_llm.BackColor = Color.Transparent
        SiticoneButton_get_llm.BadgeBackColor = Color.Red
        SiticoneButton_get_llm.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_get_llm.BadgeValue = 0
        SiticoneButton_get_llm.BadgeValueForeColor = Color.White
        SiticoneButton_get_llm.BorderColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_get_llm.BorderWidth = 2
        SiticoneButton_get_llm.ButtonBackColor = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneButton_get_llm.ButtonImage = Nothing
        SiticoneButton_get_llm.ButtonTextLeftPadding = 0
        SiticoneButton_get_llm.CanBeep = True
        SiticoneButton_get_llm.CanGlow = True
        SiticoneButton_get_llm.CanShake = True
        SiticoneButton_get_llm.ContextMenuStripEx = Nothing
        SiticoneButton_get_llm.CornerRadiusBottomLeft = 8
        SiticoneButton_get_llm.CornerRadiusBottomRight = 8
        SiticoneButton_get_llm.CornerRadiusTopLeft = 8
        SiticoneButton_get_llm.CornerRadiusTopRight = 8
        SiticoneButton_get_llm.CustomCursor = Cursors.Default
        SiticoneButton_get_llm.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_get_llm.EnableLongPress = False
        SiticoneButton_get_llm.EnablePressAnimation = True
        SiticoneButton_get_llm.EnableRippleEffect = True
        SiticoneButton_get_llm.EnableShadow = True
        SiticoneButton_get_llm.EnableTextWrapping = False
        SiticoneButton_get_llm.Font = New Font("Segoe UI", 9F)
        SiticoneButton_get_llm.GlowColor = Color.FromArgb(CByte(30), CByte(110), CByte(178), CByte(230))
        SiticoneButton_get_llm.GlowIntensity = 100
        SiticoneButton_get_llm.GlowRadius = 20F
        SiticoneButton_get_llm.GradientBackground = False
        SiticoneButton_get_llm.GradientColor = Color.FromArgb(CByte(255), CByte(77), CByte(146))
        SiticoneButton_get_llm.GradientMode = Drawing2D.LinearGradientMode.ForwardDiagonal
        SiticoneButton_get_llm.HintText = Nothing
        SiticoneButton_get_llm.HoverBackColor = Color.FromArgb(CByte(40), CByte(130), CByte(240))
        SiticoneButton_get_llm.HoverFontStyle = FontStyle.Regular
        SiticoneButton_get_llm.HoverTextColor = Color.White
        SiticoneButton_get_llm.HoverTransitionDuration = 250
        SiticoneButton_get_llm.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_get_llm.ImagePadding = 5
        SiticoneButton_get_llm.ImageSize = New Size(16, 16)
        SiticoneButton_get_llm.IsRadial = False
        SiticoneButton_get_llm.IsReadOnly = False
        SiticoneButton_get_llm.IsToggleButton = False
        SiticoneButton_get_llm.IsToggled = False
        SiticoneButton_get_llm.Location = New Point(583, 24)
        SiticoneButton_get_llm.LongPressDurationMS = 1000
        SiticoneButton_get_llm.Name = "SiticoneButton_get_llm"
        SiticoneButton_get_llm.NormalFontStyle = FontStyle.Regular
        SiticoneButton_get_llm.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_get_llm.ParticleCount = 15
        SiticoneButton_get_llm.PressAnimationScale = 0.97F
        SiticoneButton_get_llm.PressedBackColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_get_llm.PressedFontStyle = FontStyle.Regular
        SiticoneButton_get_llm.PressTransitionDuration = 150
        SiticoneButton_get_llm.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_get_llm.RippleColor = Color.White
        SiticoneButton_get_llm.RippleOpacity = 0.2F
        SiticoneButton_get_llm.RippleRadiusMultiplier = 0.6F
        SiticoneButton_get_llm.ShadowBlur = 5
        SiticoneButton_get_llm.ShadowColor = Color.FromArgb(CByte(50), CByte(0), CByte(64), CByte(128))
        SiticoneButton_get_llm.ShadowOffset = New Point(0, 2)
        SiticoneButton_get_llm.ShakeDuration = 500
        SiticoneButton_get_llm.ShakeIntensity = 5
        SiticoneButton_get_llm.Size = New Size(107, 30)
        SiticoneButton_get_llm.TabIndex = 30
        SiticoneButton_get_llm.Text = "Get LLM List"
        SiticoneButton_get_llm.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_get_llm.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_get_llm, "Connects to the Ollama host to fetch the list of currently installed models and the active server version.")
        SiticoneButton_get_llm.TooltipText = Nothing
        SiticoneButton_get_llm.UseAdvancedRendering = True
        SiticoneButton_get_llm.UseParticles = False
        ' 
        ' SiticoneTextArea_prompt
        ' 
        SiticoneTextArea_prompt.BackColor = Color.LightGray
        SiticoneTextArea_prompt.BorderStyle = BorderStyle.None
        SiticoneTextArea_prompt.Dock = DockStyle.Top
        SiticoneTextArea_prompt.Font = New Font("Cascadia Mono", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        SiticoneTextArea_prompt.Location = New Point(10, 10)
        SiticoneTextArea_prompt.Margin = New Padding(5)
        SiticoneTextArea_prompt.MinimumSize = New Size(100, 10)
        SiticoneTextArea_prompt.Multiline = True
        SiticoneTextArea_prompt.Name = "SiticoneTextArea_prompt"
        SiticoneTextArea_prompt.PlaceholderText = "Write Prompt here..."
        SiticoneTextArea_prompt.ScrollBars = ScrollBars.Vertical
        SiticoneTextArea_prompt.Size = New Size(1513, 36)
        SiticoneTextArea_prompt.TabIndex = 17
        ' 
        ' SiticoneButton_file
        ' 
        SiticoneButton_file.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_file.AccessibleName = ""
        SiticoneButton_file.AutoSizeBasedOnText = False
        SiticoneButton_file.BackColor = Color.Transparent
        SiticoneButton_file.BadgeBackColor = Color.Red
        SiticoneButton_file.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_file.BadgeValue = 0
        SiticoneButton_file.BadgeValueForeColor = Color.White
        SiticoneButton_file.BorderColor = Color.Transparent
        SiticoneButton_file.BorderWidth = 2
        SiticoneButton_file.ButtonBackColor = Color.Transparent
        SiticoneButton_file.ButtonImage = My.Resources.Resource_pic.paperclip_32
        SiticoneButton_file.ButtonTextLeftPadding = 0
        SiticoneButton_file.CanBeep = True
        SiticoneButton_file.CanGlow = False
        SiticoneButton_file.CanShake = True
        SiticoneButton_file.ContextMenuStripEx = Nothing
        SiticoneButton_file.CornerRadiusBottomLeft = 8
        SiticoneButton_file.CornerRadiusBottomRight = 8
        SiticoneButton_file.CornerRadiusTopLeft = 8
        SiticoneButton_file.CornerRadiusTopRight = 8
        SiticoneButton_file.CustomCursor = Cursors.Default
        SiticoneButton_file.DisabledTextColor = Color.Transparent
        SiticoneButton_file.EnableLongPress = False
        SiticoneButton_file.EnablePressAnimation = True
        SiticoneButton_file.EnableRippleEffect = True
        SiticoneButton_file.EnableShadow = False
        SiticoneButton_file.EnableTextWrapping = False
        SiticoneButton_file.Font = New Font("Segoe UI", 9F)
        SiticoneButton_file.GlowColor = Color.FromArgb(CByte(30), CByte(110), CByte(178), CByte(230))
        SiticoneButton_file.GlowIntensity = 100
        SiticoneButton_file.GlowRadius = 20F
        SiticoneButton_file.GradientBackground = False
        SiticoneButton_file.GradientColor = Color.FromArgb(CByte(255), CByte(77), CByte(146))
        SiticoneButton_file.GradientMode = Drawing2D.LinearGradientMode.ForwardDiagonal
        SiticoneButton_file.HintText = Nothing
        SiticoneButton_file.HoverBackColor = Color.WhiteSmoke
        SiticoneButton_file.HoverFontStyle = FontStyle.Regular
        SiticoneButton_file.HoverTextColor = Color.White
        SiticoneButton_file.HoverTransitionDuration = 250
        SiticoneButton_file.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_file.ImagePadding = 0
        SiticoneButton_file.ImageSize = New Size(32, 32)
        SiticoneButton_file.IsRadial = False
        SiticoneButton_file.IsReadOnly = False
        SiticoneButton_file.IsToggleButton = False
        SiticoneButton_file.IsToggled = False
        SiticoneButton_file.Location = New Point(-6, 1)
        SiticoneButton_file.LongPressDurationMS = 1000
        SiticoneButton_file.Name = "SiticoneButton_file"
        SiticoneButton_file.NormalFontStyle = FontStyle.Regular
        SiticoneButton_file.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_file.ParticleCount = 15
        SiticoneButton_file.PressAnimationScale = 0.97F
        SiticoneButton_file.PressedBackColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_file.PressedFontStyle = FontStyle.Regular
        SiticoneButton_file.PressTransitionDuration = 150
        SiticoneButton_file.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_file.RippleColor = Color.White
        SiticoneButton_file.RippleOpacity = 0.2F
        SiticoneButton_file.RippleRadiusMultiplier = 0.6F
        SiticoneButton_file.ShadowBlur = 5
        SiticoneButton_file.ShadowColor = Color.FromArgb(CByte(50), CByte(0), CByte(64), CByte(128))
        SiticoneButton_file.ShadowOffset = New Point(0, 2)
        SiticoneButton_file.ShakeDuration = 500
        SiticoneButton_file.ShakeIntensity = 5
        SiticoneButton_file.Size = New Size(32, 32)
        SiticoneButton_file.TabIndex = 16
        SiticoneButton_file.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_file.TextColor = Color.White
        SiticoneButton_file.TooltipText = "Add File to Prompt Content"
        SiticoneButton_file.UseAdvancedRendering = True
        SiticoneButton_file.UseParticles = False
        ' 
        ' SiticoneTabControl_tab
        ' 
        SiticoneTabControl_tab.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        SiticoneTabControl_tab.BorderColor = Color.Transparent
        SiticoneTabControl_tab.BorderWidth = 1
        SiticoneTabControl_tab.CloseButtonColor = Color.Gray
        SiticoneTabControl_tab.CloseButtonHoverColor = Color.Red
        SiticoneTabControl_tab.CloseButtonSymbolPadding = 0.25F
        SiticoneTabControl_tab.CloseButtonThickness = 1.8F
        SiticoneTabControl_tab.ContextMenuFont = New Font("Segoe UI", 10F)
        SiticoneTabControl_tab.Controls.Add(TabPage_modelinfo)
        SiticoneTabControl_tab.Controls.Add(TabPage_modelparameter)
        SiticoneTabControl_tab.Controls.Add(TabPage_tool)
        SiticoneTabControl_tab.Controls.Add(TabPage_ragtool)
        SiticoneTabControl_tab.Controls.Add(TabPage_decision)
        SiticoneTabControl_tab.Controls.Add(TabPage_requestjson)
        SiticoneTabControl_tab.Controls.Add(TabPage_responsejson)
        SiticoneTabControl_tab.Controls.Add(TabPage_responsemd)
        SiticoneTabControl_tab.Controls.Add(TabPage_responsehtml)
        SiticoneTabControl_tab.Controls.Add(TabPage_codeparameter)
        SiticoneTabControl_tab.Controls.Add(TabPage_codeblock)
        SiticoneTabControl_tab.Controls.Add(TabPage_sshbot)
        SiticoneTabControl_tab.DragIndicatorColor = Color.FromArgb(CByte(25), CByte(118), CByte(210))
        SiticoneTabControl_tab.Font = New Font("Segoe UI", 10F)
        SiticoneTabControl_tab.GhostBackColor = Color.FromArgb(CByte(20), CByte(34), CByte(30), CByte(65))
        SiticoneTabControl_tab.GhostForeColor = Color.FromArgb(CByte(180), CByte(0), CByte(0), CByte(0))
        SiticoneTabControl_tab.ItemSize = New Size(148, 50)
        SiticoneTabControl_tab.Location = New Point(0, 0)
        SiticoneTabControl_tab.Name = "SiticoneTabControl_tab"
        SiticoneTabControl_tab.PinIconHoverColor = Color.DarkGray
        SiticoneTabControl_tab.PinIconSize = 32
        SiticoneTabControl_tab.PinnedIconColor = Color.FromArgb(CByte(30), CByte(136), CByte(229))
        SiticoneTabControl_tab.RippleColor = Color.LightGray
        SiticoneTabControl_tab.SelectedIndex = 0
        SiticoneTabControl_tab.SelectedTabBackColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneTabControl_tab.SelectedTabFont = New Font("Segoe UI", 10F, FontStyle.Bold)
        SiticoneTabControl_tab.SelectedTabIndicatorColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneTabControl_tab.SelectedTabIndicatorHeight = 7
        SiticoneTabControl_tab.SelectedTextColor = Color.MediumBlue
        SiticoneTabControl_tab.SeparatorLineColor = Color.FromArgb(CByte(0), CByte(0), CByte(0))
        SiticoneTabControl_tab.SeparatorLineOpacity = 0.4F
        SiticoneTabControl_tab.ShowSeparatorLine = True
        SiticoneTabControl_tab.ShowToolTips = True
        SiticoneTabControl_tab.Size = New Size(1463, 702)
        SiticoneTabControl_tab.SizeMode = TabSizeMode.Fixed
        SiticoneTabControl_tab.TabImagePadding = 3
        SiticoneTabControl_tab.TabImageSize = 32
        SiticoneTabControl_tab.TabImageTextGap = 2
        SiticoneTabControl_tab.TabIndex = 23
        SiticoneTabControl_tab.TabWidth = 148
        SiticoneTabControl_tab.UnpinnedIconColor = Color.Gray
        SiticoneTabControl_tab.UnselectedTabColor = Color.Transparent
        SiticoneTabControl_tab.UnselectedTextColor = Color.Gray
        ' 
        ' TabPage_modelinfo
        ' 
        TabPage_modelinfo.BackColor = Color.WhiteSmoke
        TabPage_modelinfo.Controls.Add(SiticoneAuraGroupBox_vram_calc)
        TabPage_modelinfo.Controls.Add(SiticoneAuraGroupBox_chip_model_out)
        TabPage_modelinfo.Controls.Add(SiticoneAuraGroupBox_chip_model_in)
        TabPage_modelinfo.Controls.Add(SiticoneAuraGroupBox_chip_model)
        TabPage_modelinfo.Controls.Add(SplitContainer_model_info)
        TabPage_modelinfo.Controls.Add(SiticoneButton_show_licence)
        TabPage_modelinfo.Controls.Add(SiticoneLabel1_model_info_description)
        TabPage_modelinfo.Location = New Point(4, 54)
        TabPage_modelinfo.Name = "TabPage_modelinfo"
        TabPage_modelinfo.Padding = New Padding(3)
        TabPage_modelinfo.Size = New Size(1455, 644)
        SiticoneTabControl_tab.SetTabImage(TabPage_modelinfo, My.Resources.Resource_svg.Model_Info)
        TabPage_modelinfo.TabIndex = 5
        TabPage_modelinfo.Text = "Model Info"
        ' 
        ' SiticoneAuraGroupBox_vram_calc
        ' 
        SiticoneAuraGroupBox_vram_calc.AccentLineColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneAuraGroupBox_vram_calc.BackColor = Color.Transparent
        SiticoneAuraGroupBox_vram_calc.BorderColor = Color.FromArgb(CByte(201), CByte(207), CByte(216))
        SiticoneAuraGroupBox_vram_calc.Controls.Add(SiticoneLabel_kv_cache_type)
        SiticoneAuraGroupBox_vram_calc.Controls.Add(SiticoneDropdown_kv_cache_type)
        SiticoneAuraGroupBox_vram_calc.Controls.Add(SiticoneLabel_vram1)
        SiticoneAuraGroupBox_vram_calc.Controls.Add(SiticoneDropdown_vram1)
        SiticoneAuraGroupBox_vram_calc.Controls.Add(SiticoneDropdown_vram_base1)
        SiticoneAuraGroupBox_vram_calc.Controls.Add(SiticoneLabel_vram_base1)
        SiticoneAuraGroupBox_vram_calc.Controls.Add(SiticoneLabel_vram)
        SiticoneAuraGroupBox_vram_calc.Controls.Add(PictureBox_vram_bar)
        SiticoneAuraGroupBox_vram_calc.Controls.Add(SiticoneDropdown_vram)
        SiticoneAuraGroupBox_vram_calc.Controls.Add(SiticoneDropdown_calc_ctx)
        SiticoneAuraGroupBox_vram_calc.Controls.Add(SiticoneLabel_num_ctx)
        SiticoneAuraGroupBox_vram_calc.Controls.Add(SiticoneDropdown_vram_base)
        SiticoneAuraGroupBox_vram_calc.Controls.Add(SiticoneFlatPanel4)
        SiticoneAuraGroupBox_vram_calc.Controls.Add(SiticoneLabel_vram_base)
        SiticoneAuraGroupBox_vram_calc.FillColor = Color.White
        SiticoneAuraGroupBox_vram_calc.HeaderColor1 = Color.FromArgb(CByte(240), CByte(242), CByte(245))
        SiticoneAuraGroupBox_vram_calc.HeaderColor2 = Color.FromArgb(CByte(224), CByte(228), CByte(233))
        SiticoneAuraGroupBox_vram_calc.Location = New Point(6, 154)
        SiticoneAuraGroupBox_vram_calc.Name = "SiticoneAuraGroupBox_vram_calc"
        SiticoneAuraGroupBox_vram_calc.Padding = New Padding(8, 40, 8, 8)
        SiticoneAuraGroupBox_vram_calc.Size = New Size(1442, 179)
        SiticoneAuraGroupBox_vram_calc.TabIndex = 74
        SiticoneAuraGroupBox_vram_calc.Text = "VRAM Calculator"
        SiticoneAuraGroupBox_vram_calc.TitleFont = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        SiticoneAuraGroupBox_vram_calc.TitleTextColor = Color.FromArgb(CByte(55), CByte(65), CByte(81))
        ' 
        ' SiticoneLabel_kv_cache_type
        ' 
        SiticoneLabel_kv_cache_type.BackColor = Color.Transparent
        SiticoneLabel_kv_cache_type.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_kv_cache_type.Location = New Point(974, 83)
        SiticoneLabel_kv_cache_type.Name = "SiticoneLabel_kv_cache_type"
        SiticoneLabel_kv_cache_type.Size = New Size(157, 21)
        SiticoneLabel_kv_cache_type.TabIndex = 74
        SiticoneLabel_kv_cache_type.Text = "Ollama KV Cache Type:"
        ' 
        ' SiticoneDropdown_kv_cache_type
        ' 
        SiticoneDropdown_kv_cache_type.AllowMultipleSelection = False
        SiticoneDropdown_kv_cache_type.BackColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneDropdown_kv_cache_type.BorderColor = Color.Gray
        SiticoneDropdown_kv_cache_type.BorderSize = 2
        SiticoneDropdown_kv_cache_type.CanBeep = False
        SiticoneDropdown_kv_cache_type.CanShake = True
        SiticoneDropdown_kv_cache_type.CornerRadius = 8
        SiticoneDropdown_kv_cache_type.DataSource = Nothing
        SiticoneDropdown_kv_cache_type.DisplayMember = Nothing
        SiticoneDropdown_kv_cache_type.DropdownBackColor = Color.White
        SiticoneDropdown_kv_cache_type.DropdownCornerRadius = 8
        SiticoneDropdown_kv_cache_type.DropdownWidth = 0
        SiticoneDropdown_kv_cache_type.DropShadowEnabled = False
        SiticoneDropdown_kv_cache_type.Font = New Font("Segoe UI", 10F)
        SiticoneDropdown_kv_cache_type.ForeColor = Color.DimGray
        SiticoneDropdown_kv_cache_type.HoveredItemBackColor = Color.LightGray
        SiticoneDropdown_kv_cache_type.HoveredItemTextColor = Color.Black
        SiticoneDropdown_kv_cache_type.IsReadonly = False
        SiticoneDropdown_kv_cache_type.ItemHeight = 30
        SiticoneDropdown_kv_cache_type.Items.AddRange(New String() {"q4_0", "q8_0", "f16"})
        SiticoneDropdown_kv_cache_type.Location = New Point(1138, 77)
        SiticoneDropdown_kv_cache_type.MaxDropDownItems = 8
        SiticoneDropdown_kv_cache_type.Name = "SiticoneDropdown_kv_cache_type"
        SiticoneDropdown_kv_cache_type.NotFoundBackColor = Color.Transparent
        SiticoneDropdown_kv_cache_type.NotFoundFont = Nothing
        SiticoneDropdown_kv_cache_type.NotFoundTextColor = Color.Gray
        SiticoneDropdown_kv_cache_type.PlaceholderColor = Color.Gray
        SiticoneDropdown_kv_cache_type.PlaceholderDisappearsOnFocus = False
        SiticoneDropdown_kv_cache_type.PlaceholderText = "Select KV Cache Type"
        SiticoneDropdown_kv_cache_type.SearchTextColor = Color.DimGray
        SiticoneDropdown_kv_cache_type.SearchTextFont = Nothing
        SiticoneDropdown_kv_cache_type.SelectedIndex = -1
        SiticoneDropdown_kv_cache_type.SelectedItem = Nothing
        SiticoneDropdown_kv_cache_type.SelectedItemBackColor = Color.LightBlue
        SiticoneDropdown_kv_cache_type.SelectedItemTextColor = Color.Black
        SiticoneDropdown_kv_cache_type.SelectedValue = Nothing
        SiticoneDropdown_kv_cache_type.Size = New Size(135, 30)
        SiticoneDropdown_kv_cache_type.TabIndex = 73
        ToolTip1.SetToolTip(SiticoneDropdown_kv_cache_type, "Select the type of KV Cache  if you set in Ollama env.")
        SiticoneDropdown_kv_cache_type.UnselectedItemTextColor = Color.Black
        SiticoneDropdown_kv_cache_type.ValueMember = Nothing
        ' 
        ' SiticoneLabel_vram1
        ' 
        SiticoneLabel_vram1.BackColor = Color.Transparent
        SiticoneLabel_vram1.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_vram1.Location = New Point(7, 83)
        SiticoneLabel_vram1.Name = "SiticoneLabel_vram1"
        SiticoneLabel_vram1.Size = New Size(63, 21)
        SiticoneLabel_vram1.TabIndex = 70
        SiticoneLabel_vram1.Text = "VRAM1:"
        ' 
        ' SiticoneDropdown_vram1
        ' 
        SiticoneDropdown_vram1.AllowMultipleSelection = False
        SiticoneDropdown_vram1.BackColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneDropdown_vram1.BorderColor = Color.Gray
        SiticoneDropdown_vram1.BorderSize = 2
        SiticoneDropdown_vram1.CanBeep = False
        SiticoneDropdown_vram1.CanShake = True
        SiticoneDropdown_vram1.CornerRadius = 8
        SiticoneDropdown_vram1.DataSource = Nothing
        SiticoneDropdown_vram1.DisplayMember = Nothing
        SiticoneDropdown_vram1.DropdownBackColor = Color.White
        SiticoneDropdown_vram1.DropdownCornerRadius = 8
        SiticoneDropdown_vram1.DropdownWidth = 0
        SiticoneDropdown_vram1.DropShadowEnabled = False
        SiticoneDropdown_vram1.Font = New Font("Segoe UI", 10F)
        SiticoneDropdown_vram1.ForeColor = Color.DimGray
        SiticoneDropdown_vram1.HoveredItemBackColor = Color.LightGray
        SiticoneDropdown_vram1.HoveredItemTextColor = Color.Black
        SiticoneDropdown_vram1.IsReadonly = False
        SiticoneDropdown_vram1.ItemHeight = 30
        SiticoneDropdown_vram1.Items.AddRange(New String() {"0 GB (no second GPU)", "1 GB", "2 GB", "3 GB", "4 GB", "6 GB", "8 GB", "10 GB", "11 GB", "12 GB", "16 GB", "18 GB", "20 GB", "24 GB", "32 GB", "36 GB", "40 GB", "48 GB", "64 GB", "72 GB", "80 GB", "96 GB", "120 GB", "128 GB", "144 GB", "192 GB", "256 GB", "512 GB", "1024 GB"})
        SiticoneDropdown_vram1.Location = New Point(76, 77)
        SiticoneDropdown_vram1.MaxDropDownItems = 8
        SiticoneDropdown_vram1.Name = "SiticoneDropdown_vram1"
        SiticoneDropdown_vram1.NotFoundBackColor = Color.Transparent
        SiticoneDropdown_vram1.NotFoundFont = Nothing
        SiticoneDropdown_vram1.NotFoundTextColor = Color.Gray
        SiticoneDropdown_vram1.PlaceholderColor = Color.Gray
        SiticoneDropdown_vram1.PlaceholderDisappearsOnFocus = False
        SiticoneDropdown_vram1.PlaceholderText = "Select VRAM Size "
        SiticoneDropdown_vram1.SearchTextColor = Color.DimGray
        SiticoneDropdown_vram1.SearchTextFont = Nothing
        SiticoneDropdown_vram1.SelectedIndex = -1
        SiticoneDropdown_vram1.SelectedItem = Nothing
        SiticoneDropdown_vram1.SelectedItemBackColor = Color.LightBlue
        SiticoneDropdown_vram1.SelectedItemTextColor = Color.Black
        SiticoneDropdown_vram1.SelectedValue = Nothing
        SiticoneDropdown_vram1.Size = New Size(231, 30)
        SiticoneDropdown_vram1.TabIndex = 69
        ToolTip1.SetToolTip(SiticoneDropdown_vram1, "Select the total available VRAM (video memory) of your second GPU or unified memory system.")
        SiticoneDropdown_vram1.UnselectedItemTextColor = Color.Black
        SiticoneDropdown_vram1.ValueMember = Nothing
        ' 
        ' SiticoneDropdown_vram_base1
        ' 
        SiticoneDropdown_vram_base1.AllowMultipleSelection = False
        SiticoneDropdown_vram_base1.BackColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneDropdown_vram_base1.BorderColor = Color.Gray
        SiticoneDropdown_vram_base1.BorderSize = 2
        SiticoneDropdown_vram_base1.CanBeep = False
        SiticoneDropdown_vram_base1.CanShake = True
        SiticoneDropdown_vram_base1.CornerRadius = 8
        SiticoneDropdown_vram_base1.DataSource = Nothing
        SiticoneDropdown_vram_base1.DisplayMember = Nothing
        SiticoneDropdown_vram_base1.DropdownBackColor = Color.White
        SiticoneDropdown_vram_base1.DropdownCornerRadius = 8
        SiticoneDropdown_vram_base1.DropdownWidth = 0
        SiticoneDropdown_vram_base1.DropShadowEnabled = False
        SiticoneDropdown_vram_base1.Font = New Font("Segoe UI", 10F)
        SiticoneDropdown_vram_base1.ForeColor = Color.DimGray
        SiticoneDropdown_vram_base1.HoveredItemBackColor = Color.LightGray
        SiticoneDropdown_vram_base1.HoveredItemTextColor = Color.Black
        SiticoneDropdown_vram_base1.IsReadonly = False
        SiticoneDropdown_vram_base1.ItemHeight = 30
        SiticoneDropdown_vram_base1.Items.AddRange(New String() {"0 GB", "0.5 GB (Dedicated / Headless)", "1.0 GB", "1.2 GB", "1.4 GB", "1.6 GB (Standard)", "1.8 GB", "2.0 GB", "2.2 GB (Multi-Monitor / 4K)"})
        SiticoneDropdown_vram_base1.Location = New Point(428, 77)
        SiticoneDropdown_vram_base1.MaxDropDownItems = 8
        SiticoneDropdown_vram_base1.Name = "SiticoneDropdown_vram_base1"
        SiticoneDropdown_vram_base1.NotFoundBackColor = Color.Transparent
        SiticoneDropdown_vram_base1.NotFoundFont = Nothing
        SiticoneDropdown_vram_base1.NotFoundTextColor = Color.Gray
        SiticoneDropdown_vram_base1.PlaceholderColor = Color.Gray
        SiticoneDropdown_vram_base1.PlaceholderDisappearsOnFocus = False
        SiticoneDropdown_vram_base1.PlaceholderText = "Select VRAM Size "
        SiticoneDropdown_vram_base1.SearchTextColor = Color.DimGray
        SiticoneDropdown_vram_base1.SearchTextFont = Nothing
        SiticoneDropdown_vram_base1.SelectedIndex = -1
        SiticoneDropdown_vram_base1.SelectedItem = Nothing
        SiticoneDropdown_vram_base1.SelectedItemBackColor = Color.LightBlue
        SiticoneDropdown_vram_base1.SelectedItemTextColor = Color.Black
        SiticoneDropdown_vram_base1.SelectedValue = Nothing
        SiticoneDropdown_vram_base1.Size = New Size(231, 30)
        SiticoneDropdown_vram_base1.TabIndex = 71
        ToolTip1.SetToolTip(SiticoneDropdown_vram_base1, "Select the base VRAM overhead reserved by the OS, display output, and CUDA runtime (e.g., 0.5 GB for headless GPUs, 1.6 GB for standard desktop use).")
        SiticoneDropdown_vram_base1.UnselectedItemTextColor = Color.Black
        SiticoneDropdown_vram_base1.ValueMember = Nothing
        ' 
        ' SiticoneLabel_vram_base1
        ' 
        SiticoneLabel_vram_base1.BackColor = Color.Transparent
        SiticoneLabel_vram_base1.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_vram_base1.Location = New Point(326, 83)
        SiticoneLabel_vram_base1.Name = "SiticoneLabel_vram_base1"
        SiticoneLabel_vram_base1.Size = New Size(96, 21)
        SiticoneLabel_vram_base1.TabIndex = 72
        SiticoneLabel_vram_base1.Text = "VRAM1 Base:"
        ' 
        ' SiticoneLabel_vram
        ' 
        SiticoneLabel_vram.BackColor = Color.Transparent
        SiticoneLabel_vram.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_vram.Location = New Point(7, 45)
        SiticoneLabel_vram.Name = "SiticoneLabel_vram"
        SiticoneLabel_vram.Size = New Size(63, 21)
        SiticoneLabel_vram.TabIndex = 58
        SiticoneLabel_vram.Text = "VRAM:"
        ' 
        ' PictureBox_vram_bar
        ' 
        PictureBox_vram_bar.Location = New Point(1, 113)
        PictureBox_vram_bar.Name = "PictureBox_vram_bar"
        PictureBox_vram_bar.Size = New Size(1440, 55)
        PictureBox_vram_bar.TabIndex = 56
        PictureBox_vram_bar.TabStop = False
        ' 
        ' SiticoneDropdown_vram
        ' 
        SiticoneDropdown_vram.AllowMultipleSelection = False
        SiticoneDropdown_vram.BackColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneDropdown_vram.BorderColor = Color.Gray
        SiticoneDropdown_vram.BorderSize = 2
        SiticoneDropdown_vram.CanBeep = False
        SiticoneDropdown_vram.CanShake = True
        SiticoneDropdown_vram.CornerRadius = 8
        SiticoneDropdown_vram.DataSource = Nothing
        SiticoneDropdown_vram.DisplayMember = Nothing
        SiticoneDropdown_vram.DropdownBackColor = Color.White
        SiticoneDropdown_vram.DropdownCornerRadius = 8
        SiticoneDropdown_vram.DropdownWidth = 0
        SiticoneDropdown_vram.DropShadowEnabled = False
        SiticoneDropdown_vram.Font = New Font("Segoe UI", 10F)
        SiticoneDropdown_vram.ForeColor = Color.DimGray
        SiticoneDropdown_vram.HoveredItemBackColor = Color.LightGray
        SiticoneDropdown_vram.HoveredItemTextColor = Color.Black
        SiticoneDropdown_vram.IsReadonly = False
        SiticoneDropdown_vram.ItemHeight = 30
        SiticoneDropdown_vram.Items.AddRange(New String() {"1 GB", "2 GB", "3 GB", "4 GB", "6 GB", "8 GB", "10 GB", "11 GB", "12 GB", "16 GB", "18 GB", "20 GB", "24 GB", "32 GB", "36 GB", "40 GB", "48 GB", "64 GB", "72 GB", "80 GB", "96 GB", "120 GB", "128 GB", "144 GB", "192 GB", "256 GB", "512 GB", "1024 GB"})
        SiticoneDropdown_vram.Location = New Point(76, 39)
        SiticoneDropdown_vram.MaxDropDownItems = 8
        SiticoneDropdown_vram.Name = "SiticoneDropdown_vram"
        SiticoneDropdown_vram.NotFoundBackColor = Color.Transparent
        SiticoneDropdown_vram.NotFoundFont = Nothing
        SiticoneDropdown_vram.NotFoundTextColor = Color.Gray
        SiticoneDropdown_vram.PlaceholderColor = Color.Gray
        SiticoneDropdown_vram.PlaceholderDisappearsOnFocus = False
        SiticoneDropdown_vram.PlaceholderText = "Select VRAM Size "
        SiticoneDropdown_vram.SearchTextColor = Color.DimGray
        SiticoneDropdown_vram.SearchTextFont = Nothing
        SiticoneDropdown_vram.SelectedIndex = -1
        SiticoneDropdown_vram.SelectedItem = Nothing
        SiticoneDropdown_vram.SelectedItemBackColor = Color.LightBlue
        SiticoneDropdown_vram.SelectedItemTextColor = Color.Black
        SiticoneDropdown_vram.SelectedValue = Nothing
        SiticoneDropdown_vram.Size = New Size(231, 30)
        SiticoneDropdown_vram.TabIndex = 54
        ToolTip1.SetToolTip(SiticoneDropdown_vram, "Select the total available VRAM (video memory) of your main GPU or unified memory system.")
        SiticoneDropdown_vram.UnselectedItemTextColor = Color.Black
        SiticoneDropdown_vram.ValueMember = Nothing
        ' 
        ' SiticoneDropdown_calc_ctx
        ' 
        SiticoneDropdown_calc_ctx.AllowMultipleSelection = False
        SiticoneDropdown_calc_ctx.BackColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneDropdown_calc_ctx.BorderColor = Color.Gray
        SiticoneDropdown_calc_ctx.BorderSize = 2
        SiticoneDropdown_calc_ctx.CanBeep = False
        SiticoneDropdown_calc_ctx.CanShake = True
        SiticoneDropdown_calc_ctx.CornerRadius = 8
        SiticoneDropdown_calc_ctx.DataSource = Nothing
        SiticoneDropdown_calc_ctx.DisplayMember = Nothing
        SiticoneDropdown_calc_ctx.DropdownBackColor = Color.White
        SiticoneDropdown_calc_ctx.DropdownCornerRadius = 8
        SiticoneDropdown_calc_ctx.DropdownWidth = 0
        SiticoneDropdown_calc_ctx.DropShadowEnabled = False
        SiticoneDropdown_calc_ctx.Font = New Font("Segoe UI", 10F)
        SiticoneDropdown_calc_ctx.ForeColor = Color.DimGray
        SiticoneDropdown_calc_ctx.HoveredItemBackColor = Color.LightGray
        SiticoneDropdown_calc_ctx.HoveredItemTextColor = Color.Black
        SiticoneDropdown_calc_ctx.IsReadonly = False
        SiticoneDropdown_calc_ctx.ItemHeight = 30
        SiticoneDropdown_calc_ctx.Items.AddRange(New String() {"512", "1024", "2048", "4096", "8192", "12288", "16384", "24576", "32768", "49152", "65536", "98304", "131072", "196608", "262144", "524288", "1048576", "2097152"})
        SiticoneDropdown_calc_ctx.Location = New Point(1138, 40)
        SiticoneDropdown_calc_ctx.MaxDropDownItems = 8
        SiticoneDropdown_calc_ctx.Name = "SiticoneDropdown_calc_ctx"
        SiticoneDropdown_calc_ctx.NotFoundBackColor = Color.Transparent
        SiticoneDropdown_calc_ctx.NotFoundFont = Nothing
        SiticoneDropdown_calc_ctx.NotFoundTextColor = Color.Gray
        SiticoneDropdown_calc_ctx.PlaceholderColor = Color.Gray
        SiticoneDropdown_calc_ctx.PlaceholderDisappearsOnFocus = False
        SiticoneDropdown_calc_ctx.PlaceholderText = "Select num_ctx"
        SiticoneDropdown_calc_ctx.SearchTextColor = Color.DimGray
        SiticoneDropdown_calc_ctx.SearchTextFont = Nothing
        SiticoneDropdown_calc_ctx.SelectedIndex = -1
        SiticoneDropdown_calc_ctx.SelectedItem = Nothing
        SiticoneDropdown_calc_ctx.SelectedItemBackColor = Color.LightBlue
        SiticoneDropdown_calc_ctx.SelectedItemTextColor = Color.Black
        SiticoneDropdown_calc_ctx.SelectedValue = Nothing
        SiticoneDropdown_calc_ctx.Size = New Size(135, 30)
        SiticoneDropdown_calc_ctx.TabIndex = 55
        ToolTip1.SetToolTip(SiticoneDropdown_calc_ctx, "Select the target context window size (in tokens) to preview the estimated KV cache and VRAM usage.")
        SiticoneDropdown_calc_ctx.UnselectedItemTextColor = Color.Black
        SiticoneDropdown_calc_ctx.ValueMember = Nothing
        ' 
        ' SiticoneLabel_num_ctx
        ' 
        SiticoneLabel_num_ctx.BackColor = Color.Transparent
        SiticoneLabel_num_ctx.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_num_ctx.Location = New Point(974, 45)
        SiticoneLabel_num_ctx.Name = "SiticoneLabel_num_ctx"
        SiticoneLabel_num_ctx.Size = New Size(157, 21)
        SiticoneLabel_num_ctx.TabIndex = 59
        SiticoneLabel_num_ctx.Text = "Context Size (num_ctx):"
        ' 
        ' SiticoneDropdown_vram_base
        ' 
        SiticoneDropdown_vram_base.AllowMultipleSelection = False
        SiticoneDropdown_vram_base.BackColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneDropdown_vram_base.BorderColor = Color.Gray
        SiticoneDropdown_vram_base.BorderSize = 2
        SiticoneDropdown_vram_base.CanBeep = False
        SiticoneDropdown_vram_base.CanShake = True
        SiticoneDropdown_vram_base.CornerRadius = 8
        SiticoneDropdown_vram_base.DataSource = Nothing
        SiticoneDropdown_vram_base.DisplayMember = Nothing
        SiticoneDropdown_vram_base.DropdownBackColor = Color.White
        SiticoneDropdown_vram_base.DropdownCornerRadius = 8
        SiticoneDropdown_vram_base.DropdownWidth = 0
        SiticoneDropdown_vram_base.DropShadowEnabled = False
        SiticoneDropdown_vram_base.Font = New Font("Segoe UI", 10F)
        SiticoneDropdown_vram_base.ForeColor = Color.DimGray
        SiticoneDropdown_vram_base.HoveredItemBackColor = Color.LightGray
        SiticoneDropdown_vram_base.HoveredItemTextColor = Color.Black
        SiticoneDropdown_vram_base.IsReadonly = False
        SiticoneDropdown_vram_base.ItemHeight = 30
        SiticoneDropdown_vram_base.Items.AddRange(New String() {"0 GB", "0.5 GB (Dedicated / Headless)", "1.0 GB", "1.2 GB", "1.4 GB", "1.6 GB (Standard)", "1.8 GB", "2.0 GB", "2.2 GB (Multi-Monitor / 4K)"})
        SiticoneDropdown_vram_base.Location = New Point(428, 39)
        SiticoneDropdown_vram_base.MaxDropDownItems = 8
        SiticoneDropdown_vram_base.Name = "SiticoneDropdown_vram_base"
        SiticoneDropdown_vram_base.NotFoundBackColor = Color.Transparent
        SiticoneDropdown_vram_base.NotFoundFont = Nothing
        SiticoneDropdown_vram_base.NotFoundTextColor = Color.Gray
        SiticoneDropdown_vram_base.PlaceholderColor = Color.Gray
        SiticoneDropdown_vram_base.PlaceholderDisappearsOnFocus = False
        SiticoneDropdown_vram_base.PlaceholderText = "Select VRAM Size "
        SiticoneDropdown_vram_base.SearchTextColor = Color.DimGray
        SiticoneDropdown_vram_base.SearchTextFont = Nothing
        SiticoneDropdown_vram_base.SelectedIndex = -1
        SiticoneDropdown_vram_base.SelectedItem = Nothing
        SiticoneDropdown_vram_base.SelectedItemBackColor = Color.LightBlue
        SiticoneDropdown_vram_base.SelectedItemTextColor = Color.Black
        SiticoneDropdown_vram_base.SelectedValue = Nothing
        SiticoneDropdown_vram_base.Size = New Size(231, 30)
        SiticoneDropdown_vram_base.TabIndex = 60
        ToolTip1.SetToolTip(SiticoneDropdown_vram_base, "Select the base VRAM overhead reserved by the OS, display output, and CUDA runtime (e.g., 0.5 GB for headless GPUs, 1.6 GB for standard desktop use).")
        SiticoneDropdown_vram_base.UnselectedItemTextColor = Color.Black
        SiticoneDropdown_vram_base.ValueMember = Nothing
        ' 
        ' SiticoneFlatPanel4
        ' 
        SiticoneFlatPanel4.BackColor = Color.Transparent
        SiticoneFlatPanel4.Controls.Add(SiticoneLabel28)
        SiticoneFlatPanel4.Controls.Add(SiticoneToggleSwitch_use_num_ctx)
        SiticoneFlatPanel4.Location = New Point(1284, 43)
        SiticoneFlatPanel4.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel4.Name = "SiticoneFlatPanel4"
        SiticoneFlatPanel4.Size = New Size(159, 25)
        SiticoneFlatPanel4.TabIndex = 68
        ' 
        ' SiticoneLabel28
        ' 
        SiticoneLabel28.BackColor = Color.Transparent
        SiticoneLabel28.Dock = DockStyle.Right
        SiticoneLabel28.Font = New Font("Segoe UI", 10F)
        SiticoneLabel28.Location = New Point(61, 0)
        SiticoneLabel28.Name = "SiticoneLabel28"
        SiticoneLabel28.Size = New Size(98, 25)
        SiticoneLabel28.TabIndex = 55
        SiticoneLabel28.Text = "Use num_ctx"
        SiticoneLabel28.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' SiticoneToggleSwitch_use_num_ctx
        ' 
        SiticoneToggleSwitch_use_num_ctx.AccessibleDescription = "A customizable toggle switch that can be turned on or off."
        SiticoneToggleSwitch_use_num_ctx.AccessibleName = "Siticone Toggle Switch"
        SiticoneToggleSwitch_use_num_ctx.AccessibleRole = AccessibleRole.CheckButton
        SiticoneToggleSwitch_use_num_ctx.CanBeep = True
        SiticoneToggleSwitch_use_num_ctx.CanShake = True
        SiticoneToggleSwitch_use_num_ctx.DisabledColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneToggleSwitch_use_num_ctx.DisallowToggling = False
        SiticoneToggleSwitch_use_num_ctx.Dock = DockStyle.Left
        SiticoneToggleSwitch_use_num_ctx.EnableGlowEffect = True
        SiticoneToggleSwitch_use_num_ctx.ExtraThumbSize = 2
        SiticoneToggleSwitch_use_num_ctx.IsOn = False
        SiticoneToggleSwitch_use_num_ctx.IsReadOnly = False
        SiticoneToggleSwitch_use_num_ctx.IsRequired = False
        SiticoneToggleSwitch_use_num_ctx.LabelColor = Color.Black
        SiticoneToggleSwitch_use_num_ctx.LabelFont = New Font("Segoe UI", 9F)
        SiticoneToggleSwitch_use_num_ctx.Location = New Point(0, 0)
        SiticoneToggleSwitch_use_num_ctx.Logger = Nothing
        SiticoneToggleSwitch_use_num_ctx.Name = "SiticoneToggleSwitch_use_num_ctx"
        SiticoneToggleSwitch_use_num_ctx.OffBackColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_use_num_ctx.OffBackColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_use_num_ctx.OffBorderColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_use_num_ctx.OffBorderColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_use_num_ctx.OffIcon = Nothing
        SiticoneToggleSwitch_use_num_ctx.OffThumbColor1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_use_num_ctx.OffThumbColor2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_use_num_ctx.OnBackColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_use_num_ctx.OnBackColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_use_num_ctx.OnBorderColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_use_num_ctx.OnBorderColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_use_num_ctx.OnIcon = Nothing
        SiticoneToggleSwitch_use_num_ctx.OnThumbColor1 = Color.White
        SiticoneToggleSwitch_use_num_ctx.OnThumbColor2 = Color.White
        SiticoneToggleSwitch_use_num_ctx.PreventToggleOff = False
        SiticoneToggleSwitch_use_num_ctx.RippleColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneToggleSwitch_use_num_ctx.RippleExpansionRate = 2F
        SiticoneToggleSwitch_use_num_ctx.RippleOpacityDecay = 0.02F
        SiticoneToggleSwitch_use_num_ctx.Size = New Size(50, 25)
        SiticoneToggleSwitch_use_num_ctx.TabIndex = 54
        SiticoneToggleSwitch_use_num_ctx.ToggleOffSoundPath = ""
        SiticoneToggleSwitch_use_num_ctx.ToggleOnSoundPath = ""
        SiticoneToggleSwitch_use_num_ctx.ToolTipText = ""
        SiticoneToggleSwitch_use_num_ctx.TrackDeviceTheme = True
        ' 
        ' SiticoneLabel_vram_base
        ' 
        SiticoneLabel_vram_base.BackColor = Color.Transparent
        SiticoneLabel_vram_base.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_vram_base.Location = New Point(326, 45)
        SiticoneLabel_vram_base.Name = "SiticoneLabel_vram_base"
        SiticoneLabel_vram_base.Size = New Size(96, 21)
        SiticoneLabel_vram_base.TabIndex = 61
        SiticoneLabel_vram_base.Text = "VRAM Base:"
        ' 
        ' SiticoneAuraGroupBox_chip_model_out
        ' 
        SiticoneAuraGroupBox_chip_model_out.AccentLineColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneAuraGroupBox_chip_model_out.BackColor = Color.Transparent
        SiticoneAuraGroupBox_chip_model_out.BorderColor = Color.FromArgb(CByte(201), CByte(207), CByte(216))
        SiticoneAuraGroupBox_chip_model_out.Controls.Add(SiticoneChip_model_info_Speech)
        SiticoneAuraGroupBox_chip_model_out.Controls.Add(SiticoneChip_model_info_Diffusion)
        SiticoneAuraGroupBox_chip_model_out.FillColor = Color.White
        SiticoneAuraGroupBox_chip_model_out.HeaderColor1 = Color.FromArgb(CByte(240), CByte(242), CByte(245))
        SiticoneAuraGroupBox_chip_model_out.HeaderColor2 = Color.FromArgb(CByte(224), CByte(228), CByte(233))
        SiticoneAuraGroupBox_chip_model_out.Location = New Point(1183, 38)
        SiticoneAuraGroupBox_chip_model_out.Name = "SiticoneAuraGroupBox_chip_model_out"
        SiticoneAuraGroupBox_chip_model_out.Padding = New Padding(8, 40, 8, 8)
        SiticoneAuraGroupBox_chip_model_out.Size = New Size(265, 110)
        SiticoneAuraGroupBox_chip_model_out.TabIndex = 73
        SiticoneAuraGroupBox_chip_model_out.Text = "Model Output"
        SiticoneAuraGroupBox_chip_model_out.TitleFont = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        SiticoneAuraGroupBox_chip_model_out.TitleTextColor = Color.FromArgb(CByte(55), CByte(65), CByte(81))
        ' 
        ' SiticoneChip_model_info_Speech
        ' 
        SiticoneChip_model_info_Speech.AccentColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneChip_model_info_Speech.AutoDisposeOnClose = True
        SiticoneChip_model_info_Speech.Avatar = Nothing
        SiticoneChip_model_info_Speech.BackColor = Color.Transparent
        SiticoneChip_model_info_Speech.BorderColor = Color.FromArgb(CByte(210), CByte(210), CByte(210))
        SiticoneChip_model_info_Speech.BorderWidth = 1
        SiticoneChip_model_info_Speech.BottomLeftRadius = 20F
        SiticoneChip_model_info_Speech.BottomRightRadius = 20F
        SiticoneChip_model_info_Speech.CheckmarkColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Speech.CheckmarkPadding = New Padding(8, 8, 0, 8)
        SiticoneChip_model_info_Speech.CheckmarkScale = 0.6F
        SiticoneChip_model_info_Speech.CheckmarkThickness = 2F
        SiticoneChip_model_info_Speech.CheckmarkWidth = 20
        SiticoneChip_model_info_Speech.CloseButtonBorderColor = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Speech.CloseButtonBorderThickness = 1F
        SiticoneChip_model_info_Speech.CloseButtonHoverBackColor = Color.FromArgb(CByte(30), CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Speech.CloseIconColor = Color.Black
        SiticoneChip_model_info_Speech.CloseIconHoverColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Speech.CloseIconInnerPadding = 4
        SiticoneChip_model_info_Speech.CloseIconPadding = New Padding(8)
        SiticoneChip_model_info_Speech.CloseIconSize = 20
        SiticoneChip_model_info_Speech.CloseIconThickness = 1.5F
        SiticoneChip_model_info_Speech.EnableHoverAnimation = False
        SiticoneChip_model_info_Speech.EnableRipples = False
        SiticoneChip_model_info_Speech.EnableSelection = False
        SiticoneChip_model_info_Speech.FillColor = Color.Silver
        SiticoneChip_model_info_Speech.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        SiticoneChip_model_info_Speech.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        SiticoneChip_model_info_Speech.Group = ""
        SiticoneChip_model_info_Speech.HoverColor = Color.Silver
        SiticoneChip_model_info_Speech.HoverTextColor = Color.Empty
        SiticoneChip_model_info_Speech.IsSelected = False
        SiticoneChip_model_info_Speech.Location = New Point(6, 40)
        SiticoneChip_model_info_Speech.Name = "SiticoneChip_model_info_Speech"
        SiticoneChip_model_info_Speech.Padding = New Padding(8, 4, 8, 4)
        SiticoneChip_model_info_Speech.PressedColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneChip_model_info_Speech.RippleColor = Color.Gray
        SiticoneChip_model_info_Speech.RippleDurationMS = 500
        SiticoneChip_model_info_Speech.RippleOpacity = 0.1F
        SiticoneChip_model_info_Speech.SelectedFillColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        SiticoneChip_model_info_Speech.SelectedTextColor = Color.Empty
        SiticoneChip_model_info_Speech.ShowCheckmark = True
        SiticoneChip_model_info_Speech.ShowCloseButton = False
        SiticoneChip_model_info_Speech.ShowCloseButtonBorder = False
        SiticoneChip_model_info_Speech.Size = New Size(125, 29)
        SiticoneChip_model_info_Speech.TabIndex = 67
        SiticoneChip_model_info_Speech.Text = "speech"
        ToolTip1.SetToolTip(SiticoneChip_model_info_Speech, "Indicates whether the model can generate voices from text.")
        SiticoneChip_model_info_Speech.TopLeftRadius = 20F
        SiticoneChip_model_info_Speech.TopRightRadius = 20F
        ' 
        ' SiticoneChip_model_info_Diffusion
        ' 
        SiticoneChip_model_info_Diffusion.AccentColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneChip_model_info_Diffusion.AutoDisposeOnClose = True
        SiticoneChip_model_info_Diffusion.Avatar = Nothing
        SiticoneChip_model_info_Diffusion.BackColor = Color.Transparent
        SiticoneChip_model_info_Diffusion.BorderColor = Color.FromArgb(CByte(210), CByte(210), CByte(210))
        SiticoneChip_model_info_Diffusion.BorderWidth = 1
        SiticoneChip_model_info_Diffusion.BottomLeftRadius = 20F
        SiticoneChip_model_info_Diffusion.BottomRightRadius = 20F
        SiticoneChip_model_info_Diffusion.CheckmarkColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Diffusion.CheckmarkPadding = New Padding(8, 8, 0, 8)
        SiticoneChip_model_info_Diffusion.CheckmarkScale = 0.6F
        SiticoneChip_model_info_Diffusion.CheckmarkThickness = 2F
        SiticoneChip_model_info_Diffusion.CheckmarkWidth = 20
        SiticoneChip_model_info_Diffusion.CloseButtonBorderColor = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Diffusion.CloseButtonBorderThickness = 1F
        SiticoneChip_model_info_Diffusion.CloseButtonHoverBackColor = Color.FromArgb(CByte(30), CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Diffusion.CloseIconColor = Color.Black
        SiticoneChip_model_info_Diffusion.CloseIconHoverColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Diffusion.CloseIconInnerPadding = 4
        SiticoneChip_model_info_Diffusion.CloseIconPadding = New Padding(8)
        SiticoneChip_model_info_Diffusion.CloseIconSize = 20
        SiticoneChip_model_info_Diffusion.CloseIconThickness = 1.5F
        SiticoneChip_model_info_Diffusion.EnableHoverAnimation = False
        SiticoneChip_model_info_Diffusion.EnableRipples = False
        SiticoneChip_model_info_Diffusion.EnableSelection = False
        SiticoneChip_model_info_Diffusion.FillColor = Color.Silver
        SiticoneChip_model_info_Diffusion.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        SiticoneChip_model_info_Diffusion.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        SiticoneChip_model_info_Diffusion.Group = ""
        SiticoneChip_model_info_Diffusion.HoverColor = Color.Silver
        SiticoneChip_model_info_Diffusion.HoverTextColor = Color.Empty
        SiticoneChip_model_info_Diffusion.IsSelected = False
        SiticoneChip_model_info_Diffusion.Location = New Point(133, 40)
        SiticoneChip_model_info_Diffusion.Name = "SiticoneChip_model_info_Diffusion"
        SiticoneChip_model_info_Diffusion.Padding = New Padding(8, 4, 8, 4)
        SiticoneChip_model_info_Diffusion.PressedColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneChip_model_info_Diffusion.RippleColor = Color.Gray
        SiticoneChip_model_info_Diffusion.RippleDurationMS = 500
        SiticoneChip_model_info_Diffusion.RippleOpacity = 0.1F
        SiticoneChip_model_info_Diffusion.SelectedFillColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        SiticoneChip_model_info_Diffusion.SelectedTextColor = Color.Empty
        SiticoneChip_model_info_Diffusion.ShowCheckmark = True
        SiticoneChip_model_info_Diffusion.ShowCloseButton = False
        SiticoneChip_model_info_Diffusion.ShowCloseButtonBorder = False
        SiticoneChip_model_info_Diffusion.Size = New Size(125, 29)
        SiticoneChip_model_info_Diffusion.TabIndex = 50
        SiticoneChip_model_info_Diffusion.Text = "diffusion"
        ToolTip1.SetToolTip(SiticoneChip_model_info_Diffusion, "Indicates whether the model can generate images from text prompts.")
        SiticoneChip_model_info_Diffusion.TopLeftRadius = 20F
        SiticoneChip_model_info_Diffusion.TopRightRadius = 20F
        ' 
        ' SiticoneAuraGroupBox_chip_model_in
        ' 
        SiticoneAuraGroupBox_chip_model_in.AccentLineColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneAuraGroupBox_chip_model_in.BackColor = Color.Transparent
        SiticoneAuraGroupBox_chip_model_in.BorderColor = Color.FromArgb(CByte(201), CByte(207), CByte(216))
        SiticoneAuraGroupBox_chip_model_in.Controls.Add(SiticoneChip_model_info_Vision)
        SiticoneAuraGroupBox_chip_model_in.Controls.Add(SiticoneChip_model_info_Audio)
        SiticoneAuraGroupBox_chip_model_in.FillColor = Color.White
        SiticoneAuraGroupBox_chip_model_in.HeaderColor1 = Color.FromArgb(CByte(240), CByte(242), CByte(245))
        SiticoneAuraGroupBox_chip_model_in.HeaderColor2 = Color.FromArgb(CByte(224), CByte(228), CByte(233))
        SiticoneAuraGroupBox_chip_model_in.Location = New Point(912, 38)
        SiticoneAuraGroupBox_chip_model_in.Name = "SiticoneAuraGroupBox_chip_model_in"
        SiticoneAuraGroupBox_chip_model_in.Padding = New Padding(8, 40, 8, 8)
        SiticoneAuraGroupBox_chip_model_in.Size = New Size(265, 110)
        SiticoneAuraGroupBox_chip_model_in.TabIndex = 72
        SiticoneAuraGroupBox_chip_model_in.Text = "Model Input"
        SiticoneAuraGroupBox_chip_model_in.TitleFont = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        SiticoneAuraGroupBox_chip_model_in.TitleTextColor = Color.FromArgb(CByte(55), CByte(65), CByte(81))
        ' 
        ' SiticoneChip_model_info_Vision
        ' 
        SiticoneChip_model_info_Vision.AccentColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneChip_model_info_Vision.AutoDisposeOnClose = True
        SiticoneChip_model_info_Vision.Avatar = Nothing
        SiticoneChip_model_info_Vision.BackColor = Color.Transparent
        SiticoneChip_model_info_Vision.BorderColor = Color.FromArgb(CByte(210), CByte(210), CByte(210))
        SiticoneChip_model_info_Vision.BorderWidth = 1
        SiticoneChip_model_info_Vision.BottomLeftRadius = 20F
        SiticoneChip_model_info_Vision.BottomRightRadius = 20F
        SiticoneChip_model_info_Vision.CheckmarkColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Vision.CheckmarkPadding = New Padding(8, 8, 0, 8)
        SiticoneChip_model_info_Vision.CheckmarkScale = 0.6F
        SiticoneChip_model_info_Vision.CheckmarkThickness = 2F
        SiticoneChip_model_info_Vision.CheckmarkWidth = 20
        SiticoneChip_model_info_Vision.CloseButtonBorderColor = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Vision.CloseButtonBorderThickness = 1F
        SiticoneChip_model_info_Vision.CloseButtonHoverBackColor = Color.FromArgb(CByte(30), CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Vision.CloseIconColor = Color.Black
        SiticoneChip_model_info_Vision.CloseIconHoverColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Vision.CloseIconInnerPadding = 4
        SiticoneChip_model_info_Vision.CloseIconPadding = New Padding(8)
        SiticoneChip_model_info_Vision.CloseIconSize = 20
        SiticoneChip_model_info_Vision.CloseIconThickness = 1.5F
        SiticoneChip_model_info_Vision.EnableHoverAnimation = True
        SiticoneChip_model_info_Vision.EnableRipples = True
        SiticoneChip_model_info_Vision.EnableSelection = False
        SiticoneChip_model_info_Vision.FillColor = Color.Silver
        SiticoneChip_model_info_Vision.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        SiticoneChip_model_info_Vision.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        SiticoneChip_model_info_Vision.Group = ""
        SiticoneChip_model_info_Vision.HoverColor = Color.Silver
        SiticoneChip_model_info_Vision.HoverTextColor = Color.Empty
        SiticoneChip_model_info_Vision.IsSelected = False
        SiticoneChip_model_info_Vision.Location = New Point(6, 40)
        SiticoneChip_model_info_Vision.Name = "SiticoneChip_model_info_Vision"
        SiticoneChip_model_info_Vision.Padding = New Padding(8, 4, 8, 4)
        SiticoneChip_model_info_Vision.PressedColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneChip_model_info_Vision.RippleColor = Color.Gray
        SiticoneChip_model_info_Vision.RippleDurationMS = 500
        SiticoneChip_model_info_Vision.RippleOpacity = 0.1F
        SiticoneChip_model_info_Vision.SelectedFillColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        SiticoneChip_model_info_Vision.SelectedTextColor = Color.Empty
        SiticoneChip_model_info_Vision.ShowCheckmark = True
        SiticoneChip_model_info_Vision.ShowCloseButton = False
        SiticoneChip_model_info_Vision.ShowCloseButtonBorder = False
        SiticoneChip_model_info_Vision.Size = New Size(125, 29)
        SiticoneChip_model_info_Vision.TabIndex = 5
        SiticoneChip_model_info_Vision.Text = "vision"
        ToolTip1.SetToolTip(SiticoneChip_model_info_Vision, "Indicates whether the model can process and analyze images (multimodal vision).")
        SiticoneChip_model_info_Vision.TopLeftRadius = 20F
        SiticoneChip_model_info_Vision.TopRightRadius = 20F
        ' 
        ' SiticoneChip_model_info_Audio
        ' 
        SiticoneChip_model_info_Audio.AccentColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneChip_model_info_Audio.AutoDisposeOnClose = True
        SiticoneChip_model_info_Audio.Avatar = Nothing
        SiticoneChip_model_info_Audio.BackColor = Color.Transparent
        SiticoneChip_model_info_Audio.BorderColor = Color.FromArgb(CByte(210), CByte(210), CByte(210))
        SiticoneChip_model_info_Audio.BorderWidth = 1
        SiticoneChip_model_info_Audio.BottomLeftRadius = 20F
        SiticoneChip_model_info_Audio.BottomRightRadius = 20F
        SiticoneChip_model_info_Audio.CheckmarkColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Audio.CheckmarkPadding = New Padding(8, 8, 0, 8)
        SiticoneChip_model_info_Audio.CheckmarkScale = 0.6F
        SiticoneChip_model_info_Audio.CheckmarkThickness = 2F
        SiticoneChip_model_info_Audio.CheckmarkWidth = 20
        SiticoneChip_model_info_Audio.CloseButtonBorderColor = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Audio.CloseButtonBorderThickness = 1F
        SiticoneChip_model_info_Audio.CloseButtonHoverBackColor = Color.FromArgb(CByte(30), CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Audio.CloseIconColor = Color.Black
        SiticoneChip_model_info_Audio.CloseIconHoverColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Audio.CloseIconInnerPadding = 4
        SiticoneChip_model_info_Audio.CloseIconPadding = New Padding(8)
        SiticoneChip_model_info_Audio.CloseIconSize = 20
        SiticoneChip_model_info_Audio.CloseIconThickness = 1.5F
        SiticoneChip_model_info_Audio.EnableHoverAnimation = True
        SiticoneChip_model_info_Audio.EnableRipples = True
        SiticoneChip_model_info_Audio.EnableSelection = False
        SiticoneChip_model_info_Audio.FillColor = Color.Silver
        SiticoneChip_model_info_Audio.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        SiticoneChip_model_info_Audio.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        SiticoneChip_model_info_Audio.Group = ""
        SiticoneChip_model_info_Audio.HoverColor = Color.Silver
        SiticoneChip_model_info_Audio.HoverTextColor = Color.Empty
        SiticoneChip_model_info_Audio.IsSelected = False
        SiticoneChip_model_info_Audio.Location = New Point(133, 40)
        SiticoneChip_model_info_Audio.Name = "SiticoneChip_model_info_Audio"
        SiticoneChip_model_info_Audio.Padding = New Padding(8, 4, 8, 4)
        SiticoneChip_model_info_Audio.PressedColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneChip_model_info_Audio.RippleColor = Color.Gray
        SiticoneChip_model_info_Audio.RippleDurationMS = 500
        SiticoneChip_model_info_Audio.RippleOpacity = 0.1F
        SiticoneChip_model_info_Audio.SelectedFillColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        SiticoneChip_model_info_Audio.SelectedTextColor = Color.Empty
        SiticoneChip_model_info_Audio.ShowCheckmark = True
        SiticoneChip_model_info_Audio.ShowCloseButton = False
        SiticoneChip_model_info_Audio.ShowCloseButtonBorder = False
        SiticoneChip_model_info_Audio.Size = New Size(125, 29)
        SiticoneChip_model_info_Audio.TabIndex = 51
        SiticoneChip_model_info_Audio.Text = "audio"
        ToolTip1.SetToolTip(SiticoneChip_model_info_Audio, "Indicates whether the model can process audio and speech data.")
        SiticoneChip_model_info_Audio.TopLeftRadius = 20F
        SiticoneChip_model_info_Audio.TopRightRadius = 20F
        ' 
        ' SiticoneAuraGroupBox_chip_model
        ' 
        SiticoneAuraGroupBox_chip_model.AccentLineColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneAuraGroupBox_chip_model.BackColor = Color.Transparent
        SiticoneAuraGroupBox_chip_model.BorderColor = Color.FromArgb(CByte(201), CByte(207), CByte(216))
        SiticoneAuraGroupBox_chip_model.Controls.Add(SiticoneChip_model_info_Completion)
        SiticoneAuraGroupBox_chip_model.Controls.Add(SiticoneChip_model_info_Tools)
        SiticoneAuraGroupBox_chip_model.Controls.Add(SiticoneChip_model_info_Thinking)
        SiticoneAuraGroupBox_chip_model.Controls.Add(SiticoneChip_model_info_Embedding)
        SiticoneAuraGroupBox_chip_model.Controls.Add(SiticoneChip_model_info_insert)
        SiticoneAuraGroupBox_chip_model.Controls.Add(SiticoneChip_model_info_Decision)
        SiticoneAuraGroupBox_chip_model.Controls.Add(SiticoneChip_model_info_Rerank)
        SiticoneAuraGroupBox_chip_model.Controls.Add(SiticoneChip_model_info_Context)
        SiticoneAuraGroupBox_chip_model.FillColor = Color.White
        SiticoneAuraGroupBox_chip_model.HeaderColor1 = Color.FromArgb(CByte(240), CByte(242), CByte(245))
        SiticoneAuraGroupBox_chip_model.HeaderColor2 = Color.FromArgb(CByte(224), CByte(228), CByte(233))
        SiticoneAuraGroupBox_chip_model.Location = New Point(7, 38)
        SiticoneAuraGroupBox_chip_model.Name = "SiticoneAuraGroupBox_chip_model"
        SiticoneAuraGroupBox_chip_model.Padding = New Padding(8, 40, 8, 8)
        SiticoneAuraGroupBox_chip_model.Size = New Size(899, 110)
        SiticoneAuraGroupBox_chip_model.TabIndex = 71
        SiticoneAuraGroupBox_chip_model.Text = "Model Properties"
        SiticoneAuraGroupBox_chip_model.TitleFont = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        SiticoneAuraGroupBox_chip_model.TitleTextColor = Color.FromArgb(CByte(55), CByte(65), CByte(81))
        ' 
        ' SiticoneChip_model_info_Completion
        ' 
        SiticoneChip_model_info_Completion.AccentColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneChip_model_info_Completion.AutoDisposeOnClose = True
        SiticoneChip_model_info_Completion.Avatar = Nothing
        SiticoneChip_model_info_Completion.BackColor = Color.Transparent
        SiticoneChip_model_info_Completion.BorderColor = Color.FromArgb(CByte(210), CByte(210), CByte(210))
        SiticoneChip_model_info_Completion.BorderWidth = 1
        SiticoneChip_model_info_Completion.BottomLeftRadius = 20F
        SiticoneChip_model_info_Completion.BottomRightRadius = 20F
        SiticoneChip_model_info_Completion.CheckmarkColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Completion.CheckmarkPadding = New Padding(8, 8, 0, 8)
        SiticoneChip_model_info_Completion.CheckmarkScale = 0.6F
        SiticoneChip_model_info_Completion.CheckmarkThickness = 2F
        SiticoneChip_model_info_Completion.CheckmarkWidth = 20
        SiticoneChip_model_info_Completion.CloseButtonBorderColor = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Completion.CloseButtonBorderThickness = 1F
        SiticoneChip_model_info_Completion.CloseButtonHoverBackColor = Color.FromArgb(CByte(30), CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Completion.CloseIconColor = Color.Black
        SiticoneChip_model_info_Completion.CloseIconHoverColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Completion.CloseIconInnerPadding = 4
        SiticoneChip_model_info_Completion.CloseIconPadding = New Padding(8)
        SiticoneChip_model_info_Completion.CloseIconSize = 20
        SiticoneChip_model_info_Completion.CloseIconThickness = 1.5F
        SiticoneChip_model_info_Completion.EnableHoverAnimation = True
        SiticoneChip_model_info_Completion.EnableRipples = True
        SiticoneChip_model_info_Completion.EnableSelection = False
        SiticoneChip_model_info_Completion.FillColor = Color.Silver
        SiticoneChip_model_info_Completion.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        SiticoneChip_model_info_Completion.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        SiticoneChip_model_info_Completion.Group = ""
        SiticoneChip_model_info_Completion.HoverColor = Color.Silver
        SiticoneChip_model_info_Completion.HoverTextColor = Color.Empty
        SiticoneChip_model_info_Completion.IsSelected = False
        SiticoneChip_model_info_Completion.Location = New Point(6, 40)
        SiticoneChip_model_info_Completion.Name = "SiticoneChip_model_info_Completion"
        SiticoneChip_model_info_Completion.Padding = New Padding(8, 4, 8, 4)
        SiticoneChip_model_info_Completion.PressedColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneChip_model_info_Completion.RippleColor = Color.Gray
        SiticoneChip_model_info_Completion.RippleDurationMS = 500
        SiticoneChip_model_info_Completion.RippleOpacity = 0.1F
        SiticoneChip_model_info_Completion.SelectedFillColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        SiticoneChip_model_info_Completion.SelectedTextColor = Color.Empty
        SiticoneChip_model_info_Completion.ShowCheckmark = True
        SiticoneChip_model_info_Completion.ShowCloseButton = False
        SiticoneChip_model_info_Completion.ShowCloseButtonBorder = False
        SiticoneChip_model_info_Completion.Size = New Size(125, 29)
        SiticoneChip_model_info_Completion.TabIndex = 62
        SiticoneChip_model_info_Completion.Text = "completion"
        ToolTip1.SetToolTip(SiticoneChip_model_info_Completion, "Indicates whether the model supports standard text and chat completion.")
        SiticoneChip_model_info_Completion.TopLeftRadius = 20F
        SiticoneChip_model_info_Completion.TopRightRadius = 20F
        ' 
        ' SiticoneChip_model_info_Tools
        ' 
        SiticoneChip_model_info_Tools.AccentColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneChip_model_info_Tools.AutoDisposeOnClose = True
        SiticoneChip_model_info_Tools.Avatar = Nothing
        SiticoneChip_model_info_Tools.BackColor = Color.Transparent
        SiticoneChip_model_info_Tools.BorderColor = Color.FromArgb(CByte(210), CByte(210), CByte(210))
        SiticoneChip_model_info_Tools.BorderWidth = 1
        SiticoneChip_model_info_Tools.BottomLeftRadius = 20F
        SiticoneChip_model_info_Tools.BottomRightRadius = 20F
        SiticoneChip_model_info_Tools.CheckmarkColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Tools.CheckmarkPadding = New Padding(8, 8, 0, 8)
        SiticoneChip_model_info_Tools.CheckmarkScale = 0.6F
        SiticoneChip_model_info_Tools.CheckmarkThickness = 2F
        SiticoneChip_model_info_Tools.CheckmarkWidth = 20
        SiticoneChip_model_info_Tools.CloseButtonBorderColor = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Tools.CloseButtonBorderThickness = 1F
        SiticoneChip_model_info_Tools.CloseButtonHoverBackColor = Color.FromArgb(CByte(30), CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Tools.CloseIconColor = Color.Black
        SiticoneChip_model_info_Tools.CloseIconHoverColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Tools.CloseIconInnerPadding = 4
        SiticoneChip_model_info_Tools.CloseIconPadding = New Padding(8)
        SiticoneChip_model_info_Tools.CloseIconSize = 20
        SiticoneChip_model_info_Tools.CloseIconThickness = 1.5F
        SiticoneChip_model_info_Tools.EnableHoverAnimation = False
        SiticoneChip_model_info_Tools.EnableRipples = False
        SiticoneChip_model_info_Tools.EnableSelection = False
        SiticoneChip_model_info_Tools.FillColor = Color.Silver
        SiticoneChip_model_info_Tools.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        SiticoneChip_model_info_Tools.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        SiticoneChip_model_info_Tools.Group = ""
        SiticoneChip_model_info_Tools.HoverColor = Color.Silver
        SiticoneChip_model_info_Tools.HoverTextColor = Color.Empty
        SiticoneChip_model_info_Tools.IsSelected = False
        SiticoneChip_model_info_Tools.Location = New Point(768, 40)
        SiticoneChip_model_info_Tools.Name = "SiticoneChip_model_info_Tools"
        SiticoneChip_model_info_Tools.Padding = New Padding(8, 4, 8, 4)
        SiticoneChip_model_info_Tools.PressedColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneChip_model_info_Tools.RippleColor = Color.Gray
        SiticoneChip_model_info_Tools.RippleDurationMS = 500
        SiticoneChip_model_info_Tools.RippleOpacity = 0.1F
        SiticoneChip_model_info_Tools.SelectedFillColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        SiticoneChip_model_info_Tools.SelectedTextColor = Color.Empty
        SiticoneChip_model_info_Tools.ShowCheckmark = True
        SiticoneChip_model_info_Tools.ShowCloseButton = False
        SiticoneChip_model_info_Tools.ShowCloseButtonBorder = False
        SiticoneChip_model_info_Tools.Size = New Size(125, 29)
        SiticoneChip_model_info_Tools.TabIndex = 6
        SiticoneChip_model_info_Tools.Text = "tools"
        ToolTip1.SetToolTip(SiticoneChip_model_info_Tools, "Indicates whether the model supports function calling and external tool use.")
        SiticoneChip_model_info_Tools.TopLeftRadius = 20F
        SiticoneChip_model_info_Tools.TopRightRadius = 20F
        ' 
        ' SiticoneChip_model_info_Thinking
        ' 
        SiticoneChip_model_info_Thinking.AccentColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneChip_model_info_Thinking.AutoDisposeOnClose = True
        SiticoneChip_model_info_Thinking.Avatar = Nothing
        SiticoneChip_model_info_Thinking.BackColor = Color.Transparent
        SiticoneChip_model_info_Thinking.BorderColor = Color.FromArgb(CByte(210), CByte(210), CByte(210))
        SiticoneChip_model_info_Thinking.BorderWidth = 1
        SiticoneChip_model_info_Thinking.BottomLeftRadius = 20F
        SiticoneChip_model_info_Thinking.BottomRightRadius = 20F
        SiticoneChip_model_info_Thinking.CheckmarkColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Thinking.CheckmarkPadding = New Padding(8, 8, 0, 8)
        SiticoneChip_model_info_Thinking.CheckmarkScale = 0.6F
        SiticoneChip_model_info_Thinking.CheckmarkThickness = 2F
        SiticoneChip_model_info_Thinking.CheckmarkWidth = 20
        SiticoneChip_model_info_Thinking.CloseButtonBorderColor = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Thinking.CloseButtonBorderThickness = 1F
        SiticoneChip_model_info_Thinking.CloseButtonHoverBackColor = Color.FromArgb(CByte(30), CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Thinking.CloseIconColor = Color.Black
        SiticoneChip_model_info_Thinking.CloseIconHoverColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Thinking.CloseIconInnerPadding = 4
        SiticoneChip_model_info_Thinking.CloseIconPadding = New Padding(8)
        SiticoneChip_model_info_Thinking.CloseIconSize = 20
        SiticoneChip_model_info_Thinking.CloseIconThickness = 1.5F
        SiticoneChip_model_info_Thinking.EnableHoverAnimation = False
        SiticoneChip_model_info_Thinking.EnableRipples = False
        SiticoneChip_model_info_Thinking.EnableSelection = False
        SiticoneChip_model_info_Thinking.FillColor = Color.Silver
        SiticoneChip_model_info_Thinking.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        SiticoneChip_model_info_Thinking.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        SiticoneChip_model_info_Thinking.Group = ""
        SiticoneChip_model_info_Thinking.HoverColor = Color.Silver
        SiticoneChip_model_info_Thinking.HoverTextColor = Color.Empty
        SiticoneChip_model_info_Thinking.IsSelected = False
        SiticoneChip_model_info_Thinking.Location = New Point(641, 40)
        SiticoneChip_model_info_Thinking.Name = "SiticoneChip_model_info_Thinking"
        SiticoneChip_model_info_Thinking.Padding = New Padding(8, 4, 8, 4)
        SiticoneChip_model_info_Thinking.PressedColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneChip_model_info_Thinking.RippleColor = Color.Gray
        SiticoneChip_model_info_Thinking.RippleDurationMS = 500
        SiticoneChip_model_info_Thinking.RippleOpacity = 0.1F
        SiticoneChip_model_info_Thinking.SelectedFillColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        SiticoneChip_model_info_Thinking.SelectedTextColor = Color.Empty
        SiticoneChip_model_info_Thinking.ShowCheckmark = True
        SiticoneChip_model_info_Thinking.ShowCloseButton = False
        SiticoneChip_model_info_Thinking.ShowCloseButtonBorder = False
        SiticoneChip_model_info_Thinking.Size = New Size(125, 29)
        SiticoneChip_model_info_Thinking.TabIndex = 7
        SiticoneChip_model_info_Thinking.Text = "thinking"
        ToolTip1.SetToolTip(SiticoneChip_model_info_Thinking, "Indicates whether the model uses an internal reasoning (chain-of-thought) process before answering.")
        SiticoneChip_model_info_Thinking.TopLeftRadius = 20F
        SiticoneChip_model_info_Thinking.TopRightRadius = 20F
        ' 
        ' SiticoneChip_model_info_Embedding
        ' 
        SiticoneChip_model_info_Embedding.AccentColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneChip_model_info_Embedding.AutoDisposeOnClose = True
        SiticoneChip_model_info_Embedding.Avatar = Nothing
        SiticoneChip_model_info_Embedding.BackColor = Color.Transparent
        SiticoneChip_model_info_Embedding.BorderColor = Color.FromArgb(CByte(210), CByte(210), CByte(210))
        SiticoneChip_model_info_Embedding.BorderWidth = 1
        SiticoneChip_model_info_Embedding.BottomLeftRadius = 20F
        SiticoneChip_model_info_Embedding.BottomRightRadius = 20F
        SiticoneChip_model_info_Embedding.CheckmarkColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Embedding.CheckmarkPadding = New Padding(8, 8, 0, 8)
        SiticoneChip_model_info_Embedding.CheckmarkScale = 0.6F
        SiticoneChip_model_info_Embedding.CheckmarkThickness = 2F
        SiticoneChip_model_info_Embedding.CheckmarkWidth = 20
        SiticoneChip_model_info_Embedding.CloseButtonBorderColor = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Embedding.CloseButtonBorderThickness = 1F
        SiticoneChip_model_info_Embedding.CloseButtonHoverBackColor = Color.FromArgb(CByte(30), CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Embedding.CloseIconColor = Color.Black
        SiticoneChip_model_info_Embedding.CloseIconHoverColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Embedding.CloseIconInnerPadding = 4
        SiticoneChip_model_info_Embedding.CloseIconPadding = New Padding(8)
        SiticoneChip_model_info_Embedding.CloseIconSize = 20
        SiticoneChip_model_info_Embedding.CloseIconThickness = 1.5F
        SiticoneChip_model_info_Embedding.EnableHoverAnimation = False
        SiticoneChip_model_info_Embedding.EnableRipples = False
        SiticoneChip_model_info_Embedding.EnableSelection = False
        SiticoneChip_model_info_Embedding.FillColor = Color.Silver
        SiticoneChip_model_info_Embedding.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        SiticoneChip_model_info_Embedding.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        SiticoneChip_model_info_Embedding.Group = ""
        SiticoneChip_model_info_Embedding.HoverColor = Color.Silver
        SiticoneChip_model_info_Embedding.HoverTextColor = Color.Empty
        SiticoneChip_model_info_Embedding.IsSelected = False
        SiticoneChip_model_info_Embedding.Location = New Point(260, 40)
        SiticoneChip_model_info_Embedding.Name = "SiticoneChip_model_info_Embedding"
        SiticoneChip_model_info_Embedding.Padding = New Padding(8, 4, 8, 4)
        SiticoneChip_model_info_Embedding.PressedColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneChip_model_info_Embedding.RippleColor = Color.Gray
        SiticoneChip_model_info_Embedding.RippleDurationMS = 500
        SiticoneChip_model_info_Embedding.RippleOpacity = 0.1F
        SiticoneChip_model_info_Embedding.SelectedFillColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        SiticoneChip_model_info_Embedding.SelectedTextColor = Color.Empty
        SiticoneChip_model_info_Embedding.ShowCheckmark = True
        SiticoneChip_model_info_Embedding.ShowCloseButton = False
        SiticoneChip_model_info_Embedding.ShowCloseButtonBorder = False
        SiticoneChip_model_info_Embedding.Size = New Size(125, 29)
        SiticoneChip_model_info_Embedding.TabIndex = 8
        SiticoneChip_model_info_Embedding.Text = "embedding"
        ToolTip1.SetToolTip(SiticoneChip_model_info_Embedding, "Indicates whether the model can generate vector embeddings for semantic search and RAG.")
        SiticoneChip_model_info_Embedding.TopLeftRadius = 20F
        SiticoneChip_model_info_Embedding.TopRightRadius = 20F
        ' 
        ' SiticoneChip_model_info_insert
        ' 
        SiticoneChip_model_info_insert.AccentColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneChip_model_info_insert.AutoDisposeOnClose = True
        SiticoneChip_model_info_insert.Avatar = Nothing
        SiticoneChip_model_info_insert.BackColor = Color.Transparent
        SiticoneChip_model_info_insert.BorderColor = Color.FromArgb(CByte(210), CByte(210), CByte(210))
        SiticoneChip_model_info_insert.BorderWidth = 1
        SiticoneChip_model_info_insert.BottomLeftRadius = 20F
        SiticoneChip_model_info_insert.BottomRightRadius = 20F
        SiticoneChip_model_info_insert.CheckmarkColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_insert.CheckmarkPadding = New Padding(8, 8, 0, 8)
        SiticoneChip_model_info_insert.CheckmarkScale = 0.6F
        SiticoneChip_model_info_insert.CheckmarkThickness = 2F
        SiticoneChip_model_info_insert.CheckmarkWidth = 20
        SiticoneChip_model_info_insert.CloseButtonBorderColor = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_insert.CloseButtonBorderThickness = 1F
        SiticoneChip_model_info_insert.CloseButtonHoverBackColor = Color.FromArgb(CByte(30), CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_insert.CloseIconColor = Color.Black
        SiticoneChip_model_info_insert.CloseIconHoverColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_insert.CloseIconInnerPadding = 4
        SiticoneChip_model_info_insert.CloseIconPadding = New Padding(8)
        SiticoneChip_model_info_insert.CloseIconSize = 20
        SiticoneChip_model_info_insert.CloseIconThickness = 1.5F
        SiticoneChip_model_info_insert.EnableHoverAnimation = False
        SiticoneChip_model_info_insert.EnableRipples = False
        SiticoneChip_model_info_insert.EnableSelection = False
        SiticoneChip_model_info_insert.FillColor = Color.Silver
        SiticoneChip_model_info_insert.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        SiticoneChip_model_info_insert.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        SiticoneChip_model_info_insert.Group = ""
        SiticoneChip_model_info_insert.HoverColor = Color.Silver
        SiticoneChip_model_info_insert.HoverTextColor = Color.Empty
        SiticoneChip_model_info_insert.IsSelected = False
        SiticoneChip_model_info_insert.Location = New Point(133, 40)
        SiticoneChip_model_info_insert.Name = "SiticoneChip_model_info_insert"
        SiticoneChip_model_info_insert.Padding = New Padding(8, 4, 8, 4)
        SiticoneChip_model_info_insert.PressedColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneChip_model_info_insert.RippleColor = Color.Gray
        SiticoneChip_model_info_insert.RippleDurationMS = 500
        SiticoneChip_model_info_insert.RippleOpacity = 0.1F
        SiticoneChip_model_info_insert.SelectedFillColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        SiticoneChip_model_info_insert.SelectedTextColor = Color.Empty
        SiticoneChip_model_info_insert.ShowCheckmark = True
        SiticoneChip_model_info_insert.ShowCloseButton = False
        SiticoneChip_model_info_insert.ShowCloseButtonBorder = False
        SiticoneChip_model_info_insert.Size = New Size(125, 29)
        SiticoneChip_model_info_insert.TabIndex = 64
        SiticoneChip_model_info_insert.Text = "insert"
        ToolTip1.SetToolTip(SiticoneChip_model_info_insert, "Indicates whether the model supports fill-in-the-middle (FIM) text or code insertion.")
        SiticoneChip_model_info_insert.TopLeftRadius = 20F
        SiticoneChip_model_info_insert.TopRightRadius = 20F
        ' 
        ' SiticoneChip_model_info_Decision
        ' 
        SiticoneChip_model_info_Decision.AccentColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneChip_model_info_Decision.AutoDisposeOnClose = True
        SiticoneChip_model_info_Decision.Avatar = Nothing
        SiticoneChip_model_info_Decision.BackColor = Color.Transparent
        SiticoneChip_model_info_Decision.BorderColor = Color.FromArgb(CByte(210), CByte(210), CByte(210))
        SiticoneChip_model_info_Decision.BorderWidth = 1
        SiticoneChip_model_info_Decision.BottomLeftRadius = 20F
        SiticoneChip_model_info_Decision.BottomRightRadius = 20F
        SiticoneChip_model_info_Decision.CheckmarkColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Decision.CheckmarkPadding = New Padding(8, 8, 0, 8)
        SiticoneChip_model_info_Decision.CheckmarkScale = 0.6F
        SiticoneChip_model_info_Decision.CheckmarkThickness = 2F
        SiticoneChip_model_info_Decision.CheckmarkWidth = 20
        SiticoneChip_model_info_Decision.CloseButtonBorderColor = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Decision.CloseButtonBorderThickness = 1F
        SiticoneChip_model_info_Decision.CloseButtonHoverBackColor = Color.FromArgb(CByte(30), CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Decision.CloseIconColor = Color.Black
        SiticoneChip_model_info_Decision.CloseIconHoverColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Decision.CloseIconInnerPadding = 4
        SiticoneChip_model_info_Decision.CloseIconPadding = New Padding(8)
        SiticoneChip_model_info_Decision.CloseIconSize = 20
        SiticoneChip_model_info_Decision.CloseIconThickness = 1.5F
        SiticoneChip_model_info_Decision.EnableHoverAnimation = False
        SiticoneChip_model_info_Decision.EnableRipples = False
        SiticoneChip_model_info_Decision.EnableSelection = False
        SiticoneChip_model_info_Decision.FillColor = Color.Silver
        SiticoneChip_model_info_Decision.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        SiticoneChip_model_info_Decision.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        SiticoneChip_model_info_Decision.Group = ""
        SiticoneChip_model_info_Decision.HoverColor = Color.Silver
        SiticoneChip_model_info_Decision.HoverTextColor = Color.Empty
        SiticoneChip_model_info_Decision.IsSelected = False
        SiticoneChip_model_info_Decision.Location = New Point(514, 40)
        SiticoneChip_model_info_Decision.Name = "SiticoneChip_model_info_Decision"
        SiticoneChip_model_info_Decision.Padding = New Padding(8, 4, 8, 4)
        SiticoneChip_model_info_Decision.PressedColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneChip_model_info_Decision.RippleColor = Color.Gray
        SiticoneChip_model_info_Decision.RippleDurationMS = 500
        SiticoneChip_model_info_Decision.RippleOpacity = 0.1F
        SiticoneChip_model_info_Decision.SelectedFillColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        SiticoneChip_model_info_Decision.SelectedTextColor = Color.Empty
        SiticoneChip_model_info_Decision.ShowCheckmark = True
        SiticoneChip_model_info_Decision.ShowCloseButton = False
        SiticoneChip_model_info_Decision.ShowCloseButtonBorder = False
        SiticoneChip_model_info_Decision.Size = New Size(125, 29)
        SiticoneChip_model_info_Decision.TabIndex = 52
        SiticoneChip_model_info_Decision.Text = "decision"
        ToolTip1.SetToolTip(SiticoneChip_model_info_Decision, "Indicates whether the model is optimized for structured decision-making and classification tasks.")
        SiticoneChip_model_info_Decision.TopLeftRadius = 20F
        SiticoneChip_model_info_Decision.TopRightRadius = 20F
        ' 
        ' SiticoneChip_model_info_Rerank
        ' 
        SiticoneChip_model_info_Rerank.AccentColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneChip_model_info_Rerank.AutoDisposeOnClose = True
        SiticoneChip_model_info_Rerank.Avatar = Nothing
        SiticoneChip_model_info_Rerank.BackColor = Color.Transparent
        SiticoneChip_model_info_Rerank.BorderColor = Color.FromArgb(CByte(210), CByte(210), CByte(210))
        SiticoneChip_model_info_Rerank.BorderWidth = 1
        SiticoneChip_model_info_Rerank.BottomLeftRadius = 20F
        SiticoneChip_model_info_Rerank.BottomRightRadius = 20F
        SiticoneChip_model_info_Rerank.CheckmarkColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Rerank.CheckmarkPadding = New Padding(8, 8, 0, 8)
        SiticoneChip_model_info_Rerank.CheckmarkScale = 0.6F
        SiticoneChip_model_info_Rerank.CheckmarkThickness = 2F
        SiticoneChip_model_info_Rerank.CheckmarkWidth = 20
        SiticoneChip_model_info_Rerank.CloseButtonBorderColor = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Rerank.CloseButtonBorderThickness = 1F
        SiticoneChip_model_info_Rerank.CloseButtonHoverBackColor = Color.FromArgb(CByte(30), CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Rerank.CloseIconColor = Color.Black
        SiticoneChip_model_info_Rerank.CloseIconHoverColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Rerank.CloseIconInnerPadding = 4
        SiticoneChip_model_info_Rerank.CloseIconPadding = New Padding(8)
        SiticoneChip_model_info_Rerank.CloseIconSize = 20
        SiticoneChip_model_info_Rerank.CloseIconThickness = 1.5F
        SiticoneChip_model_info_Rerank.EnableHoverAnimation = False
        SiticoneChip_model_info_Rerank.EnableRipples = False
        SiticoneChip_model_info_Rerank.EnableSelection = False
        SiticoneChip_model_info_Rerank.FillColor = Color.Silver
        SiticoneChip_model_info_Rerank.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        SiticoneChip_model_info_Rerank.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        SiticoneChip_model_info_Rerank.Group = ""
        SiticoneChip_model_info_Rerank.HoverColor = Color.Silver
        SiticoneChip_model_info_Rerank.HoverTextColor = Color.Empty
        SiticoneChip_model_info_Rerank.IsSelected = False
        SiticoneChip_model_info_Rerank.Location = New Point(387, 40)
        SiticoneChip_model_info_Rerank.Name = "SiticoneChip_model_info_Rerank"
        SiticoneChip_model_info_Rerank.Padding = New Padding(8, 4, 8, 4)
        SiticoneChip_model_info_Rerank.PressedColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneChip_model_info_Rerank.RippleColor = Color.Gray
        SiticoneChip_model_info_Rerank.RippleDurationMS = 500
        SiticoneChip_model_info_Rerank.RippleOpacity = 0.1F
        SiticoneChip_model_info_Rerank.SelectedFillColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        SiticoneChip_model_info_Rerank.SelectedTextColor = Color.Empty
        SiticoneChip_model_info_Rerank.ShowCheckmark = True
        SiticoneChip_model_info_Rerank.ShowCloseButton = False
        SiticoneChip_model_info_Rerank.ShowCloseButtonBorder = False
        SiticoneChip_model_info_Rerank.Size = New Size(125, 29)
        SiticoneChip_model_info_Rerank.TabIndex = 63
        SiticoneChip_model_info_Rerank.Text = "rerank"
        ToolTip1.SetToolTip(SiticoneChip_model_info_Rerank, "Indicates whether the model supports reranking search results by relevance.")
        SiticoneChip_model_info_Rerank.TopLeftRadius = 20F
        SiticoneChip_model_info_Rerank.TopRightRadius = 20F
        ' 
        ' SiticoneChip_model_info_Context
        ' 
        SiticoneChip_model_info_Context.AccentColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        SiticoneChip_model_info_Context.AutoDisposeOnClose = True
        SiticoneChip_model_info_Context.Avatar = Nothing
        SiticoneChip_model_info_Context.BackColor = Color.Transparent
        SiticoneChip_model_info_Context.BorderColor = Color.FromArgb(CByte(210), CByte(210), CByte(210))
        SiticoneChip_model_info_Context.BorderWidth = 1
        SiticoneChip_model_info_Context.BottomLeftRadius = 20F
        SiticoneChip_model_info_Context.BottomRightRadius = 20F
        SiticoneChip_model_info_Context.CheckmarkColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Context.CheckmarkPadding = New Padding(8, 8, 0, 8)
        SiticoneChip_model_info_Context.CheckmarkScale = 0.6F
        SiticoneChip_model_info_Context.CheckmarkThickness = 2F
        SiticoneChip_model_info_Context.CheckmarkWidth = 20
        SiticoneChip_model_info_Context.CloseButtonBorderColor = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Context.CloseButtonBorderThickness = 1F
        SiticoneChip_model_info_Context.CloseButtonHoverBackColor = Color.FromArgb(CByte(30), CByte(128), CByte(128), CByte(128))
        SiticoneChip_model_info_Context.CloseIconColor = Color.Black
        SiticoneChip_model_info_Context.CloseIconHoverColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        SiticoneChip_model_info_Context.CloseIconInnerPadding = 4
        SiticoneChip_model_info_Context.CloseIconPadding = New Padding(8)
        SiticoneChip_model_info_Context.CloseIconSize = 20
        SiticoneChip_model_info_Context.CloseIconThickness = 1.5F
        SiticoneChip_model_info_Context.EnableHoverAnimation = False
        SiticoneChip_model_info_Context.EnableRipples = False
        SiticoneChip_model_info_Context.EnableSelection = False
        SiticoneChip_model_info_Context.FillColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        SiticoneChip_model_info_Context.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        SiticoneChip_model_info_Context.ForeColor = Color.FromArgb(CByte(20), CByte(20), CByte(20))
        SiticoneChip_model_info_Context.Group = ""
        SiticoneChip_model_info_Context.HoverColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        SiticoneChip_model_info_Context.HoverTextColor = Color.Empty
        SiticoneChip_model_info_Context.IsSelected = False
        SiticoneChip_model_info_Context.Location = New Point(6, 75)
        SiticoneChip_model_info_Context.Name = "SiticoneChip_model_info_Context"
        SiticoneChip_model_info_Context.Padding = New Padding(8, 4, 8, 4)
        SiticoneChip_model_info_Context.PressedColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneChip_model_info_Context.RippleColor = Color.Gray
        SiticoneChip_model_info_Context.RippleDurationMS = 500
        SiticoneChip_model_info_Context.RippleOpacity = 0.1F
        SiticoneChip_model_info_Context.SelectedFillColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        SiticoneChip_model_info_Context.SelectedTextColor = Color.Empty
        SiticoneChip_model_info_Context.ShowCheckmark = True
        SiticoneChip_model_info_Context.ShowCloseButton = False
        SiticoneChip_model_info_Context.ShowCloseButtonBorder = False
        SiticoneChip_model_info_Context.Size = New Size(252, 29)
        SiticoneChip_model_info_Context.TabIndex = 9
        SiticoneChip_model_info_Context.Text = "context: ?"
        ToolTip1.SetToolTip(SiticoneChip_model_info_Context, "Displays the maximum context window size (in tokens) supported by the model.")
        SiticoneChip_model_info_Context.TopLeftRadius = 20F
        SiticoneChip_model_info_Context.TopRightRadius = 20F
        ' 
        ' SplitContainer_model_info
        ' 
        SplitContainer_model_info.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        SplitContainer_model_info.Location = New Point(7, 339)
        SplitContainer_model_info.Name = "SplitContainer_model_info"
        ' 
        ' SplitContainer_model_info.Panel1
        ' 
        SplitContainer_model_info.Panel1.Controls.Add(SiticoneLabel_model_info_tags)
        SplitContainer_model_info.Panel1.Controls.Add(Scintilla_model_info)
        ' 
        ' SplitContainer_model_info.Panel2
        ' 
        SplitContainer_model_info.Panel2.Controls.Add(SiticoneLabel_model_info_show)
        SplitContainer_model_info.Panel2.Controls.Add(Scintilla_model_info_request)
        SplitContainer_model_info.Size = New Size(1442, 268)
        SplitContainer_model_info.SplitterDistance = 696
        SplitContainer_model_info.TabIndex = 70
        ' 
        ' SiticoneLabel_model_info_tags
        ' 
        SiticoneLabel_model_info_tags.BackColor = Color.Transparent
        SiticoneLabel_model_info_tags.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_model_info_tags.Location = New Point(3, 0)
        SiticoneLabel_model_info_tags.Name = "SiticoneLabel_model_info_tags"
        SiticoneLabel_model_info_tags.Size = New Size(151, 21)
        SiticoneLabel_model_info_tags.TabIndex = 65
        SiticoneLabel_model_info_tags.Text = "Model Info (/api/tags):"
        ' 
        ' Scintilla_model_info
        ' 
        Scintilla_model_info.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Scintilla_model_info.AutocompleteListSelectedBackColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        Scintilla_model_info.Font = New Font("Consolas", 10F)
        Scintilla_model_info.LexerName = "json"
        Scintilla_model_info.Location = New Point(3, 24)
        Scintilla_model_info.Name = "Scintilla_model_info"
        Scintilla_model_info.ScrollWidth = 70
        Scintilla_model_info.Size = New Size(690, 241)
        Scintilla_model_info.TabIndex = 49
        ' 
        ' SiticoneLabel_model_info_show
        ' 
        SiticoneLabel_model_info_show.BackColor = Color.Transparent
        SiticoneLabel_model_info_show.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_model_info_show.Location = New Point(3, 0)
        SiticoneLabel_model_info_show.Name = "SiticoneLabel_model_info_show"
        SiticoneLabel_model_info_show.Size = New Size(151, 21)
        SiticoneLabel_model_info_show.TabIndex = 66
        SiticoneLabel_model_info_show.Text = "Model Info (/api/show):"
        ' 
        ' Scintilla_model_info_request
        ' 
        Scintilla_model_info_request.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Scintilla_model_info_request.AutocompleteListSelectedBackColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        Scintilla_model_info_request.Font = New Font("Consolas", 10F)
        Scintilla_model_info_request.LexerName = "json"
        Scintilla_model_info_request.Location = New Point(3, 24)
        Scintilla_model_info_request.Name = "Scintilla_model_info_request"
        Scintilla_model_info_request.ScrollWidth = 70
        Scintilla_model_info_request.Size = New Size(736, 241)
        Scintilla_model_info_request.TabIndex = 48
        ' 
        ' SiticoneButton_show_licence
        ' 
        SiticoneButton_show_licence.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_show_licence.AccessibleName = "Show License"
        SiticoneButton_show_licence.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        SiticoneButton_show_licence.AutoSizeBasedOnText = False
        SiticoneButton_show_licence.BackColor = Color.Transparent
        SiticoneButton_show_licence.BadgeBackColor = Color.Red
        SiticoneButton_show_licence.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_show_licence.BadgeValue = 0
        SiticoneButton_show_licence.BadgeValueForeColor = Color.White
        SiticoneButton_show_licence.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_show_licence.BorderWidth = 2
        SiticoneButton_show_licence.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_show_licence.ButtonImage = Nothing
        SiticoneButton_show_licence.ButtonTextLeftPadding = 0
        SiticoneButton_show_licence.CanBeep = True
        SiticoneButton_show_licence.CanGlow = False
        SiticoneButton_show_licence.CanShake = True
        SiticoneButton_show_licence.ContextMenuStripEx = Nothing
        SiticoneButton_show_licence.CornerRadiusBottomLeft = 8
        SiticoneButton_show_licence.CornerRadiusBottomRight = 8
        SiticoneButton_show_licence.CornerRadiusTopLeft = 8
        SiticoneButton_show_licence.CornerRadiusTopRight = 8
        SiticoneButton_show_licence.CustomCursor = Cursors.Default
        SiticoneButton_show_licence.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_show_licence.EnableLongPress = False
        SiticoneButton_show_licence.EnablePressAnimation = True
        SiticoneButton_show_licence.EnableRippleEffect = True
        SiticoneButton_show_licence.EnableShadow = False
        SiticoneButton_show_licence.EnableTextWrapping = False
        SiticoneButton_show_licence.Font = New Font("Segoe UI", 9F)
        SiticoneButton_show_licence.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_show_licence.GlowIntensity = 100
        SiticoneButton_show_licence.GlowRadius = 20F
        SiticoneButton_show_licence.GradientBackground = False
        SiticoneButton_show_licence.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_show_licence.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_show_licence.HintText = Nothing
        SiticoneButton_show_licence.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_show_licence.HoverFontStyle = FontStyle.Regular
        SiticoneButton_show_licence.HoverTextColor = Color.White
        SiticoneButton_show_licence.HoverTransitionDuration = 250
        SiticoneButton_show_licence.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_show_licence.ImagePadding = 5
        SiticoneButton_show_licence.ImageSize = New Size(16, 16)
        SiticoneButton_show_licence.IsRadial = False
        SiticoneButton_show_licence.IsReadOnly = False
        SiticoneButton_show_licence.IsToggleButton = False
        SiticoneButton_show_licence.IsToggled = False
        SiticoneButton_show_licence.Location = New Point(1342, 613)
        SiticoneButton_show_licence.LongPressDurationMS = 1000
        SiticoneButton_show_licence.Name = "SiticoneButton_show_licence"
        SiticoneButton_show_licence.NormalFontStyle = FontStyle.Regular
        SiticoneButton_show_licence.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_show_licence.ParticleCount = 15
        SiticoneButton_show_licence.PressAnimationScale = 0.97F
        SiticoneButton_show_licence.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_show_licence.PressedFontStyle = FontStyle.Regular
        SiticoneButton_show_licence.PressTransitionDuration = 150
        SiticoneButton_show_licence.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_show_licence.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_show_licence.RippleOpacity = 0.3F
        SiticoneButton_show_licence.RippleRadiusMultiplier = 0.6F
        SiticoneButton_show_licence.ShadowBlur = 5
        SiticoneButton_show_licence.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_show_licence.ShadowOffset = New Point(2, 2)
        SiticoneButton_show_licence.ShakeDuration = 500
        SiticoneButton_show_licence.ShakeIntensity = 5
        SiticoneButton_show_licence.Size = New Size(107, 24)
        SiticoneButton_show_licence.TabIndex = 46
        SiticoneButton_show_licence.Text = "Show License"
        SiticoneButton_show_licence.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_show_licence.TextColor = Color.White
        SiticoneButton_show_licence.TooltipText = Nothing
        SiticoneButton_show_licence.UseAdvancedRendering = True
        SiticoneButton_show_licence.UseParticles = False
        ' 
        ' SiticoneLabel1_model_info_description
        ' 
        SiticoneLabel1_model_info_description.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        SiticoneLabel1_model_info_description.BackColor = Color.Transparent
        SiticoneLabel1_model_info_description.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        SiticoneLabel1_model_info_description.ForeColor = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneLabel1_model_info_description.Location = New Point(6, 3)
        SiticoneLabel1_model_info_description.Name = "SiticoneLabel1_model_info_description"
        SiticoneLabel1_model_info_description.Size = New Size(1443, 25)
        SiticoneLabel1_model_info_description.TabIndex = 2
        SiticoneLabel1_model_info_description.Text = "unknown"
        SiticoneLabel1_model_info_description.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' TabPage_modelparameter
        ' 
        TabPage_modelparameter.BackColor = Color.WhiteSmoke
        TabPage_modelparameter.Controls.Add(SiticoneFlatPanel6)
        TabPage_modelparameter.Controls.Add(SiticoneFlatPanel_trenn4)
        TabPage_modelparameter.Controls.Add(SiticoneLabel27)
        TabPage_modelparameter.Controls.Add(SiticoneDropdown_voice)
        TabPage_modelparameter.Controls.Add(SiticoneFlatPanel_trenn3)
        TabPage_modelparameter.Controls.Add(SiticoneFlatPanel_trenn2)
        TabPage_modelparameter.Controls.Add(SiticoneFlatPanel_trenn1)
        TabPage_modelparameter.Controls.Add(SiticoneFlatPanel_format_use)
        TabPage_modelparameter.Controls.Add(SiticoneFlatPanel_system_use)
        TabPage_modelparameter.Controls.Add(Scintilla_format)
        TabPage_modelparameter.Controls.Add(SiticoneButton_link_content_prompt)
        TabPage_modelparameter.Controls.Add(SiticoneTextArea_content_prompt)
        TabPage_modelparameter.Controls.Add(SiticoneLabel13)
        TabPage_modelparameter.Controls.Add(SiticoneButton_link_output_format)
        TabPage_modelparameter.Controls.Add(SiticoneButton_link_system_prompt)
        TabPage_modelparameter.Controls.Add(SiticoneButton_link_options_parameter)
        TabPage_modelparameter.Controls.Add(SiticoneLabel6)
        TabPage_modelparameter.Controls.Add(SiticoneButton_load_parameter)
        TabPage_modelparameter.Controls.Add(SiticoneButton_save_parameter)
        TabPage_modelparameter.Controls.Add(SiticoneLabel1)
        TabPage_modelparameter.Controls.Add(dgv_option)
        TabPage_modelparameter.Controls.Add(SiticoneLabel4)
        TabPage_modelparameter.Controls.Add(SiticoneTextArea_system)
        TabPage_modelparameter.Location = New Point(4, 54)
        TabPage_modelparameter.Name = "TabPage_modelparameter"
        TabPage_modelparameter.Padding = New Padding(3)
        TabPage_modelparameter.Size = New Size(1455, 644)
        SiticoneTabControl_tab.SetTabImage(TabPage_modelparameter, My.Resources.Resource_svg.Model_Parameter)
        TabPage_modelparameter.TabIndex = 0
        TabPage_modelparameter.Text = "Model Parameter"
        ' 
        ' SiticoneFlatPanel6
        ' 
        SiticoneFlatPanel6.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        SiticoneFlatPanel6.BackColor = Color.Transparent
        SiticoneFlatPanel6.Controls.Add(SiticoneLabel7)
        SiticoneFlatPanel6.Controls.Add(SiticoneToggleSwitch_speech_api_use)
        SiticoneFlatPanel6.Location = New Point(863, 104)
        SiticoneFlatPanel6.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel6.Name = "SiticoneFlatPanel6"
        SiticoneFlatPanel6.Size = New Size(178, 25)
        SiticoneFlatPanel6.TabIndex = 68
        ' 
        ' SiticoneLabel7
        ' 
        SiticoneLabel7.BackColor = Color.Transparent
        SiticoneLabel7.Dock = DockStyle.Right
        SiticoneLabel7.Font = New Font("Segoe UI", 10F)
        SiticoneLabel7.Location = New Point(56, 0)
        SiticoneLabel7.Name = "SiticoneLabel7"
        SiticoneLabel7.Size = New Size(122, 25)
        SiticoneLabel7.TabIndex = 55
        SiticoneLabel7.Text = "Use Speech API"
        SiticoneLabel7.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' SiticoneToggleSwitch_speech_api_use
        ' 
        SiticoneToggleSwitch_speech_api_use.AccessibleDescription = "A customizable toggle switch that can be turned on or off."
        SiticoneToggleSwitch_speech_api_use.AccessibleName = "Siticone Toggle Switch"
        SiticoneToggleSwitch_speech_api_use.AccessibleRole = AccessibleRole.CheckButton
        SiticoneToggleSwitch_speech_api_use.CanBeep = True
        SiticoneToggleSwitch_speech_api_use.CanShake = True
        SiticoneToggleSwitch_speech_api_use.DisabledColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneToggleSwitch_speech_api_use.DisallowToggling = False
        SiticoneToggleSwitch_speech_api_use.Dock = DockStyle.Left
        SiticoneToggleSwitch_speech_api_use.EnableGlowEffect = True
        SiticoneToggleSwitch_speech_api_use.ExtraThumbSize = 2
        SiticoneToggleSwitch_speech_api_use.IsOn = False
        SiticoneToggleSwitch_speech_api_use.IsReadOnly = False
        SiticoneToggleSwitch_speech_api_use.IsRequired = False
        SiticoneToggleSwitch_speech_api_use.LabelColor = Color.Black
        SiticoneToggleSwitch_speech_api_use.LabelFont = New Font("Segoe UI", 9F)
        SiticoneToggleSwitch_speech_api_use.Location = New Point(0, 0)
        SiticoneToggleSwitch_speech_api_use.Logger = Nothing
        SiticoneToggleSwitch_speech_api_use.Name = "SiticoneToggleSwitch_speech_api_use"
        SiticoneToggleSwitch_speech_api_use.OffBackColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_speech_api_use.OffBackColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_speech_api_use.OffBorderColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_speech_api_use.OffBorderColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_speech_api_use.OffIcon = Nothing
        SiticoneToggleSwitch_speech_api_use.OffThumbColor1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_speech_api_use.OffThumbColor2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_speech_api_use.OnBackColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_speech_api_use.OnBackColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_speech_api_use.OnBorderColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_speech_api_use.OnBorderColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_speech_api_use.OnIcon = Nothing
        SiticoneToggleSwitch_speech_api_use.OnThumbColor1 = Color.White
        SiticoneToggleSwitch_speech_api_use.OnThumbColor2 = Color.White
        SiticoneToggleSwitch_speech_api_use.PreventToggleOff = False
        SiticoneToggleSwitch_speech_api_use.RippleColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneToggleSwitch_speech_api_use.RippleExpansionRate = 2F
        SiticoneToggleSwitch_speech_api_use.RippleOpacityDecay = 0.02F
        SiticoneToggleSwitch_speech_api_use.Size = New Size(50, 25)
        SiticoneToggleSwitch_speech_api_use.TabIndex = 54
        SiticoneToggleSwitch_speech_api_use.ToggleOffSoundPath = ""
        SiticoneToggleSwitch_speech_api_use.ToggleOnSoundPath = ""
        SiticoneToggleSwitch_speech_api_use.ToolTipText = ""
        SiticoneToggleSwitch_speech_api_use.TrackDeviceTheme = True
        ' 
        ' SiticoneFlatPanel_trenn4
        ' 
        SiticoneFlatPanel_trenn4.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneFlatPanel_trenn4.BackColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneFlatPanel_trenn4.Controls.Add(SiticoneFlatPanel5)
        SiticoneFlatPanel_trenn4.Location = New Point(1068, 607)
        SiticoneFlatPanel_trenn4.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel_trenn4.Name = "SiticoneFlatPanel_trenn4"
        SiticoneFlatPanel_trenn4.Size = New Size(152, 36)
        SiticoneFlatPanel_trenn4.TabIndex = 67
        ' 
        ' SiticoneFlatPanel5
        ' 
        SiticoneFlatPanel5.BackColor = Color.Transparent
        SiticoneFlatPanel5.Controls.Add(SiticoneLabel10)
        SiticoneFlatPanel5.Controls.Add(SiticoneToggleSwitch_stream_use)
        SiticoneFlatPanel5.Location = New Point(8, 5)
        SiticoneFlatPanel5.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel5.Name = "SiticoneFlatPanel5"
        SiticoneFlatPanel5.Size = New Size(178, 25)
        SiticoneFlatPanel5.TabIndex = 66
        ' 
        ' SiticoneLabel10
        ' 
        SiticoneLabel10.BackColor = Color.Transparent
        SiticoneLabel10.Dock = DockStyle.Right
        SiticoneLabel10.Font = New Font("Segoe UI", 10F)
        SiticoneLabel10.Location = New Point(55, 0)
        SiticoneLabel10.Name = "SiticoneLabel10"
        SiticoneLabel10.Size = New Size(123, 25)
        SiticoneLabel10.TabIndex = 55
        SiticoneLabel10.Text = "Use Stream"
        SiticoneLabel10.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' SiticoneToggleSwitch_stream_use
        ' 
        SiticoneToggleSwitch_stream_use.AccessibleDescription = "A customizable toggle switch that can be turned on or off."
        SiticoneToggleSwitch_stream_use.AccessibleName = "Siticone Toggle Switch"
        SiticoneToggleSwitch_stream_use.AccessibleRole = AccessibleRole.CheckButton
        SiticoneToggleSwitch_stream_use.CanBeep = True
        SiticoneToggleSwitch_stream_use.CanShake = True
        SiticoneToggleSwitch_stream_use.DisabledColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneToggleSwitch_stream_use.DisallowToggling = False
        SiticoneToggleSwitch_stream_use.Dock = DockStyle.Left
        SiticoneToggleSwitch_stream_use.EnableGlowEffect = True
        SiticoneToggleSwitch_stream_use.ExtraThumbSize = 2
        SiticoneToggleSwitch_stream_use.IsOn = False
        SiticoneToggleSwitch_stream_use.IsReadOnly = False
        SiticoneToggleSwitch_stream_use.IsRequired = False
        SiticoneToggleSwitch_stream_use.LabelColor = Color.Black
        SiticoneToggleSwitch_stream_use.LabelFont = New Font("Segoe UI", 9F)
        SiticoneToggleSwitch_stream_use.Location = New Point(0, 0)
        SiticoneToggleSwitch_stream_use.Logger = Nothing
        SiticoneToggleSwitch_stream_use.Name = "SiticoneToggleSwitch_stream_use"
        SiticoneToggleSwitch_stream_use.OffBackColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_stream_use.OffBackColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_stream_use.OffBorderColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_stream_use.OffBorderColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_stream_use.OffIcon = Nothing
        SiticoneToggleSwitch_stream_use.OffThumbColor1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_stream_use.OffThumbColor2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_stream_use.OnBackColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_stream_use.OnBackColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_stream_use.OnBorderColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_stream_use.OnBorderColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_stream_use.OnIcon = Nothing
        SiticoneToggleSwitch_stream_use.OnThumbColor1 = Color.White
        SiticoneToggleSwitch_stream_use.OnThumbColor2 = Color.White
        SiticoneToggleSwitch_stream_use.PreventToggleOff = False
        SiticoneToggleSwitch_stream_use.RippleColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneToggleSwitch_stream_use.RippleExpansionRate = 2F
        SiticoneToggleSwitch_stream_use.RippleOpacityDecay = 0.02F
        SiticoneToggleSwitch_stream_use.Size = New Size(50, 25)
        SiticoneToggleSwitch_stream_use.TabIndex = 59
        SiticoneToggleSwitch_stream_use.ToggleOffSoundPath = ""
        SiticoneToggleSwitch_stream_use.ToggleOnSoundPath = ""
        ToolTip1.SetToolTip(SiticoneToggleSwitch_stream_use, "Aktiviert den Streaming-Modus: Antwort-Chunks werden live empfangen und im Markdown-Tab angezeigt.")
        SiticoneToggleSwitch_stream_use.ToolTipText = ""
        SiticoneToggleSwitch_stream_use.TrackDeviceTheme = True
        ' 
        ' SiticoneLabel27
        ' 
        SiticoneLabel27.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        SiticoneLabel27.BackColor = Color.Transparent
        SiticoneLabel27.Font = New Font("Segoe UI", 10F)
        SiticoneLabel27.Location = New Point(1047, 106)
        SiticoneLabel27.Name = "SiticoneLabel27"
        SiticoneLabel27.Size = New Size(200, 21)
        SiticoneLabel27.TabIndex = 65
        SiticoneLabel27.Text = "Text-to-Speech Speaker Voice:"
        ' 
        ' SiticoneDropdown_voice
        ' 
        SiticoneDropdown_voice.AllowMultipleSelection = False
        SiticoneDropdown_voice.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        SiticoneDropdown_voice.BackColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneDropdown_voice.BorderColor = Color.Gray
        SiticoneDropdown_voice.BorderSize = 2
        SiticoneDropdown_voice.CanBeep = False
        SiticoneDropdown_voice.CanShake = True
        SiticoneDropdown_voice.CornerRadius = 8
        SiticoneDropdown_voice.DataSource = Nothing
        SiticoneDropdown_voice.DisplayMember = Nothing
        SiticoneDropdown_voice.DropdownBackColor = Color.White
        SiticoneDropdown_voice.DropdownCornerRadius = 8
        SiticoneDropdown_voice.DropdownWidth = 0
        SiticoneDropdown_voice.DropShadowEnabled = False
        SiticoneDropdown_voice.Font = New Font("Segoe UI", 10F)
        SiticoneDropdown_voice.ForeColor = Color.DimGray
        SiticoneDropdown_voice.HoveredItemBackColor = Color.LightGray
        SiticoneDropdown_voice.HoveredItemTextColor = Color.Black
        SiticoneDropdown_voice.IsReadonly = False
        SiticoneDropdown_voice.ItemHeight = 30
        SiticoneDropdown_voice.Location = New Point(1253, 99)
        SiticoneDropdown_voice.MaxDropDownItems = 8
        SiticoneDropdown_voice.Name = "SiticoneDropdown_voice"
        SiticoneDropdown_voice.NotFoundBackColor = Color.Transparent
        SiticoneDropdown_voice.NotFoundFont = Nothing
        SiticoneDropdown_voice.NotFoundTextColor = Color.Gray
        SiticoneDropdown_voice.PlaceholderColor = Color.Gray
        SiticoneDropdown_voice.PlaceholderDisappearsOnFocus = False
        SiticoneDropdown_voice.PlaceholderText = "Select a Voice"
        SiticoneDropdown_voice.SearchTextColor = Color.DimGray
        SiticoneDropdown_voice.SearchTextFont = Nothing
        SiticoneDropdown_voice.SelectedIndex = -1
        SiticoneDropdown_voice.SelectedItem = Nothing
        SiticoneDropdown_voice.SelectedItemBackColor = Color.LightBlue
        SiticoneDropdown_voice.SelectedItemTextColor = Color.Black
        SiticoneDropdown_voice.SelectedValue = Nothing
        SiticoneDropdown_voice.Size = New Size(194, 30)
        SiticoneDropdown_voice.TabIndex = 64
        ToolTip1.SetToolTip(SiticoneDropdown_voice, "Select the speaker voice for text-to-speech generation.")
        SiticoneDropdown_voice.UnselectedItemTextColor = Color.Black
        SiticoneDropdown_voice.ValueMember = Nothing
        ' 
        ' SiticoneFlatPanel_trenn3
        ' 
        SiticoneFlatPanel_trenn3.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneFlatPanel_trenn3.BackColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneFlatPanel_trenn3.Controls.Add(SiticoneFlatPanel_thinking_use)
        SiticoneFlatPanel_trenn3.Controls.Add(SiticoneDropdown_thinking_use)
        SiticoneFlatPanel_trenn3.Location = New Point(188, 607)
        SiticoneFlatPanel_trenn3.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel_trenn3.Name = "SiticoneFlatPanel_trenn3"
        SiticoneFlatPanel_trenn3.Size = New Size(324, 36)
        SiticoneFlatPanel_trenn3.TabIndex = 63
        ' 
        ' SiticoneFlatPanel_thinking_use
        ' 
        SiticoneFlatPanel_thinking_use.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneFlatPanel_thinking_use.BackColor = Color.Transparent
        SiticoneFlatPanel_thinking_use.Controls.Add(SiticoneLabel_thinking_use)
        SiticoneFlatPanel_thinking_use.Controls.Add(SiticoneToggleSwitch_thinking_use)
        SiticoneFlatPanel_thinking_use.Location = New Point(3, 6)
        SiticoneFlatPanel_thinking_use.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel_thinking_use.Name = "SiticoneFlatPanel_thinking_use"
        SiticoneFlatPanel_thinking_use.Size = New Size(209, 25)
        SiticoneFlatPanel_thinking_use.TabIndex = 57
        ' 
        ' SiticoneLabel_thinking_use
        ' 
        SiticoneLabel_thinking_use.BackColor = Color.Transparent
        SiticoneLabel_thinking_use.Dock = DockStyle.Right
        SiticoneLabel_thinking_use.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_thinking_use.Location = New Point(50, 0)
        SiticoneLabel_thinking_use.Name = "SiticoneLabel_thinking_use"
        SiticoneLabel_thinking_use.Size = New Size(159, 25)
        SiticoneLabel_thinking_use.TabIndex = 55
        SiticoneLabel_thinking_use.Text = "Use Thinking Parameter:"
        SiticoneLabel_thinking_use.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' SiticoneToggleSwitch_thinking_use
        ' 
        SiticoneToggleSwitch_thinking_use.AccessibleDescription = "A customizable toggle switch that can be turned on or off."
        SiticoneToggleSwitch_thinking_use.AccessibleName = "Siticone Toggle Switch"
        SiticoneToggleSwitch_thinking_use.AccessibleRole = AccessibleRole.CheckButton
        SiticoneToggleSwitch_thinking_use.CanBeep = True
        SiticoneToggleSwitch_thinking_use.CanShake = True
        SiticoneToggleSwitch_thinking_use.DisabledColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneToggleSwitch_thinking_use.DisallowToggling = False
        SiticoneToggleSwitch_thinking_use.Dock = DockStyle.Left
        SiticoneToggleSwitch_thinking_use.EnableGlowEffect = True
        SiticoneToggleSwitch_thinking_use.ExtraThumbSize = 2
        SiticoneToggleSwitch_thinking_use.IsOn = False
        SiticoneToggleSwitch_thinking_use.IsReadOnly = False
        SiticoneToggleSwitch_thinking_use.IsRequired = False
        SiticoneToggleSwitch_thinking_use.LabelColor = Color.Black
        SiticoneToggleSwitch_thinking_use.LabelFont = New Font("Segoe UI", 9F)
        SiticoneToggleSwitch_thinking_use.Location = New Point(0, 0)
        SiticoneToggleSwitch_thinking_use.Logger = Nothing
        SiticoneToggleSwitch_thinking_use.Name = "SiticoneToggleSwitch_thinking_use"
        SiticoneToggleSwitch_thinking_use.OffBackColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_thinking_use.OffBackColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_thinking_use.OffBorderColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_thinking_use.OffBorderColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_thinking_use.OffIcon = Nothing
        SiticoneToggleSwitch_thinking_use.OffThumbColor1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_thinking_use.OffThumbColor2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_thinking_use.OnBackColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_thinking_use.OnBackColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_thinking_use.OnBorderColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_thinking_use.OnBorderColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_thinking_use.OnIcon = Nothing
        SiticoneToggleSwitch_thinking_use.OnThumbColor1 = Color.White
        SiticoneToggleSwitch_thinking_use.OnThumbColor2 = Color.White
        SiticoneToggleSwitch_thinking_use.PreventToggleOff = False
        SiticoneToggleSwitch_thinking_use.RippleColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneToggleSwitch_thinking_use.RippleExpansionRate = 2F
        SiticoneToggleSwitch_thinking_use.RippleOpacityDecay = 0.02F
        SiticoneToggleSwitch_thinking_use.Size = New Size(50, 25)
        SiticoneToggleSwitch_thinking_use.TabIndex = 54
        SiticoneToggleSwitch_thinking_use.ToggleOffSoundPath = ""
        SiticoneToggleSwitch_thinking_use.ToggleOnSoundPath = ""
        SiticoneToggleSwitch_thinking_use.ToolTipText = ""
        SiticoneToggleSwitch_thinking_use.TrackDeviceTheme = True
        ' 
        ' SiticoneDropdown_thinking_use
        ' 
        SiticoneDropdown_thinking_use.AllowMultipleSelection = False
        SiticoneDropdown_thinking_use.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneDropdown_thinking_use.BackColor = Color.White
        SiticoneDropdown_thinking_use.BorderColor = Color.Gray
        SiticoneDropdown_thinking_use.BorderSize = 2
        SiticoneDropdown_thinking_use.CanBeep = False
        SiticoneDropdown_thinking_use.CanShake = True
        SiticoneDropdown_thinking_use.CornerRadius = 8
        SiticoneDropdown_thinking_use.DataSource = Nothing
        SiticoneDropdown_thinking_use.DisplayMember = Nothing
        SiticoneDropdown_thinking_use.DropdownBackColor = Color.White
        SiticoneDropdown_thinking_use.DropdownCornerRadius = 8
        SiticoneDropdown_thinking_use.DropdownWidth = 0
        SiticoneDropdown_thinking_use.DropShadowEnabled = False
        SiticoneDropdown_thinking_use.Font = New Font("Segoe UI", 10F)
        SiticoneDropdown_thinking_use.ForeColor = Color.DimGray
        SiticoneDropdown_thinking_use.HoveredItemBackColor = Color.LightGray
        SiticoneDropdown_thinking_use.HoveredItemTextColor = Color.Black
        SiticoneDropdown_thinking_use.IsReadonly = False
        SiticoneDropdown_thinking_use.ItemHeight = 30
        SiticoneDropdown_thinking_use.Items.AddRange(New String() {"false", "true", "low", "medium", "high"})
        SiticoneDropdown_thinking_use.Location = New Point(218, 4)
        SiticoneDropdown_thinking_use.MaxDropDownItems = 8
        SiticoneDropdown_thinking_use.Name = "SiticoneDropdown_thinking_use"
        SiticoneDropdown_thinking_use.NotFoundBackColor = Color.Transparent
        SiticoneDropdown_thinking_use.NotFoundFont = Nothing
        SiticoneDropdown_thinking_use.NotFoundTextColor = Color.Gray
        SiticoneDropdown_thinking_use.PlaceholderColor = Color.Gray
        SiticoneDropdown_thinking_use.PlaceholderDisappearsOnFocus = False
        SiticoneDropdown_thinking_use.PlaceholderText = "Select think level"
        SiticoneDropdown_thinking_use.SearchTextColor = Color.DimGray
        SiticoneDropdown_thinking_use.SearchTextFont = Nothing
        SiticoneDropdown_thinking_use.SelectedIndex = 0
        SiticoneDropdown_thinking_use.SelectedItem = "false"
        SiticoneDropdown_thinking_use.SelectedItemBackColor = Color.LightBlue
        SiticoneDropdown_thinking_use.SelectedItemTextColor = Color.Black
        SiticoneDropdown_thinking_use.SelectedValue = Nothing
        SiticoneDropdown_thinking_use.Size = New Size(92, 30)
        SiticoneDropdown_thinking_use.TabIndex = 44
        SiticoneDropdown_thinking_use.Text = "true"
        SiticoneDropdown_thinking_use.UnselectedItemTextColor = Color.Black
        SiticoneDropdown_thinking_use.ValueMember = Nothing
        ' 
        ' SiticoneFlatPanel_trenn2
        ' 
        SiticoneFlatPanel_trenn2.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneFlatPanel_trenn2.BackColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneFlatPanel_trenn2.Controls.Add(SiticoneLabel5)
        SiticoneFlatPanel_trenn2.Controls.Add(SiticoneTextBox_timeout)
        SiticoneFlatPanel_trenn2.Location = New Point(8, 607)
        SiticoneFlatPanel_trenn2.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel_trenn2.Name = "SiticoneFlatPanel_trenn2"
        SiticoneFlatPanel_trenn2.Size = New Size(174, 36)
        SiticoneFlatPanel_trenn2.TabIndex = 62
        ' 
        ' SiticoneLabel5
        ' 
        SiticoneLabel5.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneLabel5.BackColor = Color.Transparent
        SiticoneLabel5.Font = New Font("Segoe UI", 10F)
        SiticoneLabel5.Location = New Point(3, 8)
        SiticoneLabel5.Name = "SiticoneLabel5"
        SiticoneLabel5.Size = New Size(82, 21)
        SiticoneLabel5.TabIndex = 36
        SiticoneLabel5.Text = "Timeout [s]:"
        ' 
        ' SiticoneTextBox_timeout
        ' 
        SiticoneTextBox_timeout.AccessibleDescription = "A customizable text input field."
        SiticoneTextBox_timeout.AccessibleName = "Text Box"
        SiticoneTextBox_timeout.AccessibleRole = AccessibleRole.Text
        SiticoneTextBox_timeout.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneTextBox_timeout.BackColor = Color.Transparent
        SiticoneTextBox_timeout.BlinkCount = 3
        SiticoneTextBox_timeout.BlinkShadow = False
        SiticoneTextBox_timeout.BorderColor1 = Color.LightSlateGray
        SiticoneTextBox_timeout.BorderColor2 = Color.LightSlateGray
        SiticoneTextBox_timeout.BorderFocusColor1 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_timeout.BorderFocusColor2 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_timeout.BorderSize = 2
        SiticoneTextBox_timeout.CanShake = True
        SiticoneTextBox_timeout.ContinuousBlink = False
        SiticoneTextBox_timeout.CornerRadiusBottomLeft = 8
        SiticoneTextBox_timeout.CornerRadiusBottomRight = 8
        SiticoneTextBox_timeout.CornerRadiusTopLeft = 8
        SiticoneTextBox_timeout.CornerRadiusTopRight = 8
        SiticoneTextBox_timeout.CursorBlinkRate = 500
        SiticoneTextBox_timeout.CursorColor = Color.Black
        SiticoneTextBox_timeout.CursorHeight = 26
        SiticoneTextBox_timeout.CursorOffset = 0
        SiticoneTextBox_timeout.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid
        SiticoneTextBox_timeout.CursorWidth = 1
        SiticoneTextBox_timeout.DisabledBackColor = Color.WhiteSmoke
        SiticoneTextBox_timeout.DisabledBorderColor = Color.LightGray
        SiticoneTextBox_timeout.DisabledTextColor = Color.Gray
        SiticoneTextBox_timeout.EnableDropShadow = False
        SiticoneTextBox_timeout.FillColor1 = Color.White
        SiticoneTextBox_timeout.FillColor2 = Color.White
        SiticoneTextBox_timeout.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        SiticoneTextBox_timeout.ForeColor = Color.DimGray
        SiticoneTextBox_timeout.HoverBorderColor1 = Color.Gray
        SiticoneTextBox_timeout.HoverBorderColor2 = Color.Gray
        SiticoneTextBox_timeout.IsEnabled = True
        SiticoneTextBox_timeout.Location = New Point(89, 4)
        SiticoneTextBox_timeout.Name = "SiticoneTextBox_timeout"
        SiticoneTextBox_timeout.PlaceholderColor = Color.Gray
        SiticoneTextBox_timeout.PlaceholderText = "Enter text here..."
        SiticoneTextBox_timeout.ReadOnlyBorderColor1 = Color.LightGray
        SiticoneTextBox_timeout.ReadOnlyBorderColor2 = Color.LightGray
        SiticoneTextBox_timeout.ReadOnlyFillColor1 = Color.WhiteSmoke
        SiticoneTextBox_timeout.ReadOnlyFillColor2 = Color.WhiteSmoke
        SiticoneTextBox_timeout.ReadOnlyPlaceholderColor = Color.DarkGray
        SiticoneTextBox_timeout.SelectionBackColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_timeout.ShadowAnimationDuration = 1
        SiticoneTextBox_timeout.ShadowBlur = 10
        SiticoneTextBox_timeout.ShadowColor = Color.FromArgb(CByte(15), CByte(0), CByte(0), CByte(0))
        SiticoneTextBox_timeout.Size = New Size(78, 28)
        SiticoneTextBox_timeout.SolidBorderColor = Color.LightSlateGray
        SiticoneTextBox_timeout.SolidBorderFocusColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_timeout.SolidBorderHoverColor = Color.Gray
        SiticoneTextBox_timeout.SolidFillColor = Color.White
        SiticoneTextBox_timeout.TabIndex = 37
        SiticoneTextBox_timeout.Text = "600"
        SiticoneTextBox_timeout.TextPadding = New Padding(11, 2, 11, 2)
        SiticoneTextBox_timeout.ValidationErrorMessage = "Invalid input."
        SiticoneTextBox_timeout.ValidationFunction = Nothing
        ' 
        ' SiticoneFlatPanel_trenn1
        ' 
        SiticoneFlatPanel_trenn1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneFlatPanel_trenn1.BackColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneFlatPanel_trenn1.Controls.Add(SiticoneFlatPanel_last_context)
        SiticoneFlatPanel_trenn1.Controls.Add(SiticoneButton_save_context)
        SiticoneFlatPanel_trenn1.Controls.Add(SiticoneButton_load_context)
        SiticoneFlatPanel_trenn1.Location = New Point(518, 607)
        SiticoneFlatPanel_trenn1.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel_trenn1.Name = "SiticoneFlatPanel_trenn1"
        SiticoneFlatPanel_trenn1.Size = New Size(544, 36)
        SiticoneFlatPanel_trenn1.TabIndex = 61
        ' 
        ' SiticoneFlatPanel_last_context
        ' 
        SiticoneFlatPanel_last_context.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneFlatPanel_last_context.BackColor = Color.Transparent
        SiticoneFlatPanel_last_context.Controls.Add(SiticoneLabel_last_context)
        SiticoneFlatPanel_last_context.Controls.Add(SiticoneToggleSwitch_last_context)
        SiticoneFlatPanel_last_context.Location = New Point(5, 6)
        SiticoneFlatPanel_last_context.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel_last_context.Name = "SiticoneFlatPanel_last_context"
        SiticoneFlatPanel_last_context.Size = New Size(253, 25)
        SiticoneFlatPanel_last_context.TabIndex = 58
        ' 
        ' SiticoneLabel_last_context
        ' 
        SiticoneLabel_last_context.BackColor = Color.Transparent
        SiticoneLabel_last_context.Dock = DockStyle.Right
        SiticoneLabel_last_context.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_last_context.Location = New Point(50, 0)
        SiticoneLabel_last_context.Name = "SiticoneLabel_last_context"
        SiticoneLabel_last_context.Size = New Size(203, 25)
        SiticoneLabel_last_context.TabIndex = 55
        SiticoneLabel_last_context.Text = "Use Last Context (0 Tokens)"
        SiticoneLabel_last_context.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' SiticoneToggleSwitch_last_context
        ' 
        SiticoneToggleSwitch_last_context.AccessibleDescription = "A customizable toggle switch that can be turned on or off."
        SiticoneToggleSwitch_last_context.AccessibleName = "Siticone Toggle Switch"
        SiticoneToggleSwitch_last_context.AccessibleRole = AccessibleRole.CheckButton
        SiticoneToggleSwitch_last_context.CanBeep = True
        SiticoneToggleSwitch_last_context.CanShake = True
        SiticoneToggleSwitch_last_context.DisabledColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneToggleSwitch_last_context.DisallowToggling = False
        SiticoneToggleSwitch_last_context.Dock = DockStyle.Left
        SiticoneToggleSwitch_last_context.EnableGlowEffect = True
        SiticoneToggleSwitch_last_context.ExtraThumbSize = 2
        SiticoneToggleSwitch_last_context.IsOn = False
        SiticoneToggleSwitch_last_context.IsReadOnly = False
        SiticoneToggleSwitch_last_context.IsRequired = False
        SiticoneToggleSwitch_last_context.LabelColor = Color.Black
        SiticoneToggleSwitch_last_context.LabelFont = New Font("Segoe UI", 9F)
        SiticoneToggleSwitch_last_context.Location = New Point(0, 0)
        SiticoneToggleSwitch_last_context.Logger = Nothing
        SiticoneToggleSwitch_last_context.Name = "SiticoneToggleSwitch_last_context"
        SiticoneToggleSwitch_last_context.OffBackColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_last_context.OffBackColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_last_context.OffBorderColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_last_context.OffBorderColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_last_context.OffIcon = Nothing
        SiticoneToggleSwitch_last_context.OffThumbColor1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_last_context.OffThumbColor2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_last_context.OnBackColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_last_context.OnBackColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_last_context.OnBorderColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_last_context.OnBorderColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_last_context.OnIcon = Nothing
        SiticoneToggleSwitch_last_context.OnThumbColor1 = Color.White
        SiticoneToggleSwitch_last_context.OnThumbColor2 = Color.White
        SiticoneToggleSwitch_last_context.PreventToggleOff = False
        SiticoneToggleSwitch_last_context.RippleColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneToggleSwitch_last_context.RippleExpansionRate = 2F
        SiticoneToggleSwitch_last_context.RippleOpacityDecay = 0.02F
        SiticoneToggleSwitch_last_context.Size = New Size(50, 25)
        SiticoneToggleSwitch_last_context.TabIndex = 54
        SiticoneToggleSwitch_last_context.ToggleOffSoundPath = ""
        SiticoneToggleSwitch_last_context.ToggleOnSoundPath = ""
        SiticoneToggleSwitch_last_context.ToolTipText = ""
        SiticoneToggleSwitch_last_context.TrackDeviceTheme = True
        ' 
        ' SiticoneButton_save_context
        ' 
        SiticoneButton_save_context.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_save_context.AccessibleName = "Save Context"
        SiticoneButton_save_context.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneButton_save_context.AutoSizeBasedOnText = False
        SiticoneButton_save_context.BackColor = Color.Transparent
        SiticoneButton_save_context.BadgeBackColor = Color.Red
        SiticoneButton_save_context.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_save_context.BadgeValue = 0
        SiticoneButton_save_context.BadgeValueForeColor = Color.White
        SiticoneButton_save_context.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_save_context.BorderWidth = 2
        SiticoneButton_save_context.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_save_context.ButtonImage = Nothing
        SiticoneButton_save_context.ButtonTextLeftPadding = 0
        SiticoneButton_save_context.CanBeep = True
        SiticoneButton_save_context.CanGlow = False
        SiticoneButton_save_context.CanShake = True
        SiticoneButton_save_context.ContextMenuStripEx = Nothing
        SiticoneButton_save_context.CornerRadiusBottomLeft = 8
        SiticoneButton_save_context.CornerRadiusBottomRight = 8
        SiticoneButton_save_context.CornerRadiusTopLeft = 8
        SiticoneButton_save_context.CornerRadiusTopRight = 8
        SiticoneButton_save_context.CustomCursor = Cursors.Default
        SiticoneButton_save_context.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_save_context.EnableLongPress = False
        SiticoneButton_save_context.EnablePressAnimation = True
        SiticoneButton_save_context.EnableRippleEffect = True
        SiticoneButton_save_context.EnableShadow = False
        SiticoneButton_save_context.EnableTextWrapping = False
        SiticoneButton_save_context.Font = New Font("Segoe UI", 9F)
        SiticoneButton_save_context.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_save_context.GlowIntensity = 100
        SiticoneButton_save_context.GlowRadius = 20F
        SiticoneButton_save_context.GradientBackground = False
        SiticoneButton_save_context.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_save_context.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_save_context.HintText = Nothing
        SiticoneButton_save_context.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_save_context.HoverFontStyle = FontStyle.Regular
        SiticoneButton_save_context.HoverTextColor = Color.White
        SiticoneButton_save_context.HoverTransitionDuration = 250
        SiticoneButton_save_context.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_save_context.ImagePadding = 5
        SiticoneButton_save_context.ImageSize = New Size(16, 16)
        SiticoneButton_save_context.IsRadial = False
        SiticoneButton_save_context.IsReadOnly = False
        SiticoneButton_save_context.IsToggleButton = False
        SiticoneButton_save_context.IsToggled = False
        SiticoneButton_save_context.Location = New Point(426, 6)
        SiticoneButton_save_context.LongPressDurationMS = 1000
        SiticoneButton_save_context.Name = "SiticoneButton_save_context"
        SiticoneButton_save_context.NormalFontStyle = FontStyle.Regular
        SiticoneButton_save_context.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_save_context.ParticleCount = 15
        SiticoneButton_save_context.PressAnimationScale = 0.97F
        SiticoneButton_save_context.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_save_context.PressedFontStyle = FontStyle.Regular
        SiticoneButton_save_context.PressTransitionDuration = 150
        SiticoneButton_save_context.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_save_context.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_save_context.RippleOpacity = 0.3F
        SiticoneButton_save_context.RippleRadiusMultiplier = 0.6F
        SiticoneButton_save_context.ShadowBlur = 5
        SiticoneButton_save_context.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_save_context.ShadowOffset = New Point(2, 2)
        SiticoneButton_save_context.ShakeDuration = 500
        SiticoneButton_save_context.ShakeIntensity = 5
        SiticoneButton_save_context.Size = New Size(107, 24)
        SiticoneButton_save_context.TabIndex = 60
        SiticoneButton_save_context.Text = "Save Context"
        SiticoneButton_save_context.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_save_context.TextColor = Color.White
        SiticoneButton_save_context.TooltipText = Nothing
        SiticoneButton_save_context.UseAdvancedRendering = True
        SiticoneButton_save_context.UseParticles = False
        ' 
        ' SiticoneButton_load_context
        ' 
        SiticoneButton_load_context.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_load_context.AccessibleName = "Load Context"
        SiticoneButton_load_context.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneButton_load_context.AutoSizeBasedOnText = False
        SiticoneButton_load_context.BackColor = Color.Transparent
        SiticoneButton_load_context.BadgeBackColor = Color.Red
        SiticoneButton_load_context.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_load_context.BadgeValue = 0
        SiticoneButton_load_context.BadgeValueForeColor = Color.White
        SiticoneButton_load_context.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_load_context.BorderWidth = 2
        SiticoneButton_load_context.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_load_context.ButtonImage = Nothing
        SiticoneButton_load_context.ButtonTextLeftPadding = 0
        SiticoneButton_load_context.CanBeep = True
        SiticoneButton_load_context.CanGlow = False
        SiticoneButton_load_context.CanShake = True
        SiticoneButton_load_context.ContextMenuStripEx = Nothing
        SiticoneButton_load_context.CornerRadiusBottomLeft = 8
        SiticoneButton_load_context.CornerRadiusBottomRight = 8
        SiticoneButton_load_context.CornerRadiusTopLeft = 8
        SiticoneButton_load_context.CornerRadiusTopRight = 8
        SiticoneButton_load_context.CustomCursor = Cursors.Default
        SiticoneButton_load_context.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_load_context.EnableLongPress = False
        SiticoneButton_load_context.EnablePressAnimation = True
        SiticoneButton_load_context.EnableRippleEffect = True
        SiticoneButton_load_context.EnableShadow = False
        SiticoneButton_load_context.EnableTextWrapping = False
        SiticoneButton_load_context.Font = New Font("Segoe UI", 9F)
        SiticoneButton_load_context.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_load_context.GlowIntensity = 100
        SiticoneButton_load_context.GlowRadius = 20F
        SiticoneButton_load_context.GradientBackground = False
        SiticoneButton_load_context.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_load_context.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_load_context.HintText = Nothing
        SiticoneButton_load_context.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_load_context.HoverFontStyle = FontStyle.Regular
        SiticoneButton_load_context.HoverTextColor = Color.White
        SiticoneButton_load_context.HoverTransitionDuration = 250
        SiticoneButton_load_context.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_load_context.ImagePadding = 5
        SiticoneButton_load_context.ImageSize = New Size(16, 16)
        SiticoneButton_load_context.IsRadial = False
        SiticoneButton_load_context.IsReadOnly = False
        SiticoneButton_load_context.IsToggleButton = False
        SiticoneButton_load_context.IsToggled = False
        SiticoneButton_load_context.Location = New Point(313, 6)
        SiticoneButton_load_context.LongPressDurationMS = 1000
        SiticoneButton_load_context.Name = "SiticoneButton_load_context"
        SiticoneButton_load_context.NormalFontStyle = FontStyle.Regular
        SiticoneButton_load_context.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_load_context.ParticleCount = 15
        SiticoneButton_load_context.PressAnimationScale = 0.97F
        SiticoneButton_load_context.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_load_context.PressedFontStyle = FontStyle.Regular
        SiticoneButton_load_context.PressTransitionDuration = 150
        SiticoneButton_load_context.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_load_context.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_load_context.RippleOpacity = 0.3F
        SiticoneButton_load_context.RippleRadiusMultiplier = 0.6F
        SiticoneButton_load_context.ShadowBlur = 5
        SiticoneButton_load_context.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_load_context.ShadowOffset = New Point(2, 2)
        SiticoneButton_load_context.ShakeDuration = 500
        SiticoneButton_load_context.ShakeIntensity = 5
        SiticoneButton_load_context.Size = New Size(107, 24)
        SiticoneButton_load_context.TabIndex = 59
        SiticoneButton_load_context.Text = "Load Context"
        SiticoneButton_load_context.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_load_context.TextColor = Color.White
        SiticoneButton_load_context.TooltipText = Nothing
        SiticoneButton_load_context.UseAdvancedRendering = True
        SiticoneButton_load_context.UseParticles = False
        ' 
        ' SiticoneFlatPanel_format_use
        ' 
        SiticoneFlatPanel_format_use.BackColor = Color.Transparent
        SiticoneFlatPanel_format_use.Controls.Add(SiticoneLabel_format_use)
        SiticoneFlatPanel_format_use.Controls.Add(SiticoneToggleSwitch_format_use)
        SiticoneFlatPanel_format_use.Location = New Point(232, 104)
        SiticoneFlatPanel_format_use.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel_format_use.Name = "SiticoneFlatPanel_format_use"
        SiticoneFlatPanel_format_use.Size = New Size(178, 25)
        SiticoneFlatPanel_format_use.TabIndex = 56
        ' 
        ' SiticoneLabel_format_use
        ' 
        SiticoneLabel_format_use.BackColor = Color.Transparent
        SiticoneLabel_format_use.Dock = DockStyle.Right
        SiticoneLabel_format_use.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_format_use.Location = New Point(48, 0)
        SiticoneLabel_format_use.Name = "SiticoneLabel_format_use"
        SiticoneLabel_format_use.Size = New Size(130, 25)
        SiticoneLabel_format_use.TabIndex = 55
        SiticoneLabel_format_use.Text = "Use Output Format"
        SiticoneLabel_format_use.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' SiticoneToggleSwitch_format_use
        ' 
        SiticoneToggleSwitch_format_use.AccessibleDescription = "A customizable toggle switch that can be turned on or off."
        SiticoneToggleSwitch_format_use.AccessibleName = "Siticone Toggle Switch"
        SiticoneToggleSwitch_format_use.AccessibleRole = AccessibleRole.CheckButton
        SiticoneToggleSwitch_format_use.CanBeep = True
        SiticoneToggleSwitch_format_use.CanShake = True
        SiticoneToggleSwitch_format_use.DisabledColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneToggleSwitch_format_use.DisallowToggling = False
        SiticoneToggleSwitch_format_use.Dock = DockStyle.Left
        SiticoneToggleSwitch_format_use.EnableGlowEffect = True
        SiticoneToggleSwitch_format_use.ExtraThumbSize = 2
        SiticoneToggleSwitch_format_use.IsOn = False
        SiticoneToggleSwitch_format_use.IsReadOnly = False
        SiticoneToggleSwitch_format_use.IsRequired = False
        SiticoneToggleSwitch_format_use.LabelColor = Color.Black
        SiticoneToggleSwitch_format_use.LabelFont = New Font("Segoe UI", 9F)
        SiticoneToggleSwitch_format_use.Location = New Point(0, 0)
        SiticoneToggleSwitch_format_use.Logger = Nothing
        SiticoneToggleSwitch_format_use.Name = "SiticoneToggleSwitch_format_use"
        SiticoneToggleSwitch_format_use.OffBackColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_format_use.OffBackColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_format_use.OffBorderColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_format_use.OffBorderColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_format_use.OffIcon = Nothing
        SiticoneToggleSwitch_format_use.OffThumbColor1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_format_use.OffThumbColor2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_format_use.OnBackColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_format_use.OnBackColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_format_use.OnBorderColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_format_use.OnBorderColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_format_use.OnIcon = Nothing
        SiticoneToggleSwitch_format_use.OnThumbColor1 = Color.White
        SiticoneToggleSwitch_format_use.OnThumbColor2 = Color.White
        SiticoneToggleSwitch_format_use.PreventToggleOff = False
        SiticoneToggleSwitch_format_use.RippleColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneToggleSwitch_format_use.RippleExpansionRate = 2F
        SiticoneToggleSwitch_format_use.RippleOpacityDecay = 0.02F
        SiticoneToggleSwitch_format_use.Size = New Size(50, 25)
        SiticoneToggleSwitch_format_use.TabIndex = 54
        SiticoneToggleSwitch_format_use.ToggleOffSoundPath = ""
        SiticoneToggleSwitch_format_use.ToggleOnSoundPath = ""
        SiticoneToggleSwitch_format_use.ToolTipText = ""
        SiticoneToggleSwitch_format_use.TrackDeviceTheme = True
        ' 
        ' SiticoneFlatPanel_system_use
        ' 
        SiticoneFlatPanel_system_use.BackColor = Color.Transparent
        SiticoneFlatPanel_system_use.Controls.Add(SiticoneLabel_system_use)
        SiticoneFlatPanel_system_use.Controls.Add(SiticoneToggleSwitch_system_use)
        SiticoneFlatPanel_system_use.Location = New Point(232, 4)
        SiticoneFlatPanel_system_use.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel_system_use.Name = "SiticoneFlatPanel_system_use"
        SiticoneFlatPanel_system_use.Size = New Size(178, 25)
        SiticoneFlatPanel_system_use.TabIndex = 55
        ' 
        ' SiticoneLabel_system_use
        ' 
        SiticoneLabel_system_use.BackColor = Color.Transparent
        SiticoneLabel_system_use.Dock = DockStyle.Right
        SiticoneLabel_system_use.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_system_use.Location = New Point(48, 0)
        SiticoneLabel_system_use.Name = "SiticoneLabel_system_use"
        SiticoneLabel_system_use.Size = New Size(130, 25)
        SiticoneLabel_system_use.TabIndex = 55
        SiticoneLabel_system_use.Text = "Use System Prompt"
        SiticoneLabel_system_use.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' SiticoneToggleSwitch_system_use
        ' 
        SiticoneToggleSwitch_system_use.AccessibleDescription = "A customizable toggle switch that can be turned on or off."
        SiticoneToggleSwitch_system_use.AccessibleName = "Siticone Toggle Switch"
        SiticoneToggleSwitch_system_use.AccessibleRole = AccessibleRole.CheckButton
        SiticoneToggleSwitch_system_use.CanBeep = True
        SiticoneToggleSwitch_system_use.CanShake = True
        SiticoneToggleSwitch_system_use.DisabledColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneToggleSwitch_system_use.DisallowToggling = False
        SiticoneToggleSwitch_system_use.Dock = DockStyle.Left
        SiticoneToggleSwitch_system_use.EnableGlowEffect = True
        SiticoneToggleSwitch_system_use.ExtraThumbSize = 2
        SiticoneToggleSwitch_system_use.IsOn = False
        SiticoneToggleSwitch_system_use.IsReadOnly = False
        SiticoneToggleSwitch_system_use.IsRequired = False
        SiticoneToggleSwitch_system_use.LabelColor = Color.Black
        SiticoneToggleSwitch_system_use.LabelFont = New Font("Segoe UI", 9F)
        SiticoneToggleSwitch_system_use.Location = New Point(0, 0)
        SiticoneToggleSwitch_system_use.Logger = Nothing
        SiticoneToggleSwitch_system_use.Name = "SiticoneToggleSwitch_system_use"
        SiticoneToggleSwitch_system_use.OffBackColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_system_use.OffBackColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_system_use.OffBorderColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_system_use.OffBorderColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_system_use.OffIcon = Nothing
        SiticoneToggleSwitch_system_use.OffThumbColor1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_system_use.OffThumbColor2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_system_use.OnBackColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_system_use.OnBackColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_system_use.OnBorderColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_system_use.OnBorderColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_system_use.OnIcon = Nothing
        SiticoneToggleSwitch_system_use.OnThumbColor1 = Color.White
        SiticoneToggleSwitch_system_use.OnThumbColor2 = Color.White
        SiticoneToggleSwitch_system_use.PreventToggleOff = False
        SiticoneToggleSwitch_system_use.RippleColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneToggleSwitch_system_use.RippleExpansionRate = 2F
        SiticoneToggleSwitch_system_use.RippleOpacityDecay = 0.02F
        SiticoneToggleSwitch_system_use.Size = New Size(50, 25)
        SiticoneToggleSwitch_system_use.TabIndex = 54
        SiticoneToggleSwitch_system_use.ToggleOffSoundPath = ""
        SiticoneToggleSwitch_system_use.ToggleOnSoundPath = ""
        SiticoneToggleSwitch_system_use.ToolTipText = ""
        SiticoneToggleSwitch_system_use.TrackDeviceTheme = True
        ' 
        ' Scintilla_format
        ' 
        Scintilla_format.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Scintilla_format.AutocompleteListSelectedBackColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        Scintilla_format.Font = New Font("Consolas", 10F)
        Scintilla_format.LexerName = "json"
        Scintilla_format.Location = New Point(8, 130)
        Scintilla_format.Name = "Scintilla_format"
        Scintilla_format.ScrollWidth = 70
        Scintilla_format.Size = New Size(1439, 203)
        Scintilla_format.TabIndex = 53
        ' 
        ' SiticoneButton_link_content_prompt
        ' 
        SiticoneButton_link_content_prompt.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_link_content_prompt.AccessibleName = ""
        SiticoneButton_link_content_prompt.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneButton_link_content_prompt.AutoSizeBasedOnText = False
        SiticoneButton_link_content_prompt.BackColor = Color.Transparent
        SiticoneButton_link_content_prompt.BadgeBackColor = Color.Red
        SiticoneButton_link_content_prompt.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_link_content_prompt.BadgeValue = 0
        SiticoneButton_link_content_prompt.BadgeValueForeColor = Color.White
        SiticoneButton_link_content_prompt.BorderColor = Color.Gray
        SiticoneButton_link_content_prompt.BorderWidth = 2
        SiticoneButton_link_content_prompt.ButtonBackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneButton_link_content_prompt.ButtonImage = My.Resources.Resource_pic.help_16
        SiticoneButton_link_content_prompt.ButtonTextLeftPadding = 0
        SiticoneButton_link_content_prompt.CanBeep = True
        SiticoneButton_link_content_prompt.CanGlow = False
        SiticoneButton_link_content_prompt.CanShake = True
        SiticoneButton_link_content_prompt.ContextMenuStripEx = Nothing
        SiticoneButton_link_content_prompt.CornerRadiusBottomLeft = 8
        SiticoneButton_link_content_prompt.CornerRadiusBottomRight = 8
        SiticoneButton_link_content_prompt.CornerRadiusTopLeft = 8
        SiticoneButton_link_content_prompt.CornerRadiusTopRight = 8
        SiticoneButton_link_content_prompt.CustomCursor = Cursors.Default
        SiticoneButton_link_content_prompt.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_link_content_prompt.EnableLongPress = False
        SiticoneButton_link_content_prompt.EnablePressAnimation = True
        SiticoneButton_link_content_prompt.EnableRippleEffect = True
        SiticoneButton_link_content_prompt.EnableShadow = False
        SiticoneButton_link_content_prompt.EnableTextWrapping = False
        SiticoneButton_link_content_prompt.Font = New Font("Segoe UI", 9F)
        SiticoneButton_link_content_prompt.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_content_prompt.GlowIntensity = 100
        SiticoneButton_link_content_prompt.GlowRadius = 20F
        SiticoneButton_link_content_prompt.GradientBackground = False
        SiticoneButton_link_content_prompt.GradientColor = Color.Gray
        SiticoneButton_link_content_prompt.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_link_content_prompt.HintText = Nothing
        SiticoneButton_link_content_prompt.HoverBackColor = Color.Silver
        SiticoneButton_link_content_prompt.HoverFontStyle = FontStyle.Regular
        SiticoneButton_link_content_prompt.HoverTextColor = Color.White
        SiticoneButton_link_content_prompt.HoverTransitionDuration = 250
        SiticoneButton_link_content_prompt.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_content_prompt.ImagePadding = 5
        SiticoneButton_link_content_prompt.ImageSize = New Size(16, 16)
        SiticoneButton_link_content_prompt.IsRadial = False
        SiticoneButton_link_content_prompt.IsReadOnly = False
        SiticoneButton_link_content_prompt.IsToggleButton = False
        SiticoneButton_link_content_prompt.IsToggled = False
        SiticoneButton_link_content_prompt.Location = New Point(8, 515)
        SiticoneButton_link_content_prompt.LongPressDurationMS = 1000
        SiticoneButton_link_content_prompt.Name = "SiticoneButton_link_content_prompt"
        SiticoneButton_link_content_prompt.NormalFontStyle = FontStyle.Regular
        SiticoneButton_link_content_prompt.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_link_content_prompt.ParticleCount = 15
        SiticoneButton_link_content_prompt.PressAnimationScale = 0.97F
        SiticoneButton_link_content_prompt.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_link_content_prompt.PressedFontStyle = FontStyle.Regular
        SiticoneButton_link_content_prompt.PressTransitionDuration = 150
        SiticoneButton_link_content_prompt.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_link_content_prompt.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_content_prompt.RippleOpacity = 0.3F
        SiticoneButton_link_content_prompt.RippleRadiusMultiplier = 0.6F
        SiticoneButton_link_content_prompt.ShadowBlur = 5
        SiticoneButton_link_content_prompt.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_link_content_prompt.ShadowOffset = New Point(2, 2)
        SiticoneButton_link_content_prompt.ShakeDuration = 500
        SiticoneButton_link_content_prompt.ShakeIntensity = 5
        SiticoneButton_link_content_prompt.Size = New Size(30, 24)
        SiticoneButton_link_content_prompt.TabIndex = 52
        SiticoneButton_link_content_prompt.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_content_prompt.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_link_content_prompt, "Help")
        SiticoneButton_link_content_prompt.TooltipText = Nothing
        SiticoneButton_link_content_prompt.UseAdvancedRendering = True
        SiticoneButton_link_content_prompt.UseParticles = False
        ' 
        ' SiticoneTextArea_content_prompt
        ' 
        SiticoneTextArea_content_prompt.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        SiticoneTextArea_content_prompt.BackColor = SystemColors.GradientInactiveCaption
        SiticoneTextArea_content_prompt.BorderStyle = BorderStyle.None
        SiticoneTextArea_content_prompt.Font = New Font("Century Gothic", 10F)
        SiticoneTextArea_content_prompt.Location = New Point(8, 540)
        SiticoneTextArea_content_prompt.Margin = New Padding(5)
        SiticoneTextArea_content_prompt.MinimumSize = New Size(100, 65)
        SiticoneTextArea_content_prompt.Multiline = True
        SiticoneTextArea_content_prompt.Name = "SiticoneTextArea_content_prompt"
        SiticoneTextArea_content_prompt.PlaceholderText = "Write Contentprompt here..."
        SiticoneTextArea_content_prompt.ScrollBars = ScrollBars.Vertical
        SiticoneTextArea_content_prompt.Size = New Size(1439, 65)
        SiticoneTextArea_content_prompt.TabIndex = 51
        ' 
        ' SiticoneLabel13
        ' 
        SiticoneLabel13.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        SiticoneLabel13.BackColor = Color.Transparent
        SiticoneLabel13.Font = New Font("Segoe UI", 10F)
        SiticoneLabel13.Location = New Point(44, 518)
        SiticoneLabel13.Name = "SiticoneLabel13"
        SiticoneLabel13.Size = New Size(630, 21)
        SiticoneLabel13.TabIndex = 50
        SiticoneLabel13.Text = "Content Prompt:"
        ' 
        ' SiticoneButton_link_output_format
        ' 
        SiticoneButton_link_output_format.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_link_output_format.AccessibleName = ""
        SiticoneButton_link_output_format.AutoSizeBasedOnText = False
        SiticoneButton_link_output_format.BackColor = Color.Transparent
        SiticoneButton_link_output_format.BadgeBackColor = Color.Red
        SiticoneButton_link_output_format.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_link_output_format.BadgeValue = 0
        SiticoneButton_link_output_format.BadgeValueForeColor = Color.White
        SiticoneButton_link_output_format.BorderColor = Color.Gray
        SiticoneButton_link_output_format.BorderWidth = 2
        SiticoneButton_link_output_format.ButtonBackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneButton_link_output_format.ButtonImage = My.Resources.Resource_pic.help_16
        SiticoneButton_link_output_format.ButtonTextLeftPadding = 0
        SiticoneButton_link_output_format.CanBeep = True
        SiticoneButton_link_output_format.CanGlow = False
        SiticoneButton_link_output_format.CanShake = True
        SiticoneButton_link_output_format.ContextMenuStripEx = Nothing
        SiticoneButton_link_output_format.CornerRadiusBottomLeft = 8
        SiticoneButton_link_output_format.CornerRadiusBottomRight = 8
        SiticoneButton_link_output_format.CornerRadiusTopLeft = 8
        SiticoneButton_link_output_format.CornerRadiusTopRight = 8
        SiticoneButton_link_output_format.CustomCursor = Cursors.Default
        SiticoneButton_link_output_format.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_link_output_format.EnableLongPress = False
        SiticoneButton_link_output_format.EnablePressAnimation = True
        SiticoneButton_link_output_format.EnableRippleEffect = True
        SiticoneButton_link_output_format.EnableShadow = False
        SiticoneButton_link_output_format.EnableTextWrapping = False
        SiticoneButton_link_output_format.Font = New Font("Segoe UI", 9F)
        SiticoneButton_link_output_format.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_output_format.GlowIntensity = 100
        SiticoneButton_link_output_format.GlowRadius = 20F
        SiticoneButton_link_output_format.GradientBackground = False
        SiticoneButton_link_output_format.GradientColor = Color.Gray
        SiticoneButton_link_output_format.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_link_output_format.HintText = Nothing
        SiticoneButton_link_output_format.HoverBackColor = Color.Silver
        SiticoneButton_link_output_format.HoverFontStyle = FontStyle.Regular
        SiticoneButton_link_output_format.HoverTextColor = Color.White
        SiticoneButton_link_output_format.HoverTransitionDuration = 250
        SiticoneButton_link_output_format.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_output_format.ImagePadding = 5
        SiticoneButton_link_output_format.ImageSize = New Size(16, 16)
        SiticoneButton_link_output_format.IsRadial = False
        SiticoneButton_link_output_format.IsReadOnly = False
        SiticoneButton_link_output_format.IsToggleButton = False
        SiticoneButton_link_output_format.IsToggled = False
        SiticoneButton_link_output_format.Location = New Point(8, 105)
        SiticoneButton_link_output_format.LongPressDurationMS = 1000
        SiticoneButton_link_output_format.Name = "SiticoneButton_link_output_format"
        SiticoneButton_link_output_format.NormalFontStyle = FontStyle.Regular
        SiticoneButton_link_output_format.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_link_output_format.ParticleCount = 15
        SiticoneButton_link_output_format.PressAnimationScale = 0.97F
        SiticoneButton_link_output_format.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_link_output_format.PressedFontStyle = FontStyle.Regular
        SiticoneButton_link_output_format.PressTransitionDuration = 150
        SiticoneButton_link_output_format.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_link_output_format.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_output_format.RippleOpacity = 0.3F
        SiticoneButton_link_output_format.RippleRadiusMultiplier = 0.6F
        SiticoneButton_link_output_format.ShadowBlur = 5
        SiticoneButton_link_output_format.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_link_output_format.ShadowOffset = New Point(2, 2)
        SiticoneButton_link_output_format.ShakeDuration = 500
        SiticoneButton_link_output_format.ShakeIntensity = 5
        SiticoneButton_link_output_format.Size = New Size(30, 24)
        SiticoneButton_link_output_format.TabIndex = 49
        SiticoneButton_link_output_format.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_output_format.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_link_output_format, "Help")
        SiticoneButton_link_output_format.TooltipText = Nothing
        SiticoneButton_link_output_format.UseAdvancedRendering = True
        SiticoneButton_link_output_format.UseParticles = False
        ' 
        ' SiticoneButton_link_system_prompt
        ' 
        SiticoneButton_link_system_prompt.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_link_system_prompt.AccessibleName = ""
        SiticoneButton_link_system_prompt.AutoSizeBasedOnText = False
        SiticoneButton_link_system_prompt.BackColor = Color.Transparent
        SiticoneButton_link_system_prompt.BadgeBackColor = Color.Red
        SiticoneButton_link_system_prompt.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_link_system_prompt.BadgeValue = 0
        SiticoneButton_link_system_prompt.BadgeValueForeColor = Color.White
        SiticoneButton_link_system_prompt.BorderColor = Color.Gray
        SiticoneButton_link_system_prompt.BorderWidth = 2
        SiticoneButton_link_system_prompt.ButtonBackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneButton_link_system_prompt.ButtonImage = My.Resources.Resource_pic.help_16
        SiticoneButton_link_system_prompt.ButtonTextLeftPadding = 0
        SiticoneButton_link_system_prompt.CanBeep = True
        SiticoneButton_link_system_prompt.CanGlow = False
        SiticoneButton_link_system_prompt.CanShake = True
        SiticoneButton_link_system_prompt.ContextMenuStripEx = Nothing
        SiticoneButton_link_system_prompt.CornerRadiusBottomLeft = 8
        SiticoneButton_link_system_prompt.CornerRadiusBottomRight = 8
        SiticoneButton_link_system_prompt.CornerRadiusTopLeft = 8
        SiticoneButton_link_system_prompt.CornerRadiusTopRight = 8
        SiticoneButton_link_system_prompt.CustomCursor = Cursors.Default
        SiticoneButton_link_system_prompt.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_link_system_prompt.EnableLongPress = False
        SiticoneButton_link_system_prompt.EnablePressAnimation = True
        SiticoneButton_link_system_prompt.EnableRippleEffect = True
        SiticoneButton_link_system_prompt.EnableShadow = False
        SiticoneButton_link_system_prompt.EnableTextWrapping = False
        SiticoneButton_link_system_prompt.Font = New Font("Segoe UI", 9F)
        SiticoneButton_link_system_prompt.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_system_prompt.GlowIntensity = 100
        SiticoneButton_link_system_prompt.GlowRadius = 20F
        SiticoneButton_link_system_prompt.GradientBackground = False
        SiticoneButton_link_system_prompt.GradientColor = Color.Gray
        SiticoneButton_link_system_prompt.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_link_system_prompt.HintText = Nothing
        SiticoneButton_link_system_prompt.HoverBackColor = Color.Silver
        SiticoneButton_link_system_prompt.HoverFontStyle = FontStyle.Regular
        SiticoneButton_link_system_prompt.HoverTextColor = Color.White
        SiticoneButton_link_system_prompt.HoverTransitionDuration = 250
        SiticoneButton_link_system_prompt.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_system_prompt.ImagePadding = 5
        SiticoneButton_link_system_prompt.ImageSize = New Size(16, 16)
        SiticoneButton_link_system_prompt.IsRadial = False
        SiticoneButton_link_system_prompt.IsReadOnly = False
        SiticoneButton_link_system_prompt.IsToggleButton = False
        SiticoneButton_link_system_prompt.IsToggled = False
        SiticoneButton_link_system_prompt.Location = New Point(8, 6)
        SiticoneButton_link_system_prompt.LongPressDurationMS = 1000
        SiticoneButton_link_system_prompt.Name = "SiticoneButton_link_system_prompt"
        SiticoneButton_link_system_prompt.NormalFontStyle = FontStyle.Regular
        SiticoneButton_link_system_prompt.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_link_system_prompt.ParticleCount = 15
        SiticoneButton_link_system_prompt.PressAnimationScale = 0.97F
        SiticoneButton_link_system_prompt.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_link_system_prompt.PressedFontStyle = FontStyle.Regular
        SiticoneButton_link_system_prompt.PressTransitionDuration = 150
        SiticoneButton_link_system_prompt.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_link_system_prompt.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_system_prompt.RippleOpacity = 0.3F
        SiticoneButton_link_system_prompt.RippleRadiusMultiplier = 0.6F
        SiticoneButton_link_system_prompt.ShadowBlur = 5
        SiticoneButton_link_system_prompt.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_link_system_prompt.ShadowOffset = New Point(2, 2)
        SiticoneButton_link_system_prompt.ShakeDuration = 500
        SiticoneButton_link_system_prompt.ShakeIntensity = 5
        SiticoneButton_link_system_prompt.Size = New Size(30, 24)
        SiticoneButton_link_system_prompt.TabIndex = 48
        SiticoneButton_link_system_prompt.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_system_prompt.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_link_system_prompt, "Help")
        SiticoneButton_link_system_prompt.TooltipText = Nothing
        SiticoneButton_link_system_prompt.UseAdvancedRendering = True
        SiticoneButton_link_system_prompt.UseParticles = False
        ' 
        ' SiticoneButton_link_options_parameter
        ' 
        SiticoneButton_link_options_parameter.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_link_options_parameter.AccessibleName = ""
        SiticoneButton_link_options_parameter.AutoSizeBasedOnText = False
        SiticoneButton_link_options_parameter.BackColor = Color.Transparent
        SiticoneButton_link_options_parameter.BadgeBackColor = Color.Red
        SiticoneButton_link_options_parameter.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_link_options_parameter.BadgeValue = 0
        SiticoneButton_link_options_parameter.BadgeValueForeColor = Color.White
        SiticoneButton_link_options_parameter.BorderColor = Color.Gray
        SiticoneButton_link_options_parameter.BorderWidth = 2
        SiticoneButton_link_options_parameter.ButtonBackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneButton_link_options_parameter.ButtonImage = My.Resources.Resource_pic.help_16
        SiticoneButton_link_options_parameter.ButtonTextLeftPadding = 0
        SiticoneButton_link_options_parameter.CanBeep = True
        SiticoneButton_link_options_parameter.CanGlow = False
        SiticoneButton_link_options_parameter.CanShake = True
        SiticoneButton_link_options_parameter.ContextMenuStripEx = Nothing
        SiticoneButton_link_options_parameter.CornerRadiusBottomLeft = 8
        SiticoneButton_link_options_parameter.CornerRadiusBottomRight = 8
        SiticoneButton_link_options_parameter.CornerRadiusTopLeft = 8
        SiticoneButton_link_options_parameter.CornerRadiusTopRight = 8
        SiticoneButton_link_options_parameter.CustomCursor = Cursors.Default
        SiticoneButton_link_options_parameter.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_link_options_parameter.EnableLongPress = False
        SiticoneButton_link_options_parameter.EnablePressAnimation = True
        SiticoneButton_link_options_parameter.EnableRippleEffect = True
        SiticoneButton_link_options_parameter.EnableShadow = False
        SiticoneButton_link_options_parameter.EnableTextWrapping = False
        SiticoneButton_link_options_parameter.Font = New Font("Segoe UI", 9F)
        SiticoneButton_link_options_parameter.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_options_parameter.GlowIntensity = 100
        SiticoneButton_link_options_parameter.GlowRadius = 20F
        SiticoneButton_link_options_parameter.GradientBackground = False
        SiticoneButton_link_options_parameter.GradientColor = Color.Gray
        SiticoneButton_link_options_parameter.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_link_options_parameter.HintText = Nothing
        SiticoneButton_link_options_parameter.HoverBackColor = Color.Silver
        SiticoneButton_link_options_parameter.HoverFontStyle = FontStyle.Regular
        SiticoneButton_link_options_parameter.HoverTextColor = Color.White
        SiticoneButton_link_options_parameter.HoverTransitionDuration = 250
        SiticoneButton_link_options_parameter.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_options_parameter.ImagePadding = 5
        SiticoneButton_link_options_parameter.ImageSize = New Size(16, 16)
        SiticoneButton_link_options_parameter.IsRadial = False
        SiticoneButton_link_options_parameter.IsReadOnly = False
        SiticoneButton_link_options_parameter.IsToggleButton = False
        SiticoneButton_link_options_parameter.IsToggled = False
        SiticoneButton_link_options_parameter.Location = New Point(8, 339)
        SiticoneButton_link_options_parameter.LongPressDurationMS = 1000
        SiticoneButton_link_options_parameter.Name = "SiticoneButton_link_options_parameter"
        SiticoneButton_link_options_parameter.NormalFontStyle = FontStyle.Regular
        SiticoneButton_link_options_parameter.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_link_options_parameter.ParticleCount = 15
        SiticoneButton_link_options_parameter.PressAnimationScale = 0.97F
        SiticoneButton_link_options_parameter.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_link_options_parameter.PressedFontStyle = FontStyle.Regular
        SiticoneButton_link_options_parameter.PressTransitionDuration = 150
        SiticoneButton_link_options_parameter.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_link_options_parameter.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_options_parameter.RippleOpacity = 0.3F
        SiticoneButton_link_options_parameter.RippleRadiusMultiplier = 0.6F
        SiticoneButton_link_options_parameter.ShadowBlur = 5
        SiticoneButton_link_options_parameter.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_link_options_parameter.ShadowOffset = New Point(2, 2)
        SiticoneButton_link_options_parameter.ShakeDuration = 500
        SiticoneButton_link_options_parameter.ShakeIntensity = 5
        SiticoneButton_link_options_parameter.Size = New Size(30, 24)
        SiticoneButton_link_options_parameter.TabIndex = 45
        SiticoneButton_link_options_parameter.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_options_parameter.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_link_options_parameter, "Help")
        SiticoneButton_link_options_parameter.TooltipText = Nothing
        SiticoneButton_link_options_parameter.UseAdvancedRendering = True
        SiticoneButton_link_options_parameter.UseParticles = False
        ' 
        ' SiticoneLabel6
        ' 
        SiticoneLabel6.BackColor = Color.Transparent
        SiticoneLabel6.Font = New Font("Segoe UI", 10F)
        SiticoneLabel6.Location = New Point(44, 107)
        SiticoneLabel6.Name = "SiticoneLabel6"
        SiticoneLabel6.Size = New Size(116, 21)
        SiticoneLabel6.TabIndex = 38
        SiticoneLabel6.Text = "Output Format:"
        ' 
        ' SiticoneButton_load_parameter
        ' 
        SiticoneButton_load_parameter.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_load_parameter.AccessibleName = "Load Parameter"
        SiticoneButton_load_parameter.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        SiticoneButton_load_parameter.AutoSizeBasedOnText = False
        SiticoneButton_load_parameter.BackColor = Color.Transparent
        SiticoneButton_load_parameter.BadgeBackColor = Color.Red
        SiticoneButton_load_parameter.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_load_parameter.BadgeValue = 0
        SiticoneButton_load_parameter.BadgeValueForeColor = Color.White
        SiticoneButton_load_parameter.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_load_parameter.BorderWidth = 2
        SiticoneButton_load_parameter.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_load_parameter.ButtonImage = Nothing
        SiticoneButton_load_parameter.ButtonTextLeftPadding = 0
        SiticoneButton_load_parameter.CanBeep = True
        SiticoneButton_load_parameter.CanGlow = False
        SiticoneButton_load_parameter.CanShake = True
        SiticoneButton_load_parameter.ContextMenuStripEx = Nothing
        SiticoneButton_load_parameter.CornerRadiusBottomLeft = 8
        SiticoneButton_load_parameter.CornerRadiusBottomRight = 8
        SiticoneButton_load_parameter.CornerRadiusTopLeft = 8
        SiticoneButton_load_parameter.CornerRadiusTopRight = 8
        SiticoneButton_load_parameter.CustomCursor = Cursors.Default
        SiticoneButton_load_parameter.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_load_parameter.EnableLongPress = False
        SiticoneButton_load_parameter.EnablePressAnimation = True
        SiticoneButton_load_parameter.EnableRippleEffect = True
        SiticoneButton_load_parameter.EnableShadow = False
        SiticoneButton_load_parameter.EnableTextWrapping = False
        SiticoneButton_load_parameter.Font = New Font("Segoe UI", 9F)
        SiticoneButton_load_parameter.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_load_parameter.GlowIntensity = 100
        SiticoneButton_load_parameter.GlowRadius = 20F
        SiticoneButton_load_parameter.GradientBackground = False
        SiticoneButton_load_parameter.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_load_parameter.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_load_parameter.HintText = Nothing
        SiticoneButton_load_parameter.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_load_parameter.HoverFontStyle = FontStyle.Regular
        SiticoneButton_load_parameter.HoverTextColor = Color.White
        SiticoneButton_load_parameter.HoverTransitionDuration = 250
        SiticoneButton_load_parameter.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_load_parameter.ImagePadding = 5
        SiticoneButton_load_parameter.ImageSize = New Size(16, 16)
        SiticoneButton_load_parameter.IsRadial = False
        SiticoneButton_load_parameter.IsReadOnly = False
        SiticoneButton_load_parameter.IsToggleButton = False
        SiticoneButton_load_parameter.IsToggled = False
        SiticoneButton_load_parameter.Location = New Point(1230, 614)
        SiticoneButton_load_parameter.LongPressDurationMS = 1000
        SiticoneButton_load_parameter.Name = "SiticoneButton_load_parameter"
        SiticoneButton_load_parameter.NormalFontStyle = FontStyle.Regular
        SiticoneButton_load_parameter.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_load_parameter.ParticleCount = 15
        SiticoneButton_load_parameter.PressAnimationScale = 0.97F
        SiticoneButton_load_parameter.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_load_parameter.PressedFontStyle = FontStyle.Regular
        SiticoneButton_load_parameter.PressTransitionDuration = 150
        SiticoneButton_load_parameter.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_load_parameter.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_load_parameter.RippleOpacity = 0.3F
        SiticoneButton_load_parameter.RippleRadiusMultiplier = 0.6F
        SiticoneButton_load_parameter.ShadowBlur = 5
        SiticoneButton_load_parameter.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_load_parameter.ShadowOffset = New Point(2, 2)
        SiticoneButton_load_parameter.ShakeDuration = 500
        SiticoneButton_load_parameter.ShakeIntensity = 5
        SiticoneButton_load_parameter.Size = New Size(107, 24)
        SiticoneButton_load_parameter.TabIndex = 35
        SiticoneButton_load_parameter.Text = "Load Parameter"
        SiticoneButton_load_parameter.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_load_parameter.TextColor = Color.White
        SiticoneButton_load_parameter.TooltipText = Nothing
        SiticoneButton_load_parameter.UseAdvancedRendering = True
        SiticoneButton_load_parameter.UseParticles = False
        ' 
        ' SiticoneButton_save_parameter
        ' 
        SiticoneButton_save_parameter.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_save_parameter.AccessibleName = "Save Parameter"
        SiticoneButton_save_parameter.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        SiticoneButton_save_parameter.AutoSizeBasedOnText = False
        SiticoneButton_save_parameter.BackColor = Color.Transparent
        SiticoneButton_save_parameter.BadgeBackColor = Color.Red
        SiticoneButton_save_parameter.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_save_parameter.BadgeValue = 0
        SiticoneButton_save_parameter.BadgeValueForeColor = Color.White
        SiticoneButton_save_parameter.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_save_parameter.BorderWidth = 2
        SiticoneButton_save_parameter.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_save_parameter.ButtonImage = Nothing
        SiticoneButton_save_parameter.ButtonTextLeftPadding = 0
        SiticoneButton_save_parameter.CanBeep = True
        SiticoneButton_save_parameter.CanGlow = False
        SiticoneButton_save_parameter.CanShake = True
        SiticoneButton_save_parameter.ContextMenuStripEx = Nothing
        SiticoneButton_save_parameter.CornerRadiusBottomLeft = 8
        SiticoneButton_save_parameter.CornerRadiusBottomRight = 8
        SiticoneButton_save_parameter.CornerRadiusTopLeft = 8
        SiticoneButton_save_parameter.CornerRadiusTopRight = 8
        SiticoneButton_save_parameter.CustomCursor = Cursors.Default
        SiticoneButton_save_parameter.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_save_parameter.EnableLongPress = False
        SiticoneButton_save_parameter.EnablePressAnimation = True
        SiticoneButton_save_parameter.EnableRippleEffect = True
        SiticoneButton_save_parameter.EnableShadow = False
        SiticoneButton_save_parameter.EnableTextWrapping = False
        SiticoneButton_save_parameter.Font = New Font("Segoe UI", 9F)
        SiticoneButton_save_parameter.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_save_parameter.GlowIntensity = 100
        SiticoneButton_save_parameter.GlowRadius = 20F
        SiticoneButton_save_parameter.GradientBackground = False
        SiticoneButton_save_parameter.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_save_parameter.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_save_parameter.HintText = Nothing
        SiticoneButton_save_parameter.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_save_parameter.HoverFontStyle = FontStyle.Regular
        SiticoneButton_save_parameter.HoverTextColor = Color.White
        SiticoneButton_save_parameter.HoverTransitionDuration = 250
        SiticoneButton_save_parameter.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_save_parameter.ImagePadding = 5
        SiticoneButton_save_parameter.ImageSize = New Size(16, 16)
        SiticoneButton_save_parameter.IsRadial = False
        SiticoneButton_save_parameter.IsReadOnly = False
        SiticoneButton_save_parameter.IsToggleButton = False
        SiticoneButton_save_parameter.IsToggled = False
        SiticoneButton_save_parameter.Location = New Point(1343, 614)
        SiticoneButton_save_parameter.LongPressDurationMS = 1000
        SiticoneButton_save_parameter.Name = "SiticoneButton_save_parameter"
        SiticoneButton_save_parameter.NormalFontStyle = FontStyle.Regular
        SiticoneButton_save_parameter.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_save_parameter.ParticleCount = 15
        SiticoneButton_save_parameter.PressAnimationScale = 0.97F
        SiticoneButton_save_parameter.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_save_parameter.PressedFontStyle = FontStyle.Regular
        SiticoneButton_save_parameter.PressTransitionDuration = 150
        SiticoneButton_save_parameter.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_save_parameter.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_save_parameter.RippleOpacity = 0.3F
        SiticoneButton_save_parameter.RippleRadiusMultiplier = 0.6F
        SiticoneButton_save_parameter.ShadowBlur = 5
        SiticoneButton_save_parameter.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_save_parameter.ShadowOffset = New Point(2, 2)
        SiticoneButton_save_parameter.ShakeDuration = 500
        SiticoneButton_save_parameter.ShakeIntensity = 5
        SiticoneButton_save_parameter.Size = New Size(107, 24)
        SiticoneButton_save_parameter.TabIndex = 34
        SiticoneButton_save_parameter.Text = "Save Parameter"
        SiticoneButton_save_parameter.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_save_parameter.TextColor = Color.White
        SiticoneButton_save_parameter.TooltipText = Nothing
        SiticoneButton_save_parameter.UseAdvancedRendering = True
        SiticoneButton_save_parameter.UseParticles = False
        ' 
        ' SiticoneLabel1
        ' 
        SiticoneLabel1.BackColor = Color.Transparent
        SiticoneLabel1.Font = New Font("Segoe UI", 10F)
        SiticoneLabel1.Location = New Point(44, 342)
        SiticoneLabel1.Name = "SiticoneLabel1"
        SiticoneLabel1.Size = New Size(129, 21)
        SiticoneLabel1.TabIndex = 33
        SiticoneLabel1.Text = "Options Parameter:"
        ' 
        ' dgv_option
        ' 
        dgv_option.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgv_option.BackgroundColor = Color.White
        dgv_option.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv_option.Location = New Point(8, 364)
        dgv_option.Name = "dgv_option"
        dgv_option.Size = New Size(1439, 145)
        dgv_option.TabIndex = 32
        ' 
        ' SiticoneLabel4
        ' 
        SiticoneLabel4.BackColor = Color.Transparent
        SiticoneLabel4.Font = New Font("Segoe UI", 10F)
        SiticoneLabel4.Location = New Point(44, 9)
        SiticoneLabel4.Name = "SiticoneLabel4"
        SiticoneLabel4.Size = New Size(116, 21)
        SiticoneLabel4.TabIndex = 30
        SiticoneLabel4.Text = "System Prompt:"
        ' 
        ' SiticoneTextArea_system
        ' 
        SiticoneTextArea_system.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        SiticoneTextArea_system.BackColor = SystemColors.GradientInactiveCaption
        SiticoneTextArea_system.BorderStyle = BorderStyle.None
        SiticoneTextArea_system.Font = New Font("Century Gothic", 10F)
        SiticoneTextArea_system.Location = New Point(8, 32)
        SiticoneTextArea_system.Margin = New Padding(5)
        SiticoneTextArea_system.MinimumSize = New Size(100, 65)
        SiticoneTextArea_system.Multiline = True
        SiticoneTextArea_system.Name = "SiticoneTextArea_system"
        SiticoneTextArea_system.PlaceholderText = "Write Systemprompt here..."
        SiticoneTextArea_system.ScrollBars = ScrollBars.Vertical
        SiticoneTextArea_system.Size = New Size(1439, 65)
        SiticoneTextArea_system.TabIndex = 25
        ' 
        ' TabPage_tool
        ' 
        TabPage_tool.BackColor = Color.WhiteSmoke
        TabPage_tool.Controls.Add(SiticoneFlatPanel_tools)
        TabPage_tool.Controls.Add(Scintilla_Tools_pythoncode)
        TabPage_tool.Controls.Add(SiticoneButton_link_tool_python_code)
        TabPage_tool.Controls.Add(SiticoneButton_link_tool_system_prompt)
        TabPage_tool.Controls.Add(SiticoneButton_resp_clp)
        TabPage_tool.Controls.Add(SiticoneButton_load_tools)
        TabPage_tool.Controls.Add(SiticoneButton_save_tools)
        TabPage_tool.Controls.Add(SiticoneTextArea_Tools_system)
        TabPage_tool.Controls.Add(SiticoneLabel9)
        TabPage_tool.Controls.Add(SiticoneLabel8)
        TabPage_tool.Location = New Point(4, 54)
        TabPage_tool.Name = "TabPage_tool"
        TabPage_tool.Padding = New Padding(3)
        TabPage_tool.Size = New Size(1455, 644)
        SiticoneTabControl_tab.SetTabImage(TabPage_tool, My.Resources.Resource_svg.Tools)
        TabPage_tool.TabIndex = 8
        TabPage_tool.Text = "Tools"
        ' 
        ' SiticoneFlatPanel_tools
        ' 
        SiticoneFlatPanel_tools.BackColor = Color.Transparent
        SiticoneFlatPanel_tools.Controls.Add(SiticoneLabel_tools)
        SiticoneFlatPanel_tools.Controls.Add(SiticoneToggleSwitch_tools)
        SiticoneFlatPanel_tools.Location = New Point(232, 6)
        SiticoneFlatPanel_tools.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel_tools.Name = "SiticoneFlatPanel_tools"
        SiticoneFlatPanel_tools.Size = New Size(120, 25)
        SiticoneFlatPanel_tools.TabIndex = 59
        ' 
        ' SiticoneLabel_tools
        ' 
        SiticoneLabel_tools.BackColor = Color.Transparent
        SiticoneLabel_tools.Dock = DockStyle.Right
        SiticoneLabel_tools.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_tools.Location = New Point(56, 0)
        SiticoneLabel_tools.Name = "SiticoneLabel_tools"
        SiticoneLabel_tools.Size = New Size(64, 25)
        SiticoneLabel_tools.TabIndex = 55
        SiticoneLabel_tools.Text = "Use Tool"
        SiticoneLabel_tools.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' SiticoneToggleSwitch_tools
        ' 
        SiticoneToggleSwitch_tools.AccessibleDescription = "A customizable toggle switch that can be turned on or off."
        SiticoneToggleSwitch_tools.AccessibleName = "Siticone Toggle Switch"
        SiticoneToggleSwitch_tools.AccessibleRole = AccessibleRole.CheckButton
        SiticoneToggleSwitch_tools.CanBeep = True
        SiticoneToggleSwitch_tools.CanShake = True
        SiticoneToggleSwitch_tools.DisabledColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneToggleSwitch_tools.DisallowToggling = False
        SiticoneToggleSwitch_tools.Dock = DockStyle.Left
        SiticoneToggleSwitch_tools.EnableGlowEffect = True
        SiticoneToggleSwitch_tools.ExtraThumbSize = 2
        SiticoneToggleSwitch_tools.IsOn = False
        SiticoneToggleSwitch_tools.IsReadOnly = False
        SiticoneToggleSwitch_tools.IsRequired = False
        SiticoneToggleSwitch_tools.LabelColor = Color.Black
        SiticoneToggleSwitch_tools.LabelFont = New Font("Segoe UI", 9F)
        SiticoneToggleSwitch_tools.Location = New Point(0, 0)
        SiticoneToggleSwitch_tools.Logger = Nothing
        SiticoneToggleSwitch_tools.Name = "SiticoneToggleSwitch_tools"
        SiticoneToggleSwitch_tools.OffBackColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_tools.OffBackColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_tools.OffBorderColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_tools.OffBorderColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_tools.OffIcon = Nothing
        SiticoneToggleSwitch_tools.OffThumbColor1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_tools.OffThumbColor2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_tools.OnBackColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_tools.OnBackColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_tools.OnBorderColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_tools.OnBorderColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_tools.OnIcon = Nothing
        SiticoneToggleSwitch_tools.OnThumbColor1 = Color.White
        SiticoneToggleSwitch_tools.OnThumbColor2 = Color.White
        SiticoneToggleSwitch_tools.PreventToggleOff = False
        SiticoneToggleSwitch_tools.RippleColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneToggleSwitch_tools.RippleExpansionRate = 2F
        SiticoneToggleSwitch_tools.RippleOpacityDecay = 0.02F
        SiticoneToggleSwitch_tools.Size = New Size(50, 25)
        SiticoneToggleSwitch_tools.TabIndex = 54
        SiticoneToggleSwitch_tools.ToggleOffSoundPath = ""
        SiticoneToggleSwitch_tools.ToggleOnSoundPath = ""
        SiticoneToggleSwitch_tools.ToolTipText = ""
        SiticoneToggleSwitch_tools.TrackDeviceTheme = True
        ' 
        ' Scintilla_Tools_pythoncode
        ' 
        Scintilla_Tools_pythoncode._ScintillaManagedDragDrop = True
        Scintilla_Tools_pythoncode.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Scintilla_Tools_pythoncode.AutocompleteListSelectedBackColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        Scintilla_Tools_pythoncode.Font = New Font("Consolas", 10F)
        Scintilla_Tools_pythoncode.LexerName = "python"
        Scintilla_Tools_pythoncode.Location = New Point(6, 445)
        Scintilla_Tools_pythoncode.Name = "Scintilla_Tools_pythoncode"
        Scintilla_Tools_pythoncode.ScrollWidth = 70
        Scintilla_Tools_pythoncode.Size = New Size(1441, 163)
        Scintilla_Tools_pythoncode.TabIndex = 58
        ' 
        ' SiticoneButton_link_tool_python_code
        ' 
        SiticoneButton_link_tool_python_code.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_link_tool_python_code.AccessibleName = ""
        SiticoneButton_link_tool_python_code.AutoSizeBasedOnText = False
        SiticoneButton_link_tool_python_code.BackColor = Color.Transparent
        SiticoneButton_link_tool_python_code.BadgeBackColor = Color.Red
        SiticoneButton_link_tool_python_code.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_link_tool_python_code.BadgeValue = 0
        SiticoneButton_link_tool_python_code.BadgeValueForeColor = Color.White
        SiticoneButton_link_tool_python_code.BorderColor = Color.Gray
        SiticoneButton_link_tool_python_code.BorderWidth = 2
        SiticoneButton_link_tool_python_code.ButtonBackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneButton_link_tool_python_code.ButtonImage = My.Resources.Resource_pic.help_16
        SiticoneButton_link_tool_python_code.ButtonTextLeftPadding = 0
        SiticoneButton_link_tool_python_code.CanBeep = True
        SiticoneButton_link_tool_python_code.CanGlow = False
        SiticoneButton_link_tool_python_code.CanShake = True
        SiticoneButton_link_tool_python_code.ContextMenuStripEx = Nothing
        SiticoneButton_link_tool_python_code.CornerRadiusBottomLeft = 8
        SiticoneButton_link_tool_python_code.CornerRadiusBottomRight = 8
        SiticoneButton_link_tool_python_code.CornerRadiusTopLeft = 8
        SiticoneButton_link_tool_python_code.CornerRadiusTopRight = 8
        SiticoneButton_link_tool_python_code.CustomCursor = Cursors.Default
        SiticoneButton_link_tool_python_code.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_link_tool_python_code.EnableLongPress = False
        SiticoneButton_link_tool_python_code.EnablePressAnimation = True
        SiticoneButton_link_tool_python_code.EnableRippleEffect = True
        SiticoneButton_link_tool_python_code.EnableShadow = False
        SiticoneButton_link_tool_python_code.EnableTextWrapping = False
        SiticoneButton_link_tool_python_code.Font = New Font("Segoe UI", 9F)
        SiticoneButton_link_tool_python_code.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_tool_python_code.GlowIntensity = 100
        SiticoneButton_link_tool_python_code.GlowRadius = 20F
        SiticoneButton_link_tool_python_code.GradientBackground = False
        SiticoneButton_link_tool_python_code.GradientColor = Color.Gray
        SiticoneButton_link_tool_python_code.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_link_tool_python_code.HintText = Nothing
        SiticoneButton_link_tool_python_code.HoverBackColor = Color.Silver
        SiticoneButton_link_tool_python_code.HoverFontStyle = FontStyle.Regular
        SiticoneButton_link_tool_python_code.HoverTextColor = Color.White
        SiticoneButton_link_tool_python_code.HoverTransitionDuration = 250
        SiticoneButton_link_tool_python_code.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_tool_python_code.ImagePadding = 5
        SiticoneButton_link_tool_python_code.ImageSize = New Size(16, 16)
        SiticoneButton_link_tool_python_code.IsRadial = False
        SiticoneButton_link_tool_python_code.IsReadOnly = False
        SiticoneButton_link_tool_python_code.IsToggleButton = False
        SiticoneButton_link_tool_python_code.IsToggled = False
        SiticoneButton_link_tool_python_code.Location = New Point(8, 420)
        SiticoneButton_link_tool_python_code.LongPressDurationMS = 1000
        SiticoneButton_link_tool_python_code.Name = "SiticoneButton_link_tool_python_code"
        SiticoneButton_link_tool_python_code.NormalFontStyle = FontStyle.Regular
        SiticoneButton_link_tool_python_code.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_link_tool_python_code.ParticleCount = 15
        SiticoneButton_link_tool_python_code.PressAnimationScale = 0.97F
        SiticoneButton_link_tool_python_code.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_link_tool_python_code.PressedFontStyle = FontStyle.Regular
        SiticoneButton_link_tool_python_code.PressTransitionDuration = 150
        SiticoneButton_link_tool_python_code.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_link_tool_python_code.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_tool_python_code.RippleOpacity = 0.3F
        SiticoneButton_link_tool_python_code.RippleRadiusMultiplier = 0.6F
        SiticoneButton_link_tool_python_code.ShadowBlur = 5
        SiticoneButton_link_tool_python_code.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_link_tool_python_code.ShadowOffset = New Point(2, 2)
        SiticoneButton_link_tool_python_code.ShakeDuration = 500
        SiticoneButton_link_tool_python_code.ShakeIntensity = 5
        SiticoneButton_link_tool_python_code.Size = New Size(30, 24)
        SiticoneButton_link_tool_python_code.TabIndex = 56
        SiticoneButton_link_tool_python_code.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_tool_python_code.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_link_tool_python_code, "Help")
        SiticoneButton_link_tool_python_code.TooltipText = Nothing
        SiticoneButton_link_tool_python_code.UseAdvancedRendering = True
        SiticoneButton_link_tool_python_code.UseParticles = False
        ' 
        ' SiticoneButton_link_tool_system_prompt
        ' 
        SiticoneButton_link_tool_system_prompt.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_link_tool_system_prompt.AccessibleName = ""
        SiticoneButton_link_tool_system_prompt.AutoSizeBasedOnText = False
        SiticoneButton_link_tool_system_prompt.BackColor = Color.Transparent
        SiticoneButton_link_tool_system_prompt.BadgeBackColor = Color.Red
        SiticoneButton_link_tool_system_prompt.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_link_tool_system_prompt.BadgeValue = 0
        SiticoneButton_link_tool_system_prompt.BadgeValueForeColor = Color.White
        SiticoneButton_link_tool_system_prompt.BorderColor = Color.Gray
        SiticoneButton_link_tool_system_prompt.BorderWidth = 2
        SiticoneButton_link_tool_system_prompt.ButtonBackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneButton_link_tool_system_prompt.ButtonImage = My.Resources.Resource_pic.help_16
        SiticoneButton_link_tool_system_prompt.ButtonTextLeftPadding = 0
        SiticoneButton_link_tool_system_prompt.CanBeep = True
        SiticoneButton_link_tool_system_prompt.CanGlow = False
        SiticoneButton_link_tool_system_prompt.CanShake = True
        SiticoneButton_link_tool_system_prompt.ContextMenuStripEx = Nothing
        SiticoneButton_link_tool_system_prompt.CornerRadiusBottomLeft = 8
        SiticoneButton_link_tool_system_prompt.CornerRadiusBottomRight = 8
        SiticoneButton_link_tool_system_prompt.CornerRadiusTopLeft = 8
        SiticoneButton_link_tool_system_prompt.CornerRadiusTopRight = 8
        SiticoneButton_link_tool_system_prompt.CustomCursor = Cursors.Default
        SiticoneButton_link_tool_system_prompt.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_link_tool_system_prompt.EnableLongPress = False
        SiticoneButton_link_tool_system_prompt.EnablePressAnimation = True
        SiticoneButton_link_tool_system_prompt.EnableRippleEffect = True
        SiticoneButton_link_tool_system_prompt.EnableShadow = False
        SiticoneButton_link_tool_system_prompt.EnableTextWrapping = False
        SiticoneButton_link_tool_system_prompt.Font = New Font("Segoe UI", 9F)
        SiticoneButton_link_tool_system_prompt.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_tool_system_prompt.GlowIntensity = 100
        SiticoneButton_link_tool_system_prompt.GlowRadius = 20F
        SiticoneButton_link_tool_system_prompt.GradientBackground = False
        SiticoneButton_link_tool_system_prompt.GradientColor = Color.Gray
        SiticoneButton_link_tool_system_prompt.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_link_tool_system_prompt.HintText = Nothing
        SiticoneButton_link_tool_system_prompt.HoverBackColor = Color.Silver
        SiticoneButton_link_tool_system_prompt.HoverFontStyle = FontStyle.Regular
        SiticoneButton_link_tool_system_prompt.HoverTextColor = Color.White
        SiticoneButton_link_tool_system_prompt.HoverTransitionDuration = 250
        SiticoneButton_link_tool_system_prompt.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_tool_system_prompt.ImagePadding = 5
        SiticoneButton_link_tool_system_prompt.ImageSize = New Size(16, 16)
        SiticoneButton_link_tool_system_prompt.IsRadial = False
        SiticoneButton_link_tool_system_prompt.IsReadOnly = False
        SiticoneButton_link_tool_system_prompt.IsToggleButton = False
        SiticoneButton_link_tool_system_prompt.IsToggled = False
        SiticoneButton_link_tool_system_prompt.Location = New Point(8, 6)
        SiticoneButton_link_tool_system_prompt.LongPressDurationMS = 1000
        SiticoneButton_link_tool_system_prompt.Name = "SiticoneButton_link_tool_system_prompt"
        SiticoneButton_link_tool_system_prompt.NormalFontStyle = FontStyle.Regular
        SiticoneButton_link_tool_system_prompt.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_link_tool_system_prompt.ParticleCount = 15
        SiticoneButton_link_tool_system_prompt.PressAnimationScale = 0.97F
        SiticoneButton_link_tool_system_prompt.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_link_tool_system_prompt.PressedFontStyle = FontStyle.Regular
        SiticoneButton_link_tool_system_prompt.PressTransitionDuration = 150
        SiticoneButton_link_tool_system_prompt.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_link_tool_system_prompt.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_tool_system_prompt.RippleOpacity = 0.3F
        SiticoneButton_link_tool_system_prompt.RippleRadiusMultiplier = 0.6F
        SiticoneButton_link_tool_system_prompt.ShadowBlur = 5
        SiticoneButton_link_tool_system_prompt.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_link_tool_system_prompt.ShadowOffset = New Point(2, 2)
        SiticoneButton_link_tool_system_prompt.ShakeDuration = 500
        SiticoneButton_link_tool_system_prompt.ShakeIntensity = 5
        SiticoneButton_link_tool_system_prompt.Size = New Size(30, 24)
        SiticoneButton_link_tool_system_prompt.TabIndex = 54
        SiticoneButton_link_tool_system_prompt.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_tool_system_prompt.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_link_tool_system_prompt, "Help")
        SiticoneButton_link_tool_system_prompt.TooltipText = Nothing
        SiticoneButton_link_tool_system_prompt.UseAdvancedRendering = True
        SiticoneButton_link_tool_system_prompt.UseParticles = False
        ' 
        ' SiticoneButton_resp_clp
        ' 
        SiticoneButton_resp_clp.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_resp_clp.AccessibleName = "Tools resp > CLP"
        SiticoneButton_resp_clp.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneButton_resp_clp.AutoSizeBasedOnText = False
        SiticoneButton_resp_clp.BackColor = Color.Transparent
        SiticoneButton_resp_clp.BadgeBackColor = Color.Red
        SiticoneButton_resp_clp.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_resp_clp.BadgeValue = 0
        SiticoneButton_resp_clp.BadgeValueForeColor = Color.White
        SiticoneButton_resp_clp.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_resp_clp.BorderWidth = 2
        SiticoneButton_resp_clp.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_resp_clp.ButtonImage = Nothing
        SiticoneButton_resp_clp.ButtonTextLeftPadding = 0
        SiticoneButton_resp_clp.CanBeep = True
        SiticoneButton_resp_clp.CanGlow = False
        SiticoneButton_resp_clp.CanShake = True
        SiticoneButton_resp_clp.ContextMenuStripEx = Nothing
        SiticoneButton_resp_clp.CornerRadiusBottomLeft = 8
        SiticoneButton_resp_clp.CornerRadiusBottomRight = 8
        SiticoneButton_resp_clp.CornerRadiusTopLeft = 8
        SiticoneButton_resp_clp.CornerRadiusTopRight = 8
        SiticoneButton_resp_clp.CustomCursor = Cursors.Default
        SiticoneButton_resp_clp.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_resp_clp.EnableLongPress = False
        SiticoneButton_resp_clp.EnablePressAnimation = True
        SiticoneButton_resp_clp.EnableRippleEffect = True
        SiticoneButton_resp_clp.EnableShadow = False
        SiticoneButton_resp_clp.EnableTextWrapping = False
        SiticoneButton_resp_clp.Font = New Font("Segoe UI", 9F)
        SiticoneButton_resp_clp.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_resp_clp.GlowIntensity = 100
        SiticoneButton_resp_clp.GlowRadius = 20F
        SiticoneButton_resp_clp.GradientBackground = False
        SiticoneButton_resp_clp.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_resp_clp.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_resp_clp.HintText = Nothing
        SiticoneButton_resp_clp.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_resp_clp.HoverFontStyle = FontStyle.Regular
        SiticoneButton_resp_clp.HoverTextColor = Color.White
        SiticoneButton_resp_clp.HoverTransitionDuration = 250
        SiticoneButton_resp_clp.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_resp_clp.ImagePadding = 5
        SiticoneButton_resp_clp.ImageSize = New Size(16, 16)
        SiticoneButton_resp_clp.IsRadial = False
        SiticoneButton_resp_clp.IsReadOnly = False
        SiticoneButton_resp_clp.IsToggleButton = False
        SiticoneButton_resp_clp.IsToggled = False
        SiticoneButton_resp_clp.Location = New Point(8, 614)
        SiticoneButton_resp_clp.LongPressDurationMS = 1000
        SiticoneButton_resp_clp.Name = "SiticoneButton_resp_clp"
        SiticoneButton_resp_clp.NormalFontStyle = FontStyle.Regular
        SiticoneButton_resp_clp.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_resp_clp.ParticleCount = 15
        SiticoneButton_resp_clp.PressAnimationScale = 0.97F
        SiticoneButton_resp_clp.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_resp_clp.PressedFontStyle = FontStyle.Regular
        SiticoneButton_resp_clp.PressTransitionDuration = 150
        SiticoneButton_resp_clp.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_resp_clp.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_resp_clp.RippleOpacity = 0.3F
        SiticoneButton_resp_clp.RippleRadiusMultiplier = 0.6F
        SiticoneButton_resp_clp.ShadowBlur = 5
        SiticoneButton_resp_clp.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_resp_clp.ShadowOffset = New Point(2, 2)
        SiticoneButton_resp_clp.ShakeDuration = 500
        SiticoneButton_resp_clp.ShakeIntensity = 5
        SiticoneButton_resp_clp.Size = New Size(107, 24)
        SiticoneButton_resp_clp.TabIndex = 52
        SiticoneButton_resp_clp.Text = "Tools resp > CLP"
        SiticoneButton_resp_clp.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_resp_clp.TextColor = Color.White
        SiticoneButton_resp_clp.TooltipText = Nothing
        SiticoneButton_resp_clp.UseAdvancedRendering = True
        SiticoneButton_resp_clp.UseParticles = False
        ' 
        ' SiticoneButton_load_tools
        ' 
        SiticoneButton_load_tools.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_load_tools.AccessibleName = "Load Tools"
        SiticoneButton_load_tools.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        SiticoneButton_load_tools.AutoSizeBasedOnText = False
        SiticoneButton_load_tools.BackColor = Color.Transparent
        SiticoneButton_load_tools.BadgeBackColor = Color.Red
        SiticoneButton_load_tools.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_load_tools.BadgeValue = 0
        SiticoneButton_load_tools.BadgeValueForeColor = Color.White
        SiticoneButton_load_tools.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_load_tools.BorderWidth = 2
        SiticoneButton_load_tools.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_load_tools.ButtonImage = Nothing
        SiticoneButton_load_tools.ButtonTextLeftPadding = 0
        SiticoneButton_load_tools.CanBeep = True
        SiticoneButton_load_tools.CanGlow = False
        SiticoneButton_load_tools.CanShake = True
        SiticoneButton_load_tools.ContextMenuStripEx = Nothing
        SiticoneButton_load_tools.CornerRadiusBottomLeft = 8
        SiticoneButton_load_tools.CornerRadiusBottomRight = 8
        SiticoneButton_load_tools.CornerRadiusTopLeft = 8
        SiticoneButton_load_tools.CornerRadiusTopRight = 8
        SiticoneButton_load_tools.CustomCursor = Cursors.Default
        SiticoneButton_load_tools.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_load_tools.EnableLongPress = False
        SiticoneButton_load_tools.EnablePressAnimation = True
        SiticoneButton_load_tools.EnableRippleEffect = True
        SiticoneButton_load_tools.EnableShadow = False
        SiticoneButton_load_tools.EnableTextWrapping = False
        SiticoneButton_load_tools.Font = New Font("Segoe UI", 9F)
        SiticoneButton_load_tools.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_load_tools.GlowIntensity = 100
        SiticoneButton_load_tools.GlowRadius = 20F
        SiticoneButton_load_tools.GradientBackground = False
        SiticoneButton_load_tools.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_load_tools.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_load_tools.HintText = Nothing
        SiticoneButton_load_tools.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_load_tools.HoverFontStyle = FontStyle.Regular
        SiticoneButton_load_tools.HoverTextColor = Color.White
        SiticoneButton_load_tools.HoverTransitionDuration = 250
        SiticoneButton_load_tools.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_load_tools.ImagePadding = 5
        SiticoneButton_load_tools.ImageSize = New Size(16, 16)
        SiticoneButton_load_tools.IsRadial = False
        SiticoneButton_load_tools.IsReadOnly = False
        SiticoneButton_load_tools.IsToggleButton = False
        SiticoneButton_load_tools.IsToggled = False
        SiticoneButton_load_tools.Location = New Point(1231, 614)
        SiticoneButton_load_tools.LongPressDurationMS = 1000
        SiticoneButton_load_tools.Name = "SiticoneButton_load_tools"
        SiticoneButton_load_tools.NormalFontStyle = FontStyle.Regular
        SiticoneButton_load_tools.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_load_tools.ParticleCount = 15
        SiticoneButton_load_tools.PressAnimationScale = 0.97F
        SiticoneButton_load_tools.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_load_tools.PressedFontStyle = FontStyle.Regular
        SiticoneButton_load_tools.PressTransitionDuration = 150
        SiticoneButton_load_tools.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_load_tools.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_load_tools.RippleOpacity = 0.3F
        SiticoneButton_load_tools.RippleRadiusMultiplier = 0.6F
        SiticoneButton_load_tools.ShadowBlur = 5
        SiticoneButton_load_tools.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_load_tools.ShadowOffset = New Point(2, 2)
        SiticoneButton_load_tools.ShakeDuration = 500
        SiticoneButton_load_tools.ShakeIntensity = 5
        SiticoneButton_load_tools.Size = New Size(107, 24)
        SiticoneButton_load_tools.TabIndex = 49
        SiticoneButton_load_tools.Text = "Load Tools"
        SiticoneButton_load_tools.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_load_tools.TextColor = Color.White
        SiticoneButton_load_tools.TooltipText = Nothing
        SiticoneButton_load_tools.UseAdvancedRendering = True
        SiticoneButton_load_tools.UseParticles = False
        ' 
        ' SiticoneButton_save_tools
        ' 
        SiticoneButton_save_tools.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_save_tools.AccessibleName = "Save Tools"
        SiticoneButton_save_tools.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        SiticoneButton_save_tools.AutoSizeBasedOnText = False
        SiticoneButton_save_tools.BackColor = Color.Transparent
        SiticoneButton_save_tools.BadgeBackColor = Color.Red
        SiticoneButton_save_tools.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_save_tools.BadgeValue = 0
        SiticoneButton_save_tools.BadgeValueForeColor = Color.White
        SiticoneButton_save_tools.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_save_tools.BorderWidth = 2
        SiticoneButton_save_tools.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_save_tools.ButtonImage = Nothing
        SiticoneButton_save_tools.ButtonTextLeftPadding = 0
        SiticoneButton_save_tools.CanBeep = True
        SiticoneButton_save_tools.CanGlow = False
        SiticoneButton_save_tools.CanShake = True
        SiticoneButton_save_tools.ContextMenuStripEx = Nothing
        SiticoneButton_save_tools.CornerRadiusBottomLeft = 8
        SiticoneButton_save_tools.CornerRadiusBottomRight = 8
        SiticoneButton_save_tools.CornerRadiusTopLeft = 8
        SiticoneButton_save_tools.CornerRadiusTopRight = 8
        SiticoneButton_save_tools.CustomCursor = Cursors.Default
        SiticoneButton_save_tools.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_save_tools.EnableLongPress = False
        SiticoneButton_save_tools.EnablePressAnimation = True
        SiticoneButton_save_tools.EnableRippleEffect = True
        SiticoneButton_save_tools.EnableShadow = False
        SiticoneButton_save_tools.EnableTextWrapping = False
        SiticoneButton_save_tools.Font = New Font("Segoe UI", 9F)
        SiticoneButton_save_tools.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_save_tools.GlowIntensity = 100
        SiticoneButton_save_tools.GlowRadius = 20F
        SiticoneButton_save_tools.GradientBackground = False
        SiticoneButton_save_tools.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_save_tools.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_save_tools.HintText = Nothing
        SiticoneButton_save_tools.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_save_tools.HoverFontStyle = FontStyle.Regular
        SiticoneButton_save_tools.HoverTextColor = Color.White
        SiticoneButton_save_tools.HoverTransitionDuration = 250
        SiticoneButton_save_tools.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_save_tools.ImagePadding = 5
        SiticoneButton_save_tools.ImageSize = New Size(16, 16)
        SiticoneButton_save_tools.IsRadial = False
        SiticoneButton_save_tools.IsReadOnly = False
        SiticoneButton_save_tools.IsToggleButton = False
        SiticoneButton_save_tools.IsToggled = False
        SiticoneButton_save_tools.Location = New Point(1344, 614)
        SiticoneButton_save_tools.LongPressDurationMS = 1000
        SiticoneButton_save_tools.Name = "SiticoneButton_save_tools"
        SiticoneButton_save_tools.NormalFontStyle = FontStyle.Regular
        SiticoneButton_save_tools.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_save_tools.ParticleCount = 15
        SiticoneButton_save_tools.PressAnimationScale = 0.97F
        SiticoneButton_save_tools.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_save_tools.PressedFontStyle = FontStyle.Regular
        SiticoneButton_save_tools.PressTransitionDuration = 150
        SiticoneButton_save_tools.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_save_tools.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_save_tools.RippleOpacity = 0.3F
        SiticoneButton_save_tools.RippleRadiusMultiplier = 0.6F
        SiticoneButton_save_tools.ShadowBlur = 5
        SiticoneButton_save_tools.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_save_tools.ShadowOffset = New Point(2, 2)
        SiticoneButton_save_tools.ShakeDuration = 500
        SiticoneButton_save_tools.ShakeIntensity = 5
        SiticoneButton_save_tools.Size = New Size(107, 24)
        SiticoneButton_save_tools.TabIndex = 48
        SiticoneButton_save_tools.Text = "Save Tools"
        SiticoneButton_save_tools.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_save_tools.TextColor = Color.White
        SiticoneButton_save_tools.TooltipText = Nothing
        SiticoneButton_save_tools.UseAdvancedRendering = True
        SiticoneButton_save_tools.UseParticles = False
        ' 
        ' SiticoneTextArea_Tools_system
        ' 
        SiticoneTextArea_Tools_system.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        SiticoneTextArea_Tools_system.BackColor = SystemColors.GradientInactiveCaption
        SiticoneTextArea_Tools_system.BorderStyle = BorderStyle.None
        SiticoneTextArea_Tools_system.Font = New Font("Century Gothic", 10F)
        SiticoneTextArea_Tools_system.Location = New Point(8, 32)
        SiticoneTextArea_Tools_system.Margin = New Padding(5)
        SiticoneTextArea_Tools_system.MinimumSize = New Size(100, 65)
        SiticoneTextArea_Tools_system.Multiline = True
        SiticoneTextArea_Tools_system.Name = "SiticoneTextArea_Tools_system"
        SiticoneTextArea_Tools_system.PlaceholderText = "Write addition Prompt here..."
        SiticoneTextArea_Tools_system.ScrollBars = ScrollBars.Vertical
        SiticoneTextArea_Tools_system.Size = New Size(1439, 380)
        SiticoneTextArea_Tools_system.TabIndex = 45
        ' 
        ' SiticoneLabel9
        ' 
        SiticoneLabel9.BackColor = Color.Transparent
        SiticoneLabel9.Font = New Font("Segoe UI", 10F)
        SiticoneLabel9.Location = New Point(44, 8)
        SiticoneLabel9.Name = "SiticoneLabel9"
        SiticoneLabel9.Size = New Size(150, 21)
        SiticoneLabel9.TabIndex = 44
        SiticoneLabel9.Text = "Tool System Prompt:"
        ' 
        ' SiticoneLabel8
        ' 
        SiticoneLabel8.BackColor = Color.Transparent
        SiticoneLabel8.Font = New Font("Segoe UI", 10F)
        SiticoneLabel8.Location = New Point(44, 423)
        SiticoneLabel8.Name = "SiticoneLabel8"
        SiticoneLabel8.Size = New Size(150, 21)
        SiticoneLabel8.TabIndex = 32
        SiticoneLabel8.Text = "Tool Python Code:"
        ' 
        ' TabPage_ragtool
        ' 
        TabPage_ragtool.BackColor = Color.WhiteSmoke
        TabPage_ragtool.Controls.Add(SiticoneFlatPanel_ragtools)
        TabPage_ragtool.Controls.Add(SiticoneButton_link_rag_tool_system_prompt)
        TabPage_ragtool.Controls.Add(SiticoneButton_load_rag)
        TabPage_ragtool.Controls.Add(SiticoneButton_save_rag)
        TabPage_ragtool.Controls.Add(SiticoneTextArea_Rag_system)
        TabPage_ragtool.Controls.Add(SiticoneLabel11)
        TabPage_ragtool.Controls.Add(SiticoneDropdown_delta_val)
        TabPage_ragtool.Controls.Add(SiticoneLabel1_delta)
        TabPage_ragtool.Controls.Add(SiticoneButton_resp_clp_rag)
        TabPage_ragtool.Controls.Add(SiticoneLabel_HitCountVal)
        TabPage_ragtool.Controls.Add(SiticoneLabel_HitCount)
        TabPage_ragtool.Controls.Add(SiticoneLabel_SentencesCountVal)
        TabPage_ragtool.Controls.Add(SiticoneLabel_SentencesCount)
        TabPage_ragtool.Controls.Add(SiticoneButton_ragpath)
        TabPage_ragtool.Controls.Add(SiticoneLabel1_ragpath)
        TabPage_ragtool.Controls.Add(SiticoneTextBox_ragpath)
        TabPage_ragtool.Location = New Point(4, 54)
        TabPage_ragtool.Name = "TabPage_ragtool"
        TabPage_ragtool.Padding = New Padding(3)
        TabPage_ragtool.Size = New Size(1455, 644)
        SiticoneTabControl_tab.SetTabImage(TabPage_ragtool, My.Resources.Resource_svg.RAG_Tool)
        TabPage_ragtool.TabIndex = 9
        TabPage_ragtool.Text = "RAG Tool"
        ' 
        ' SiticoneFlatPanel_ragtools
        ' 
        SiticoneFlatPanel_ragtools.BackColor = Color.Transparent
        SiticoneFlatPanel_ragtools.Controls.Add(SiticoneLabel_ragtools)
        SiticoneFlatPanel_ragtools.Controls.Add(SiticoneToggleSwitch_ragtools)
        SiticoneFlatPanel_ragtools.Location = New Point(232, 6)
        SiticoneFlatPanel_ragtools.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel_ragtools.Name = "SiticoneFlatPanel_ragtools"
        SiticoneFlatPanel_ragtools.Size = New Size(154, 25)
        SiticoneFlatPanel_ragtools.TabIndex = 69
        ' 
        ' SiticoneLabel_ragtools
        ' 
        SiticoneLabel_ragtools.BackColor = Color.Transparent
        SiticoneLabel_ragtools.Dock = DockStyle.Right
        SiticoneLabel_ragtools.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_ragtools.Location = New Point(52, 0)
        SiticoneLabel_ragtools.Name = "SiticoneLabel_ragtools"
        SiticoneLabel_ragtools.Size = New Size(102, 25)
        SiticoneLabel_ragtools.TabIndex = 55
        SiticoneLabel_ragtools.Text = "Use RAG Tool"
        SiticoneLabel_ragtools.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' SiticoneToggleSwitch_ragtools
        ' 
        SiticoneToggleSwitch_ragtools.AccessibleDescription = "A customizable toggle switch that can be turned on or off."
        SiticoneToggleSwitch_ragtools.AccessibleName = "Siticone Toggle Switch"
        SiticoneToggleSwitch_ragtools.AccessibleRole = AccessibleRole.CheckButton
        SiticoneToggleSwitch_ragtools.CanBeep = True
        SiticoneToggleSwitch_ragtools.CanShake = True
        SiticoneToggleSwitch_ragtools.DisabledColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneToggleSwitch_ragtools.DisallowToggling = False
        SiticoneToggleSwitch_ragtools.Dock = DockStyle.Left
        SiticoneToggleSwitch_ragtools.EnableGlowEffect = True
        SiticoneToggleSwitch_ragtools.ExtraThumbSize = 2
        SiticoneToggleSwitch_ragtools.IsOn = False
        SiticoneToggleSwitch_ragtools.IsReadOnly = False
        SiticoneToggleSwitch_ragtools.IsRequired = False
        SiticoneToggleSwitch_ragtools.LabelColor = Color.Black
        SiticoneToggleSwitch_ragtools.LabelFont = New Font("Segoe UI", 9F)
        SiticoneToggleSwitch_ragtools.Location = New Point(0, 0)
        SiticoneToggleSwitch_ragtools.Logger = Nothing
        SiticoneToggleSwitch_ragtools.Name = "SiticoneToggleSwitch_ragtools"
        SiticoneToggleSwitch_ragtools.OffBackColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_ragtools.OffBackColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_ragtools.OffBorderColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_ragtools.OffBorderColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_ragtools.OffIcon = Nothing
        SiticoneToggleSwitch_ragtools.OffThumbColor1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_ragtools.OffThumbColor2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_ragtools.OnBackColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_ragtools.OnBackColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_ragtools.OnBorderColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_ragtools.OnBorderColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_ragtools.OnIcon = Nothing
        SiticoneToggleSwitch_ragtools.OnThumbColor1 = Color.White
        SiticoneToggleSwitch_ragtools.OnThumbColor2 = Color.White
        SiticoneToggleSwitch_ragtools.PreventToggleOff = False
        SiticoneToggleSwitch_ragtools.RippleColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneToggleSwitch_ragtools.RippleExpansionRate = 2F
        SiticoneToggleSwitch_ragtools.RippleOpacityDecay = 0.02F
        SiticoneToggleSwitch_ragtools.Size = New Size(50, 25)
        SiticoneToggleSwitch_ragtools.TabIndex = 54
        SiticoneToggleSwitch_ragtools.ToggleOffSoundPath = ""
        SiticoneToggleSwitch_ragtools.ToggleOnSoundPath = ""
        SiticoneToggleSwitch_ragtools.ToolTipText = ""
        SiticoneToggleSwitch_ragtools.TrackDeviceTheme = True
        ' 
        ' SiticoneButton_link_rag_tool_system_prompt
        ' 
        SiticoneButton_link_rag_tool_system_prompt.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_link_rag_tool_system_prompt.AccessibleName = ""
        SiticoneButton_link_rag_tool_system_prompt.AutoSizeBasedOnText = False
        SiticoneButton_link_rag_tool_system_prompt.BackColor = Color.Transparent
        SiticoneButton_link_rag_tool_system_prompt.BadgeBackColor = Color.Red
        SiticoneButton_link_rag_tool_system_prompt.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_link_rag_tool_system_prompt.BadgeValue = 0
        SiticoneButton_link_rag_tool_system_prompt.BadgeValueForeColor = Color.White
        SiticoneButton_link_rag_tool_system_prompt.BorderColor = Color.Gray
        SiticoneButton_link_rag_tool_system_prompt.BorderWidth = 2
        SiticoneButton_link_rag_tool_system_prompt.ButtonBackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneButton_link_rag_tool_system_prompt.ButtonImage = My.Resources.Resource_pic.help_16
        SiticoneButton_link_rag_tool_system_prompt.ButtonTextLeftPadding = 0
        SiticoneButton_link_rag_tool_system_prompt.CanBeep = True
        SiticoneButton_link_rag_tool_system_prompt.CanGlow = False
        SiticoneButton_link_rag_tool_system_prompt.CanShake = True
        SiticoneButton_link_rag_tool_system_prompt.ContextMenuStripEx = Nothing
        SiticoneButton_link_rag_tool_system_prompt.CornerRadiusBottomLeft = 8
        SiticoneButton_link_rag_tool_system_prompt.CornerRadiusBottomRight = 8
        SiticoneButton_link_rag_tool_system_prompt.CornerRadiusTopLeft = 8
        SiticoneButton_link_rag_tool_system_prompt.CornerRadiusTopRight = 8
        SiticoneButton_link_rag_tool_system_prompt.CustomCursor = Cursors.Default
        SiticoneButton_link_rag_tool_system_prompt.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_link_rag_tool_system_prompt.EnableLongPress = False
        SiticoneButton_link_rag_tool_system_prompt.EnablePressAnimation = True
        SiticoneButton_link_rag_tool_system_prompt.EnableRippleEffect = True
        SiticoneButton_link_rag_tool_system_prompt.EnableShadow = False
        SiticoneButton_link_rag_tool_system_prompt.EnableTextWrapping = False
        SiticoneButton_link_rag_tool_system_prompt.Font = New Font("Segoe UI", 9F)
        SiticoneButton_link_rag_tool_system_prompt.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_rag_tool_system_prompt.GlowIntensity = 100
        SiticoneButton_link_rag_tool_system_prompt.GlowRadius = 20F
        SiticoneButton_link_rag_tool_system_prompt.GradientBackground = False
        SiticoneButton_link_rag_tool_system_prompt.GradientColor = Color.Gray
        SiticoneButton_link_rag_tool_system_prompt.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_link_rag_tool_system_prompt.HintText = Nothing
        SiticoneButton_link_rag_tool_system_prompt.HoverBackColor = Color.Silver
        SiticoneButton_link_rag_tool_system_prompt.HoverFontStyle = FontStyle.Regular
        SiticoneButton_link_rag_tool_system_prompt.HoverTextColor = Color.White
        SiticoneButton_link_rag_tool_system_prompt.HoverTransitionDuration = 250
        SiticoneButton_link_rag_tool_system_prompt.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_rag_tool_system_prompt.ImagePadding = 5
        SiticoneButton_link_rag_tool_system_prompt.ImageSize = New Size(16, 16)
        SiticoneButton_link_rag_tool_system_prompt.IsRadial = False
        SiticoneButton_link_rag_tool_system_prompt.IsReadOnly = False
        SiticoneButton_link_rag_tool_system_prompt.IsToggleButton = False
        SiticoneButton_link_rag_tool_system_prompt.IsToggled = False
        SiticoneButton_link_rag_tool_system_prompt.Location = New Point(8, 6)
        SiticoneButton_link_rag_tool_system_prompt.LongPressDurationMS = 1000
        SiticoneButton_link_rag_tool_system_prompt.Name = "SiticoneButton_link_rag_tool_system_prompt"
        SiticoneButton_link_rag_tool_system_prompt.NormalFontStyle = FontStyle.Regular
        SiticoneButton_link_rag_tool_system_prompt.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_link_rag_tool_system_prompt.ParticleCount = 15
        SiticoneButton_link_rag_tool_system_prompt.PressAnimationScale = 0.97F
        SiticoneButton_link_rag_tool_system_prompt.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_link_rag_tool_system_prompt.PressedFontStyle = FontStyle.Regular
        SiticoneButton_link_rag_tool_system_prompt.PressTransitionDuration = 150
        SiticoneButton_link_rag_tool_system_prompt.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_link_rag_tool_system_prompt.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_rag_tool_system_prompt.RippleOpacity = 0.3F
        SiticoneButton_link_rag_tool_system_prompt.RippleRadiusMultiplier = 0.6F
        SiticoneButton_link_rag_tool_system_prompt.ShadowBlur = 5
        SiticoneButton_link_rag_tool_system_prompt.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_link_rag_tool_system_prompt.ShadowOffset = New Point(2, 2)
        SiticoneButton_link_rag_tool_system_prompt.ShakeDuration = 500
        SiticoneButton_link_rag_tool_system_prompt.ShakeIntensity = 5
        SiticoneButton_link_rag_tool_system_prompt.Size = New Size(30, 24)
        SiticoneButton_link_rag_tool_system_prompt.TabIndex = 66
        SiticoneButton_link_rag_tool_system_prompt.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_rag_tool_system_prompt.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_link_rag_tool_system_prompt, "Help")
        SiticoneButton_link_rag_tool_system_prompt.TooltipText = Nothing
        SiticoneButton_link_rag_tool_system_prompt.UseAdvancedRendering = True
        SiticoneButton_link_rag_tool_system_prompt.UseParticles = False
        ' 
        ' SiticoneButton_load_rag
        ' 
        SiticoneButton_load_rag.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_load_rag.AccessibleName = "Load RAG"
        SiticoneButton_load_rag.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        SiticoneButton_load_rag.AutoSizeBasedOnText = False
        SiticoneButton_load_rag.BackColor = Color.Transparent
        SiticoneButton_load_rag.BadgeBackColor = Color.Red
        SiticoneButton_load_rag.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_load_rag.BadgeValue = 0
        SiticoneButton_load_rag.BadgeValueForeColor = Color.White
        SiticoneButton_load_rag.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_load_rag.BorderWidth = 2
        SiticoneButton_load_rag.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_load_rag.ButtonImage = Nothing
        SiticoneButton_load_rag.ButtonTextLeftPadding = 0
        SiticoneButton_load_rag.CanBeep = True
        SiticoneButton_load_rag.CanGlow = False
        SiticoneButton_load_rag.CanShake = True
        SiticoneButton_load_rag.ContextMenuStripEx = Nothing
        SiticoneButton_load_rag.CornerRadiusBottomLeft = 8
        SiticoneButton_load_rag.CornerRadiusBottomRight = 8
        SiticoneButton_load_rag.CornerRadiusTopLeft = 8
        SiticoneButton_load_rag.CornerRadiusTopRight = 8
        SiticoneButton_load_rag.CustomCursor = Cursors.Default
        SiticoneButton_load_rag.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_load_rag.EnableLongPress = False
        SiticoneButton_load_rag.EnablePressAnimation = True
        SiticoneButton_load_rag.EnableRippleEffect = True
        SiticoneButton_load_rag.EnableShadow = False
        SiticoneButton_load_rag.EnableTextWrapping = False
        SiticoneButton_load_rag.Font = New Font("Segoe UI", 9F)
        SiticoneButton_load_rag.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_load_rag.GlowIntensity = 100
        SiticoneButton_load_rag.GlowRadius = 20F
        SiticoneButton_load_rag.GradientBackground = False
        SiticoneButton_load_rag.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_load_rag.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_load_rag.HintText = Nothing
        SiticoneButton_load_rag.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_load_rag.HoverFontStyle = FontStyle.Regular
        SiticoneButton_load_rag.HoverTextColor = Color.White
        SiticoneButton_load_rag.HoverTransitionDuration = 250
        SiticoneButton_load_rag.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_load_rag.ImagePadding = 5
        SiticoneButton_load_rag.ImageSize = New Size(16, 16)
        SiticoneButton_load_rag.IsRadial = False
        SiticoneButton_load_rag.IsReadOnly = False
        SiticoneButton_load_rag.IsToggleButton = False
        SiticoneButton_load_rag.IsToggled = False
        SiticoneButton_load_rag.Location = New Point(1231, 614)
        SiticoneButton_load_rag.LongPressDurationMS = 1000
        SiticoneButton_load_rag.Name = "SiticoneButton_load_rag"
        SiticoneButton_load_rag.NormalFontStyle = FontStyle.Regular
        SiticoneButton_load_rag.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_load_rag.ParticleCount = 15
        SiticoneButton_load_rag.PressAnimationScale = 0.97F
        SiticoneButton_load_rag.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_load_rag.PressedFontStyle = FontStyle.Regular
        SiticoneButton_load_rag.PressTransitionDuration = 150
        SiticoneButton_load_rag.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_load_rag.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_load_rag.RippleOpacity = 0.3F
        SiticoneButton_load_rag.RippleRadiusMultiplier = 0.6F
        SiticoneButton_load_rag.ShadowBlur = 5
        SiticoneButton_load_rag.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_load_rag.ShadowOffset = New Point(2, 2)
        SiticoneButton_load_rag.ShakeDuration = 500
        SiticoneButton_load_rag.ShakeIntensity = 5
        SiticoneButton_load_rag.Size = New Size(107, 24)
        SiticoneButton_load_rag.TabIndex = 65
        SiticoneButton_load_rag.Text = "Load RAG"
        SiticoneButton_load_rag.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_load_rag.TextColor = Color.White
        SiticoneButton_load_rag.TooltipText = Nothing
        SiticoneButton_load_rag.UseAdvancedRendering = True
        SiticoneButton_load_rag.UseParticles = False
        ' 
        ' SiticoneButton_save_rag
        ' 
        SiticoneButton_save_rag.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_save_rag.AccessibleName = "Save RAG"
        SiticoneButton_save_rag.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        SiticoneButton_save_rag.AutoSizeBasedOnText = False
        SiticoneButton_save_rag.BackColor = Color.Transparent
        SiticoneButton_save_rag.BadgeBackColor = Color.Red
        SiticoneButton_save_rag.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_save_rag.BadgeValue = 0
        SiticoneButton_save_rag.BadgeValueForeColor = Color.White
        SiticoneButton_save_rag.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_save_rag.BorderWidth = 2
        SiticoneButton_save_rag.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_save_rag.ButtonImage = Nothing
        SiticoneButton_save_rag.ButtonTextLeftPadding = 0
        SiticoneButton_save_rag.CanBeep = True
        SiticoneButton_save_rag.CanGlow = False
        SiticoneButton_save_rag.CanShake = True
        SiticoneButton_save_rag.ContextMenuStripEx = Nothing
        SiticoneButton_save_rag.CornerRadiusBottomLeft = 8
        SiticoneButton_save_rag.CornerRadiusBottomRight = 8
        SiticoneButton_save_rag.CornerRadiusTopLeft = 8
        SiticoneButton_save_rag.CornerRadiusTopRight = 8
        SiticoneButton_save_rag.CustomCursor = Cursors.Default
        SiticoneButton_save_rag.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_save_rag.EnableLongPress = False
        SiticoneButton_save_rag.EnablePressAnimation = True
        SiticoneButton_save_rag.EnableRippleEffect = True
        SiticoneButton_save_rag.EnableShadow = False
        SiticoneButton_save_rag.EnableTextWrapping = False
        SiticoneButton_save_rag.Font = New Font("Segoe UI", 9F)
        SiticoneButton_save_rag.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_save_rag.GlowIntensity = 100
        SiticoneButton_save_rag.GlowRadius = 20F
        SiticoneButton_save_rag.GradientBackground = False
        SiticoneButton_save_rag.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_save_rag.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_save_rag.HintText = Nothing
        SiticoneButton_save_rag.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_save_rag.HoverFontStyle = FontStyle.Regular
        SiticoneButton_save_rag.HoverTextColor = Color.White
        SiticoneButton_save_rag.HoverTransitionDuration = 250
        SiticoneButton_save_rag.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_save_rag.ImagePadding = 5
        SiticoneButton_save_rag.ImageSize = New Size(16, 16)
        SiticoneButton_save_rag.IsRadial = False
        SiticoneButton_save_rag.IsReadOnly = False
        SiticoneButton_save_rag.IsToggleButton = False
        SiticoneButton_save_rag.IsToggled = False
        SiticoneButton_save_rag.Location = New Point(1344, 614)
        SiticoneButton_save_rag.LongPressDurationMS = 1000
        SiticoneButton_save_rag.Name = "SiticoneButton_save_rag"
        SiticoneButton_save_rag.NormalFontStyle = FontStyle.Regular
        SiticoneButton_save_rag.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_save_rag.ParticleCount = 15
        SiticoneButton_save_rag.PressAnimationScale = 0.97F
        SiticoneButton_save_rag.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_save_rag.PressedFontStyle = FontStyle.Regular
        SiticoneButton_save_rag.PressTransitionDuration = 150
        SiticoneButton_save_rag.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_save_rag.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_save_rag.RippleOpacity = 0.3F
        SiticoneButton_save_rag.RippleRadiusMultiplier = 0.6F
        SiticoneButton_save_rag.ShadowBlur = 5
        SiticoneButton_save_rag.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_save_rag.ShadowOffset = New Point(2, 2)
        SiticoneButton_save_rag.ShakeDuration = 500
        SiticoneButton_save_rag.ShakeIntensity = 5
        SiticoneButton_save_rag.Size = New Size(107, 24)
        SiticoneButton_save_rag.TabIndex = 64
        SiticoneButton_save_rag.Text = "Save RAG"
        SiticoneButton_save_rag.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_save_rag.TextColor = Color.White
        SiticoneButton_save_rag.TooltipText = Nothing
        SiticoneButton_save_rag.UseAdvancedRendering = True
        SiticoneButton_save_rag.UseParticles = False
        ' 
        ' SiticoneTextArea_Rag_system
        ' 
        SiticoneTextArea_Rag_system.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        SiticoneTextArea_Rag_system.BackColor = SystemColors.GradientInactiveCaption
        SiticoneTextArea_Rag_system.BorderStyle = BorderStyle.None
        SiticoneTextArea_Rag_system.Font = New Font("Century Gothic", 10F)
        SiticoneTextArea_Rag_system.Location = New Point(8, 32)
        SiticoneTextArea_Rag_system.Margin = New Padding(5)
        SiticoneTextArea_Rag_system.MinimumSize = New Size(100, 65)
        SiticoneTextArea_Rag_system.Multiline = True
        SiticoneTextArea_Rag_system.Name = "SiticoneTextArea_Rag_system"
        SiticoneTextArea_Rag_system.PlaceholderText = "Write addition Prompt here..."
        SiticoneTextArea_Rag_system.ScrollBars = ScrollBars.Vertical
        SiticoneTextArea_Rag_system.Size = New Size(1439, 465)
        SiticoneTextArea_Rag_system.TabIndex = 63
        ' 
        ' SiticoneLabel11
        ' 
        SiticoneLabel11.BackColor = Color.Transparent
        SiticoneLabel11.Font = New Font("Segoe UI", 10F)
        SiticoneLabel11.Location = New Point(44, 8)
        SiticoneLabel11.Name = "SiticoneLabel11"
        SiticoneLabel11.Size = New Size(174, 21)
        SiticoneLabel11.TabIndex = 62
        SiticoneLabel11.Text = "RAG Tool System Prompt:"
        ' 
        ' SiticoneDropdown_delta_val
        ' 
        SiticoneDropdown_delta_val.AllowMultipleSelection = False
        SiticoneDropdown_delta_val.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        SiticoneDropdown_delta_val.BackColor = Color.Transparent
        SiticoneDropdown_delta_val.BorderColor = Color.Gray
        SiticoneDropdown_delta_val.BorderSize = 2
        SiticoneDropdown_delta_val.CanBeep = False
        SiticoneDropdown_delta_val.CanShake = True
        SiticoneDropdown_delta_val.CornerRadius = 8
        SiticoneDropdown_delta_val.DataSource = Nothing
        SiticoneDropdown_delta_val.DisplayMember = Nothing
        SiticoneDropdown_delta_val.DropdownBackColor = Color.White
        SiticoneDropdown_delta_val.DropdownCornerRadius = 8
        SiticoneDropdown_delta_val.DropdownWidth = 0
        SiticoneDropdown_delta_val.DropShadowEnabled = False
        SiticoneDropdown_delta_val.Font = New Font("Segoe UI", 10F)
        SiticoneDropdown_delta_val.ForeColor = Color.DimGray
        SiticoneDropdown_delta_val.HoveredItemBackColor = Color.LightGray
        SiticoneDropdown_delta_val.HoveredItemTextColor = Color.Black
        SiticoneDropdown_delta_val.IsReadonly = False
        SiticoneDropdown_delta_val.ItemHeight = 30
        SiticoneDropdown_delta_val.Items.AddRange(New String() {"0", "1", "2", "3", "4", "5", "6", "7", "8", "9"})
        SiticoneDropdown_delta_val.Location = New Point(1392, 505)
        SiticoneDropdown_delta_val.MaxDropDownItems = 10
        SiticoneDropdown_delta_val.Name = "SiticoneDropdown_delta_val"
        SiticoneDropdown_delta_val.NotFoundBackColor = Color.Transparent
        SiticoneDropdown_delta_val.NotFoundFont = Nothing
        SiticoneDropdown_delta_val.NotFoundTextColor = Color.Gray
        SiticoneDropdown_delta_val.PlaceholderColor = Color.Gray
        SiticoneDropdown_delta_val.PlaceholderDisappearsOnFocus = False
        SiticoneDropdown_delta_val.PlaceholderText = "Select a Delta Value"
        SiticoneDropdown_delta_val.SearchPlaceholderText = "1"
        SiticoneDropdown_delta_val.SearchTextColor = Color.DimGray
        SiticoneDropdown_delta_val.SearchTextFont = Nothing
        SiticoneDropdown_delta_val.SelectedIndex = 1
        SiticoneDropdown_delta_val.SelectedItem = "1"
        SiticoneDropdown_delta_val.SelectedItemBackColor = Color.LightBlue
        SiticoneDropdown_delta_val.SelectedItemTextColor = Color.Black
        SiticoneDropdown_delta_val.SelectedValue = Nothing
        SiticoneDropdown_delta_val.Size = New Size(57, 30)
        SiticoneDropdown_delta_val.TabIndex = 59
        SiticoneDropdown_delta_val.Text = "1"
        SiticoneDropdown_delta_val.UnselectedItemTextColor = Color.Black
        SiticoneDropdown_delta_val.ValueMember = Nothing
        ' 
        ' SiticoneLabel1_delta
        ' 
        SiticoneLabel1_delta.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        SiticoneLabel1_delta.BackColor = Color.Transparent
        SiticoneLabel1_delta.Font = New Font("Segoe UI", 10F)
        SiticoneLabel1_delta.Location = New Point(1341, 510)
        SiticoneLabel1_delta.Name = "SiticoneLabel1_delta"
        SiticoneLabel1_delta.Size = New Size(45, 21)
        SiticoneLabel1_delta.TabIndex = 58
        SiticoneLabel1_delta.Text = "Delta:"
        ' 
        ' SiticoneButton_resp_clp_rag
        ' 
        SiticoneButton_resp_clp_rag.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_resp_clp_rag.AccessibleName = "Tools resp > CLP"
        SiticoneButton_resp_clp_rag.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneButton_resp_clp_rag.AutoSizeBasedOnText = False
        SiticoneButton_resp_clp_rag.BackColor = Color.Transparent
        SiticoneButton_resp_clp_rag.BadgeBackColor = Color.Red
        SiticoneButton_resp_clp_rag.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_resp_clp_rag.BadgeValue = 0
        SiticoneButton_resp_clp_rag.BadgeValueForeColor = Color.White
        SiticoneButton_resp_clp_rag.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_resp_clp_rag.BorderWidth = 2
        SiticoneButton_resp_clp_rag.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_resp_clp_rag.ButtonImage = Nothing
        SiticoneButton_resp_clp_rag.ButtonTextLeftPadding = 0
        SiticoneButton_resp_clp_rag.CanBeep = True
        SiticoneButton_resp_clp_rag.CanGlow = False
        SiticoneButton_resp_clp_rag.CanShake = True
        SiticoneButton_resp_clp_rag.ContextMenuStripEx = Nothing
        SiticoneButton_resp_clp_rag.CornerRadiusBottomLeft = 8
        SiticoneButton_resp_clp_rag.CornerRadiusBottomRight = 8
        SiticoneButton_resp_clp_rag.CornerRadiusTopLeft = 8
        SiticoneButton_resp_clp_rag.CornerRadiusTopRight = 8
        SiticoneButton_resp_clp_rag.CustomCursor = Cursors.Default
        SiticoneButton_resp_clp_rag.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_resp_clp_rag.EnableLongPress = False
        SiticoneButton_resp_clp_rag.EnablePressAnimation = True
        SiticoneButton_resp_clp_rag.EnableRippleEffect = True
        SiticoneButton_resp_clp_rag.EnableShadow = False
        SiticoneButton_resp_clp_rag.EnableTextWrapping = False
        SiticoneButton_resp_clp_rag.Font = New Font("Segoe UI", 9F)
        SiticoneButton_resp_clp_rag.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_resp_clp_rag.GlowIntensity = 100
        SiticoneButton_resp_clp_rag.GlowRadius = 20F
        SiticoneButton_resp_clp_rag.GradientBackground = False
        SiticoneButton_resp_clp_rag.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_resp_clp_rag.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_resp_clp_rag.HintText = Nothing
        SiticoneButton_resp_clp_rag.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_resp_clp_rag.HoverFontStyle = FontStyle.Regular
        SiticoneButton_resp_clp_rag.HoverTextColor = Color.White
        SiticoneButton_resp_clp_rag.HoverTransitionDuration = 250
        SiticoneButton_resp_clp_rag.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_resp_clp_rag.ImagePadding = 5
        SiticoneButton_resp_clp_rag.ImageSize = New Size(16, 16)
        SiticoneButton_resp_clp_rag.IsRadial = False
        SiticoneButton_resp_clp_rag.IsReadOnly = False
        SiticoneButton_resp_clp_rag.IsToggleButton = False
        SiticoneButton_resp_clp_rag.IsToggled = False
        SiticoneButton_resp_clp_rag.Location = New Point(8, 614)
        SiticoneButton_resp_clp_rag.LongPressDurationMS = 1000
        SiticoneButton_resp_clp_rag.Name = "SiticoneButton_resp_clp_rag"
        SiticoneButton_resp_clp_rag.NormalFontStyle = FontStyle.Regular
        SiticoneButton_resp_clp_rag.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_resp_clp_rag.ParticleCount = 15
        SiticoneButton_resp_clp_rag.PressAnimationScale = 0.97F
        SiticoneButton_resp_clp_rag.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_resp_clp_rag.PressedFontStyle = FontStyle.Regular
        SiticoneButton_resp_clp_rag.PressTransitionDuration = 150
        SiticoneButton_resp_clp_rag.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_resp_clp_rag.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_resp_clp_rag.RippleOpacity = 0.3F
        SiticoneButton_resp_clp_rag.RippleRadiusMultiplier = 0.6F
        SiticoneButton_resp_clp_rag.ShadowBlur = 5
        SiticoneButton_resp_clp_rag.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_resp_clp_rag.ShadowOffset = New Point(2, 2)
        SiticoneButton_resp_clp_rag.ShakeDuration = 500
        SiticoneButton_resp_clp_rag.ShakeIntensity = 5
        SiticoneButton_resp_clp_rag.Size = New Size(107, 24)
        SiticoneButton_resp_clp_rag.TabIndex = 57
        SiticoneButton_resp_clp_rag.Text = "Tools resp > CLP"
        SiticoneButton_resp_clp_rag.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_resp_clp_rag.TextColor = Color.White
        SiticoneButton_resp_clp_rag.TooltipText = Nothing
        SiticoneButton_resp_clp_rag.UseAdvancedRendering = True
        SiticoneButton_resp_clp_rag.UseParticles = False
        ' 
        ' SiticoneLabel_HitCountVal
        ' 
        SiticoneLabel_HitCountVal.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneLabel_HitCountVal.BackColor = Color.Transparent
        SiticoneLabel_HitCountVal.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        SiticoneLabel_HitCountVal.Location = New Point(288, 577)
        SiticoneLabel_HitCountVal.Name = "SiticoneLabel_HitCountVal"
        SiticoneLabel_HitCountVal.Size = New Size(49, 28)
        SiticoneLabel_HitCountVal.TabIndex = 56
        SiticoneLabel_HitCountVal.Text = "0"
        ' 
        ' SiticoneLabel_HitCount
        ' 
        SiticoneLabel_HitCount.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneLabel_HitCount.BackColor = Color.Transparent
        SiticoneLabel_HitCount.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        SiticoneLabel_HitCount.Location = New Point(104, 577)
        SiticoneLabel_HitCount.Name = "SiticoneLabel_HitCount"
        SiticoneLabel_HitCount.Size = New Size(178, 28)
        SiticoneLabel_HitCount.TabIndex = 55
        SiticoneLabel_HitCount.Text = "Hit Count:"
        ' 
        ' SiticoneLabel_SentencesCountVal
        ' 
        SiticoneLabel_SentencesCountVal.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneLabel_SentencesCountVal.BackColor = Color.Transparent
        SiticoneLabel_SentencesCountVal.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        SiticoneLabel_SentencesCountVal.Location = New Point(288, 549)
        SiticoneLabel_SentencesCountVal.Name = "SiticoneLabel_SentencesCountVal"
        SiticoneLabel_SentencesCountVal.Size = New Size(49, 28)
        SiticoneLabel_SentencesCountVal.TabIndex = 54
        SiticoneLabel_SentencesCountVal.Text = "0"
        ' 
        ' SiticoneLabel_SentencesCount
        ' 
        SiticoneLabel_SentencesCount.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneLabel_SentencesCount.BackColor = Color.Transparent
        SiticoneLabel_SentencesCount.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        SiticoneLabel_SentencesCount.Location = New Point(104, 549)
        SiticoneLabel_SentencesCount.Name = "SiticoneLabel_SentencesCount"
        SiticoneLabel_SentencesCount.Size = New Size(178, 28)
        SiticoneLabel_SentencesCount.TabIndex = 53
        SiticoneLabel_SentencesCount.Text = "Sentences Count:"
        ' 
        ' SiticoneButton_ragpath
        ' 
        SiticoneButton_ragpath.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_ragpath.AccessibleName = "..."
        SiticoneButton_ragpath.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        SiticoneButton_ragpath.AutoSizeBasedOnText = False
        SiticoneButton_ragpath.BackColor = Color.Transparent
        SiticoneButton_ragpath.BadgeBackColor = Color.Red
        SiticoneButton_ragpath.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_ragpath.BadgeValue = 0
        SiticoneButton_ragpath.BadgeValueForeColor = Color.White
        SiticoneButton_ragpath.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_ragpath.BorderWidth = 2
        SiticoneButton_ragpath.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_ragpath.ButtonImage = Nothing
        SiticoneButton_ragpath.ButtonTextLeftPadding = 0
        SiticoneButton_ragpath.CanBeep = True
        SiticoneButton_ragpath.CanGlow = False
        SiticoneButton_ragpath.CanShake = True
        SiticoneButton_ragpath.ContextMenuStripEx = Nothing
        SiticoneButton_ragpath.CornerRadiusBottomLeft = 8
        SiticoneButton_ragpath.CornerRadiusBottomRight = 8
        SiticoneButton_ragpath.CornerRadiusTopLeft = 8
        SiticoneButton_ragpath.CornerRadiusTopRight = 8
        SiticoneButton_ragpath.CustomCursor = Cursors.Default
        SiticoneButton_ragpath.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_ragpath.EnableLongPress = False
        SiticoneButton_ragpath.EnablePressAnimation = True
        SiticoneButton_ragpath.EnableRippleEffect = True
        SiticoneButton_ragpath.EnableShadow = False
        SiticoneButton_ragpath.EnableTextWrapping = False
        SiticoneButton_ragpath.Font = New Font("Segoe UI", 9F)
        SiticoneButton_ragpath.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_ragpath.GlowIntensity = 100
        SiticoneButton_ragpath.GlowRadius = 20F
        SiticoneButton_ragpath.GradientBackground = False
        SiticoneButton_ragpath.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_ragpath.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_ragpath.HintText = Nothing
        SiticoneButton_ragpath.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_ragpath.HoverFontStyle = FontStyle.Regular
        SiticoneButton_ragpath.HoverTextColor = Color.White
        SiticoneButton_ragpath.HoverTransitionDuration = 250
        SiticoneButton_ragpath.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_ragpath.ImagePadding = 5
        SiticoneButton_ragpath.ImageSize = New Size(16, 16)
        SiticoneButton_ragpath.IsRadial = False
        SiticoneButton_ragpath.IsReadOnly = False
        SiticoneButton_ragpath.IsToggleButton = False
        SiticoneButton_ragpath.IsToggled = False
        SiticoneButton_ragpath.Location = New Point(1285, 505)
        SiticoneButton_ragpath.LongPressDurationMS = 1000
        SiticoneButton_ragpath.Name = "SiticoneButton_ragpath"
        SiticoneButton_ragpath.NormalFontStyle = FontStyle.Regular
        SiticoneButton_ragpath.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_ragpath.ParticleCount = 15
        SiticoneButton_ragpath.PressAnimationScale = 0.97F
        SiticoneButton_ragpath.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_ragpath.PressedFontStyle = FontStyle.Regular
        SiticoneButton_ragpath.PressTransitionDuration = 150
        SiticoneButton_ragpath.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_ragpath.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_ragpath.RippleOpacity = 0.3F
        SiticoneButton_ragpath.RippleRadiusMultiplier = 0.6F
        SiticoneButton_ragpath.ShadowBlur = 5
        SiticoneButton_ragpath.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_ragpath.ShadowOffset = New Point(2, 2)
        SiticoneButton_ragpath.ShakeDuration = 500
        SiticoneButton_ragpath.ShakeIntensity = 5
        SiticoneButton_ragpath.Size = New Size(42, 30)
        SiticoneButton_ragpath.TabIndex = 50
        SiticoneButton_ragpath.Text = "..."
        SiticoneButton_ragpath.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_ragpath.TextColor = Color.White
        SiticoneButton_ragpath.TooltipText = Nothing
        SiticoneButton_ragpath.UseAdvancedRendering = True
        SiticoneButton_ragpath.UseParticles = False
        ' 
        ' SiticoneLabel1_ragpath
        ' 
        SiticoneLabel1_ragpath.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        SiticoneLabel1_ragpath.BackColor = Color.Transparent
        SiticoneLabel1_ragpath.Font = New Font("Segoe UI", 10F)
        SiticoneLabel1_ragpath.Location = New Point(6, 510)
        SiticoneLabel1_ragpath.Name = "SiticoneLabel1_ragpath"
        SiticoneLabel1_ragpath.Size = New Size(82, 21)
        SiticoneLabel1_ragpath.TabIndex = 49
        SiticoneLabel1_ragpath.Text = "Source File:"
        ' 
        ' SiticoneTextBox_ragpath
        ' 
        SiticoneTextBox_ragpath.AccessibleDescription = "A customizable text input field."
        SiticoneTextBox_ragpath.AccessibleName = "Text Box"
        SiticoneTextBox_ragpath.AccessibleRole = AccessibleRole.Text
        SiticoneTextBox_ragpath.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        SiticoneTextBox_ragpath.BackColor = Color.Transparent
        SiticoneTextBox_ragpath.BlinkCount = 3
        SiticoneTextBox_ragpath.BlinkShadow = False
        SiticoneTextBox_ragpath.BorderColor1 = Color.LightSlateGray
        SiticoneTextBox_ragpath.BorderColor2 = Color.LightSlateGray
        SiticoneTextBox_ragpath.BorderFocusColor1 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ragpath.BorderFocusColor2 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ragpath.CanShake = True
        SiticoneTextBox_ragpath.ContinuousBlink = False
        SiticoneTextBox_ragpath.CornerRadiusBottomLeft = 8
        SiticoneTextBox_ragpath.CornerRadiusBottomRight = 8
        SiticoneTextBox_ragpath.CornerRadiusTopLeft = 8
        SiticoneTextBox_ragpath.CornerRadiusTopRight = 8
        SiticoneTextBox_ragpath.CursorBlinkRate = 500
        SiticoneTextBox_ragpath.CursorColor = Color.Black
        SiticoneTextBox_ragpath.CursorHeight = 30
        SiticoneTextBox_ragpath.CursorOffset = 0
        SiticoneTextBox_ragpath.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid
        SiticoneTextBox_ragpath.CursorWidth = 1
        SiticoneTextBox_ragpath.DisabledBackColor = Color.WhiteSmoke
        SiticoneTextBox_ragpath.DisabledBorderColor = Color.LightGray
        SiticoneTextBox_ragpath.DisabledTextColor = Color.Gray
        SiticoneTextBox_ragpath.Enabled = False
        SiticoneTextBox_ragpath.EnableDropShadow = False
        SiticoneTextBox_ragpath.FillColor1 = Color.White
        SiticoneTextBox_ragpath.FillColor2 = Color.White
        SiticoneTextBox_ragpath.Font = New Font("Segoe UI", 9.5F)
        SiticoneTextBox_ragpath.ForeColor = Color.DimGray
        SiticoneTextBox_ragpath.HoverBorderColor1 = Color.Gray
        SiticoneTextBox_ragpath.HoverBorderColor2 = Color.Gray
        SiticoneTextBox_ragpath.IsEnabled = True
        SiticoneTextBox_ragpath.Location = New Point(94, 505)
        SiticoneTextBox_ragpath.Name = "SiticoneTextBox_ragpath"
        SiticoneTextBox_ragpath.PlaceholderColor = Color.Gray
        SiticoneTextBox_ragpath.PlaceholderText = "Select a source file"
        SiticoneTextBox_ragpath.ReadOnlyBorderColor1 = Color.LightGray
        SiticoneTextBox_ragpath.ReadOnlyBorderColor2 = Color.LightGray
        SiticoneTextBox_ragpath.ReadOnlyFillColor1 = Color.WhiteSmoke
        SiticoneTextBox_ragpath.ReadOnlyFillColor2 = Color.WhiteSmoke
        SiticoneTextBox_ragpath.ReadOnlyPlaceholderColor = Color.DarkGray
        SiticoneTextBox_ragpath.SelectionBackColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ragpath.ShadowAnimationDuration = 1
        SiticoneTextBox_ragpath.ShadowBlur = 10
        SiticoneTextBox_ragpath.ShadowColor = Color.FromArgb(CByte(15), CByte(0), CByte(0), CByte(0))
        SiticoneTextBox_ragpath.Size = New Size(1185, 30)
        SiticoneTextBox_ragpath.SolidBorderColor = Color.LightSlateGray
        SiticoneTextBox_ragpath.SolidBorderFocusColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ragpath.SolidBorderHoverColor = Color.Gray
        SiticoneTextBox_ragpath.SolidFillColor = Color.White
        SiticoneTextBox_ragpath.TabIndex = 48
        SiticoneTextBox_ragpath.TextPadding = New Padding(16, 0, 6, 0)
        SiticoneTextBox_ragpath.ValidationErrorMessage = "Invalid input."
        SiticoneTextBox_ragpath.ValidationFunction = Nothing
        ' 
        ' TabPage_decision
        ' 
        TabPage_decision.Controls.Add(SiticoneButton_load_decision)
        TabPage_decision.Controls.Add(SiticoneButton_save_decision)
        TabPage_decision.Controls.Add(SiticoneButton_link_decition_tool)
        TabPage_decision.Controls.Add(Scintilla_Decision_Json)
        TabPage_decision.Controls.Add(SiticoneLabel26)
        TabPage_decision.Controls.Add(SiticoneFlatPanel_decisiontools)
        TabPage_decision.Location = New Point(4, 54)
        TabPage_decision.Name = "TabPage_decision"
        TabPage_decision.Padding = New Padding(3)
        TabPage_decision.Size = New Size(1455, 644)
        SiticoneTabControl_tab.SetTabImage(TabPage_decision, My.Resources.Resource_svg.Decision_Tool)
        TabPage_decision.TabIndex = 11
        TabPage_decision.Text = "Decision Tool"
        TabPage_decision.UseVisualStyleBackColor = True
        ' 
        ' SiticoneButton_load_decision
        ' 
        SiticoneButton_load_decision.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_load_decision.AccessibleName = "Load Decision"
        SiticoneButton_load_decision.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        SiticoneButton_load_decision.AutoSizeBasedOnText = False
        SiticoneButton_load_decision.BackColor = Color.Transparent
        SiticoneButton_load_decision.BadgeBackColor = Color.Red
        SiticoneButton_load_decision.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_load_decision.BadgeValue = 0
        SiticoneButton_load_decision.BadgeValueForeColor = Color.White
        SiticoneButton_load_decision.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_load_decision.BorderWidth = 2
        SiticoneButton_load_decision.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_load_decision.ButtonImage = Nothing
        SiticoneButton_load_decision.ButtonTextLeftPadding = 0
        SiticoneButton_load_decision.CanBeep = True
        SiticoneButton_load_decision.CanGlow = False
        SiticoneButton_load_decision.CanShake = True
        SiticoneButton_load_decision.ContextMenuStripEx = Nothing
        SiticoneButton_load_decision.CornerRadiusBottomLeft = 8
        SiticoneButton_load_decision.CornerRadiusBottomRight = 8
        SiticoneButton_load_decision.CornerRadiusTopLeft = 8
        SiticoneButton_load_decision.CornerRadiusTopRight = 8
        SiticoneButton_load_decision.CustomCursor = Cursors.Default
        SiticoneButton_load_decision.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_load_decision.EnableLongPress = False
        SiticoneButton_load_decision.EnablePressAnimation = True
        SiticoneButton_load_decision.EnableRippleEffect = True
        SiticoneButton_load_decision.EnableShadow = False
        SiticoneButton_load_decision.EnableTextWrapping = False
        SiticoneButton_load_decision.Font = New Font("Segoe UI", 9F)
        SiticoneButton_load_decision.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_load_decision.GlowIntensity = 100
        SiticoneButton_load_decision.GlowRadius = 20F
        SiticoneButton_load_decision.GradientBackground = False
        SiticoneButton_load_decision.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_load_decision.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_load_decision.HintText = Nothing
        SiticoneButton_load_decision.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_load_decision.HoverFontStyle = FontStyle.Regular
        SiticoneButton_load_decision.HoverTextColor = Color.White
        SiticoneButton_load_decision.HoverTransitionDuration = 250
        SiticoneButton_load_decision.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_load_decision.ImagePadding = 5
        SiticoneButton_load_decision.ImageSize = New Size(16, 16)
        SiticoneButton_load_decision.IsRadial = False
        SiticoneButton_load_decision.IsReadOnly = False
        SiticoneButton_load_decision.IsToggleButton = False
        SiticoneButton_load_decision.IsToggled = False
        SiticoneButton_load_decision.Location = New Point(1231, 614)
        SiticoneButton_load_decision.LongPressDurationMS = 1000
        SiticoneButton_load_decision.Name = "SiticoneButton_load_decision"
        SiticoneButton_load_decision.NormalFontStyle = FontStyle.Regular
        SiticoneButton_load_decision.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_load_decision.ParticleCount = 15
        SiticoneButton_load_decision.PressAnimationScale = 0.97F
        SiticoneButton_load_decision.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_load_decision.PressedFontStyle = FontStyle.Regular
        SiticoneButton_load_decision.PressTransitionDuration = 150
        SiticoneButton_load_decision.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_load_decision.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_load_decision.RippleOpacity = 0.3F
        SiticoneButton_load_decision.RippleRadiusMultiplier = 0.6F
        SiticoneButton_load_decision.ShadowBlur = 5
        SiticoneButton_load_decision.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_load_decision.ShadowOffset = New Point(2, 2)
        SiticoneButton_load_decision.ShakeDuration = 500
        SiticoneButton_load_decision.ShakeIntensity = 5
        SiticoneButton_load_decision.Size = New Size(107, 24)
        SiticoneButton_load_decision.TabIndex = 75
        SiticoneButton_load_decision.Text = "Load Decision"
        SiticoneButton_load_decision.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_load_decision.TextColor = Color.White
        SiticoneButton_load_decision.TooltipText = Nothing
        SiticoneButton_load_decision.UseAdvancedRendering = True
        SiticoneButton_load_decision.UseParticles = False
        ' 
        ' SiticoneButton_save_decision
        ' 
        SiticoneButton_save_decision.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_save_decision.AccessibleName = "Save Decision"
        SiticoneButton_save_decision.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        SiticoneButton_save_decision.AutoSizeBasedOnText = False
        SiticoneButton_save_decision.BackColor = Color.Transparent
        SiticoneButton_save_decision.BadgeBackColor = Color.Red
        SiticoneButton_save_decision.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_save_decision.BadgeValue = 0
        SiticoneButton_save_decision.BadgeValueForeColor = Color.White
        SiticoneButton_save_decision.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_save_decision.BorderWidth = 2
        SiticoneButton_save_decision.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_save_decision.ButtonImage = Nothing
        SiticoneButton_save_decision.ButtonTextLeftPadding = 0
        SiticoneButton_save_decision.CanBeep = True
        SiticoneButton_save_decision.CanGlow = False
        SiticoneButton_save_decision.CanShake = True
        SiticoneButton_save_decision.ContextMenuStripEx = Nothing
        SiticoneButton_save_decision.CornerRadiusBottomLeft = 8
        SiticoneButton_save_decision.CornerRadiusBottomRight = 8
        SiticoneButton_save_decision.CornerRadiusTopLeft = 8
        SiticoneButton_save_decision.CornerRadiusTopRight = 8
        SiticoneButton_save_decision.CustomCursor = Cursors.Default
        SiticoneButton_save_decision.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_save_decision.EnableLongPress = False
        SiticoneButton_save_decision.EnablePressAnimation = True
        SiticoneButton_save_decision.EnableRippleEffect = True
        SiticoneButton_save_decision.EnableShadow = False
        SiticoneButton_save_decision.EnableTextWrapping = False
        SiticoneButton_save_decision.Font = New Font("Segoe UI", 9F)
        SiticoneButton_save_decision.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_save_decision.GlowIntensity = 100
        SiticoneButton_save_decision.GlowRadius = 20F
        SiticoneButton_save_decision.GradientBackground = False
        SiticoneButton_save_decision.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_save_decision.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_save_decision.HintText = Nothing
        SiticoneButton_save_decision.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_save_decision.HoverFontStyle = FontStyle.Regular
        SiticoneButton_save_decision.HoverTextColor = Color.White
        SiticoneButton_save_decision.HoverTransitionDuration = 250
        SiticoneButton_save_decision.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_save_decision.ImagePadding = 5
        SiticoneButton_save_decision.ImageSize = New Size(16, 16)
        SiticoneButton_save_decision.IsRadial = False
        SiticoneButton_save_decision.IsReadOnly = False
        SiticoneButton_save_decision.IsToggleButton = False
        SiticoneButton_save_decision.IsToggled = False
        SiticoneButton_save_decision.Location = New Point(1344, 614)
        SiticoneButton_save_decision.LongPressDurationMS = 1000
        SiticoneButton_save_decision.Name = "SiticoneButton_save_decision"
        SiticoneButton_save_decision.NormalFontStyle = FontStyle.Regular
        SiticoneButton_save_decision.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_save_decision.ParticleCount = 15
        SiticoneButton_save_decision.PressAnimationScale = 0.97F
        SiticoneButton_save_decision.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_save_decision.PressedFontStyle = FontStyle.Regular
        SiticoneButton_save_decision.PressTransitionDuration = 150
        SiticoneButton_save_decision.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_save_decision.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_save_decision.RippleOpacity = 0.3F
        SiticoneButton_save_decision.RippleRadiusMultiplier = 0.6F
        SiticoneButton_save_decision.ShadowBlur = 5
        SiticoneButton_save_decision.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_save_decision.ShadowOffset = New Point(2, 2)
        SiticoneButton_save_decision.ShakeDuration = 500
        SiticoneButton_save_decision.ShakeIntensity = 5
        SiticoneButton_save_decision.Size = New Size(107, 24)
        SiticoneButton_save_decision.TabIndex = 74
        SiticoneButton_save_decision.Text = "Save Decision"
        SiticoneButton_save_decision.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_save_decision.TextColor = Color.White
        SiticoneButton_save_decision.TooltipText = Nothing
        SiticoneButton_save_decision.UseAdvancedRendering = True
        SiticoneButton_save_decision.UseParticles = False
        ' 
        ' SiticoneButton_link_decition_tool
        ' 
        SiticoneButton_link_decition_tool.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_link_decition_tool.AccessibleName = ""
        SiticoneButton_link_decition_tool.AutoSizeBasedOnText = False
        SiticoneButton_link_decition_tool.BackColor = Color.Transparent
        SiticoneButton_link_decition_tool.BadgeBackColor = Color.Red
        SiticoneButton_link_decition_tool.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_link_decition_tool.BadgeValue = 0
        SiticoneButton_link_decition_tool.BadgeValueForeColor = Color.White
        SiticoneButton_link_decition_tool.BorderColor = Color.Gray
        SiticoneButton_link_decition_tool.BorderWidth = 2
        SiticoneButton_link_decition_tool.ButtonBackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneButton_link_decition_tool.ButtonImage = My.Resources.Resource_pic.help_16
        SiticoneButton_link_decition_tool.ButtonTextLeftPadding = 0
        SiticoneButton_link_decition_tool.CanBeep = True
        SiticoneButton_link_decition_tool.CanGlow = False
        SiticoneButton_link_decition_tool.CanShake = True
        SiticoneButton_link_decition_tool.ContextMenuStripEx = Nothing
        SiticoneButton_link_decition_tool.CornerRadiusBottomLeft = 8
        SiticoneButton_link_decition_tool.CornerRadiusBottomRight = 8
        SiticoneButton_link_decition_tool.CornerRadiusTopLeft = 8
        SiticoneButton_link_decition_tool.CornerRadiusTopRight = 8
        SiticoneButton_link_decition_tool.CustomCursor = Cursors.Default
        SiticoneButton_link_decition_tool.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_link_decition_tool.EnableLongPress = False
        SiticoneButton_link_decition_tool.EnablePressAnimation = True
        SiticoneButton_link_decition_tool.EnableRippleEffect = True
        SiticoneButton_link_decition_tool.EnableShadow = False
        SiticoneButton_link_decition_tool.EnableTextWrapping = False
        SiticoneButton_link_decition_tool.Font = New Font("Segoe UI", 9F)
        SiticoneButton_link_decition_tool.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_decition_tool.GlowIntensity = 100
        SiticoneButton_link_decition_tool.GlowRadius = 20F
        SiticoneButton_link_decition_tool.GradientBackground = False
        SiticoneButton_link_decition_tool.GradientColor = Color.Gray
        SiticoneButton_link_decition_tool.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_link_decition_tool.HintText = Nothing
        SiticoneButton_link_decition_tool.HoverBackColor = Color.Silver
        SiticoneButton_link_decition_tool.HoverFontStyle = FontStyle.Regular
        SiticoneButton_link_decition_tool.HoverTextColor = Color.White
        SiticoneButton_link_decition_tool.HoverTransitionDuration = 250
        SiticoneButton_link_decition_tool.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_decition_tool.ImagePadding = 5
        SiticoneButton_link_decition_tool.ImageSize = New Size(16, 16)
        SiticoneButton_link_decition_tool.IsRadial = False
        SiticoneButton_link_decition_tool.IsReadOnly = False
        SiticoneButton_link_decition_tool.IsToggleButton = False
        SiticoneButton_link_decition_tool.IsToggled = False
        SiticoneButton_link_decition_tool.Location = New Point(8, 6)
        SiticoneButton_link_decition_tool.LongPressDurationMS = 1000
        SiticoneButton_link_decition_tool.Name = "SiticoneButton_link_decition_tool"
        SiticoneButton_link_decition_tool.NormalFontStyle = FontStyle.Regular
        SiticoneButton_link_decition_tool.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_link_decition_tool.ParticleCount = 15
        SiticoneButton_link_decition_tool.PressAnimationScale = 0.97F
        SiticoneButton_link_decition_tool.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_link_decition_tool.PressedFontStyle = FontStyle.Regular
        SiticoneButton_link_decition_tool.PressTransitionDuration = 150
        SiticoneButton_link_decition_tool.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_link_decition_tool.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_decition_tool.RippleOpacity = 0.3F
        SiticoneButton_link_decition_tool.RippleRadiusMultiplier = 0.6F
        SiticoneButton_link_decition_tool.ShadowBlur = 5
        SiticoneButton_link_decition_tool.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_link_decition_tool.ShadowOffset = New Point(2, 2)
        SiticoneButton_link_decition_tool.ShakeDuration = 500
        SiticoneButton_link_decition_tool.ShakeIntensity = 5
        SiticoneButton_link_decition_tool.Size = New Size(30, 24)
        SiticoneButton_link_decition_tool.TabIndex = 73
        SiticoneButton_link_decition_tool.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_decition_tool.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_link_decition_tool, "Help")
        SiticoneButton_link_decition_tool.TooltipText = Nothing
        SiticoneButton_link_decition_tool.UseAdvancedRendering = True
        SiticoneButton_link_decition_tool.UseParticles = False
        ' 
        ' Scintilla_Decision_Json
        ' 
        Scintilla_Decision_Json.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Scintilla_Decision_Json.AutocompleteListSelectedBackColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        Scintilla_Decision_Json.Font = New Font("Consolas", 10F)
        Scintilla_Decision_Json.LexerName = "json"
        Scintilla_Decision_Json.Location = New Point(8, 33)
        Scintilla_Decision_Json.Name = "Scintilla_Decision_Json"
        Scintilla_Decision_Json.ScrollWidth = 497
        Scintilla_Decision_Json.Size = New Size(1439, 575)
        Scintilla_Decision_Json.TabIndex = 72
        ' 
        ' SiticoneLabel26
        ' 
        SiticoneLabel26.BackColor = Color.Transparent
        SiticoneLabel26.Font = New Font("Segoe UI", 10F)
        SiticoneLabel26.Location = New Point(44, 8)
        SiticoneLabel26.Name = "SiticoneLabel26"
        SiticoneLabel26.Size = New Size(211, 21)
        SiticoneLabel26.TabIndex = 71
        SiticoneLabel26.Text = "Decision Tool Questions JSON:"
        ' 
        ' SiticoneFlatPanel_decisiontools
        ' 
        SiticoneFlatPanel_decisiontools.BackColor = Color.Transparent
        SiticoneFlatPanel_decisiontools.Controls.Add(SiticoneLabel_decisiontools)
        SiticoneFlatPanel_decisiontools.Controls.Add(SiticoneToggleSwitch_decisiontools)
        SiticoneFlatPanel_decisiontools.Location = New Point(261, 6)
        SiticoneFlatPanel_decisiontools.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel_decisiontools.Name = "SiticoneFlatPanel_decisiontools"
        SiticoneFlatPanel_decisiontools.Size = New Size(173, 25)
        SiticoneFlatPanel_decisiontools.TabIndex = 70
        ' 
        ' SiticoneLabel_decisiontools
        ' 
        SiticoneLabel_decisiontools.BackColor = Color.Transparent
        SiticoneLabel_decisiontools.Dock = DockStyle.Right
        SiticoneLabel_decisiontools.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_decisiontools.Location = New Point(54, 0)
        SiticoneLabel_decisiontools.Name = "SiticoneLabel_decisiontools"
        SiticoneLabel_decisiontools.Size = New Size(119, 25)
        SiticoneLabel_decisiontools.TabIndex = 55
        SiticoneLabel_decisiontools.Text = "Use Decision Tool"
        SiticoneLabel_decisiontools.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' SiticoneToggleSwitch_decisiontools
        ' 
        SiticoneToggleSwitch_decisiontools.AccessibleDescription = "A customizable toggle switch that can be turned on or off."
        SiticoneToggleSwitch_decisiontools.AccessibleName = "Siticone Toggle Switch"
        SiticoneToggleSwitch_decisiontools.AccessibleRole = AccessibleRole.CheckButton
        SiticoneToggleSwitch_decisiontools.CanBeep = True
        SiticoneToggleSwitch_decisiontools.CanShake = True
        SiticoneToggleSwitch_decisiontools.DisabledColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneToggleSwitch_decisiontools.DisallowToggling = False
        SiticoneToggleSwitch_decisiontools.Dock = DockStyle.Left
        SiticoneToggleSwitch_decisiontools.EnableGlowEffect = True
        SiticoneToggleSwitch_decisiontools.ExtraThumbSize = 2
        SiticoneToggleSwitch_decisiontools.IsOn = False
        SiticoneToggleSwitch_decisiontools.IsReadOnly = False
        SiticoneToggleSwitch_decisiontools.IsRequired = False
        SiticoneToggleSwitch_decisiontools.LabelColor = Color.Black
        SiticoneToggleSwitch_decisiontools.LabelFont = New Font("Segoe UI", 9F)
        SiticoneToggleSwitch_decisiontools.Location = New Point(0, 0)
        SiticoneToggleSwitch_decisiontools.Logger = Nothing
        SiticoneToggleSwitch_decisiontools.Name = "SiticoneToggleSwitch_decisiontools"
        SiticoneToggleSwitch_decisiontools.OffBackColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_decisiontools.OffBackColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_decisiontools.OffBorderColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_decisiontools.OffBorderColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_decisiontools.OffIcon = Nothing
        SiticoneToggleSwitch_decisiontools.OffThumbColor1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_decisiontools.OffThumbColor2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_decisiontools.OnBackColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_decisiontools.OnBackColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_decisiontools.OnBorderColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_decisiontools.OnBorderColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_decisiontools.OnIcon = Nothing
        SiticoneToggleSwitch_decisiontools.OnThumbColor1 = Color.White
        SiticoneToggleSwitch_decisiontools.OnThumbColor2 = Color.White
        SiticoneToggleSwitch_decisiontools.PreventToggleOff = False
        SiticoneToggleSwitch_decisiontools.RippleColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneToggleSwitch_decisiontools.RippleExpansionRate = 2F
        SiticoneToggleSwitch_decisiontools.RippleOpacityDecay = 0.02F
        SiticoneToggleSwitch_decisiontools.Size = New Size(50, 25)
        SiticoneToggleSwitch_decisiontools.TabIndex = 54
        SiticoneToggleSwitch_decisiontools.ToggleOffSoundPath = ""
        SiticoneToggleSwitch_decisiontools.ToggleOnSoundPath = ""
        SiticoneToggleSwitch_decisiontools.ToolTipText = ""
        SiticoneToggleSwitch_decisiontools.TrackDeviceTheme = True
        ' 
        ' TabPage_requestjson
        ' 
        TabPage_requestjson.BackColor = Color.White
        TabPage_requestjson.Controls.Add(Scintilla_Request_JSON)
        TabPage_requestjson.Location = New Point(4, 54)
        TabPage_requestjson.Name = "TabPage_requestjson"
        TabPage_requestjson.Padding = New Padding(3)
        TabPage_requestjson.Size = New Size(1455, 644)
        SiticoneTabControl_tab.SetTabImage(TabPage_requestjson, My.Resources.Resource_svg.Request_JSON)
        TabPage_requestjson.TabIndex = 1
        TabPage_requestjson.Text = "Request JSON"
        ' 
        ' Scintilla_Request_JSON
        ' 
        Scintilla_Request_JSON.AutocompleteListSelectedBackColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        Scintilla_Request_JSON.Dock = DockStyle.Fill
        Scintilla_Request_JSON.Font = New Font("Consolas", 10F)
        Scintilla_Request_JSON.LexerName = "json"
        Scintilla_Request_JSON.Location = New Point(3, 3)
        Scintilla_Request_JSON.Name = "Scintilla_Request_JSON"
        Scintilla_Request_JSON.ScrollWidth = 70
        Scintilla_Request_JSON.Size = New Size(1449, 638)
        Scintilla_Request_JSON.TabIndex = 69
        ' 
        ' TabPage_responsejson
        ' 
        TabPage_responsejson.BackColor = Color.White
        TabPage_responsejson.Controls.Add(Scintilla_Response_JSON)
        TabPage_responsejson.Location = New Point(4, 54)
        TabPage_responsejson.Name = "TabPage_responsejson"
        TabPage_responsejson.Padding = New Padding(3)
        TabPage_responsejson.Size = New Size(1455, 644)
        SiticoneTabControl_tab.SetTabImage(TabPage_responsejson, My.Resources.Resource_svg.Response_JSON)
        TabPage_responsejson.TabIndex = 2
        TabPage_responsejson.Text = "Response JSON"
        ' 
        ' Scintilla_Response_JSON
        ' 
        Scintilla_Response_JSON.AutocompleteListSelectedBackColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        Scintilla_Response_JSON.Dock = DockStyle.Fill
        Scintilla_Response_JSON.Font = New Font("Consolas", 10F)
        Scintilla_Response_JSON.LexerName = "json"
        Scintilla_Response_JSON.Location = New Point(3, 3)
        Scintilla_Response_JSON.Name = "Scintilla_Response_JSON"
        Scintilla_Response_JSON.ScrollWidth = 70
        Scintilla_Response_JSON.Size = New Size(1449, 638)
        Scintilla_Response_JSON.TabIndex = 70
        ' 
        ' TabPage_responsemd
        ' 
        TabPage_responsemd.BackColor = Color.White
        TabPage_responsemd.Controls.Add(Scintilla_response)
        TabPage_responsemd.Location = New Point(4, 54)
        TabPage_responsemd.Name = "TabPage_responsemd"
        TabPage_responsemd.Padding = New Padding(3)
        TabPage_responsemd.Size = New Size(1455, 644)
        SiticoneTabControl_tab.SetTabImage(TabPage_responsemd, My.Resources.Resource_svg.Response_MD)
        TabPage_responsemd.TabIndex = 3
        TabPage_responsemd.Text = "Response MD"
        ' 
        ' Scintilla_response
        ' 
        Scintilla_response.AutocompleteListSelectedBackColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        Scintilla_response.Dock = DockStyle.Fill
        Scintilla_response.Font = New Font("Consolas", 10F)
        Scintilla_response.LexerName = "markdown"
        Scintilla_response.Location = New Point(3, 3)
        Scintilla_response.Name = "Scintilla_response"
        Scintilla_response.ScrollWidth = 70
        Scintilla_response.Size = New Size(1449, 638)
        Scintilla_response.TabIndex = 71
        ' 
        ' TabPage_responsehtml
        ' 
        TabPage_responsehtml.BackColor = Color.White
        TabPage_responsehtml.Controls.Add(WebView21)
        TabPage_responsehtml.Location = New Point(4, 54)
        TabPage_responsehtml.Name = "TabPage_responsehtml"
        TabPage_responsehtml.Padding = New Padding(3)
        TabPage_responsehtml.Size = New Size(1455, 644)
        SiticoneTabControl_tab.SetTabImage(TabPage_responsehtml, My.Resources.Resource_svg.Response_HTML)
        TabPage_responsehtml.TabIndex = 4
        TabPage_responsehtml.Text = "Response HTML"
        ' 
        ' TabPage_codeparameter
        ' 
        TabPage_codeparameter.BackColor = Color.WhiteSmoke
        TabPage_codeparameter.Controls.Add(SiticoneButton_link_execute_list)
        TabPage_codeparameter.Controls.Add(SiticoneButton_load_execute)
        TabPage_codeparameter.Controls.Add(SiticoneButton_save_execute)
        TabPage_codeparameter.Controls.Add(dvg_execute)
        TabPage_codeparameter.Controls.Add(SiticoneLabel2)
        TabPage_codeparameter.Location = New Point(4, 54)
        TabPage_codeparameter.Name = "TabPage_codeparameter"
        TabPage_codeparameter.Padding = New Padding(3)
        TabPage_codeparameter.Size = New Size(1455, 644)
        SiticoneTabControl_tab.SetTabImage(TabPage_codeparameter, My.Resources.Resource_svg.Code_Parameter)
        TabPage_codeparameter.TabIndex = 7
        TabPage_codeparameter.Text = "Code Parameter"
        ' 
        ' SiticoneButton_link_execute_list
        ' 
        SiticoneButton_link_execute_list.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_link_execute_list.AccessibleName = ""
        SiticoneButton_link_execute_list.AutoSizeBasedOnText = False
        SiticoneButton_link_execute_list.BackColor = Color.Transparent
        SiticoneButton_link_execute_list.BadgeBackColor = Color.Red
        SiticoneButton_link_execute_list.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_link_execute_list.BadgeValue = 0
        SiticoneButton_link_execute_list.BadgeValueForeColor = Color.White
        SiticoneButton_link_execute_list.BorderColor = Color.Gray
        SiticoneButton_link_execute_list.BorderWidth = 2
        SiticoneButton_link_execute_list.ButtonBackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneButton_link_execute_list.ButtonImage = My.Resources.Resource_pic.help_16
        SiticoneButton_link_execute_list.ButtonTextLeftPadding = 0
        SiticoneButton_link_execute_list.CanBeep = True
        SiticoneButton_link_execute_list.CanGlow = False
        SiticoneButton_link_execute_list.CanShake = True
        SiticoneButton_link_execute_list.ContextMenuStripEx = Nothing
        SiticoneButton_link_execute_list.CornerRadiusBottomLeft = 8
        SiticoneButton_link_execute_list.CornerRadiusBottomRight = 8
        SiticoneButton_link_execute_list.CornerRadiusTopLeft = 8
        SiticoneButton_link_execute_list.CornerRadiusTopRight = 8
        SiticoneButton_link_execute_list.CustomCursor = Cursors.Default
        SiticoneButton_link_execute_list.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_link_execute_list.EnableLongPress = False
        SiticoneButton_link_execute_list.EnablePressAnimation = True
        SiticoneButton_link_execute_list.EnableRippleEffect = True
        SiticoneButton_link_execute_list.EnableShadow = False
        SiticoneButton_link_execute_list.EnableTextWrapping = False
        SiticoneButton_link_execute_list.Font = New Font("Segoe UI", 9F)
        SiticoneButton_link_execute_list.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_execute_list.GlowIntensity = 100
        SiticoneButton_link_execute_list.GlowRadius = 20F
        SiticoneButton_link_execute_list.GradientBackground = False
        SiticoneButton_link_execute_list.GradientColor = Color.Gray
        SiticoneButton_link_execute_list.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_link_execute_list.HintText = Nothing
        SiticoneButton_link_execute_list.HoverBackColor = Color.Silver
        SiticoneButton_link_execute_list.HoverFontStyle = FontStyle.Regular
        SiticoneButton_link_execute_list.HoverTextColor = Color.White
        SiticoneButton_link_execute_list.HoverTransitionDuration = 250
        SiticoneButton_link_execute_list.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_execute_list.ImagePadding = 5
        SiticoneButton_link_execute_list.ImageSize = New Size(16, 16)
        SiticoneButton_link_execute_list.IsRadial = False
        SiticoneButton_link_execute_list.IsReadOnly = False
        SiticoneButton_link_execute_list.IsToggleButton = False
        SiticoneButton_link_execute_list.IsToggled = False
        SiticoneButton_link_execute_list.Location = New Point(8, 6)
        SiticoneButton_link_execute_list.LongPressDurationMS = 1000
        SiticoneButton_link_execute_list.Name = "SiticoneButton_link_execute_list"
        SiticoneButton_link_execute_list.NormalFontStyle = FontStyle.Regular
        SiticoneButton_link_execute_list.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_link_execute_list.ParticleCount = 15
        SiticoneButton_link_execute_list.PressAnimationScale = 0.97F
        SiticoneButton_link_execute_list.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_link_execute_list.PressedFontStyle = FontStyle.Regular
        SiticoneButton_link_execute_list.PressTransitionDuration = 150
        SiticoneButton_link_execute_list.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_link_execute_list.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_link_execute_list.RippleOpacity = 0.3F
        SiticoneButton_link_execute_list.RippleRadiusMultiplier = 0.6F
        SiticoneButton_link_execute_list.ShadowBlur = 5
        SiticoneButton_link_execute_list.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_link_execute_list.ShadowOffset = New Point(2, 2)
        SiticoneButton_link_execute_list.ShakeDuration = 500
        SiticoneButton_link_execute_list.ShakeIntensity = 5
        SiticoneButton_link_execute_list.Size = New Size(30, 24)
        SiticoneButton_link_execute_list.TabIndex = 68
        SiticoneButton_link_execute_list.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_link_execute_list.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_link_execute_list, "Help")
        SiticoneButton_link_execute_list.TooltipText = Nothing
        SiticoneButton_link_execute_list.UseAdvancedRendering = True
        SiticoneButton_link_execute_list.UseParticles = False
        ' 
        ' SiticoneButton_load_execute
        ' 
        SiticoneButton_load_execute.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_load_execute.AccessibleName = "Load Parameter"
        SiticoneButton_load_execute.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        SiticoneButton_load_execute.AutoSizeBasedOnText = False
        SiticoneButton_load_execute.BackColor = Color.Transparent
        SiticoneButton_load_execute.BadgeBackColor = Color.Red
        SiticoneButton_load_execute.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_load_execute.BadgeValue = 0
        SiticoneButton_load_execute.BadgeValueForeColor = Color.White
        SiticoneButton_load_execute.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_load_execute.BorderWidth = 2
        SiticoneButton_load_execute.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_load_execute.ButtonImage = Nothing
        SiticoneButton_load_execute.ButtonTextLeftPadding = 0
        SiticoneButton_load_execute.CanBeep = True
        SiticoneButton_load_execute.CanGlow = False
        SiticoneButton_load_execute.CanShake = True
        SiticoneButton_load_execute.ContextMenuStripEx = Nothing
        SiticoneButton_load_execute.CornerRadiusBottomLeft = 8
        SiticoneButton_load_execute.CornerRadiusBottomRight = 8
        SiticoneButton_load_execute.CornerRadiusTopLeft = 8
        SiticoneButton_load_execute.CornerRadiusTopRight = 8
        SiticoneButton_load_execute.CustomCursor = Cursors.Default
        SiticoneButton_load_execute.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_load_execute.EnableLongPress = False
        SiticoneButton_load_execute.EnablePressAnimation = True
        SiticoneButton_load_execute.EnableRippleEffect = True
        SiticoneButton_load_execute.EnableShadow = False
        SiticoneButton_load_execute.EnableTextWrapping = False
        SiticoneButton_load_execute.Font = New Font("Segoe UI", 9F)
        SiticoneButton_load_execute.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_load_execute.GlowIntensity = 100
        SiticoneButton_load_execute.GlowRadius = 20F
        SiticoneButton_load_execute.GradientBackground = False
        SiticoneButton_load_execute.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_load_execute.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_load_execute.HintText = Nothing
        SiticoneButton_load_execute.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_load_execute.HoverFontStyle = FontStyle.Regular
        SiticoneButton_load_execute.HoverTextColor = Color.White
        SiticoneButton_load_execute.HoverTransitionDuration = 250
        SiticoneButton_load_execute.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_load_execute.ImagePadding = 5
        SiticoneButton_load_execute.ImageSize = New Size(16, 16)
        SiticoneButton_load_execute.IsRadial = False
        SiticoneButton_load_execute.IsReadOnly = False
        SiticoneButton_load_execute.IsToggleButton = False
        SiticoneButton_load_execute.IsToggled = False
        SiticoneButton_load_execute.Location = New Point(1231, 614)
        SiticoneButton_load_execute.LongPressDurationMS = 1000
        SiticoneButton_load_execute.Name = "SiticoneButton_load_execute"
        SiticoneButton_load_execute.NormalFontStyle = FontStyle.Regular
        SiticoneButton_load_execute.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_load_execute.ParticleCount = 15
        SiticoneButton_load_execute.PressAnimationScale = 0.97F
        SiticoneButton_load_execute.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_load_execute.PressedFontStyle = FontStyle.Regular
        SiticoneButton_load_execute.PressTransitionDuration = 150
        SiticoneButton_load_execute.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_load_execute.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_load_execute.RippleOpacity = 0.3F
        SiticoneButton_load_execute.RippleRadiusMultiplier = 0.6F
        SiticoneButton_load_execute.ShadowBlur = 5
        SiticoneButton_load_execute.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_load_execute.ShadowOffset = New Point(2, 2)
        SiticoneButton_load_execute.ShakeDuration = 500
        SiticoneButton_load_execute.ShakeIntensity = 5
        SiticoneButton_load_execute.Size = New Size(107, 24)
        SiticoneButton_load_execute.TabIndex = 37
        SiticoneButton_load_execute.Text = "Load Parameter"
        SiticoneButton_load_execute.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_load_execute.TextColor = Color.White
        SiticoneButton_load_execute.TooltipText = Nothing
        SiticoneButton_load_execute.UseAdvancedRendering = True
        SiticoneButton_load_execute.UseParticles = False
        ' 
        ' SiticoneButton_save_execute
        ' 
        SiticoneButton_save_execute.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_save_execute.AccessibleName = "Save Parameter"
        SiticoneButton_save_execute.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        SiticoneButton_save_execute.AutoSizeBasedOnText = False
        SiticoneButton_save_execute.BackColor = Color.Transparent
        SiticoneButton_save_execute.BadgeBackColor = Color.Red
        SiticoneButton_save_execute.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_save_execute.BadgeValue = 0
        SiticoneButton_save_execute.BadgeValueForeColor = Color.White
        SiticoneButton_save_execute.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_save_execute.BorderWidth = 2
        SiticoneButton_save_execute.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_save_execute.ButtonImage = Nothing
        SiticoneButton_save_execute.ButtonTextLeftPadding = 0
        SiticoneButton_save_execute.CanBeep = True
        SiticoneButton_save_execute.CanGlow = False
        SiticoneButton_save_execute.CanShake = True
        SiticoneButton_save_execute.ContextMenuStripEx = Nothing
        SiticoneButton_save_execute.CornerRadiusBottomLeft = 8
        SiticoneButton_save_execute.CornerRadiusBottomRight = 8
        SiticoneButton_save_execute.CornerRadiusTopLeft = 8
        SiticoneButton_save_execute.CornerRadiusTopRight = 8
        SiticoneButton_save_execute.CustomCursor = Cursors.Default
        SiticoneButton_save_execute.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_save_execute.EnableLongPress = False
        SiticoneButton_save_execute.EnablePressAnimation = True
        SiticoneButton_save_execute.EnableRippleEffect = True
        SiticoneButton_save_execute.EnableShadow = False
        SiticoneButton_save_execute.EnableTextWrapping = False
        SiticoneButton_save_execute.Font = New Font("Segoe UI", 9F)
        SiticoneButton_save_execute.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_save_execute.GlowIntensity = 100
        SiticoneButton_save_execute.GlowRadius = 20F
        SiticoneButton_save_execute.GradientBackground = False
        SiticoneButton_save_execute.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_save_execute.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_save_execute.HintText = Nothing
        SiticoneButton_save_execute.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_save_execute.HoverFontStyle = FontStyle.Regular
        SiticoneButton_save_execute.HoverTextColor = Color.White
        SiticoneButton_save_execute.HoverTransitionDuration = 250
        SiticoneButton_save_execute.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_save_execute.ImagePadding = 5
        SiticoneButton_save_execute.ImageSize = New Size(16, 16)
        SiticoneButton_save_execute.IsRadial = False
        SiticoneButton_save_execute.IsReadOnly = False
        SiticoneButton_save_execute.IsToggleButton = False
        SiticoneButton_save_execute.IsToggled = False
        SiticoneButton_save_execute.Location = New Point(1344, 614)
        SiticoneButton_save_execute.LongPressDurationMS = 1000
        SiticoneButton_save_execute.Name = "SiticoneButton_save_execute"
        SiticoneButton_save_execute.NormalFontStyle = FontStyle.Regular
        SiticoneButton_save_execute.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_save_execute.ParticleCount = 15
        SiticoneButton_save_execute.PressAnimationScale = 0.97F
        SiticoneButton_save_execute.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_save_execute.PressedFontStyle = FontStyle.Regular
        SiticoneButton_save_execute.PressTransitionDuration = 150
        SiticoneButton_save_execute.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_save_execute.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_save_execute.RippleOpacity = 0.3F
        SiticoneButton_save_execute.RippleRadiusMultiplier = 0.6F
        SiticoneButton_save_execute.ShadowBlur = 5
        SiticoneButton_save_execute.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_save_execute.ShadowOffset = New Point(2, 2)
        SiticoneButton_save_execute.ShakeDuration = 500
        SiticoneButton_save_execute.ShakeIntensity = 5
        SiticoneButton_save_execute.Size = New Size(107, 24)
        SiticoneButton_save_execute.TabIndex = 36
        SiticoneButton_save_execute.Text = "Save Parameter"
        SiticoneButton_save_execute.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_save_execute.TextColor = Color.White
        SiticoneButton_save_execute.TooltipText = Nothing
        SiticoneButton_save_execute.UseAdvancedRendering = True
        SiticoneButton_save_execute.UseParticles = False
        ' 
        ' dvg_execute
        ' 
        dvg_execute.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dvg_execute.BackgroundColor = Color.White
        dvg_execute.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dvg_execute.Location = New Point(8, 31)
        dvg_execute.Name = "dvg_execute"
        dvg_execute.Size = New Size(1439, 577)
        dvg_execute.TabIndex = 33
        ' 
        ' SiticoneLabel2
        ' 
        SiticoneLabel2.BackColor = Color.Transparent
        SiticoneLabel2.Font = New Font("Segoe UI", 10F)
        SiticoneLabel2.Location = New Point(44, 9)
        SiticoneLabel2.Name = "SiticoneLabel2"
        SiticoneLabel2.Size = New Size(171, 21)
        SiticoneLabel2.TabIndex = 31
        SiticoneLabel2.Text = "Execute List:"
        ' 
        ' TabPage_codeblock
        ' 
        TabPage_codeblock.BackColor = Color.WhiteSmoke
        TabPage_codeblock.Controls.Add(SiticoneFlatPanel_UseShellExecute)
        TabPage_codeblock.Controls.Add(SiticoneButton_execute_run)
        TabPage_codeblock.Controls.Add(SiticoneButton_code_save)
        TabPage_codeblock.Controls.Add(SiticoneLabel_runpath)
        TabPage_codeblock.Controls.Add(SiticoneSplitContainer_runcont)
        TabPage_codeblock.Controls.Add(SiticoneButton_code_run)
        TabPage_codeblock.Controls.Add(SiticoneDropdown_language)
        TabPage_codeblock.Location = New Point(4, 54)
        TabPage_codeblock.Name = "TabPage_codeblock"
        TabPage_codeblock.Size = New Size(1455, 644)
        SiticoneTabControl_tab.SetTabImage(TabPage_codeblock, My.Resources.Resource_svg.Code_Block)
        TabPage_codeblock.TabIndex = 6
        TabPage_codeblock.Text = "Code Block"
        ' 
        ' SiticoneFlatPanel_UseShellExecute
        ' 
        SiticoneFlatPanel_UseShellExecute.BackColor = Color.Transparent
        SiticoneFlatPanel_UseShellExecute.Controls.Add(SiticoneLabel_UseShellExecute)
        SiticoneFlatPanel_UseShellExecute.Controls.Add(SiticoneToggleSwitch_UseShellExecute)
        SiticoneFlatPanel_UseShellExecute.Location = New Point(412, 5)
        SiticoneFlatPanel_UseShellExecute.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel_UseShellExecute.Name = "SiticoneFlatPanel_UseShellExecute"
        SiticoneFlatPanel_UseShellExecute.Size = New Size(179, 25)
        SiticoneFlatPanel_UseShellExecute.TabIndex = 70
        ' 
        ' SiticoneLabel_UseShellExecute
        ' 
        SiticoneLabel_UseShellExecute.BackColor = Color.Transparent
        SiticoneLabel_UseShellExecute.Dock = DockStyle.Right
        SiticoneLabel_UseShellExecute.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_UseShellExecute.Location = New Point(60, 0)
        SiticoneLabel_UseShellExecute.Name = "SiticoneLabel_UseShellExecute"
        SiticoneLabel_UseShellExecute.Size = New Size(119, 25)
        SiticoneLabel_UseShellExecute.TabIndex = 55
        SiticoneLabel_UseShellExecute.Text = "Use Shell Execute"
        SiticoneLabel_UseShellExecute.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' SiticoneToggleSwitch_UseShellExecute
        ' 
        SiticoneToggleSwitch_UseShellExecute.AccessibleDescription = "A customizable toggle switch that can be turned on or off."
        SiticoneToggleSwitch_UseShellExecute.AccessibleName = "Siticone Toggle Switch"
        SiticoneToggleSwitch_UseShellExecute.AccessibleRole = AccessibleRole.CheckButton
        SiticoneToggleSwitch_UseShellExecute.CanBeep = True
        SiticoneToggleSwitch_UseShellExecute.CanShake = True
        SiticoneToggleSwitch_UseShellExecute.DisabledColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneToggleSwitch_UseShellExecute.DisallowToggling = False
        SiticoneToggleSwitch_UseShellExecute.Dock = DockStyle.Left
        SiticoneToggleSwitch_UseShellExecute.EnableGlowEffect = True
        SiticoneToggleSwitch_UseShellExecute.ExtraThumbSize = 2
        SiticoneToggleSwitch_UseShellExecute.IsOn = False
        SiticoneToggleSwitch_UseShellExecute.IsReadOnly = False
        SiticoneToggleSwitch_UseShellExecute.IsRequired = False
        SiticoneToggleSwitch_UseShellExecute.LabelColor = Color.Black
        SiticoneToggleSwitch_UseShellExecute.LabelFont = New Font("Segoe UI", 9F)
        SiticoneToggleSwitch_UseShellExecute.Location = New Point(0, 0)
        SiticoneToggleSwitch_UseShellExecute.Logger = Nothing
        SiticoneToggleSwitch_UseShellExecute.Name = "SiticoneToggleSwitch_UseShellExecute"
        SiticoneToggleSwitch_UseShellExecute.OffBackColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_UseShellExecute.OffBackColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_UseShellExecute.OffBorderColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_UseShellExecute.OffBorderColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_UseShellExecute.OffIcon = Nothing
        SiticoneToggleSwitch_UseShellExecute.OffThumbColor1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_UseShellExecute.OffThumbColor2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_UseShellExecute.OnBackColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_UseShellExecute.OnBackColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_UseShellExecute.OnBorderColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_UseShellExecute.OnBorderColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_UseShellExecute.OnIcon = Nothing
        SiticoneToggleSwitch_UseShellExecute.OnThumbColor1 = Color.White
        SiticoneToggleSwitch_UseShellExecute.OnThumbColor2 = Color.White
        SiticoneToggleSwitch_UseShellExecute.PreventToggleOff = False
        SiticoneToggleSwitch_UseShellExecute.RippleColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneToggleSwitch_UseShellExecute.RippleExpansionRate = 2F
        SiticoneToggleSwitch_UseShellExecute.RippleOpacityDecay = 0.02F
        SiticoneToggleSwitch_UseShellExecute.Size = New Size(50, 25)
        SiticoneToggleSwitch_UseShellExecute.TabIndex = 54
        SiticoneToggleSwitch_UseShellExecute.ToggleOffSoundPath = ""
        SiticoneToggleSwitch_UseShellExecute.ToggleOnSoundPath = ""
        SiticoneToggleSwitch_UseShellExecute.ToolTipText = ""
        SiticoneToggleSwitch_UseShellExecute.TrackDeviceTheme = True
        ' 
        ' SiticoneButton_execute_run
        ' 
        SiticoneButton_execute_run.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_execute_run.AccessibleName = ""
        SiticoneButton_execute_run.AutoSizeBasedOnText = False
        SiticoneButton_execute_run.BackColor = Color.Transparent
        SiticoneButton_execute_run.BadgeBackColor = Color.Red
        SiticoneButton_execute_run.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_execute_run.BadgeValue = 0
        SiticoneButton_execute_run.BadgeValueForeColor = Color.White
        SiticoneButton_execute_run.BorderColor = Color.Gray
        SiticoneButton_execute_run.BorderWidth = 2
        SiticoneButton_execute_run.ButtonBackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneButton_execute_run.ButtonImage = My.Resources.Resource_pic.help_16
        SiticoneButton_execute_run.ButtonTextLeftPadding = 0
        SiticoneButton_execute_run.CanBeep = True
        SiticoneButton_execute_run.CanGlow = False
        SiticoneButton_execute_run.CanShake = True
        SiticoneButton_execute_run.ContextMenuStripEx = Nothing
        SiticoneButton_execute_run.CornerRadiusBottomLeft = 8
        SiticoneButton_execute_run.CornerRadiusBottomRight = 8
        SiticoneButton_execute_run.CornerRadiusTopLeft = 8
        SiticoneButton_execute_run.CornerRadiusTopRight = 8
        SiticoneButton_execute_run.CustomCursor = Cursors.Default
        SiticoneButton_execute_run.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_execute_run.EnableLongPress = False
        SiticoneButton_execute_run.EnablePressAnimation = True
        SiticoneButton_execute_run.EnableRippleEffect = True
        SiticoneButton_execute_run.EnableShadow = False
        SiticoneButton_execute_run.EnableTextWrapping = False
        SiticoneButton_execute_run.Font = New Font("Segoe UI", 9F)
        SiticoneButton_execute_run.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_execute_run.GlowIntensity = 100
        SiticoneButton_execute_run.GlowRadius = 20F
        SiticoneButton_execute_run.GradientBackground = False
        SiticoneButton_execute_run.GradientColor = Color.Gray
        SiticoneButton_execute_run.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_execute_run.HintText = Nothing
        SiticoneButton_execute_run.HoverBackColor = Color.Silver
        SiticoneButton_execute_run.HoverFontStyle = FontStyle.Regular
        SiticoneButton_execute_run.HoverTextColor = Color.White
        SiticoneButton_execute_run.HoverTransitionDuration = 250
        SiticoneButton_execute_run.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_execute_run.ImagePadding = 5
        SiticoneButton_execute_run.ImageSize = New Size(16, 16)
        SiticoneButton_execute_run.IsRadial = False
        SiticoneButton_execute_run.IsReadOnly = False
        SiticoneButton_execute_run.IsToggleButton = False
        SiticoneButton_execute_run.IsToggled = False
        SiticoneButton_execute_run.Location = New Point(8, 6)
        SiticoneButton_execute_run.LongPressDurationMS = 1000
        SiticoneButton_execute_run.Name = "SiticoneButton_execute_run"
        SiticoneButton_execute_run.NormalFontStyle = FontStyle.Regular
        SiticoneButton_execute_run.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_execute_run.ParticleCount = 15
        SiticoneButton_execute_run.PressAnimationScale = 0.97F
        SiticoneButton_execute_run.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_execute_run.PressedFontStyle = FontStyle.Regular
        SiticoneButton_execute_run.PressTransitionDuration = 150
        SiticoneButton_execute_run.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_execute_run.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_execute_run.RippleOpacity = 0.3F
        SiticoneButton_execute_run.RippleRadiusMultiplier = 0.6F
        SiticoneButton_execute_run.ShadowBlur = 5
        SiticoneButton_execute_run.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_execute_run.ShadowOffset = New Point(2, 2)
        SiticoneButton_execute_run.ShakeDuration = 500
        SiticoneButton_execute_run.ShakeIntensity = 5
        SiticoneButton_execute_run.Size = New Size(30, 24)
        SiticoneButton_execute_run.TabIndex = 69
        SiticoneButton_execute_run.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_execute_run.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_execute_run, "Help")
        SiticoneButton_execute_run.TooltipText = Nothing
        SiticoneButton_execute_run.UseAdvancedRendering = True
        SiticoneButton_execute_run.UseParticles = False
        ' 
        ' SiticoneButton_code_save
        ' 
        SiticoneButton_code_save.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_code_save.AccessibleName = "Save Code"
        SiticoneButton_code_save.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        SiticoneButton_code_save.AutoSizeBasedOnText = False
        SiticoneButton_code_save.BackColor = Color.Transparent
        SiticoneButton_code_save.BadgeBackColor = Color.Red
        SiticoneButton_code_save.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_code_save.BadgeValue = 0
        SiticoneButton_code_save.BadgeValueForeColor = Color.White
        SiticoneButton_code_save.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_code_save.BorderWidth = 2
        SiticoneButton_code_save.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_code_save.ButtonImage = Nothing
        SiticoneButton_code_save.ButtonTextLeftPadding = 0
        SiticoneButton_code_save.CanBeep = True
        SiticoneButton_code_save.CanGlow = False
        SiticoneButton_code_save.CanShake = True
        SiticoneButton_code_save.ContextMenuStripEx = Nothing
        SiticoneButton_code_save.CornerRadiusBottomLeft = 8
        SiticoneButton_code_save.CornerRadiusBottomRight = 8
        SiticoneButton_code_save.CornerRadiusTopLeft = 8
        SiticoneButton_code_save.CornerRadiusTopRight = 8
        SiticoneButton_code_save.CustomCursor = Cursors.Default
        SiticoneButton_code_save.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_code_save.Enabled = False
        SiticoneButton_code_save.EnableLongPress = False
        SiticoneButton_code_save.EnablePressAnimation = True
        SiticoneButton_code_save.EnableRippleEffect = True
        SiticoneButton_code_save.EnableShadow = False
        SiticoneButton_code_save.EnableTextWrapping = False
        SiticoneButton_code_save.Font = New Font("Segoe UI", 9F)
        SiticoneButton_code_save.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_code_save.GlowIntensity = 100
        SiticoneButton_code_save.GlowRadius = 20F
        SiticoneButton_code_save.GradientBackground = False
        SiticoneButton_code_save.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_code_save.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_code_save.HintText = Nothing
        SiticoneButton_code_save.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_code_save.HoverFontStyle = FontStyle.Regular
        SiticoneButton_code_save.HoverTextColor = Color.White
        SiticoneButton_code_save.HoverTransitionDuration = 250
        SiticoneButton_code_save.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_code_save.ImagePadding = 5
        SiticoneButton_code_save.ImageSize = New Size(16, 16)
        SiticoneButton_code_save.IsRadial = False
        SiticoneButton_code_save.IsReadOnly = False
        SiticoneButton_code_save.IsToggleButton = False
        SiticoneButton_code_save.IsToggled = False
        SiticoneButton_code_save.Location = New Point(1342, 6)
        SiticoneButton_code_save.LongPressDurationMS = 1000
        SiticoneButton_code_save.Name = "SiticoneButton_code_save"
        SiticoneButton_code_save.NormalFontStyle = FontStyle.Regular
        SiticoneButton_code_save.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_code_save.ParticleCount = 15
        SiticoneButton_code_save.PressAnimationScale = 0.97F
        SiticoneButton_code_save.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_code_save.PressedFontStyle = FontStyle.Regular
        SiticoneButton_code_save.PressTransitionDuration = 150
        SiticoneButton_code_save.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_code_save.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_code_save.RippleOpacity = 0.3F
        SiticoneButton_code_save.RippleRadiusMultiplier = 0.6F
        SiticoneButton_code_save.ShadowBlur = 5
        SiticoneButton_code_save.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_code_save.ShadowOffset = New Point(2, 2)
        SiticoneButton_code_save.ShakeDuration = 500
        SiticoneButton_code_save.ShakeIntensity = 5
        SiticoneButton_code_save.Size = New Size(107, 24)
        SiticoneButton_code_save.TabIndex = 32
        SiticoneButton_code_save.Text = "Save Code"
        SiticoneButton_code_save.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_code_save.TextColor = Color.White
        SiticoneButton_code_save.TooltipText = Nothing
        SiticoneButton_code_save.UseAdvancedRendering = True
        SiticoneButton_code_save.UseParticles = False
        ' 
        ' SiticoneLabel_runpath
        ' 
        SiticoneLabel_runpath.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        SiticoneLabel_runpath.BackColor = Color.Transparent
        SiticoneLabel_runpath.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_runpath.Location = New Point(596, 8)
        SiticoneLabel_runpath.Name = "SiticoneLabel_runpath"
        SiticoneLabel_runpath.Size = New Size(740, 23)
        SiticoneLabel_runpath.TabIndex = 31
        SiticoneLabel_runpath.Tag = ""
        SiticoneLabel_runpath.Text = "path:"
        ' 
        ' SiticoneSplitContainer_runcont
        ' 
        SiticoneSplitContainer_runcont.AccessibleDescription = "Allows resizing of two panels using a movable splitter"
        SiticoneSplitContainer_runcont.AccessibleName = "Split Container"
        SiticoneSplitContainer_runcont.AccessibleRole = AccessibleRole.Pane
        SiticoneSplitContainer_runcont.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        SiticoneSplitContainer_runcont.AnimationInterval = 15
        SiticoneSplitContainer_runcont.AnimationStep = 5
        SiticoneSplitContainer_runcont.AspectRatio = 1F
        SiticoneSplitContainer_runcont.AutoHideDelay = 2000
        SiticoneSplitContainer_runcont.BackColor = SystemColors.Control
        SiticoneSplitContainer_runcont.CollapseThreshold = 10
        SiticoneSplitContainer_runcont.DragUpdateInterval = 16
        SiticoneSplitContainer_runcont.EnableAnimatedSplitter = False
        SiticoneSplitContainer_runcont.EnableAutoHide = False
        SiticoneSplitContainer_runcont.EnableDynamicResizing = True
        SiticoneSplitContainer_runcont.EnableHotkeys = True
        SiticoneSplitContainer_runcont.EnableKeyboardNavigation = True
        SiticoneSplitContainer_runcont.EnablePanelCollapse = False
        SiticoneSplitContainer_runcont.EnablePanelReordering = False
        SiticoneSplitContainer_runcont.EnableSmoothDrag = False
        SiticoneSplitContainer_runcont.EnableSnapping = False
        SiticoneSplitContainer_runcont.EnableSplitterHighlight = True
        SiticoneSplitContainer_runcont.EnableSplitterLock = False
        SiticoneSplitContainer_runcont.EnableStateManagement = True
        SiticoneSplitContainer_runcont.FixedPanel = FixedPanel.Panel2
        SiticoneSplitContainer_runcont.IsSplitterLocked = False
        SiticoneSplitContainer_runcont.Location = New Point(5, 33)
        SiticoneSplitContainer_runcont.MaintainAspectRatio = False
        SiticoneSplitContainer_runcont.Name = "SiticoneSplitContainer_runcont"
        SiticoneSplitContainer_runcont.Orientation = Orientation.Horizontal
        ' 
        ' SiticoneSplitContainer_runcont.Panel1
        ' 
        SiticoneSplitContainer_runcont.Panel1.Controls.Add(Scintilla_code_block)
        SiticoneSplitContainer_runcont.Panel1Title = "Code:"
        ' 
        ' SiticoneSplitContainer_runcont.Panel2
        ' 
        SiticoneSplitContainer_runcont.Panel2.Controls.Add(SiticoneTextArea_run_output)
        SiticoneSplitContainer_runcont.Panel2Title = "Output:"
        SiticoneSplitContainer_runcont.ShowPanelHeaders = False
        SiticoneSplitContainer_runcont.Size = New Size(1447, 608)
        SiticoneSplitContainer_runcont.SnapDistance = 20
        SiticoneSplitContainer_runcont.SnapPositions = New Single() {0.25F, 0.5F, 0.75F}
        SiticoneSplitContainer_runcont.SplitterCursor = Cursors.HSplit
        SiticoneSplitContainer_runcont.SplitterDistance = 460
        SiticoneSplitContainer_runcont.SplitterHighlightColor = Color.DodgerBlue
        SiticoneSplitContainer_runcont.SplitterMoveable = True
        SiticoneSplitContainer_runcont.SplitterMoveLeftKey = Keys.Left
        SiticoneSplitContainer_runcont.SplitterMoveRightKey = Keys.Right
        SiticoneSplitContainer_runcont.SplitterPositionKey = "EnhancedSplitContainer_SplitterPosition"
        SiticoneSplitContainer_runcont.SplitterTexture = Nothing
        SiticoneSplitContainer_runcont.SwapPanelsHotkey = Keys.Control Or Keys.Alt Or Keys.S
        SiticoneSplitContainer_runcont.TabIndex = 29
        SiticoneSplitContainer_runcont.ToggleOrientationHotkey = Keys.Control Or Keys.Alt Or Keys.O
        ' 
        ' Scintilla_code_block
        ' 
        Scintilla_code_block._ScintillaManagedDragDrop = True
        Scintilla_code_block.AutocompleteListSelectedBackColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        Scintilla_code_block.Dock = DockStyle.Fill
        Scintilla_code_block.Font = New Font("Consolas", 10F)
        Scintilla_code_block.LexerName = "python"
        Scintilla_code_block.Location = New Point(0, 0)
        Scintilla_code_block.Name = "Scintilla_code_block"
        Scintilla_code_block.ScrollWidth = 70
        Scintilla_code_block.Size = New Size(1447, 460)
        Scintilla_code_block.TabIndex = 59
        ' 
        ' SiticoneTextArea_run_output
        ' 
        SiticoneTextArea_run_output.BorderStyle = BorderStyle.None
        SiticoneTextArea_run_output.Dock = DockStyle.Fill
        SiticoneTextArea_run_output.Font = New Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        SiticoneTextArea_run_output.Location = New Point(0, 0)
        SiticoneTextArea_run_output.Margin = New Padding(5)
        SiticoneTextArea_run_output.MinimumSize = New Size(100, 10)
        SiticoneTextArea_run_output.Multiline = True
        SiticoneTextArea_run_output.Name = "SiticoneTextArea_run_output"
        SiticoneTextArea_run_output.PlaceholderText = "Wait for Output..."
        SiticoneTextArea_run_output.ScrollBars = ScrollBars.Vertical
        SiticoneTextArea_run_output.Size = New Size(1447, 144)
        SiticoneTextArea_run_output.TabIndex = 2
        ' 
        ' SiticoneButton_code_run
        ' 
        SiticoneButton_code_run.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_code_run.AccessibleName = "Run"
        SiticoneButton_code_run.AutoSizeBasedOnText = False
        SiticoneButton_code_run.BackColor = Color.Transparent
        SiticoneButton_code_run.BadgeBackColor = Color.Red
        SiticoneButton_code_run.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_code_run.BadgeValue = 0
        SiticoneButton_code_run.BadgeValueForeColor = Color.White
        SiticoneButton_code_run.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_code_run.BorderWidth = 2
        SiticoneButton_code_run.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_code_run.ButtonImage = Nothing
        SiticoneButton_code_run.ButtonTextLeftPadding = 0
        SiticoneButton_code_run.CanBeep = True
        SiticoneButton_code_run.CanGlow = False
        SiticoneButton_code_run.CanShake = True
        SiticoneButton_code_run.ContextMenuStripEx = Nothing
        SiticoneButton_code_run.CornerRadiusBottomLeft = 8
        SiticoneButton_code_run.CornerRadiusBottomRight = 8
        SiticoneButton_code_run.CornerRadiusTopLeft = 8
        SiticoneButton_code_run.CornerRadiusTopRight = 8
        SiticoneButton_code_run.CustomCursor = Cursors.Default
        SiticoneButton_code_run.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_code_run.Enabled = False
        SiticoneButton_code_run.EnableLongPress = False
        SiticoneButton_code_run.EnablePressAnimation = True
        SiticoneButton_code_run.EnableRippleEffect = True
        SiticoneButton_code_run.EnableShadow = False
        SiticoneButton_code_run.EnableTextWrapping = False
        SiticoneButton_code_run.Font = New Font("Segoe UI", 9F)
        SiticoneButton_code_run.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_code_run.GlowIntensity = 100
        SiticoneButton_code_run.GlowRadius = 20F
        SiticoneButton_code_run.GradientBackground = False
        SiticoneButton_code_run.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_code_run.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_code_run.HintText = Nothing
        SiticoneButton_code_run.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_code_run.HoverFontStyle = FontStyle.Regular
        SiticoneButton_code_run.HoverTextColor = Color.White
        SiticoneButton_code_run.HoverTransitionDuration = 250
        SiticoneButton_code_run.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_code_run.ImagePadding = 5
        SiticoneButton_code_run.ImageSize = New Size(16, 16)
        SiticoneButton_code_run.IsRadial = False
        SiticoneButton_code_run.IsReadOnly = False
        SiticoneButton_code_run.IsToggleButton = False
        SiticoneButton_code_run.IsToggled = False
        SiticoneButton_code_run.Location = New Point(299, 6)
        SiticoneButton_code_run.LongPressDurationMS = 1000
        SiticoneButton_code_run.Name = "SiticoneButton_code_run"
        SiticoneButton_code_run.NormalFontStyle = FontStyle.Regular
        SiticoneButton_code_run.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_code_run.ParticleCount = 15
        SiticoneButton_code_run.PressAnimationScale = 0.97F
        SiticoneButton_code_run.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_code_run.PressedFontStyle = FontStyle.Regular
        SiticoneButton_code_run.PressTransitionDuration = 150
        SiticoneButton_code_run.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_code_run.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_code_run.RippleOpacity = 0.3F
        SiticoneButton_code_run.RippleRadiusMultiplier = 0.6F
        SiticoneButton_code_run.ShadowBlur = 5
        SiticoneButton_code_run.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_code_run.ShadowOffset = New Point(2, 2)
        SiticoneButton_code_run.ShakeDuration = 500
        SiticoneButton_code_run.ShakeIntensity = 5
        SiticoneButton_code_run.Size = New Size(107, 24)
        SiticoneButton_code_run.TabIndex = 28
        SiticoneButton_code_run.Text = "Run"
        SiticoneButton_code_run.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_code_run.TextColor = Color.White
        SiticoneButton_code_run.TooltipText = Nothing
        SiticoneButton_code_run.UseAdvancedRendering = True
        SiticoneButton_code_run.UseParticles = False
        ' 
        ' SiticoneDropdown_language
        ' 
        SiticoneDropdown_language.AllowMultipleSelection = False
        SiticoneDropdown_language.BackColor = Color.Transparent
        SiticoneDropdown_language.BorderColor = Color.Gray
        SiticoneDropdown_language.BorderSize = 2
        SiticoneDropdown_language.CanBeep = False
        SiticoneDropdown_language.CanShake = True
        SiticoneDropdown_language.CornerRadius = 8
        SiticoneDropdown_language.DataSource = Nothing
        SiticoneDropdown_language.DisplayMember = Nothing
        SiticoneDropdown_language.DropdownBackColor = Color.White
        SiticoneDropdown_language.DropdownCornerRadius = 8
        SiticoneDropdown_language.DropdownWidth = 0
        SiticoneDropdown_language.DropShadowEnabled = False
        SiticoneDropdown_language.Font = New Font("Segoe UI", 10F)
        SiticoneDropdown_language.ForeColor = Color.DimGray
        SiticoneDropdown_language.HoveredItemBackColor = Color.LightGray
        SiticoneDropdown_language.HoveredItemTextColor = Color.Black
        SiticoneDropdown_language.IsReadonly = False
        SiticoneDropdown_language.ItemHeight = 30
        SiticoneDropdown_language.Location = New Point(44, 6)
        SiticoneDropdown_language.MaxDropDownItems = 8
        SiticoneDropdown_language.Name = "SiticoneDropdown_language"
        SiticoneDropdown_language.NotFoundBackColor = Color.Transparent
        SiticoneDropdown_language.NotFoundFont = Nothing
        SiticoneDropdown_language.NotFoundTextColor = Color.Gray
        SiticoneDropdown_language.PlaceholderColor = Color.Gray
        SiticoneDropdown_language.PlaceholderDisappearsOnFocus = False
        SiticoneDropdown_language.PlaceholderText = "Select a language"
        SiticoneDropdown_language.SearchTextColor = Color.DimGray
        SiticoneDropdown_language.SearchTextFont = Nothing
        SiticoneDropdown_language.SelectedIndex = -1
        SiticoneDropdown_language.SelectedItem = Nothing
        SiticoneDropdown_language.SelectedItemBackColor = Color.LightBlue
        SiticoneDropdown_language.SelectedItemTextColor = Color.Black
        SiticoneDropdown_language.SelectedValue = Nothing
        SiticoneDropdown_language.Size = New Size(249, 23)
        SiticoneDropdown_language.TabIndex = 27
        SiticoneDropdown_language.UnselectedItemTextColor = Color.Black
        SiticoneDropdown_language.ValueMember = Nothing
        ' 
        ' TabPage_sshbot
        ' 
        TabPage_sshbot.Controls.Add(SiticoneButton_load_ssh)
        TabPage_sshbot.Controls.Add(SiticoneButton_save_ssh)
        TabPage_sshbot.Controls.Add(SiticoneButton_ssh_par)
        TabPage_sshbot.Controls.Add(SiticoneLabel25)
        TabPage_sshbot.Controls.Add(SiticoneLabel24)
        TabPage_sshbot.Controls.Add(SiticoneLabel23)
        TabPage_sshbot.Controls.Add(SiticoneLabel22)
        TabPage_sshbot.Controls.Add(SiticoneLabel21)
        TabPage_sshbot.Controls.Add(SiticoneLabel20)
        TabPage_sshbot.Controls.Add(SiticoneLabel19)
        TabPage_sshbot.Controls.Add(SiticoneLabel18)
        TabPage_sshbot.Controls.Add(SiticoneTextArea_ssh_response)
        TabPage_sshbot.Controls.Add(SiticoneButton_ssh_response)
        TabPage_sshbot.Controls.Add(SiticoneLabel17)
        TabPage_sshbot.Controls.Add(SiticoneFlatPanel3)
        TabPage_sshbot.Controls.Add(SiticoneTextBox_ssh_maxi)
        TabPage_sshbot.Controls.Add(SiticoneFlatPanel2)
        TabPage_sshbot.Controls.Add(SiticoneTextBox_ssh_timeout)
        TabPage_sshbot.Controls.Add(SiticoneTextBox_ssh_pwrequest)
        TabPage_sshbot.Controls.Add(SiticoneTextBox_ssh_sudopw)
        TabPage_sshbot.Controls.Add(SiticoneTextBox_ssh_regex)
        TabPage_sshbot.Controls.Add(SiticoneButton_test)
        TabPage_sshbot.Controls.Add(SiticoneTextBox_ssh_pw)
        TabPage_sshbot.Controls.Add(SiticoneTextBox_ssh_user)
        TabPage_sshbot.Controls.Add(SiticoneTextBox_ssh_address)
        TabPage_sshbot.Controls.Add(SiticoneButton_connectssh)
        TabPage_sshbot.Controls.Add(WebViewTerminal)
        TabPage_sshbot.Controls.Add(SiticoneFlatPanel1)
        TabPage_sshbot.Controls.Add(SiticoneButton_ssh_system)
        TabPage_sshbot.Controls.Add(SiticoneLabel3)
        TabPage_sshbot.Controls.Add(SiticoneTextArea_ssh_system)
        TabPage_sshbot.Location = New Point(4, 54)
        TabPage_sshbot.Name = "TabPage_sshbot"
        TabPage_sshbot.Size = New Size(1455, 644)
        SiticoneTabControl_tab.SetTabImage(TabPage_sshbot, CType(resources.GetObject("TabPage_sshbot.TabImage"), Image))
        TabPage_sshbot.TabIndex = 10
        TabPage_sshbot.Text = "SSH Bot"
        TabPage_sshbot.UseVisualStyleBackColor = True
        ' 
        ' SiticoneButton_load_ssh
        ' 
        SiticoneButton_load_ssh.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_load_ssh.AccessibleName = "Load SSH"
        SiticoneButton_load_ssh.AutoSizeBasedOnText = False
        SiticoneButton_load_ssh.BackColor = Color.Transparent
        SiticoneButton_load_ssh.BadgeBackColor = Color.Red
        SiticoneButton_load_ssh.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_load_ssh.BadgeValue = 0
        SiticoneButton_load_ssh.BadgeValueForeColor = Color.White
        SiticoneButton_load_ssh.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_load_ssh.BorderWidth = 2
        SiticoneButton_load_ssh.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_load_ssh.ButtonImage = Nothing
        SiticoneButton_load_ssh.ButtonTextLeftPadding = 0
        SiticoneButton_load_ssh.CanBeep = True
        SiticoneButton_load_ssh.CanGlow = False
        SiticoneButton_load_ssh.CanShake = True
        SiticoneButton_load_ssh.ContextMenuStripEx = Nothing
        SiticoneButton_load_ssh.CornerRadiusBottomLeft = 8
        SiticoneButton_load_ssh.CornerRadiusBottomRight = 8
        SiticoneButton_load_ssh.CornerRadiusTopLeft = 8
        SiticoneButton_load_ssh.CornerRadiusTopRight = 8
        SiticoneButton_load_ssh.CustomCursor = Cursors.Default
        SiticoneButton_load_ssh.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_load_ssh.EnableLongPress = False
        SiticoneButton_load_ssh.EnablePressAnimation = True
        SiticoneButton_load_ssh.EnableRippleEffect = True
        SiticoneButton_load_ssh.EnableShadow = False
        SiticoneButton_load_ssh.EnableTextWrapping = False
        SiticoneButton_load_ssh.Font = New Font("Segoe UI", 9F)
        SiticoneButton_load_ssh.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_load_ssh.GlowIntensity = 100
        SiticoneButton_load_ssh.GlowRadius = 20F
        SiticoneButton_load_ssh.GradientBackground = False
        SiticoneButton_load_ssh.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_load_ssh.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_load_ssh.HintText = Nothing
        SiticoneButton_load_ssh.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_load_ssh.HoverFontStyle = FontStyle.Regular
        SiticoneButton_load_ssh.HoverTextColor = Color.White
        SiticoneButton_load_ssh.HoverTransitionDuration = 250
        SiticoneButton_load_ssh.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_load_ssh.ImagePadding = 5
        SiticoneButton_load_ssh.ImageSize = New Size(16, 16)
        SiticoneButton_load_ssh.IsRadial = False
        SiticoneButton_load_ssh.IsReadOnly = False
        SiticoneButton_load_ssh.IsToggleButton = False
        SiticoneButton_load_ssh.IsToggled = False
        SiticoneButton_load_ssh.Location = New Point(1048, 201)
        SiticoneButton_load_ssh.LongPressDurationMS = 1000
        SiticoneButton_load_ssh.Name = "SiticoneButton_load_ssh"
        SiticoneButton_load_ssh.NormalFontStyle = FontStyle.Regular
        SiticoneButton_load_ssh.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_load_ssh.ParticleCount = 15
        SiticoneButton_load_ssh.PressAnimationScale = 0.97F
        SiticoneButton_load_ssh.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_load_ssh.PressedFontStyle = FontStyle.Regular
        SiticoneButton_load_ssh.PressTransitionDuration = 150
        SiticoneButton_load_ssh.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_load_ssh.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_load_ssh.RippleOpacity = 0.3F
        SiticoneButton_load_ssh.RippleRadiusMultiplier = 0.6F
        SiticoneButton_load_ssh.ShadowBlur = 5
        SiticoneButton_load_ssh.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_load_ssh.ShadowOffset = New Point(2, 2)
        SiticoneButton_load_ssh.ShakeDuration = 500
        SiticoneButton_load_ssh.ShakeIntensity = 5
        SiticoneButton_load_ssh.Size = New Size(88, 24)
        SiticoneButton_load_ssh.TabIndex = 89
        SiticoneButton_load_ssh.Text = "Load SSH"
        SiticoneButton_load_ssh.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_load_ssh.TextColor = Color.White
        SiticoneButton_load_ssh.TooltipText = "Load SHH Settings"
        SiticoneButton_load_ssh.UseAdvancedRendering = True
        SiticoneButton_load_ssh.UseParticles = False
        ' 
        ' SiticoneButton_save_ssh
        ' 
        SiticoneButton_save_ssh.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_save_ssh.AccessibleName = "Save SSH"
        SiticoneButton_save_ssh.AutoSizeBasedOnText = False
        SiticoneButton_save_ssh.BackColor = Color.Transparent
        SiticoneButton_save_ssh.BadgeBackColor = Color.Red
        SiticoneButton_save_ssh.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_save_ssh.BadgeValue = 0
        SiticoneButton_save_ssh.BadgeValueForeColor = Color.White
        SiticoneButton_save_ssh.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_save_ssh.BorderWidth = 2
        SiticoneButton_save_ssh.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_save_ssh.ButtonImage = Nothing
        SiticoneButton_save_ssh.ButtonTextLeftPadding = 0
        SiticoneButton_save_ssh.CanBeep = True
        SiticoneButton_save_ssh.CanGlow = False
        SiticoneButton_save_ssh.CanShake = True
        SiticoneButton_save_ssh.ContextMenuStripEx = Nothing
        SiticoneButton_save_ssh.CornerRadiusBottomLeft = 8
        SiticoneButton_save_ssh.CornerRadiusBottomRight = 8
        SiticoneButton_save_ssh.CornerRadiusTopLeft = 8
        SiticoneButton_save_ssh.CornerRadiusTopRight = 8
        SiticoneButton_save_ssh.CustomCursor = Cursors.Default
        SiticoneButton_save_ssh.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_save_ssh.EnableLongPress = False
        SiticoneButton_save_ssh.EnablePressAnimation = True
        SiticoneButton_save_ssh.EnableRippleEffect = True
        SiticoneButton_save_ssh.EnableShadow = False
        SiticoneButton_save_ssh.EnableTextWrapping = False
        SiticoneButton_save_ssh.Font = New Font("Segoe UI", 9F)
        SiticoneButton_save_ssh.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_save_ssh.GlowIntensity = 100
        SiticoneButton_save_ssh.GlowRadius = 20F
        SiticoneButton_save_ssh.GradientBackground = False
        SiticoneButton_save_ssh.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_save_ssh.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_save_ssh.HintText = Nothing
        SiticoneButton_save_ssh.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_save_ssh.HoverFontStyle = FontStyle.Regular
        SiticoneButton_save_ssh.HoverTextColor = Color.White
        SiticoneButton_save_ssh.HoverTransitionDuration = 250
        SiticoneButton_save_ssh.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_save_ssh.ImagePadding = 5
        SiticoneButton_save_ssh.ImageSize = New Size(16, 16)
        SiticoneButton_save_ssh.IsRadial = False
        SiticoneButton_save_ssh.IsReadOnly = False
        SiticoneButton_save_ssh.IsToggleButton = False
        SiticoneButton_save_ssh.IsToggled = False
        SiticoneButton_save_ssh.Location = New Point(1142, 201)
        SiticoneButton_save_ssh.LongPressDurationMS = 1000
        SiticoneButton_save_ssh.Name = "SiticoneButton_save_ssh"
        SiticoneButton_save_ssh.NormalFontStyle = FontStyle.Regular
        SiticoneButton_save_ssh.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_save_ssh.ParticleCount = 15
        SiticoneButton_save_ssh.PressAnimationScale = 0.97F
        SiticoneButton_save_ssh.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_save_ssh.PressedFontStyle = FontStyle.Regular
        SiticoneButton_save_ssh.PressTransitionDuration = 150
        SiticoneButton_save_ssh.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_save_ssh.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_save_ssh.RippleOpacity = 0.3F
        SiticoneButton_save_ssh.RippleRadiusMultiplier = 0.6F
        SiticoneButton_save_ssh.ShadowBlur = 5
        SiticoneButton_save_ssh.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_save_ssh.ShadowOffset = New Point(2, 2)
        SiticoneButton_save_ssh.ShakeDuration = 500
        SiticoneButton_save_ssh.ShakeIntensity = 5
        SiticoneButton_save_ssh.Size = New Size(88, 24)
        SiticoneButton_save_ssh.TabIndex = 88
        SiticoneButton_save_ssh.Text = "Save SSH"
        SiticoneButton_save_ssh.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_save_ssh.TextColor = Color.White
        SiticoneButton_save_ssh.TooltipText = "Save SSH Settings"
        SiticoneButton_save_ssh.UseAdvancedRendering = True
        SiticoneButton_save_ssh.UseParticles = False
        ' 
        ' SiticoneButton_ssh_par
        ' 
        SiticoneButton_ssh_par.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_ssh_par.AccessibleName = ""
        SiticoneButton_ssh_par.AutoSizeBasedOnText = False
        SiticoneButton_ssh_par.BackColor = Color.Transparent
        SiticoneButton_ssh_par.BadgeBackColor = Color.Red
        SiticoneButton_ssh_par.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_ssh_par.BadgeValue = 0
        SiticoneButton_ssh_par.BadgeValueForeColor = Color.White
        SiticoneButton_ssh_par.BorderColor = Color.Gray
        SiticoneButton_ssh_par.BorderWidth = 2
        SiticoneButton_ssh_par.ButtonBackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneButton_ssh_par.ButtonImage = My.Resources.Resource_pic.help_16
        SiticoneButton_ssh_par.ButtonTextLeftPadding = 0
        SiticoneButton_ssh_par.CanBeep = True
        SiticoneButton_ssh_par.CanGlow = False
        SiticoneButton_ssh_par.CanShake = True
        SiticoneButton_ssh_par.ContextMenuStripEx = Nothing
        SiticoneButton_ssh_par.CornerRadiusBottomLeft = 8
        SiticoneButton_ssh_par.CornerRadiusBottomRight = 8
        SiticoneButton_ssh_par.CornerRadiusTopLeft = 8
        SiticoneButton_ssh_par.CornerRadiusTopRight = 8
        SiticoneButton_ssh_par.CustomCursor = Cursors.Default
        SiticoneButton_ssh_par.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_ssh_par.EnableLongPress = False
        SiticoneButton_ssh_par.EnablePressAnimation = True
        SiticoneButton_ssh_par.EnableRippleEffect = True
        SiticoneButton_ssh_par.EnableShadow = False
        SiticoneButton_ssh_par.EnableTextWrapping = False
        SiticoneButton_ssh_par.Font = New Font("Segoe UI", 9F)
        SiticoneButton_ssh_par.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_ssh_par.GlowIntensity = 100
        SiticoneButton_ssh_par.GlowRadius = 20F
        SiticoneButton_ssh_par.GradientBackground = False
        SiticoneButton_ssh_par.GradientColor = Color.Gray
        SiticoneButton_ssh_par.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_ssh_par.HintText = Nothing
        SiticoneButton_ssh_par.HoverBackColor = Color.Silver
        SiticoneButton_ssh_par.HoverFontStyle = FontStyle.Regular
        SiticoneButton_ssh_par.HoverTextColor = Color.White
        SiticoneButton_ssh_par.HoverTransitionDuration = 250
        SiticoneButton_ssh_par.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_ssh_par.ImagePadding = 5
        SiticoneButton_ssh_par.ImageSize = New Size(16, 16)
        SiticoneButton_ssh_par.IsRadial = False
        SiticoneButton_ssh_par.IsReadOnly = False
        SiticoneButton_ssh_par.IsToggleButton = False
        SiticoneButton_ssh_par.IsToggled = False
        SiticoneButton_ssh_par.Location = New Point(8, 201)
        SiticoneButton_ssh_par.LongPressDurationMS = 1000
        SiticoneButton_ssh_par.Name = "SiticoneButton_ssh_par"
        SiticoneButton_ssh_par.NormalFontStyle = FontStyle.Regular
        SiticoneButton_ssh_par.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_ssh_par.ParticleCount = 15
        SiticoneButton_ssh_par.PressAnimationScale = 0.97F
        SiticoneButton_ssh_par.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_ssh_par.PressedFontStyle = FontStyle.Regular
        SiticoneButton_ssh_par.PressTransitionDuration = 150
        SiticoneButton_ssh_par.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_ssh_par.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_ssh_par.RippleOpacity = 0.3F
        SiticoneButton_ssh_par.RippleRadiusMultiplier = 0.6F
        SiticoneButton_ssh_par.ShadowBlur = 5
        SiticoneButton_ssh_par.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_ssh_par.ShadowOffset = New Point(2, 2)
        SiticoneButton_ssh_par.ShakeDuration = 500
        SiticoneButton_ssh_par.ShakeIntensity = 5
        SiticoneButton_ssh_par.Size = New Size(30, 24)
        SiticoneButton_ssh_par.TabIndex = 87
        SiticoneButton_ssh_par.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_ssh_par.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_ssh_par, "Help")
        SiticoneButton_ssh_par.TooltipText = Nothing
        SiticoneButton_ssh_par.UseAdvancedRendering = True
        SiticoneButton_ssh_par.UseParticles = False
        ' 
        ' SiticoneLabel25
        ' 
        SiticoneLabel25.BackColor = Color.Transparent
        SiticoneLabel25.Font = New Font("Segoe UI", 10F)
        SiticoneLabel25.Location = New Point(1050, 231)
        SiticoneLabel25.Name = "SiticoneLabel25"
        SiticoneLabel25.Size = New Size(122, 23)
        SiticoneLabel25.TabIndex = 86
        SiticoneLabel25.Text = "Max. Agent-Steps:"
        ' 
        ' SiticoneLabel24
        ' 
        SiticoneLabel24.BackColor = Color.Transparent
        SiticoneLabel24.Font = New Font("Segoe UI", 10F)
        SiticoneLabel24.Location = New Point(886, 232)
        SiticoneLabel24.Name = "SiticoneLabel24"
        SiticoneLabel24.Size = New Size(82, 23)
        SiticoneLabel24.TabIndex = 85
        SiticoneLabel24.Text = "Timeout [s]:"
        ' 
        ' SiticoneLabel23
        ' 
        SiticoneLabel23.BackColor = Color.Transparent
        SiticoneLabel23.Font = New Font("Segoe UI", 10F)
        SiticoneLabel23.Location = New Point(637, 232)
        SiticoneLabel23.Name = "SiticoneLabel23"
        SiticoneLabel23.Size = New Size(114, 23)
        SiticoneLabel23.TabIndex = 84
        SiticoneLabel23.Text = "Sudo-Password:"
        ' 
        ' SiticoneLabel22
        ' 
        SiticoneLabel22.BackColor = Color.Transparent
        SiticoneLabel22.Font = New Font("Segoe UI", 10F)
        SiticoneLabel22.Location = New Point(637, 202)
        SiticoneLabel22.Name = "SiticoneLabel22"
        SiticoneLabel22.Size = New Size(91, 23)
        SiticoneLabel22.TabIndex = 83
        SiticoneLabel22.Text = "Password:"
        ' 
        ' SiticoneLabel21
        ' 
        SiticoneLabel21.BackColor = Color.Transparent
        SiticoneLabel21.Font = New Font("Segoe UI", 10F)
        SiticoneLabel21.Location = New Point(365, 232)
        SiticoneLabel21.Name = "SiticoneLabel21"
        SiticoneLabel21.Size = New Size(102, 23)
        SiticoneLabel21.TabIndex = 82
        SiticoneLabel21.Text = "Sudo-Prompt:"
        ' 
        ' SiticoneLabel20
        ' 
        SiticoneLabel20.BackColor = Color.Transparent
        SiticoneLabel20.Font = New Font("Segoe UI", 10F)
        SiticoneLabel20.Location = New Point(365, 202)
        SiticoneLabel20.Name = "SiticoneLabel20"
        SiticoneLabel20.Size = New Size(91, 23)
        SiticoneLabel20.TabIndex = 81
        SiticoneLabel20.Text = "Username:"
        ' 
        ' SiticoneLabel19
        ' 
        SiticoneLabel19.BackColor = Color.Transparent
        SiticoneLabel19.Font = New Font("Segoe UI", 10F)
        SiticoneLabel19.Location = New Point(8, 232)
        SiticoneLabel19.Name = "SiticoneLabel19"
        SiticoneLabel19.Size = New Size(159, 23)
        SiticoneLabel19.TabIndex = 80
        SiticoneLabel19.Text = "Terminal-Prompt RegEx:"
        ' 
        ' SiticoneLabel18
        ' 
        SiticoneLabel18.BackColor = Color.Transparent
        SiticoneLabel18.Font = New Font("Segoe UI", 10F)
        SiticoneLabel18.Location = New Point(71, 202)
        SiticoneLabel18.Name = "SiticoneLabel18"
        SiticoneLabel18.Size = New Size(94, 23)
        SiticoneLabel18.TabIndex = 79
        SiticoneLabel18.Text = "SSH Host / IP:"
        ' 
        ' SiticoneTextArea_ssh_response
        ' 
        SiticoneTextArea_ssh_response.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        SiticoneTextArea_ssh_response.BackColor = SystemColors.GradientInactiveCaption
        SiticoneTextArea_ssh_response.BorderStyle = BorderStyle.None
        SiticoneTextArea_ssh_response.Font = New Font("Century Gothic", 10F)
        SiticoneTextArea_ssh_response.Location = New Point(8, 129)
        SiticoneTextArea_ssh_response.Margin = New Padding(5)
        SiticoneTextArea_ssh_response.MinimumSize = New Size(100, 65)
        SiticoneTextArea_ssh_response.Multiline = True
        SiticoneTextArea_ssh_response.Name = "SiticoneTextArea_ssh_response"
        SiticoneTextArea_ssh_response.PlaceholderText = "Write addition Prompt here..."
        SiticoneTextArea_ssh_response.ScrollBars = ScrollBars.Vertical
        SiticoneTextArea_ssh_response.Size = New Size(1439, 65)
        SiticoneTextArea_ssh_response.TabIndex = 78
        ' 
        ' SiticoneButton_ssh_response
        ' 
        SiticoneButton_ssh_response.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_ssh_response.AccessibleName = ""
        SiticoneButton_ssh_response.AutoSizeBasedOnText = False
        SiticoneButton_ssh_response.BackColor = Color.Transparent
        SiticoneButton_ssh_response.BadgeBackColor = Color.Red
        SiticoneButton_ssh_response.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_ssh_response.BadgeValue = 0
        SiticoneButton_ssh_response.BadgeValueForeColor = Color.White
        SiticoneButton_ssh_response.BorderColor = Color.Gray
        SiticoneButton_ssh_response.BorderWidth = 2
        SiticoneButton_ssh_response.ButtonBackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneButton_ssh_response.ButtonImage = My.Resources.Resource_pic.help_16
        SiticoneButton_ssh_response.ButtonTextLeftPadding = 0
        SiticoneButton_ssh_response.CanBeep = True
        SiticoneButton_ssh_response.CanGlow = False
        SiticoneButton_ssh_response.CanShake = True
        SiticoneButton_ssh_response.ContextMenuStripEx = Nothing
        SiticoneButton_ssh_response.CornerRadiusBottomLeft = 8
        SiticoneButton_ssh_response.CornerRadiusBottomRight = 8
        SiticoneButton_ssh_response.CornerRadiusTopLeft = 8
        SiticoneButton_ssh_response.CornerRadiusTopRight = 8
        SiticoneButton_ssh_response.CustomCursor = Cursors.Default
        SiticoneButton_ssh_response.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_ssh_response.EnableLongPress = False
        SiticoneButton_ssh_response.EnablePressAnimation = True
        SiticoneButton_ssh_response.EnableRippleEffect = True
        SiticoneButton_ssh_response.EnableShadow = False
        SiticoneButton_ssh_response.EnableTextWrapping = False
        SiticoneButton_ssh_response.Font = New Font("Segoe UI", 9F)
        SiticoneButton_ssh_response.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_ssh_response.GlowIntensity = 100
        SiticoneButton_ssh_response.GlowRadius = 20F
        SiticoneButton_ssh_response.GradientBackground = False
        SiticoneButton_ssh_response.GradientColor = Color.Gray
        SiticoneButton_ssh_response.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_ssh_response.HintText = Nothing
        SiticoneButton_ssh_response.HoverBackColor = Color.Silver
        SiticoneButton_ssh_response.HoverFontStyle = FontStyle.Regular
        SiticoneButton_ssh_response.HoverTextColor = Color.White
        SiticoneButton_ssh_response.HoverTransitionDuration = 250
        SiticoneButton_ssh_response.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_ssh_response.ImagePadding = 5
        SiticoneButton_ssh_response.ImageSize = New Size(16, 16)
        SiticoneButton_ssh_response.IsRadial = False
        SiticoneButton_ssh_response.IsReadOnly = False
        SiticoneButton_ssh_response.IsToggleButton = False
        SiticoneButton_ssh_response.IsToggled = False
        SiticoneButton_ssh_response.Location = New Point(8, 100)
        SiticoneButton_ssh_response.LongPressDurationMS = 1000
        SiticoneButton_ssh_response.Name = "SiticoneButton_ssh_response"
        SiticoneButton_ssh_response.NormalFontStyle = FontStyle.Regular
        SiticoneButton_ssh_response.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_ssh_response.ParticleCount = 15
        SiticoneButton_ssh_response.PressAnimationScale = 0.97F
        SiticoneButton_ssh_response.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_ssh_response.PressedFontStyle = FontStyle.Regular
        SiticoneButton_ssh_response.PressTransitionDuration = 150
        SiticoneButton_ssh_response.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_ssh_response.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_ssh_response.RippleOpacity = 0.3F
        SiticoneButton_ssh_response.RippleRadiusMultiplier = 0.6F
        SiticoneButton_ssh_response.ShadowBlur = 5
        SiticoneButton_ssh_response.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_ssh_response.ShadowOffset = New Point(2, 2)
        SiticoneButton_ssh_response.ShakeDuration = 500
        SiticoneButton_ssh_response.ShakeIntensity = 5
        SiticoneButton_ssh_response.Size = New Size(30, 24)
        SiticoneButton_ssh_response.TabIndex = 77
        SiticoneButton_ssh_response.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_ssh_response.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_ssh_response, "Help")
        SiticoneButton_ssh_response.TooltipText = Nothing
        SiticoneButton_ssh_response.UseAdvancedRendering = True
        SiticoneButton_ssh_response.UseParticles = False
        ' 
        ' SiticoneLabel17
        ' 
        SiticoneLabel17.BackColor = Color.Transparent
        SiticoneLabel17.Font = New Font("Segoe UI", 10F)
        SiticoneLabel17.Location = New Point(46, 103)
        SiticoneLabel17.Name = "SiticoneLabel17"
        SiticoneLabel17.Size = New Size(189, 21)
        SiticoneLabel17.TabIndex = 76
        SiticoneLabel17.Text = "SSH Bot Response Prompt:"
        ' 
        ' SiticoneFlatPanel3
        ' 
        SiticoneFlatPanel3.BackColor = Color.Transparent
        SiticoneFlatPanel3.Controls.Add(SiticoneLabel16)
        SiticoneFlatPanel3.Controls.Add(SiticoneToggleSwitch_sshreinsert)
        SiticoneFlatPanel3.Location = New Point(1236, 230)
        SiticoneFlatPanel3.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel3.Name = "SiticoneFlatPanel3"
        SiticoneFlatPanel3.Size = New Size(173, 25)
        SiticoneFlatPanel3.TabIndex = 75
        ' 
        ' SiticoneLabel16
        ' 
        SiticoneLabel16.BackColor = Color.Transparent
        SiticoneLabel16.Dock = DockStyle.Right
        SiticoneLabel16.Font = New Font("Segoe UI", 10F)
        SiticoneLabel16.Location = New Point(58, 0)
        SiticoneLabel16.Name = "SiticoneLabel16"
        SiticoneLabel16.Size = New Size(115, 25)
        SiticoneLabel16.TabIndex = 55
        SiticoneLabel16.Text = "Re Insert System"
        SiticoneLabel16.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' SiticoneToggleSwitch_sshreinsert
        ' 
        SiticoneToggleSwitch_sshreinsert.AccessibleDescription = "A customizable toggle switch that can be turned on or off."
        SiticoneToggleSwitch_sshreinsert.AccessibleName = "Siticone Toggle Switch"
        SiticoneToggleSwitch_sshreinsert.AccessibleRole = AccessibleRole.CheckButton
        SiticoneToggleSwitch_sshreinsert.CanBeep = True
        SiticoneToggleSwitch_sshreinsert.CanShake = True
        SiticoneToggleSwitch_sshreinsert.DisabledColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneToggleSwitch_sshreinsert.DisallowToggling = False
        SiticoneToggleSwitch_sshreinsert.Dock = DockStyle.Left
        SiticoneToggleSwitch_sshreinsert.EnableGlowEffect = True
        SiticoneToggleSwitch_sshreinsert.ExtraThumbSize = 2
        SiticoneToggleSwitch_sshreinsert.IsOn = False
        SiticoneToggleSwitch_sshreinsert.IsReadOnly = False
        SiticoneToggleSwitch_sshreinsert.IsRequired = False
        SiticoneToggleSwitch_sshreinsert.LabelColor = Color.Black
        SiticoneToggleSwitch_sshreinsert.LabelFont = New Font("Segoe UI", 9F)
        SiticoneToggleSwitch_sshreinsert.Location = New Point(0, 0)
        SiticoneToggleSwitch_sshreinsert.Logger = Nothing
        SiticoneToggleSwitch_sshreinsert.Name = "SiticoneToggleSwitch_sshreinsert"
        SiticoneToggleSwitch_sshreinsert.OffBackColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_sshreinsert.OffBackColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_sshreinsert.OffBorderColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_sshreinsert.OffBorderColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_sshreinsert.OffIcon = Nothing
        SiticoneToggleSwitch_sshreinsert.OffThumbColor1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_sshreinsert.OffThumbColor2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_sshreinsert.OnBackColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_sshreinsert.OnBackColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_sshreinsert.OnBorderColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_sshreinsert.OnBorderColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_sshreinsert.OnIcon = Nothing
        SiticoneToggleSwitch_sshreinsert.OnThumbColor1 = Color.White
        SiticoneToggleSwitch_sshreinsert.OnThumbColor2 = Color.White
        SiticoneToggleSwitch_sshreinsert.PreventToggleOff = False
        SiticoneToggleSwitch_sshreinsert.RippleColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneToggleSwitch_sshreinsert.RippleExpansionRate = 2F
        SiticoneToggleSwitch_sshreinsert.RippleOpacityDecay = 0.02F
        SiticoneToggleSwitch_sshreinsert.Size = New Size(50, 25)
        SiticoneToggleSwitch_sshreinsert.TabIndex = 54
        SiticoneToggleSwitch_sshreinsert.ToggleOffSoundPath = ""
        SiticoneToggleSwitch_sshreinsert.ToggleOnSoundPath = ""
        SiticoneToggleSwitch_sshreinsert.ToolTipText = resources.GetString("SiticoneToggleSwitch_sshreinsert.ToolTipText")
        SiticoneToggleSwitch_sshreinsert.TrackDeviceTheme = True
        ' 
        ' SiticoneTextBox_ssh_maxi
        ' 
        SiticoneTextBox_ssh_maxi.AccessibleDescription = "A customizable text input field."
        SiticoneTextBox_ssh_maxi.AccessibleName = "Text Box"
        SiticoneTextBox_ssh_maxi.AccessibleRole = AccessibleRole.Text
        SiticoneTextBox_ssh_maxi.BackColor = Color.Transparent
        SiticoneTextBox_ssh_maxi.BlinkCount = 3
        SiticoneTextBox_ssh_maxi.BlinkShadow = False
        SiticoneTextBox_ssh_maxi.BorderColor1 = Color.LightSlateGray
        SiticoneTextBox_ssh_maxi.BorderColor2 = Color.LightSlateGray
        SiticoneTextBox_ssh_maxi.BorderFocusColor1 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_maxi.BorderFocusColor2 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_maxi.CanShake = True
        SiticoneTextBox_ssh_maxi.ContinuousBlink = False
        SiticoneTextBox_ssh_maxi.CursorBlinkRate = 500
        SiticoneTextBox_ssh_maxi.CursorColor = Color.Black
        SiticoneTextBox_ssh_maxi.CursorHeight = 26
        SiticoneTextBox_ssh_maxi.CursorOffset = 0
        SiticoneTextBox_ssh_maxi.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid
        SiticoneTextBox_ssh_maxi.CursorWidth = 1
        SiticoneTextBox_ssh_maxi.DisabledBackColor = Color.WhiteSmoke
        SiticoneTextBox_ssh_maxi.DisabledBorderColor = Color.LightGray
        SiticoneTextBox_ssh_maxi.DisabledTextColor = Color.Gray
        SiticoneTextBox_ssh_maxi.EnableDropShadow = False
        SiticoneTextBox_ssh_maxi.FillColor1 = Color.White
        SiticoneTextBox_ssh_maxi.FillColor2 = Color.White
        SiticoneTextBox_ssh_maxi.Font = New Font("Segoe UI", 9.5F)
        SiticoneTextBox_ssh_maxi.ForeColor = Color.DimGray
        SiticoneTextBox_ssh_maxi.HoverBorderColor1 = Color.Gray
        SiticoneTextBox_ssh_maxi.HoverBorderColor2 = Color.Gray
        SiticoneTextBox_ssh_maxi.IsEnabled = True
        SiticoneTextBox_ssh_maxi.Location = New Point(1178, 230)
        SiticoneTextBox_ssh_maxi.Name = "SiticoneTextBox_ssh_maxi"
        SiticoneTextBox_ssh_maxi.PlaceholderColor = Color.Gray
        SiticoneTextBox_ssh_maxi.PlaceholderText = "Enter SSH max Iterations here..."
        SiticoneTextBox_ssh_maxi.ReadOnlyBorderColor1 = Color.LightGray
        SiticoneTextBox_ssh_maxi.ReadOnlyBorderColor2 = Color.LightGray
        SiticoneTextBox_ssh_maxi.ReadOnlyFillColor1 = Color.WhiteSmoke
        SiticoneTextBox_ssh_maxi.ReadOnlyFillColor2 = Color.WhiteSmoke
        SiticoneTextBox_ssh_maxi.ReadOnlyPlaceholderColor = Color.DarkGray
        SiticoneTextBox_ssh_maxi.SelectionBackColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_maxi.ShadowAnimationDuration = 1
        SiticoneTextBox_ssh_maxi.ShadowBlur = 10
        SiticoneTextBox_ssh_maxi.ShadowColor = Color.FromArgb(CByte(15), CByte(0), CByte(0), CByte(0))
        SiticoneTextBox_ssh_maxi.Size = New Size(52, 24)
        SiticoneTextBox_ssh_maxi.SolidBorderColor = Color.LightSlateGray
        SiticoneTextBox_ssh_maxi.SolidBorderFocusColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_maxi.SolidBorderHoverColor = Color.Gray
        SiticoneTextBox_ssh_maxi.SolidFillColor = Color.White
        SiticoneTextBox_ssh_maxi.TabIndex = 74
        SiticoneTextBox_ssh_maxi.TextPadding = New Padding(16, 0, 6, 0)
        SiticoneTextBox_ssh_maxi.ValidationErrorMessage = "Invalid input."
        SiticoneTextBox_ssh_maxi.ValidationFunction = Nothing
        ' 
        ' SiticoneFlatPanel2
        ' 
        SiticoneFlatPanel2.BackColor = Color.Transparent
        SiticoneFlatPanel2.Controls.Add(SiticoneLabel14)
        SiticoneFlatPanel2.Controls.Add(SiticoneToggleSwitch_sshautoexecute)
        SiticoneFlatPanel2.Location = New Point(1236, 202)
        SiticoneFlatPanel2.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel2.Name = "SiticoneFlatPanel2"
        SiticoneFlatPanel2.Size = New Size(173, 25)
        SiticoneFlatPanel2.TabIndex = 73
        ' 
        ' SiticoneLabel14
        ' 
        SiticoneLabel14.BackColor = Color.Transparent
        SiticoneLabel14.Dock = DockStyle.Right
        SiticoneLabel14.Font = New Font("Segoe UI", 10F)
        SiticoneLabel14.Location = New Point(80, 0)
        SiticoneLabel14.Name = "SiticoneLabel14"
        SiticoneLabel14.Size = New Size(93, 25)
        SiticoneLabel14.TabIndex = 55
        SiticoneLabel14.Text = "Auto Execute"
        SiticoneLabel14.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' SiticoneToggleSwitch_sshautoexecute
        ' 
        SiticoneToggleSwitch_sshautoexecute.AccessibleDescription = "A customizable toggle switch that can be turned on or off."
        SiticoneToggleSwitch_sshautoexecute.AccessibleName = "Siticone Toggle Switch"
        SiticoneToggleSwitch_sshautoexecute.AccessibleRole = AccessibleRole.CheckButton
        SiticoneToggleSwitch_sshautoexecute.CanBeep = True
        SiticoneToggleSwitch_sshautoexecute.CanShake = True
        SiticoneToggleSwitch_sshautoexecute.DisabledColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneToggleSwitch_sshautoexecute.DisallowToggling = False
        SiticoneToggleSwitch_sshautoexecute.Dock = DockStyle.Left
        SiticoneToggleSwitch_sshautoexecute.EnableGlowEffect = True
        SiticoneToggleSwitch_sshautoexecute.ExtraThumbSize = 2
        SiticoneToggleSwitch_sshautoexecute.IsOn = False
        SiticoneToggleSwitch_sshautoexecute.IsReadOnly = False
        SiticoneToggleSwitch_sshautoexecute.IsRequired = False
        SiticoneToggleSwitch_sshautoexecute.LabelColor = Color.Black
        SiticoneToggleSwitch_sshautoexecute.LabelFont = New Font("Segoe UI", 9F)
        SiticoneToggleSwitch_sshautoexecute.Location = New Point(0, 0)
        SiticoneToggleSwitch_sshautoexecute.Logger = Nothing
        SiticoneToggleSwitch_sshautoexecute.Name = "SiticoneToggleSwitch_sshautoexecute"
        SiticoneToggleSwitch_sshautoexecute.OffBackColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_sshautoexecute.OffBackColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_sshautoexecute.OffBorderColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_sshautoexecute.OffBorderColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_sshautoexecute.OffIcon = Nothing
        SiticoneToggleSwitch_sshautoexecute.OffThumbColor1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_sshautoexecute.OffThumbColor2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_sshautoexecute.OnBackColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_sshautoexecute.OnBackColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_sshautoexecute.OnBorderColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_sshautoexecute.OnBorderColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_sshautoexecute.OnIcon = Nothing
        SiticoneToggleSwitch_sshautoexecute.OnThumbColor1 = Color.White
        SiticoneToggleSwitch_sshautoexecute.OnThumbColor2 = Color.White
        SiticoneToggleSwitch_sshautoexecute.PreventToggleOff = False
        SiticoneToggleSwitch_sshautoexecute.RippleColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneToggleSwitch_sshautoexecute.RippleExpansionRate = 2F
        SiticoneToggleSwitch_sshautoexecute.RippleOpacityDecay = 0.02F
        SiticoneToggleSwitch_sshautoexecute.Size = New Size(50, 25)
        SiticoneToggleSwitch_sshautoexecute.TabIndex = 54
        SiticoneToggleSwitch_sshautoexecute.ToggleOffSoundPath = ""
        SiticoneToggleSwitch_sshautoexecute.ToggleOnSoundPath = ""
        SiticoneToggleSwitch_sshautoexecute.ToolTipText = "Executes the SSH commands generated by the AI immediately and without prompting. WARNING: If disabled, every single command must be manually approved by the user."
        SiticoneToggleSwitch_sshautoexecute.TrackDeviceTheme = True
        ' 
        ' SiticoneTextBox_ssh_timeout
        ' 
        SiticoneTextBox_ssh_timeout.AccessibleDescription = "A customizable text input field."
        SiticoneTextBox_ssh_timeout.AccessibleName = "Text Box"
        SiticoneTextBox_ssh_timeout.AccessibleRole = AccessibleRole.Text
        SiticoneTextBox_ssh_timeout.BackColor = Color.Transparent
        SiticoneTextBox_ssh_timeout.BlinkCount = 3
        SiticoneTextBox_ssh_timeout.BlinkShadow = False
        SiticoneTextBox_ssh_timeout.BorderColor1 = Color.LightSlateGray
        SiticoneTextBox_ssh_timeout.BorderColor2 = Color.LightSlateGray
        SiticoneTextBox_ssh_timeout.BorderFocusColor1 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_timeout.BorderFocusColor2 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_timeout.CanShake = True
        SiticoneTextBox_ssh_timeout.ContinuousBlink = False
        SiticoneTextBox_ssh_timeout.CursorBlinkRate = 500
        SiticoneTextBox_ssh_timeout.CursorColor = Color.Black
        SiticoneTextBox_ssh_timeout.CursorHeight = 26
        SiticoneTextBox_ssh_timeout.CursorOffset = 0
        SiticoneTextBox_ssh_timeout.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid
        SiticoneTextBox_ssh_timeout.CursorWidth = 1
        SiticoneTextBox_ssh_timeout.DisabledBackColor = Color.WhiteSmoke
        SiticoneTextBox_ssh_timeout.DisabledBorderColor = Color.LightGray
        SiticoneTextBox_ssh_timeout.DisabledTextColor = Color.Gray
        SiticoneTextBox_ssh_timeout.EnableDropShadow = False
        SiticoneTextBox_ssh_timeout.FillColor1 = Color.White
        SiticoneTextBox_ssh_timeout.FillColor2 = Color.White
        SiticoneTextBox_ssh_timeout.Font = New Font("Segoe UI", 9.5F)
        SiticoneTextBox_ssh_timeout.ForeColor = Color.DimGray
        SiticoneTextBox_ssh_timeout.HoverBorderColor1 = Color.Gray
        SiticoneTextBox_ssh_timeout.HoverBorderColor2 = Color.Gray
        SiticoneTextBox_ssh_timeout.IsEnabled = True
        SiticoneTextBox_ssh_timeout.Location = New Point(974, 231)
        SiticoneTextBox_ssh_timeout.Name = "SiticoneTextBox_ssh_timeout"
        SiticoneTextBox_ssh_timeout.PlaceholderColor = Color.Gray
        SiticoneTextBox_ssh_timeout.PlaceholderText = "Enter SSH Timeout [s] here..."
        SiticoneTextBox_ssh_timeout.ReadOnlyBorderColor1 = Color.LightGray
        SiticoneTextBox_ssh_timeout.ReadOnlyBorderColor2 = Color.LightGray
        SiticoneTextBox_ssh_timeout.ReadOnlyFillColor1 = Color.WhiteSmoke
        SiticoneTextBox_ssh_timeout.ReadOnlyFillColor2 = Color.WhiteSmoke
        SiticoneTextBox_ssh_timeout.ReadOnlyPlaceholderColor = Color.DarkGray
        SiticoneTextBox_ssh_timeout.SelectionBackColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_timeout.ShadowAnimationDuration = 1
        SiticoneTextBox_ssh_timeout.ShadowBlur = 10
        SiticoneTextBox_ssh_timeout.ShadowColor = Color.FromArgb(CByte(15), CByte(0), CByte(0), CByte(0))
        SiticoneTextBox_ssh_timeout.Size = New Size(70, 24)
        SiticoneTextBox_ssh_timeout.SolidBorderColor = Color.LightSlateGray
        SiticoneTextBox_ssh_timeout.SolidBorderFocusColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_timeout.SolidBorderHoverColor = Color.Gray
        SiticoneTextBox_ssh_timeout.SolidFillColor = Color.White
        SiticoneTextBox_ssh_timeout.TabIndex = 72
        SiticoneTextBox_ssh_timeout.TextPadding = New Padding(16, 0, 6, 0)
        SiticoneTextBox_ssh_timeout.ValidationErrorMessage = "Invalid input."
        SiticoneTextBox_ssh_timeout.ValidationFunction = Nothing
        ' 
        ' SiticoneTextBox_ssh_pwrequest
        ' 
        SiticoneTextBox_ssh_pwrequest.AccessibleDescription = "A customizable text input field."
        SiticoneTextBox_ssh_pwrequest.AccessibleName = "Text Box"
        SiticoneTextBox_ssh_pwrequest.AccessibleRole = AccessibleRole.Text
        SiticoneTextBox_ssh_pwrequest.BackColor = Color.Transparent
        SiticoneTextBox_ssh_pwrequest.BlinkCount = 3
        SiticoneTextBox_ssh_pwrequest.BlinkShadow = False
        SiticoneTextBox_ssh_pwrequest.BorderColor1 = Color.LightSlateGray
        SiticoneTextBox_ssh_pwrequest.BorderColor2 = Color.LightSlateGray
        SiticoneTextBox_ssh_pwrequest.BorderFocusColor1 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_pwrequest.BorderFocusColor2 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_pwrequest.CanShake = True
        SiticoneTextBox_ssh_pwrequest.ContinuousBlink = False
        SiticoneTextBox_ssh_pwrequest.CursorBlinkRate = 500
        SiticoneTextBox_ssh_pwrequest.CursorColor = Color.Black
        SiticoneTextBox_ssh_pwrequest.CursorHeight = 26
        SiticoneTextBox_ssh_pwrequest.CursorOffset = 0
        SiticoneTextBox_ssh_pwrequest.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid
        SiticoneTextBox_ssh_pwrequest.CursorWidth = 1
        SiticoneTextBox_ssh_pwrequest.DisabledBackColor = Color.WhiteSmoke
        SiticoneTextBox_ssh_pwrequest.DisabledBorderColor = Color.LightGray
        SiticoneTextBox_ssh_pwrequest.DisabledTextColor = Color.Gray
        SiticoneTextBox_ssh_pwrequest.EnableDropShadow = False
        SiticoneTextBox_ssh_pwrequest.FillColor1 = Color.White
        SiticoneTextBox_ssh_pwrequest.FillColor2 = Color.White
        SiticoneTextBox_ssh_pwrequest.Font = New Font("Segoe UI", 9.5F)
        SiticoneTextBox_ssh_pwrequest.ForeColor = Color.DimGray
        SiticoneTextBox_ssh_pwrequest.HoverBorderColor1 = Color.Gray
        SiticoneTextBox_ssh_pwrequest.HoverBorderColor2 = Color.Gray
        SiticoneTextBox_ssh_pwrequest.IsEnabled = True
        SiticoneTextBox_ssh_pwrequest.Location = New Point(473, 231)
        SiticoneTextBox_ssh_pwrequest.Name = "SiticoneTextBox_ssh_pwrequest"
        SiticoneTextBox_ssh_pwrequest.PlaceholderColor = Color.Gray
        SiticoneTextBox_ssh_pwrequest.PlaceholderText = "Enter Sudo Prompt here..."
        SiticoneTextBox_ssh_pwrequest.ReadOnlyBorderColor1 = Color.LightGray
        SiticoneTextBox_ssh_pwrequest.ReadOnlyBorderColor2 = Color.LightGray
        SiticoneTextBox_ssh_pwrequest.ReadOnlyFillColor1 = Color.WhiteSmoke
        SiticoneTextBox_ssh_pwrequest.ReadOnlyFillColor2 = Color.WhiteSmoke
        SiticoneTextBox_ssh_pwrequest.ReadOnlyPlaceholderColor = Color.DarkGray
        SiticoneTextBox_ssh_pwrequest.SelectionBackColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_pwrequest.ShadowAnimationDuration = 1
        SiticoneTextBox_ssh_pwrequest.ShadowBlur = 10
        SiticoneTextBox_ssh_pwrequest.ShadowColor = Color.FromArgb(CByte(15), CByte(0), CByte(0), CByte(0))
        SiticoneTextBox_ssh_pwrequest.Size = New Size(158, 24)
        SiticoneTextBox_ssh_pwrequest.SolidBorderColor = Color.LightSlateGray
        SiticoneTextBox_ssh_pwrequest.SolidBorderFocusColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_pwrequest.SolidBorderHoverColor = Color.Gray
        SiticoneTextBox_ssh_pwrequest.SolidFillColor = Color.White
        SiticoneTextBox_ssh_pwrequest.TabIndex = 71
        SiticoneTextBox_ssh_pwrequest.TextPadding = New Padding(16, 0, 6, 0)
        SiticoneTextBox_ssh_pwrequest.ValidationErrorMessage = "Invalid input."
        SiticoneTextBox_ssh_pwrequest.ValidationFunction = Nothing
        ' 
        ' SiticoneTextBox_ssh_sudopw
        ' 
        SiticoneTextBox_ssh_sudopw.AccessibleDescription = "A customizable text input field."
        SiticoneTextBox_ssh_sudopw.AccessibleName = "Text Box"
        SiticoneTextBox_ssh_sudopw.AccessibleRole = AccessibleRole.Text
        SiticoneTextBox_ssh_sudopw.BackColor = Color.Transparent
        SiticoneTextBox_ssh_sudopw.BlinkCount = 3
        SiticoneTextBox_ssh_sudopw.BlinkShadow = False
        SiticoneTextBox_ssh_sudopw.BorderColor1 = Color.LightSlateGray
        SiticoneTextBox_ssh_sudopw.BorderColor2 = Color.LightSlateGray
        SiticoneTextBox_ssh_sudopw.BorderFocusColor1 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_sudopw.BorderFocusColor2 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_sudopw.CanShake = True
        SiticoneTextBox_ssh_sudopw.ContinuousBlink = False
        SiticoneTextBox_ssh_sudopw.CursorBlinkRate = 500
        SiticoneTextBox_ssh_sudopw.CursorColor = Color.Black
        SiticoneTextBox_ssh_sudopw.CursorHeight = 26
        SiticoneTextBox_ssh_sudopw.CursorOffset = 0
        SiticoneTextBox_ssh_sudopw.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid
        SiticoneTextBox_ssh_sudopw.CursorWidth = 1
        SiticoneTextBox_ssh_sudopw.DisabledBackColor = Color.WhiteSmoke
        SiticoneTextBox_ssh_sudopw.DisabledBorderColor = Color.LightGray
        SiticoneTextBox_ssh_sudopw.DisabledTextColor = Color.Gray
        SiticoneTextBox_ssh_sudopw.EnableDropShadow = False
        SiticoneTextBox_ssh_sudopw.FillColor1 = Color.White
        SiticoneTextBox_ssh_sudopw.FillColor2 = Color.White
        SiticoneTextBox_ssh_sudopw.Font = New Font("Segoe UI", 9.5F)
        SiticoneTextBox_ssh_sudopw.ForeColor = Color.DimGray
        SiticoneTextBox_ssh_sudopw.HoverBorderColor1 = Color.Gray
        SiticoneTextBox_ssh_sudopw.HoverBorderColor2 = Color.Gray
        SiticoneTextBox_ssh_sudopw.IsEnabled = True
        SiticoneTextBox_ssh_sudopw.Location = New Point(751, 231)
        SiticoneTextBox_ssh_sudopw.Name = "SiticoneTextBox_ssh_sudopw"
        SiticoneTextBox_ssh_sudopw.PlaceholderColor = Color.Gray
        SiticoneTextBox_ssh_sudopw.PlaceholderText = "Enter Sudo Password here..."
        SiticoneTextBox_ssh_sudopw.ReadOnlyBorderColor1 = Color.LightGray
        SiticoneTextBox_ssh_sudopw.ReadOnlyBorderColor2 = Color.LightGray
        SiticoneTextBox_ssh_sudopw.ReadOnlyFillColor1 = Color.WhiteSmoke
        SiticoneTextBox_ssh_sudopw.ReadOnlyFillColor2 = Color.WhiteSmoke
        SiticoneTextBox_ssh_sudopw.ReadOnlyPlaceholderColor = Color.DarkGray
        SiticoneTextBox_ssh_sudopw.SelectionBackColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_sudopw.ShadowAnimationDuration = 1
        SiticoneTextBox_ssh_sudopw.ShadowBlur = 10
        SiticoneTextBox_ssh_sudopw.ShadowColor = Color.FromArgb(CByte(15), CByte(0), CByte(0), CByte(0))
        SiticoneTextBox_ssh_sudopw.Size = New Size(129, 24)
        SiticoneTextBox_ssh_sudopw.SolidBorderColor = Color.LightSlateGray
        SiticoneTextBox_ssh_sudopw.SolidBorderFocusColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_sudopw.SolidBorderHoverColor = Color.Gray
        SiticoneTextBox_ssh_sudopw.SolidFillColor = Color.White
        SiticoneTextBox_ssh_sudopw.TabIndex = 70
        SiticoneTextBox_ssh_sudopw.TextPadding = New Padding(16, 0, 6, 0)
        SiticoneTextBox_ssh_sudopw.UseSystemPasswordChar = True
        SiticoneTextBox_ssh_sudopw.ValidationErrorMessage = "Invalid input."
        SiticoneTextBox_ssh_sudopw.ValidationFunction = Nothing
        ' 
        ' SiticoneTextBox_ssh_regex
        ' 
        SiticoneTextBox_ssh_regex.AccessibleDescription = "A customizable text input field."
        SiticoneTextBox_ssh_regex.AccessibleName = "Text Box"
        SiticoneTextBox_ssh_regex.AccessibleRole = AccessibleRole.Text
        SiticoneTextBox_ssh_regex.BackColor = Color.Transparent
        SiticoneTextBox_ssh_regex.BlinkCount = 3
        SiticoneTextBox_ssh_regex.BlinkShadow = False
        SiticoneTextBox_ssh_regex.BorderColor1 = Color.LightSlateGray
        SiticoneTextBox_ssh_regex.BorderColor2 = Color.LightSlateGray
        SiticoneTextBox_ssh_regex.BorderFocusColor1 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_regex.BorderFocusColor2 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_regex.CanShake = True
        SiticoneTextBox_ssh_regex.ContinuousBlink = False
        SiticoneTextBox_ssh_regex.CursorBlinkRate = 500
        SiticoneTextBox_ssh_regex.CursorColor = Color.Black
        SiticoneTextBox_ssh_regex.CursorHeight = 26
        SiticoneTextBox_ssh_regex.CursorOffset = 0
        SiticoneTextBox_ssh_regex.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid
        SiticoneTextBox_ssh_regex.CursorWidth = 1
        SiticoneTextBox_ssh_regex.DisabledBackColor = Color.WhiteSmoke
        SiticoneTextBox_ssh_regex.DisabledBorderColor = Color.LightGray
        SiticoneTextBox_ssh_regex.DisabledTextColor = Color.Gray
        SiticoneTextBox_ssh_regex.EnableDropShadow = False
        SiticoneTextBox_ssh_regex.FillColor1 = Color.White
        SiticoneTextBox_ssh_regex.FillColor2 = Color.White
        SiticoneTextBox_ssh_regex.Font = New Font("Segoe UI", 9.5F)
        SiticoneTextBox_ssh_regex.ForeColor = Color.DimGray
        SiticoneTextBox_ssh_regex.HoverBorderColor1 = Color.Gray
        SiticoneTextBox_ssh_regex.HoverBorderColor2 = Color.Gray
        SiticoneTextBox_ssh_regex.IsEnabled = True
        SiticoneTextBox_ssh_regex.Location = New Point(169, 231)
        SiticoneTextBox_ssh_regex.Name = "SiticoneTextBox_ssh_regex"
        SiticoneTextBox_ssh_regex.PlaceholderColor = Color.Gray
        SiticoneTextBox_ssh_regex.PlaceholderText = "Enter SSH RegEx here..."
        SiticoneTextBox_ssh_regex.ReadOnlyBorderColor1 = Color.LightGray
        SiticoneTextBox_ssh_regex.ReadOnlyBorderColor2 = Color.LightGray
        SiticoneTextBox_ssh_regex.ReadOnlyFillColor1 = Color.WhiteSmoke
        SiticoneTextBox_ssh_regex.ReadOnlyFillColor2 = Color.WhiteSmoke
        SiticoneTextBox_ssh_regex.ReadOnlyPlaceholderColor = Color.DarkGray
        SiticoneTextBox_ssh_regex.SelectionBackColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_regex.ShadowAnimationDuration = 1
        SiticoneTextBox_ssh_regex.ShadowBlur = 10
        SiticoneTextBox_ssh_regex.ShadowColor = Color.FromArgb(CByte(15), CByte(0), CByte(0), CByte(0))
        SiticoneTextBox_ssh_regex.Size = New Size(190, 24)
        SiticoneTextBox_ssh_regex.SolidBorderColor = Color.LightSlateGray
        SiticoneTextBox_ssh_regex.SolidBorderFocusColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_regex.SolidBorderHoverColor = Color.Gray
        SiticoneTextBox_ssh_regex.SolidFillColor = Color.White
        SiticoneTextBox_ssh_regex.TabIndex = 69
        SiticoneTextBox_ssh_regex.TextPadding = New Padding(16, 0, 6, 0)
        SiticoneTextBox_ssh_regex.ValidationErrorMessage = "Invalid input."
        SiticoneTextBox_ssh_regex.ValidationFunction = Nothing
        ' 
        ' SiticoneButton_test
        ' 
        SiticoneButton_test.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_test.AccessibleName = "Test Sudo"
        SiticoneButton_test.AutoSizeBasedOnText = False
        SiticoneButton_test.BackColor = Color.Transparent
        SiticoneButton_test.BadgeBackColor = Color.Red
        SiticoneButton_test.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_test.BadgeValue = 0
        SiticoneButton_test.BadgeValueForeColor = Color.White
        SiticoneButton_test.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_test.BorderWidth = 2
        SiticoneButton_test.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_test.ButtonImage = Nothing
        SiticoneButton_test.ButtonTextLeftPadding = 0
        SiticoneButton_test.CanBeep = True
        SiticoneButton_test.CanGlow = False
        SiticoneButton_test.CanShake = True
        SiticoneButton_test.ContextMenuStripEx = Nothing
        SiticoneButton_test.CornerRadiusBottomLeft = 8
        SiticoneButton_test.CornerRadiusBottomRight = 8
        SiticoneButton_test.CornerRadiusTopLeft = 8
        SiticoneButton_test.CornerRadiusTopRight = 8
        SiticoneButton_test.CustomCursor = Cursors.Default
        SiticoneButton_test.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_test.EnableLongPress = False
        SiticoneButton_test.EnablePressAnimation = True
        SiticoneButton_test.EnableRippleEffect = True
        SiticoneButton_test.EnableShadow = False
        SiticoneButton_test.EnableTextWrapping = False
        SiticoneButton_test.Font = New Font("Segoe UI", 9F)
        SiticoneButton_test.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_test.GlowIntensity = 100
        SiticoneButton_test.GlowRadius = 20F
        SiticoneButton_test.GradientBackground = False
        SiticoneButton_test.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_test.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_test.HintText = Nothing
        SiticoneButton_test.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_test.HoverFontStyle = FontStyle.Regular
        SiticoneButton_test.HoverTextColor = Color.White
        SiticoneButton_test.HoverTransitionDuration = 250
        SiticoneButton_test.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_test.ImagePadding = 5
        SiticoneButton_test.ImageSize = New Size(16, 16)
        SiticoneButton_test.IsRadial = False
        SiticoneButton_test.IsReadOnly = False
        SiticoneButton_test.IsToggleButton = False
        SiticoneButton_test.IsToggled = False
        SiticoneButton_test.Location = New Point(962, 201)
        SiticoneButton_test.LongPressDurationMS = 1000
        SiticoneButton_test.Name = "SiticoneButton_test"
        SiticoneButton_test.NormalFontStyle = FontStyle.Regular
        SiticoneButton_test.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_test.ParticleCount = 15
        SiticoneButton_test.PressAnimationScale = 0.97F
        SiticoneButton_test.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_test.PressedFontStyle = FontStyle.Regular
        SiticoneButton_test.PressTransitionDuration = 150
        SiticoneButton_test.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_test.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_test.RippleOpacity = 0.3F
        SiticoneButton_test.RippleRadiusMultiplier = 0.6F
        SiticoneButton_test.ShadowBlur = 5
        SiticoneButton_test.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_test.ShadowOffset = New Point(2, 2)
        SiticoneButton_test.ShakeDuration = 500
        SiticoneButton_test.ShakeIntensity = 5
        SiticoneButton_test.Size = New Size(70, 24)
        SiticoneButton_test.TabIndex = 67
        SiticoneButton_test.Text = "Test Sudo"
        SiticoneButton_test.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_test.TextColor = Color.White
        SiticoneButton_test.TooltipText = "Testing Sudo Login"
        SiticoneButton_test.UseAdvancedRendering = True
        SiticoneButton_test.UseParticles = False
        ' 
        ' SiticoneTextBox_ssh_pw
        ' 
        SiticoneTextBox_ssh_pw.AccessibleDescription = "A customizable text input field."
        SiticoneTextBox_ssh_pw.AccessibleName = "Text Box"
        SiticoneTextBox_ssh_pw.AccessibleRole = AccessibleRole.Text
        SiticoneTextBox_ssh_pw.BackColor = Color.Transparent
        SiticoneTextBox_ssh_pw.BlinkCount = 3
        SiticoneTextBox_ssh_pw.BlinkShadow = False
        SiticoneTextBox_ssh_pw.BorderColor1 = Color.LightSlateGray
        SiticoneTextBox_ssh_pw.BorderColor2 = Color.LightSlateGray
        SiticoneTextBox_ssh_pw.BorderFocusColor1 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_pw.BorderFocusColor2 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_pw.CanShake = True
        SiticoneTextBox_ssh_pw.ContinuousBlink = False
        SiticoneTextBox_ssh_pw.CursorBlinkRate = 500
        SiticoneTextBox_ssh_pw.CursorColor = Color.Black
        SiticoneTextBox_ssh_pw.CursorHeight = 26
        SiticoneTextBox_ssh_pw.CursorOffset = 0
        SiticoneTextBox_ssh_pw.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid
        SiticoneTextBox_ssh_pw.CursorWidth = 1
        SiticoneTextBox_ssh_pw.DisabledBackColor = Color.WhiteSmoke
        SiticoneTextBox_ssh_pw.DisabledBorderColor = Color.LightGray
        SiticoneTextBox_ssh_pw.DisabledTextColor = Color.Gray
        SiticoneTextBox_ssh_pw.EnableDropShadow = False
        SiticoneTextBox_ssh_pw.FillColor1 = Color.White
        SiticoneTextBox_ssh_pw.FillColor2 = Color.White
        SiticoneTextBox_ssh_pw.Font = New Font("Segoe UI", 9.5F)
        SiticoneTextBox_ssh_pw.ForeColor = Color.DimGray
        SiticoneTextBox_ssh_pw.HoverBorderColor1 = Color.Gray
        SiticoneTextBox_ssh_pw.HoverBorderColor2 = Color.Gray
        SiticoneTextBox_ssh_pw.IsEnabled = True
        SiticoneTextBox_ssh_pw.Location = New Point(751, 201)
        SiticoneTextBox_ssh_pw.Name = "SiticoneTextBox_ssh_pw"
        SiticoneTextBox_ssh_pw.PlaceholderColor = Color.Gray
        SiticoneTextBox_ssh_pw.PlaceholderText = "Enter SSH Password here..."
        SiticoneTextBox_ssh_pw.ReadOnlyBorderColor1 = Color.LightGray
        SiticoneTextBox_ssh_pw.ReadOnlyBorderColor2 = Color.LightGray
        SiticoneTextBox_ssh_pw.ReadOnlyFillColor1 = Color.WhiteSmoke
        SiticoneTextBox_ssh_pw.ReadOnlyFillColor2 = Color.WhiteSmoke
        SiticoneTextBox_ssh_pw.ReadOnlyPlaceholderColor = Color.DarkGray
        SiticoneTextBox_ssh_pw.SelectionBackColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_pw.ShadowAnimationDuration = 1
        SiticoneTextBox_ssh_pw.ShadowBlur = 10
        SiticoneTextBox_ssh_pw.ShadowColor = Color.FromArgb(CByte(15), CByte(0), CByte(0), CByte(0))
        SiticoneTextBox_ssh_pw.Size = New Size(129, 24)
        SiticoneTextBox_ssh_pw.SolidBorderColor = Color.LightSlateGray
        SiticoneTextBox_ssh_pw.SolidBorderFocusColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_pw.SolidBorderHoverColor = Color.Gray
        SiticoneTextBox_ssh_pw.SolidFillColor = Color.White
        SiticoneTextBox_ssh_pw.TabIndex = 66
        SiticoneTextBox_ssh_pw.TextPadding = New Padding(16, 0, 6, 0)
        SiticoneTextBox_ssh_pw.UseSystemPasswordChar = True
        SiticoneTextBox_ssh_pw.ValidationErrorMessage = "Invalid input."
        SiticoneTextBox_ssh_pw.ValidationFunction = Nothing
        ' 
        ' SiticoneTextBox_ssh_user
        ' 
        SiticoneTextBox_ssh_user.AccessibleDescription = "A customizable text input field."
        SiticoneTextBox_ssh_user.AccessibleName = "Text Box"
        SiticoneTextBox_ssh_user.AccessibleRole = AccessibleRole.Text
        SiticoneTextBox_ssh_user.BackColor = Color.Transparent
        SiticoneTextBox_ssh_user.BlinkCount = 3
        SiticoneTextBox_ssh_user.BlinkShadow = False
        SiticoneTextBox_ssh_user.BorderColor1 = Color.LightSlateGray
        SiticoneTextBox_ssh_user.BorderColor2 = Color.LightSlateGray
        SiticoneTextBox_ssh_user.BorderFocusColor1 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_user.BorderFocusColor2 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_user.CanShake = True
        SiticoneTextBox_ssh_user.ContinuousBlink = False
        SiticoneTextBox_ssh_user.CursorBlinkRate = 500
        SiticoneTextBox_ssh_user.CursorColor = Color.Black
        SiticoneTextBox_ssh_user.CursorHeight = 26
        SiticoneTextBox_ssh_user.CursorOffset = 0
        SiticoneTextBox_ssh_user.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid
        SiticoneTextBox_ssh_user.CursorWidth = 1
        SiticoneTextBox_ssh_user.DisabledBackColor = Color.WhiteSmoke
        SiticoneTextBox_ssh_user.DisabledBorderColor = Color.LightGray
        SiticoneTextBox_ssh_user.DisabledTextColor = Color.Gray
        SiticoneTextBox_ssh_user.EnableDropShadow = False
        SiticoneTextBox_ssh_user.FillColor1 = Color.White
        SiticoneTextBox_ssh_user.FillColor2 = Color.White
        SiticoneTextBox_ssh_user.Font = New Font("Segoe UI", 9.5F)
        SiticoneTextBox_ssh_user.ForeColor = Color.DimGray
        SiticoneTextBox_ssh_user.HoverBorderColor1 = Color.Gray
        SiticoneTextBox_ssh_user.HoverBorderColor2 = Color.Gray
        SiticoneTextBox_ssh_user.IsEnabled = True
        SiticoneTextBox_ssh_user.Location = New Point(473, 201)
        SiticoneTextBox_ssh_user.Name = "SiticoneTextBox_ssh_user"
        SiticoneTextBox_ssh_user.PlaceholderColor = Color.Gray
        SiticoneTextBox_ssh_user.PlaceholderText = "Enter SSH User here..."
        SiticoneTextBox_ssh_user.ReadOnlyBorderColor1 = Color.LightGray
        SiticoneTextBox_ssh_user.ReadOnlyBorderColor2 = Color.LightGray
        SiticoneTextBox_ssh_user.ReadOnlyFillColor1 = Color.WhiteSmoke
        SiticoneTextBox_ssh_user.ReadOnlyFillColor2 = Color.WhiteSmoke
        SiticoneTextBox_ssh_user.ReadOnlyPlaceholderColor = Color.DarkGray
        SiticoneTextBox_ssh_user.SelectionBackColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_user.ShadowAnimationDuration = 1
        SiticoneTextBox_ssh_user.ShadowBlur = 10
        SiticoneTextBox_ssh_user.ShadowColor = Color.FromArgb(CByte(15), CByte(0), CByte(0), CByte(0))
        SiticoneTextBox_ssh_user.Size = New Size(158, 24)
        SiticoneTextBox_ssh_user.SolidBorderColor = Color.LightSlateGray
        SiticoneTextBox_ssh_user.SolidBorderFocusColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_user.SolidBorderHoverColor = Color.Gray
        SiticoneTextBox_ssh_user.SolidFillColor = Color.White
        SiticoneTextBox_ssh_user.TabIndex = 65
        SiticoneTextBox_ssh_user.TextPadding = New Padding(16, 0, 6, 0)
        SiticoneTextBox_ssh_user.ValidationErrorMessage = "Invalid input."
        SiticoneTextBox_ssh_user.ValidationFunction = Nothing
        ' 
        ' SiticoneTextBox_ssh_address
        ' 
        SiticoneTextBox_ssh_address.AccessibleDescription = "A customizable text input field."
        SiticoneTextBox_ssh_address.AccessibleName = "Text Box"
        SiticoneTextBox_ssh_address.AccessibleRole = AccessibleRole.Text
        SiticoneTextBox_ssh_address.BackColor = Color.Transparent
        SiticoneTextBox_ssh_address.BlinkCount = 3
        SiticoneTextBox_ssh_address.BlinkShadow = False
        SiticoneTextBox_ssh_address.BorderColor1 = Color.LightSlateGray
        SiticoneTextBox_ssh_address.BorderColor2 = Color.LightSlateGray
        SiticoneTextBox_ssh_address.BorderFocusColor1 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_address.BorderFocusColor2 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_address.CanShake = True
        SiticoneTextBox_ssh_address.ContinuousBlink = False
        SiticoneTextBox_ssh_address.CursorBlinkRate = 500
        SiticoneTextBox_ssh_address.CursorColor = Color.Black
        SiticoneTextBox_ssh_address.CursorHeight = 26
        SiticoneTextBox_ssh_address.CursorOffset = 0
        SiticoneTextBox_ssh_address.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid
        SiticoneTextBox_ssh_address.CursorWidth = 1
        SiticoneTextBox_ssh_address.DisabledBackColor = Color.WhiteSmoke
        SiticoneTextBox_ssh_address.DisabledBorderColor = Color.LightGray
        SiticoneTextBox_ssh_address.DisabledTextColor = Color.Gray
        SiticoneTextBox_ssh_address.EnableDropShadow = False
        SiticoneTextBox_ssh_address.FillColor1 = Color.White
        SiticoneTextBox_ssh_address.FillColor2 = Color.White
        SiticoneTextBox_ssh_address.Font = New Font("Segoe UI", 9.5F)
        SiticoneTextBox_ssh_address.ForeColor = Color.DimGray
        SiticoneTextBox_ssh_address.HoverBorderColor1 = Color.Gray
        SiticoneTextBox_ssh_address.HoverBorderColor2 = Color.Gray
        SiticoneTextBox_ssh_address.IsEnabled = True
        SiticoneTextBox_ssh_address.Location = New Point(169, 201)
        SiticoneTextBox_ssh_address.Name = "SiticoneTextBox_ssh_address"
        SiticoneTextBox_ssh_address.PlaceholderColor = Color.Gray
        SiticoneTextBox_ssh_address.PlaceholderText = "Enter SSH Address here..."
        SiticoneTextBox_ssh_address.ReadOnlyBorderColor1 = Color.LightGray
        SiticoneTextBox_ssh_address.ReadOnlyBorderColor2 = Color.LightGray
        SiticoneTextBox_ssh_address.ReadOnlyFillColor1 = Color.WhiteSmoke
        SiticoneTextBox_ssh_address.ReadOnlyFillColor2 = Color.WhiteSmoke
        SiticoneTextBox_ssh_address.ReadOnlyPlaceholderColor = Color.DarkGray
        SiticoneTextBox_ssh_address.SelectionBackColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_address.ShadowAnimationDuration = 1
        SiticoneTextBox_ssh_address.ShadowBlur = 10
        SiticoneTextBox_ssh_address.ShadowColor = Color.FromArgb(CByte(15), CByte(0), CByte(0), CByte(0))
        SiticoneTextBox_ssh_address.Size = New Size(190, 24)
        SiticoneTextBox_ssh_address.SolidBorderColor = Color.LightSlateGray
        SiticoneTextBox_ssh_address.SolidBorderFocusColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_ssh_address.SolidBorderHoverColor = Color.Gray
        SiticoneTextBox_ssh_address.SolidFillColor = Color.White
        SiticoneTextBox_ssh_address.TabIndex = 64
        SiticoneTextBox_ssh_address.TextPadding = New Padding(16, 0, 6, 0)
        SiticoneTextBox_ssh_address.ValidationErrorMessage = "Invalid input."
        SiticoneTextBox_ssh_address.ValidationFunction = Nothing
        ' 
        ' SiticoneButton_connectssh
        ' 
        SiticoneButton_connectssh.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_connectssh.AccessibleName = "Connect"
        SiticoneButton_connectssh.AutoSizeBasedOnText = False
        SiticoneButton_connectssh.BackColor = Color.Transparent
        SiticoneButton_connectssh.BadgeBackColor = Color.Red
        SiticoneButton_connectssh.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_connectssh.BadgeValue = 0
        SiticoneButton_connectssh.BadgeValueForeColor = Color.White
        SiticoneButton_connectssh.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_connectssh.BorderWidth = 2
        SiticoneButton_connectssh.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_connectssh.ButtonImage = Nothing
        SiticoneButton_connectssh.ButtonTextLeftPadding = 0
        SiticoneButton_connectssh.CanBeep = True
        SiticoneButton_connectssh.CanGlow = False
        SiticoneButton_connectssh.CanShake = True
        SiticoneButton_connectssh.ContextMenuStripEx = Nothing
        SiticoneButton_connectssh.CornerRadiusBottomLeft = 8
        SiticoneButton_connectssh.CornerRadiusBottomRight = 8
        SiticoneButton_connectssh.CornerRadiusTopLeft = 8
        SiticoneButton_connectssh.CornerRadiusTopRight = 8
        SiticoneButton_connectssh.CustomCursor = Cursors.Default
        SiticoneButton_connectssh.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_connectssh.EnableLongPress = False
        SiticoneButton_connectssh.EnablePressAnimation = True
        SiticoneButton_connectssh.EnableRippleEffect = True
        SiticoneButton_connectssh.EnableShadow = False
        SiticoneButton_connectssh.EnableTextWrapping = False
        SiticoneButton_connectssh.Font = New Font("Segoe UI", 9F)
        SiticoneButton_connectssh.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_connectssh.GlowIntensity = 100
        SiticoneButton_connectssh.GlowRadius = 20F
        SiticoneButton_connectssh.GradientBackground = False
        SiticoneButton_connectssh.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_connectssh.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_connectssh.HintText = Nothing
        SiticoneButton_connectssh.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_connectssh.HoverFontStyle = FontStyle.Regular
        SiticoneButton_connectssh.HoverTextColor = Color.White
        SiticoneButton_connectssh.HoverTransitionDuration = 250
        SiticoneButton_connectssh.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_connectssh.ImagePadding = 5
        SiticoneButton_connectssh.ImageSize = New Size(16, 16)
        SiticoneButton_connectssh.IsRadial = False
        SiticoneButton_connectssh.IsReadOnly = False
        SiticoneButton_connectssh.IsToggleButton = False
        SiticoneButton_connectssh.IsToggled = False
        SiticoneButton_connectssh.Location = New Point(886, 201)
        SiticoneButton_connectssh.LongPressDurationMS = 1000
        SiticoneButton_connectssh.Name = "SiticoneButton_connectssh"
        SiticoneButton_connectssh.NormalFontStyle = FontStyle.Regular
        SiticoneButton_connectssh.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_connectssh.ParticleCount = 15
        SiticoneButton_connectssh.PressAnimationScale = 0.97F
        SiticoneButton_connectssh.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_connectssh.PressedFontStyle = FontStyle.Regular
        SiticoneButton_connectssh.PressTransitionDuration = 150
        SiticoneButton_connectssh.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_connectssh.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_connectssh.RippleOpacity = 0.3F
        SiticoneButton_connectssh.RippleRadiusMultiplier = 0.6F
        SiticoneButton_connectssh.ShadowBlur = 5
        SiticoneButton_connectssh.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_connectssh.ShadowOffset = New Point(2, 2)
        SiticoneButton_connectssh.ShakeDuration = 500
        SiticoneButton_connectssh.ShakeIntensity = 5
        SiticoneButton_connectssh.Size = New Size(70, 24)
        SiticoneButton_connectssh.TabIndex = 63
        SiticoneButton_connectssh.Text = "Connect"
        SiticoneButton_connectssh.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_connectssh.TextColor = Color.White
        SiticoneButton_connectssh.TooltipText = "Connect to SSH Server"
        SiticoneButton_connectssh.UseAdvancedRendering = True
        SiticoneButton_connectssh.UseParticles = False
        ' 
        ' WebViewTerminal
        ' 
        WebViewTerminal.AllowExternalDrop = True
        WebViewTerminal.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        WebViewTerminal.CreationProperties = Nothing
        WebViewTerminal.DefaultBackgroundColor = Color.White
        WebViewTerminal.Location = New Point(8, 261)
        WebViewTerminal.Name = "WebViewTerminal"
        WebViewTerminal.Size = New Size(1439, 380)
        WebViewTerminal.TabIndex = 62
        WebViewTerminal.ZoomFactor = 1R
        ' 
        ' SiticoneFlatPanel1
        ' 
        SiticoneFlatPanel1.BackColor = Color.Transparent
        SiticoneFlatPanel1.Controls.Add(SiticoneLabel15)
        SiticoneFlatPanel1.Controls.Add(SiticoneToggleSwitch_sshbot)
        SiticoneFlatPanel1.Location = New Point(246, 4)
        SiticoneFlatPanel1.MinimumSize = New Size(20, 20)
        SiticoneFlatPanel1.Name = "SiticoneFlatPanel1"
        SiticoneFlatPanel1.Size = New Size(143, 25)
        SiticoneFlatPanel1.TabIndex = 61
        ' 
        ' SiticoneLabel15
        ' 
        SiticoneLabel15.BackColor = Color.Transparent
        SiticoneLabel15.Dock = DockStyle.Right
        SiticoneLabel15.Font = New Font("Segoe UI", 10F)
        SiticoneLabel15.Location = New Point(56, 0)
        SiticoneLabel15.Name = "SiticoneLabel15"
        SiticoneLabel15.Size = New Size(87, 25)
        SiticoneLabel15.TabIndex = 55
        SiticoneLabel15.Text = "Use SSH Bot"
        SiticoneLabel15.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' SiticoneToggleSwitch_sshbot
        ' 
        SiticoneToggleSwitch_sshbot.AccessibleDescription = "A customizable toggle switch that can be turned on or off."
        SiticoneToggleSwitch_sshbot.AccessibleName = "Siticone Toggle Switch"
        SiticoneToggleSwitch_sshbot.AccessibleRole = AccessibleRole.CheckButton
        SiticoneToggleSwitch_sshbot.CanBeep = True
        SiticoneToggleSwitch_sshbot.CanShake = True
        SiticoneToggleSwitch_sshbot.DisabledColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneToggleSwitch_sshbot.DisallowToggling = False
        SiticoneToggleSwitch_sshbot.Dock = DockStyle.Left
        SiticoneToggleSwitch_sshbot.EnableGlowEffect = True
        SiticoneToggleSwitch_sshbot.ExtraThumbSize = 2
        SiticoneToggleSwitch_sshbot.IsOn = False
        SiticoneToggleSwitch_sshbot.IsReadOnly = False
        SiticoneToggleSwitch_sshbot.IsRequired = False
        SiticoneToggleSwitch_sshbot.LabelColor = Color.Black
        SiticoneToggleSwitch_sshbot.LabelFont = New Font("Segoe UI", 9F)
        SiticoneToggleSwitch_sshbot.Location = New Point(0, 0)
        SiticoneToggleSwitch_sshbot.Logger = Nothing
        SiticoneToggleSwitch_sshbot.Name = "SiticoneToggleSwitch_sshbot"
        SiticoneToggleSwitch_sshbot.OffBackColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_sshbot.OffBackColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_sshbot.OffBorderColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_sshbot.OffBorderColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_sshbot.OffIcon = Nothing
        SiticoneToggleSwitch_sshbot.OffThumbColor1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_sshbot.OffThumbColor2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_sshbot.OnBackColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_sshbot.OnBackColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_sshbot.OnBorderColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_sshbot.OnBorderColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_sshbot.OnIcon = Nothing
        SiticoneToggleSwitch_sshbot.OnThumbColor1 = Color.White
        SiticoneToggleSwitch_sshbot.OnThumbColor2 = Color.White
        SiticoneToggleSwitch_sshbot.PreventToggleOff = False
        SiticoneToggleSwitch_sshbot.RippleColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneToggleSwitch_sshbot.RippleExpansionRate = 2F
        SiticoneToggleSwitch_sshbot.RippleOpacityDecay = 0.02F
        SiticoneToggleSwitch_sshbot.Size = New Size(50, 25)
        SiticoneToggleSwitch_sshbot.TabIndex = 54
        SiticoneToggleSwitch_sshbot.ToggleOffSoundPath = ""
        SiticoneToggleSwitch_sshbot.ToggleOnSoundPath = ""
        SiticoneToggleSwitch_sshbot.ToolTipText = ""
        SiticoneToggleSwitch_sshbot.TrackDeviceTheme = True
        ' 
        ' SiticoneButton_ssh_system
        ' 
        SiticoneButton_ssh_system.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_ssh_system.AccessibleName = ""
        SiticoneButton_ssh_system.AutoSizeBasedOnText = False
        SiticoneButton_ssh_system.BackColor = Color.Transparent
        SiticoneButton_ssh_system.BadgeBackColor = Color.Red
        SiticoneButton_ssh_system.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_ssh_system.BadgeValue = 0
        SiticoneButton_ssh_system.BadgeValueForeColor = Color.White
        SiticoneButton_ssh_system.BorderColor = Color.Gray
        SiticoneButton_ssh_system.BorderWidth = 2
        SiticoneButton_ssh_system.ButtonBackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        SiticoneButton_ssh_system.ButtonImage = My.Resources.Resource_pic.help_16
        SiticoneButton_ssh_system.ButtonTextLeftPadding = 0
        SiticoneButton_ssh_system.CanBeep = True
        SiticoneButton_ssh_system.CanGlow = False
        SiticoneButton_ssh_system.CanShake = True
        SiticoneButton_ssh_system.ContextMenuStripEx = Nothing
        SiticoneButton_ssh_system.CornerRadiusBottomLeft = 8
        SiticoneButton_ssh_system.CornerRadiusBottomRight = 8
        SiticoneButton_ssh_system.CornerRadiusTopLeft = 8
        SiticoneButton_ssh_system.CornerRadiusTopRight = 8
        SiticoneButton_ssh_system.CustomCursor = Cursors.Default
        SiticoneButton_ssh_system.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_ssh_system.EnableLongPress = False
        SiticoneButton_ssh_system.EnablePressAnimation = True
        SiticoneButton_ssh_system.EnableRippleEffect = True
        SiticoneButton_ssh_system.EnableShadow = False
        SiticoneButton_ssh_system.EnableTextWrapping = False
        SiticoneButton_ssh_system.Font = New Font("Segoe UI", 9F)
        SiticoneButton_ssh_system.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_ssh_system.GlowIntensity = 100
        SiticoneButton_ssh_system.GlowRadius = 20F
        SiticoneButton_ssh_system.GradientBackground = False
        SiticoneButton_ssh_system.GradientColor = Color.Gray
        SiticoneButton_ssh_system.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_ssh_system.HintText = Nothing
        SiticoneButton_ssh_system.HoverBackColor = Color.Silver
        SiticoneButton_ssh_system.HoverFontStyle = FontStyle.Regular
        SiticoneButton_ssh_system.HoverTextColor = Color.White
        SiticoneButton_ssh_system.HoverTransitionDuration = 250
        SiticoneButton_ssh_system.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_ssh_system.ImagePadding = 5
        SiticoneButton_ssh_system.ImageSize = New Size(16, 16)
        SiticoneButton_ssh_system.IsRadial = False
        SiticoneButton_ssh_system.IsReadOnly = False
        SiticoneButton_ssh_system.IsToggleButton = False
        SiticoneButton_ssh_system.IsToggled = False
        SiticoneButton_ssh_system.Location = New Point(8, 6)
        SiticoneButton_ssh_system.LongPressDurationMS = 1000
        SiticoneButton_ssh_system.Name = "SiticoneButton_ssh_system"
        SiticoneButton_ssh_system.NormalFontStyle = FontStyle.Regular
        SiticoneButton_ssh_system.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_ssh_system.ParticleCount = 15
        SiticoneButton_ssh_system.PressAnimationScale = 0.97F
        SiticoneButton_ssh_system.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_ssh_system.PressedFontStyle = FontStyle.Regular
        SiticoneButton_ssh_system.PressTransitionDuration = 150
        SiticoneButton_ssh_system.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_ssh_system.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_ssh_system.RippleOpacity = 0.3F
        SiticoneButton_ssh_system.RippleRadiusMultiplier = 0.6F
        SiticoneButton_ssh_system.ShadowBlur = 5
        SiticoneButton_ssh_system.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_ssh_system.ShadowOffset = New Point(2, 2)
        SiticoneButton_ssh_system.ShakeDuration = 500
        SiticoneButton_ssh_system.ShakeIntensity = 5
        SiticoneButton_ssh_system.Size = New Size(30, 24)
        SiticoneButton_ssh_system.TabIndex = 58
        SiticoneButton_ssh_system.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_ssh_system.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_ssh_system, "Help")
        SiticoneButton_ssh_system.TooltipText = Nothing
        SiticoneButton_ssh_system.UseAdvancedRendering = True
        SiticoneButton_ssh_system.UseParticles = False
        ' 
        ' SiticoneLabel3
        ' 
        SiticoneLabel3.BackColor = Color.Transparent
        SiticoneLabel3.Font = New Font("Segoe UI", 10F)
        SiticoneLabel3.Location = New Point(44, 8)
        SiticoneLabel3.Name = "SiticoneLabel3"
        SiticoneLabel3.Size = New Size(170, 21)
        SiticoneLabel3.TabIndex = 56
        SiticoneLabel3.Text = "SSH Bot System Prompt:"
        ' 
        ' SiticoneTextArea_ssh_system
        ' 
        SiticoneTextArea_ssh_system.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        SiticoneTextArea_ssh_system.BackColor = SystemColors.GradientInactiveCaption
        SiticoneTextArea_ssh_system.BorderStyle = BorderStyle.None
        SiticoneTextArea_ssh_system.Font = New Font("Century Gothic", 10F)
        SiticoneTextArea_ssh_system.Location = New Point(8, 32)
        SiticoneTextArea_ssh_system.Margin = New Padding(5)
        SiticoneTextArea_ssh_system.MinimumSize = New Size(100, 65)
        SiticoneTextArea_ssh_system.Multiline = True
        SiticoneTextArea_ssh_system.Name = "SiticoneTextArea_ssh_system"
        SiticoneTextArea_ssh_system.PlaceholderText = "Write addition Prompt here..."
        SiticoneTextArea_ssh_system.ScrollBars = ScrollBars.Vertical
        SiticoneTextArea_ssh_system.Size = New Size(1439, 65)
        SiticoneTextArea_ssh_system.TabIndex = 57
        ' 
        ' SiticoneDropdown_default
        ' 
        SiticoneDropdown_default.AllowMultipleSelection = False
        SiticoneDropdown_default.BackColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneDropdown_default.BorderColor = Color.Gray
        SiticoneDropdown_default.BorderSize = 2
        SiticoneDropdown_default.CanBeep = False
        SiticoneDropdown_default.CanShake = True
        SiticoneDropdown_default.CornerRadius = 8
        SiticoneDropdown_default.DataSource = Nothing
        SiticoneDropdown_default.DisplayMember = Nothing
        SiticoneDropdown_default.DropdownBackColor = Color.White
        SiticoneDropdown_default.DropdownCornerRadius = 8
        SiticoneDropdown_default.DropdownWidth = 0
        SiticoneDropdown_default.DropShadowEnabled = False
        SiticoneDropdown_default.Font = New Font("Segoe UI", 10F)
        SiticoneDropdown_default.ForeColor = Color.DimGray
        SiticoneDropdown_default.HoveredItemBackColor = Color.LightGray
        SiticoneDropdown_default.HoveredItemTextColor = Color.Black
        SiticoneDropdown_default.IsReadonly = False
        SiticoneDropdown_default.ItemHeight = 30
        SiticoneDropdown_default.Location = New Point(1241, 24)
        SiticoneDropdown_default.MaxDropDownItems = 8
        SiticoneDropdown_default.Name = "SiticoneDropdown_default"
        SiticoneDropdown_default.NotFoundBackColor = Color.Transparent
        SiticoneDropdown_default.NotFoundFont = Nothing
        SiticoneDropdown_default.NotFoundTextColor = Color.Gray
        SiticoneDropdown_default.PlaceholderColor = Color.Gray
        SiticoneDropdown_default.PlaceholderDisappearsOnFocus = False
        SiticoneDropdown_default.PlaceholderText = "Select a Default"
        SiticoneDropdown_default.SearchTextColor = Color.DimGray
        SiticoneDropdown_default.SearchTextFont = Nothing
        SiticoneDropdown_default.SelectedIndex = -1
        SiticoneDropdown_default.SelectedItem = Nothing
        SiticoneDropdown_default.SelectedItemBackColor = Color.LightBlue
        SiticoneDropdown_default.SelectedItemTextColor = Color.Black
        SiticoneDropdown_default.SelectedValue = Nothing
        SiticoneDropdown_default.Size = New Size(134, 30)
        SiticoneDropdown_default.TabIndex = 35
        ToolTip1.SetToolTip(SiticoneDropdown_default, "Loads a predefined configuration profile, including model paths, RAG documents, code interpreters, and system settings.")
        SiticoneDropdown_default.UnselectedItemTextColor = Color.Black
        SiticoneDropdown_default.ValueMember = Nothing
        ' 
        ' SiticoneButton_preload
        ' 
        SiticoneButton_preload.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_preload.AccessibleName = "Pre Load LLM"
        SiticoneButton_preload.AutoSizeBasedOnText = False
        SiticoneButton_preload.BackColor = Color.Transparent
        SiticoneButton_preload.BadgeBackColor = Color.Red
        SiticoneButton_preload.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_preload.BadgeValue = 0
        SiticoneButton_preload.BadgeValueForeColor = Color.White
        SiticoneButton_preload.BorderColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_preload.BorderWidth = 2
        SiticoneButton_preload.ButtonBackColor = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneButton_preload.ButtonImage = Nothing
        SiticoneButton_preload.ButtonTextLeftPadding = 0
        SiticoneButton_preload.CanBeep = True
        SiticoneButton_preload.CanGlow = True
        SiticoneButton_preload.CanShake = True
        SiticoneButton_preload.ContextMenuStripEx = Nothing
        SiticoneButton_preload.CornerRadiusBottomLeft = 8
        SiticoneButton_preload.CornerRadiusBottomRight = 8
        SiticoneButton_preload.CornerRadiusTopLeft = 8
        SiticoneButton_preload.CornerRadiusTopRight = 8
        SiticoneButton_preload.CustomCursor = Cursors.Default
        SiticoneButton_preload.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_preload.Enabled = False
        SiticoneButton_preload.EnableLongPress = False
        SiticoneButton_preload.EnablePressAnimation = True
        SiticoneButton_preload.EnableRippleEffect = True
        SiticoneButton_preload.EnableShadow = True
        SiticoneButton_preload.EnableTextWrapping = False
        SiticoneButton_preload.Font = New Font("Segoe UI", 9F)
        SiticoneButton_preload.GlowColor = Color.FromArgb(CByte(30), CByte(110), CByte(178), CByte(230))
        SiticoneButton_preload.GlowIntensity = 100
        SiticoneButton_preload.GlowRadius = 20F
        SiticoneButton_preload.GradientBackground = False
        SiticoneButton_preload.GradientColor = Color.FromArgb(CByte(255), CByte(77), CByte(146))
        SiticoneButton_preload.GradientMode = Drawing2D.LinearGradientMode.ForwardDiagonal
        SiticoneButton_preload.HintText = Nothing
        SiticoneButton_preload.HoverBackColor = Color.FromArgb(CByte(40), CByte(130), CByte(240))
        SiticoneButton_preload.HoverFontStyle = FontStyle.Regular
        SiticoneButton_preload.HoverTextColor = Color.White
        SiticoneButton_preload.HoverTransitionDuration = 250
        SiticoneButton_preload.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_preload.ImagePadding = 5
        SiticoneButton_preload.ImageSize = New Size(16, 16)
        SiticoneButton_preload.IsRadial = False
        SiticoneButton_preload.IsReadOnly = False
        SiticoneButton_preload.IsToggleButton = False
        SiticoneButton_preload.IsToggled = False
        SiticoneButton_preload.Location = New Point(696, 24)
        SiticoneButton_preload.LongPressDurationMS = 1000
        SiticoneButton_preload.Name = "SiticoneButton_preload"
        SiticoneButton_preload.NormalFontStyle = FontStyle.Regular
        SiticoneButton_preload.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_preload.ParticleCount = 15
        SiticoneButton_preload.PressAnimationScale = 0.97F
        SiticoneButton_preload.PressedBackColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_preload.PressedFontStyle = FontStyle.Regular
        SiticoneButton_preload.PressTransitionDuration = 150
        SiticoneButton_preload.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_preload.RippleColor = Color.White
        SiticoneButton_preload.RippleOpacity = 0.2F
        SiticoneButton_preload.RippleRadiusMultiplier = 0.6F
        SiticoneButton_preload.ShadowBlur = 5
        SiticoneButton_preload.ShadowColor = Color.FromArgb(CByte(50), CByte(0), CByte(64), CByte(128))
        SiticoneButton_preload.ShadowOffset = New Point(0, 2)
        SiticoneButton_preload.ShakeDuration = 500
        SiticoneButton_preload.ShakeIntensity = 5
        SiticoneButton_preload.Size = New Size(107, 30)
        SiticoneButton_preload.TabIndex = 37
        SiticoneButton_preload.Text = "Pre Load LLM"
        SiticoneButton_preload.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_preload.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_preload, "Preloads the selected model into system memory (RAM/VRAM) beforehand to eliminate wait times on your first query.")
        SiticoneButton_preload.TooltipText = Nothing
        SiticoneButton_preload.UseAdvancedRendering = True
        SiticoneButton_preload.UseParticles = False
        ' 
        ' SiticoneToggleSwitch_test
        ' 
        SiticoneToggleSwitch_test.AccessibleDescription = "A customizable toggle switch that can be turned on or off."
        SiticoneToggleSwitch_test.AccessibleName = "Siticone Toggle Switch"
        SiticoneToggleSwitch_test.AccessibleRole = AccessibleRole.CheckButton
        SiticoneToggleSwitch_test.CanBeep = True
        SiticoneToggleSwitch_test.CanShake = True
        SiticoneToggleSwitch_test.DisabledColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneToggleSwitch_test.DisallowToggling = False
        SiticoneToggleSwitch_test.EnableGlowEffect = True
        SiticoneToggleSwitch_test.ExtraThumbSize = 2
        SiticoneToggleSwitch_test.IsOn = False
        SiticoneToggleSwitch_test.IsReadOnly = False
        SiticoneToggleSwitch_test.IsRequired = False
        SiticoneToggleSwitch_test.LabelColor = Color.Black
        SiticoneToggleSwitch_test.LabelFont = New Font("Segoe UI", 9F)
        SiticoneToggleSwitch_test.Location = New Point(1133, 26)
        SiticoneToggleSwitch_test.Logger = Nothing
        SiticoneToggleSwitch_test.Name = "SiticoneToggleSwitch_test"
        SiticoneToggleSwitch_test.OffBackColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_test.OffBackColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_test.OffBorderColor1 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_test.OffBorderColor2 = Color.FromArgb(CByte(229), CByte(229), CByte(229))
        SiticoneToggleSwitch_test.OffIcon = Nothing
        SiticoneToggleSwitch_test.OffThumbColor1 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_test.OffThumbColor2 = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        SiticoneToggleSwitch_test.OnBackColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_test.OnBackColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_test.OnBorderColor1 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_test.OnBorderColor2 = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneToggleSwitch_test.OnIcon = Nothing
        SiticoneToggleSwitch_test.OnThumbColor1 = Color.White
        SiticoneToggleSwitch_test.OnThumbColor2 = Color.White
        SiticoneToggleSwitch_test.PreventToggleOff = False
        SiticoneToggleSwitch_test.RippleColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneToggleSwitch_test.RippleExpansionRate = 2F
        SiticoneToggleSwitch_test.RippleOpacityDecay = 0.02F
        SiticoneToggleSwitch_test.Size = New Size(50, 25)
        SiticoneToggleSwitch_test.TabIndex = 51
        SiticoneToggleSwitch_test.ToggleOffSoundPath = ""
        SiticoneToggleSwitch_test.ToggleOnSoundPath = ""
        ToolTip1.SetToolTip(SiticoneToggleSwitch_test, "Enables Test Mode: Generates the request JSON but bypasses the HTTP call to the model. Manually entered markdown text is sent directly to the rendering and analysis pipeline instead.")
        SiticoneToggleSwitch_test.ToolTipText = ""
        SiticoneToggleSwitch_test.TrackDeviceTheme = True
        SiticoneToggleSwitch_test.Visible = False
        ' 
        ' SiticoneDropdown_wisperlang
        ' 
        SiticoneDropdown_wisperlang.AllowMultipleSelection = False
        SiticoneDropdown_wisperlang.BackColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneDropdown_wisperlang.BorderColor = Color.Gray
        SiticoneDropdown_wisperlang.BorderSize = 2
        SiticoneDropdown_wisperlang.CanBeep = False
        SiticoneDropdown_wisperlang.CanShake = True
        SiticoneDropdown_wisperlang.CornerRadius = 8
        SiticoneDropdown_wisperlang.DataSource = Nothing
        SiticoneDropdown_wisperlang.DisplayMember = Nothing
        SiticoneDropdown_wisperlang.DropdownBackColor = Color.White
        SiticoneDropdown_wisperlang.DropdownCornerRadius = 8
        SiticoneDropdown_wisperlang.DropdownWidth = 0
        SiticoneDropdown_wisperlang.DropShadowEnabled = False
        SiticoneDropdown_wisperlang.Font = New Font("Segoe UI", 10F)
        SiticoneDropdown_wisperlang.ForeColor = Color.DimGray
        SiticoneDropdown_wisperlang.HoveredItemBackColor = Color.LightGray
        SiticoneDropdown_wisperlang.HoveredItemTextColor = Color.Black
        SiticoneDropdown_wisperlang.IsReadonly = False
        SiticoneDropdown_wisperlang.ItemHeight = 30
        SiticoneDropdown_wisperlang.Items.AddRange(New String() {"Auto Detection,auto", "German,de", "English,en", "Spanish,es", "French,fr", "Italian,it", "Dutch,nl", "Polish,pl", "Portuguese,pt", "Russian,ru", "Chinese,zh", "Japanese,ja", "Korean,ko", "Turkish,tr", "Swedish,sv", "Norwegian,no", "Danish,da", "Finnish,fi", "Greek,el", "Czech,cs", "Hungarian,hu", "Romanian,ro", "Ukrainian,uk", "Arabic,ar", "Persian,fa", "Hindi,hi"})
        SiticoneDropdown_wisperlang.Location = New Point(1381, 24)
        SiticoneDropdown_wisperlang.MaxDropDownItems = 8
        SiticoneDropdown_wisperlang.Name = "SiticoneDropdown_wisperlang"
        SiticoneDropdown_wisperlang.NotFoundBackColor = Color.Transparent
        SiticoneDropdown_wisperlang.NotFoundFont = Nothing
        SiticoneDropdown_wisperlang.NotFoundTextColor = Color.Gray
        SiticoneDropdown_wisperlang.PlaceholderColor = Color.Gray
        SiticoneDropdown_wisperlang.PlaceholderDisappearsOnFocus = False
        SiticoneDropdown_wisperlang.PlaceholderText = "Select a Default"
        SiticoneDropdown_wisperlang.SearchTextColor = Color.DimGray
        SiticoneDropdown_wisperlang.SearchTextFont = Nothing
        SiticoneDropdown_wisperlang.SelectedIndex = -1
        SiticoneDropdown_wisperlang.SelectedItem = Nothing
        SiticoneDropdown_wisperlang.SelectedItemBackColor = Color.LightBlue
        SiticoneDropdown_wisperlang.SelectedItemTextColor = Color.Black
        SiticoneDropdown_wisperlang.SelectedValue = Nothing
        SiticoneDropdown_wisperlang.Size = New Size(134, 30)
        SiticoneDropdown_wisperlang.TabIndex = 53
        ToolTip1.SetToolTip(SiticoneDropdown_wisperlang, "Selects the target language for Whisper voice-to-text recognition (set to ""auto"" for automatic detection).")
        SiticoneDropdown_wisperlang.UnselectedItemTextColor = Color.Black
        SiticoneDropdown_wisperlang.ValueMember = Nothing
        ' 
        ' SiticoneTextBox_apikey
        ' 
        SiticoneTextBox_apikey.AccessibleDescription = "A customizable text input field."
        SiticoneTextBox_apikey.AccessibleName = "Text Box"
        SiticoneTextBox_apikey.AccessibleRole = AccessibleRole.Text
        SiticoneTextBox_apikey.BackColor = Color.Transparent
        SiticoneTextBox_apikey.BlinkCount = 3
        SiticoneTextBox_apikey.BlinkShadow = False
        SiticoneTextBox_apikey.BorderColor1 = Color.LightSlateGray
        SiticoneTextBox_apikey.BorderColor2 = Color.LightSlateGray
        SiticoneTextBox_apikey.BorderFocusColor1 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_apikey.BorderFocusColor2 = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_apikey.CanShake = True
        SiticoneTextBox_apikey.ContinuousBlink = False
        SiticoneTextBox_apikey.CornerRadiusBottomLeft = 8
        SiticoneTextBox_apikey.CornerRadiusBottomRight = 8
        SiticoneTextBox_apikey.CornerRadiusTopLeft = 8
        SiticoneTextBox_apikey.CornerRadiusTopRight = 8
        SiticoneTextBox_apikey.CursorBlinkRate = 500
        SiticoneTextBox_apikey.CursorColor = Color.Black
        SiticoneTextBox_apikey.CursorHeight = 26
        SiticoneTextBox_apikey.CursorOffset = 0
        SiticoneTextBox_apikey.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid
        SiticoneTextBox_apikey.CursorWidth = 1
        SiticoneTextBox_apikey.DisabledBackColor = Color.WhiteSmoke
        SiticoneTextBox_apikey.DisabledBorderColor = Color.LightGray
        SiticoneTextBox_apikey.DisabledTextColor = Color.Gray
        SiticoneTextBox_apikey.EnableDropShadow = False
        SiticoneTextBox_apikey.FillColor1 = Color.AliceBlue
        SiticoneTextBox_apikey.FillColor2 = Color.AliceBlue
        SiticoneTextBox_apikey.Font = New Font("Segoe UI", 9.5F)
        SiticoneTextBox_apikey.ForeColor = Color.DimGray
        SiticoneTextBox_apikey.HoverBorderColor1 = Color.Gray
        SiticoneTextBox_apikey.HoverBorderColor2 = Color.Gray
        SiticoneTextBox_apikey.IsEnabled = True
        SiticoneTextBox_apikey.Location = New Point(280, 24)
        SiticoneTextBox_apikey.Name = "SiticoneTextBox_apikey"
        SiticoneTextBox_apikey.PlaceholderColor = Color.Gray
        SiticoneTextBox_apikey.PlaceholderText = "Enter Ollama API Key"
        SiticoneTextBox_apikey.ReadOnlyBorderColor1 = Color.LightGray
        SiticoneTextBox_apikey.ReadOnlyBorderColor2 = Color.LightGray
        SiticoneTextBox_apikey.ReadOnlyFillColor1 = Color.WhiteSmoke
        SiticoneTextBox_apikey.ReadOnlyFillColor2 = Color.WhiteSmoke
        SiticoneTextBox_apikey.ReadOnlyPlaceholderColor = Color.DarkGray
        SiticoneTextBox_apikey.SelectionBackColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_apikey.ShadowAnimationDuration = 1
        SiticoneTextBox_apikey.ShadowBlur = 10
        SiticoneTextBox_apikey.ShadowColor = Color.FromArgb(CByte(15), CByte(0), CByte(0), CByte(0))
        SiticoneTextBox_apikey.Size = New Size(259, 30)
        SiticoneTextBox_apikey.SolidBorderColor = Color.LightSlateGray
        SiticoneTextBox_apikey.SolidBorderFocusColor = Color.FromArgb(CByte(77), CByte(77), CByte(255))
        SiticoneTextBox_apikey.SolidBorderHoverColor = Color.Gray
        SiticoneTextBox_apikey.SolidFillColor = Color.FromArgb(CByte(209), CByte(232), CByte(255))
        SiticoneTextBox_apikey.TabIndex = 56
        SiticoneTextBox_apikey.TextPadding = New Padding(16, 0, 6, 0)
        ToolTip1.SetToolTip(SiticoneTextBox_apikey, "Specifies the host address and port of the Ollama server (e.g., localhost:11434 or 192.168.1.100:11434).")
        SiticoneTextBox_apikey.UseSystemPasswordChar = True
        SiticoneTextBox_apikey.ValidationErrorMessage = "Invalid input."
        SiticoneTextBox_apikey.ValidationFunction = Nothing
        ' 
        ' SiticoneButton_manage_servers
        ' 
        SiticoneButton_manage_servers.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_manage_servers.AccessibleName = "..."
        SiticoneButton_manage_servers.AutoSizeBasedOnText = False
        SiticoneButton_manage_servers.BackColor = Color.Transparent
        SiticoneButton_manage_servers.BadgeBackColor = Color.Red
        SiticoneButton_manage_servers.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_manage_servers.BadgeValue = 0
        SiticoneButton_manage_servers.BadgeValueForeColor = Color.White
        SiticoneButton_manage_servers.BorderColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_manage_servers.BorderWidth = 2
        SiticoneButton_manage_servers.ButtonBackColor = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneButton_manage_servers.ButtonImage = Nothing
        SiticoneButton_manage_servers.ButtonTextLeftPadding = 0
        SiticoneButton_manage_servers.CanBeep = True
        SiticoneButton_manage_servers.CanGlow = True
        SiticoneButton_manage_servers.CanShake = True
        SiticoneButton_manage_servers.ContextMenuStripEx = Nothing
        SiticoneButton_manage_servers.CornerRadiusBottomLeft = 8
        SiticoneButton_manage_servers.CornerRadiusBottomRight = 8
        SiticoneButton_manage_servers.CornerRadiusTopLeft = 8
        SiticoneButton_manage_servers.CornerRadiusTopRight = 8
        SiticoneButton_manage_servers.CustomCursor = Cursors.Default
        SiticoneButton_manage_servers.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_manage_servers.EnableLongPress = False
        SiticoneButton_manage_servers.EnablePressAnimation = True
        SiticoneButton_manage_servers.EnableRippleEffect = True
        SiticoneButton_manage_servers.EnableShadow = True
        SiticoneButton_manage_servers.EnableTextWrapping = False
        SiticoneButton_manage_servers.Font = New Font("Segoe UI", 9F)
        SiticoneButton_manage_servers.GlowColor = Color.FromArgb(CByte(30), CByte(110), CByte(178), CByte(230))
        SiticoneButton_manage_servers.GlowIntensity = 100
        SiticoneButton_manage_servers.GlowRadius = 20F
        SiticoneButton_manage_servers.GradientBackground = False
        SiticoneButton_manage_servers.GradientColor = Color.FromArgb(CByte(255), CByte(77), CByte(146))
        SiticoneButton_manage_servers.GradientMode = Drawing2D.LinearGradientMode.ForwardDiagonal
        SiticoneButton_manage_servers.HintText = Nothing
        SiticoneButton_manage_servers.HoverBackColor = Color.FromArgb(CByte(40), CByte(130), CByte(240))
        SiticoneButton_manage_servers.HoverFontStyle = FontStyle.Regular
        SiticoneButton_manage_servers.HoverTextColor = Color.White
        SiticoneButton_manage_servers.HoverTransitionDuration = 250
        SiticoneButton_manage_servers.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_manage_servers.ImagePadding = 5
        SiticoneButton_manage_servers.ImageSize = New Size(16, 16)
        SiticoneButton_manage_servers.IsRadial = False
        SiticoneButton_manage_servers.IsReadOnly = False
        SiticoneButton_manage_servers.IsToggleButton = False
        SiticoneButton_manage_servers.IsToggled = False
        SiticoneButton_manage_servers.Location = New Point(545, 24)
        SiticoneButton_manage_servers.LongPressDurationMS = 1000
        SiticoneButton_manage_servers.Name = "SiticoneButton_manage_servers"
        SiticoneButton_manage_servers.NormalFontStyle = FontStyle.Regular
        SiticoneButton_manage_servers.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_manage_servers.ParticleCount = 15
        SiticoneButton_manage_servers.PressAnimationScale = 0.97F
        SiticoneButton_manage_servers.PressedBackColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_manage_servers.PressedFontStyle = FontStyle.Regular
        SiticoneButton_manage_servers.PressTransitionDuration = 150
        SiticoneButton_manage_servers.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_manage_servers.RippleColor = Color.White
        SiticoneButton_manage_servers.RippleOpacity = 0.2F
        SiticoneButton_manage_servers.RippleRadiusMultiplier = 0.6F
        SiticoneButton_manage_servers.ShadowBlur = 5
        SiticoneButton_manage_servers.ShadowColor = Color.FromArgb(CByte(50), CByte(0), CByte(64), CByte(128))
        SiticoneButton_manage_servers.ShadowOffset = New Point(0, 2)
        SiticoneButton_manage_servers.ShakeDuration = 500
        SiticoneButton_manage_servers.ShakeIntensity = 5
        SiticoneButton_manage_servers.Size = New Size(32, 30)
        SiticoneButton_manage_servers.TabIndex = 58
        SiticoneButton_manage_servers.Tag = ""
        SiticoneButton_manage_servers.Text = "..."
        SiticoneButton_manage_servers.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_manage_servers.TextColor = Color.White
        ToolTip1.SetToolTip(SiticoneButton_manage_servers, "Manage saved Ollama servers and API keys")
        SiticoneButton_manage_servers.TooltipText = Nothing
        SiticoneButton_manage_servers.UseAdvancedRendering = True
        SiticoneButton_manage_servers.UseParticles = False
        ' 
        ' SiticoneLabel_host
        ' 
        SiticoneLabel_host.BackColor = Color.Transparent
        SiticoneLabel_host.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_host.Location = New Point(15, 0)
        SiticoneLabel_host.Name = "SiticoneLabel_host"
        SiticoneLabel_host.Size = New Size(116, 21)
        SiticoneLabel_host.TabIndex = 24
        SiticoneLabel_host.Text = "Ollama Address:"
        ' 
        ' SiticoneButton_HTMLtoPDF
        ' 
        SiticoneButton_HTMLtoPDF.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_HTMLtoPDF.AccessibleName = ""
        SiticoneButton_HTMLtoPDF.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        SiticoneButton_HTMLtoPDF.AutoSizeBasedOnText = False
        SiticoneButton_HTMLtoPDF.BackColor = Color.Transparent
        SiticoneButton_HTMLtoPDF.BadgeBackColor = Color.Red
        SiticoneButton_HTMLtoPDF.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_HTMLtoPDF.BadgeValue = 0
        SiticoneButton_HTMLtoPDF.BadgeValueForeColor = Color.White
        SiticoneButton_HTMLtoPDF.BorderColor = Color.Transparent
        SiticoneButton_HTMLtoPDF.BorderWidth = 2
        SiticoneButton_HTMLtoPDF.ButtonBackColor = Color.Transparent
        SiticoneButton_HTMLtoPDF.ButtonImage = My.Resources.Resource_pic.save_32
        SiticoneButton_HTMLtoPDF.ButtonTextLeftPadding = 0
        SiticoneButton_HTMLtoPDF.CanBeep = True
        SiticoneButton_HTMLtoPDF.CanGlow = False
        SiticoneButton_HTMLtoPDF.CanShake = True
        SiticoneButton_HTMLtoPDF.ContextMenuStripEx = Nothing
        SiticoneButton_HTMLtoPDF.CornerRadiusBottomLeft = 8
        SiticoneButton_HTMLtoPDF.CornerRadiusBottomRight = 8
        SiticoneButton_HTMLtoPDF.CornerRadiusTopLeft = 8
        SiticoneButton_HTMLtoPDF.CornerRadiusTopRight = 8
        SiticoneButton_HTMLtoPDF.CustomCursor = Cursors.Default
        SiticoneButton_HTMLtoPDF.DisabledTextColor = Color.Transparent
        SiticoneButton_HTMLtoPDF.Enabled = False
        SiticoneButton_HTMLtoPDF.EnableLongPress = False
        SiticoneButton_HTMLtoPDF.EnablePressAnimation = True
        SiticoneButton_HTMLtoPDF.EnableRippleEffect = True
        SiticoneButton_HTMLtoPDF.EnableShadow = False
        SiticoneButton_HTMLtoPDF.EnableTextWrapping = False
        SiticoneButton_HTMLtoPDF.Font = New Font("Segoe UI", 9F)
        SiticoneButton_HTMLtoPDF.GlowColor = Color.FromArgb(CByte(30), CByte(110), CByte(178), CByte(230))
        SiticoneButton_HTMLtoPDF.GlowIntensity = 100
        SiticoneButton_HTMLtoPDF.GlowRadius = 20F
        SiticoneButton_HTMLtoPDF.GradientBackground = False
        SiticoneButton_HTMLtoPDF.GradientColor = Color.FromArgb(CByte(255), CByte(77), CByte(146))
        SiticoneButton_HTMLtoPDF.GradientMode = Drawing2D.LinearGradientMode.ForwardDiagonal
        SiticoneButton_HTMLtoPDF.HintText = Nothing
        SiticoneButton_HTMLtoPDF.HoverBackColor = Color.WhiteSmoke
        SiticoneButton_HTMLtoPDF.HoverFontStyle = FontStyle.Regular
        SiticoneButton_HTMLtoPDF.HoverTextColor = Color.White
        SiticoneButton_HTMLtoPDF.HoverTransitionDuration = 250
        SiticoneButton_HTMLtoPDF.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_HTMLtoPDF.ImagePadding = 5
        SiticoneButton_HTMLtoPDF.ImageSize = New Size(32, 32)
        SiticoneButton_HTMLtoPDF.IsRadial = False
        SiticoneButton_HTMLtoPDF.IsReadOnly = False
        SiticoneButton_HTMLtoPDF.IsToggleButton = False
        SiticoneButton_HTMLtoPDF.IsToggled = False
        SiticoneButton_HTMLtoPDF.Location = New Point(1427, 1)
        SiticoneButton_HTMLtoPDF.LongPressDurationMS = 1000
        SiticoneButton_HTMLtoPDF.Name = "SiticoneButton_HTMLtoPDF"
        SiticoneButton_HTMLtoPDF.NormalFontStyle = FontStyle.Regular
        SiticoneButton_HTMLtoPDF.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_HTMLtoPDF.ParticleCount = 15
        SiticoneButton_HTMLtoPDF.PressAnimationScale = 0.97F
        SiticoneButton_HTMLtoPDF.PressedBackColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_HTMLtoPDF.PressedFontStyle = FontStyle.Regular
        SiticoneButton_HTMLtoPDF.PressTransitionDuration = 150
        SiticoneButton_HTMLtoPDF.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_HTMLtoPDF.RippleColor = Color.White
        SiticoneButton_HTMLtoPDF.RippleOpacity = 0.2F
        SiticoneButton_HTMLtoPDF.RippleRadiusMultiplier = 0.6F
        SiticoneButton_HTMLtoPDF.ShadowBlur = 5
        SiticoneButton_HTMLtoPDF.ShadowColor = Color.FromArgb(CByte(50), CByte(0), CByte(64), CByte(128))
        SiticoneButton_HTMLtoPDF.ShadowOffset = New Point(0, 2)
        SiticoneButton_HTMLtoPDF.ShakeDuration = 500
        SiticoneButton_HTMLtoPDF.ShakeIntensity = 5
        SiticoneButton_HTMLtoPDF.Size = New Size(32, 32)
        SiticoneButton_HTMLtoPDF.TabIndex = 16
        SiticoneButton_HTMLtoPDF.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_HTMLtoPDF.TextColor = Color.White
        SiticoneButton_HTMLtoPDF.TooltipText = "Save Result to PDF, HTML or MD"
        SiticoneButton_HTMLtoPDF.UseAdvancedRendering = True
        SiticoneButton_HTMLtoPDF.UseParticles = False
        ' 
        ' SiticonePanel_prompt
        ' 
        SiticonePanel_prompt.AcrylicTintColor = Color.FromArgb(CByte(128), CByte(255), CByte(255), CByte(255))
        SiticonePanel_prompt.AutoSizeMode = AutoSizeMode.GrowAndShrink
        SiticonePanel_prompt.BackColor = Color.Transparent
        SiticonePanel_prompt.BorderAlignment = Drawing2D.PenAlignment.Center
        SiticonePanel_prompt.BorderDashPattern = Nothing
        SiticonePanel_prompt.BorderGradientEndColor = Color.Purple
        SiticonePanel_prompt.BorderGradientStartColor = Color.Blue
        SiticonePanel_prompt.BorderThickness = 2F
        SiticonePanel_prompt.Controls.Add(SiticonePanel_prompt_action)
        SiticonePanel_prompt.Controls.Add(SiticoneFlowPanel_prompt_filecontent)
        SiticonePanel_prompt.Controls.Add(SiticoneTextArea_prompt)
        SiticonePanel_prompt.CornerRadiusBottomLeft = 20F
        SiticonePanel_prompt.CornerRadiusBottomRight = 20F
        SiticonePanel_prompt.CornerRadiusTopLeft = 20F
        SiticonePanel_prompt.CornerRadiusTopRight = 20F
        SiticonePanel_prompt.Dock = DockStyle.Bottom
        SiticonePanel_prompt.EnableAcrylicEffect = False
        SiticonePanel_prompt.EnableMicaEffect = False
        SiticonePanel_prompt.EnableRippleEffect = False
        SiticonePanel_prompt.FillColor = Color.LightGray
        SiticonePanel_prompt.ForeColor = SystemColors.ControlText
        SiticonePanel_prompt.GradientColors = New Color() {Color.White, Color.LightGray, Color.Gray}
        SiticonePanel_prompt.GradientPositions = New Single() {0F, 0.5F, 1F}
        SiticonePanel_prompt.Location = New Point(5, 808)
        SiticonePanel_prompt.Name = "SiticonePanel_prompt"
        SiticonePanel_prompt.Padding = New Padding(10)
        SiticonePanel_prompt.PatternStyle = Drawing2D.HatchStyle.Max
        SiticonePanel_prompt.RippleAlpha = 50
        SiticonePanel_prompt.RippleAlphaDecrement = 3
        SiticonePanel_prompt.RippleColor = Color.FromArgb(CByte(50), CByte(255), CByte(255), CByte(255))
        SiticonePanel_prompt.RippleMaxSize = 600F
        SiticonePanel_prompt.RippleSpeed = 15F
        SiticonePanel_prompt.ShowBorder = False
        SiticonePanel_prompt.Size = New Size(1533, 92)
        SiticonePanel_prompt.TabIndex = 40
        SiticonePanel_prompt.TabStop = True
        SiticonePanel_prompt.TrackSystemTheme = False
        SiticonePanel_prompt.UseBorderGradient = False
        SiticonePanel_prompt.UseMultiGradient = False
        SiticonePanel_prompt.UsePatternTexture = False
        SiticonePanel_prompt.UseRadialGradient = False
        ' 
        ' SiticonePanel_prompt_action
        ' 
        SiticonePanel_prompt_action.AcrylicTintColor = Color.FromArgb(CByte(128), CByte(255), CByte(255), CByte(255))
        SiticonePanel_prompt_action.BackColor = Color.LightGray
        SiticonePanel_prompt_action.BorderAlignment = Drawing2D.PenAlignment.Center
        SiticonePanel_prompt_action.BorderDashPattern = Nothing
        SiticonePanel_prompt_action.BorderGradientEndColor = Color.Purple
        SiticonePanel_prompt_action.BorderGradientStartColor = Color.Blue
        SiticonePanel_prompt_action.BorderThickness = 2F
        SiticonePanel_prompt_action.Controls.Add(SiticonehLineProgress_llm_timeout)
        SiticonePanel_prompt_action.Controls.Add(SiticoneButton_wisper)
        SiticonePanel_prompt_action.Controls.Add(SiticoneButton_audio)
        SiticonePanel_prompt_action.Controls.Add(SiticoneButton_clear_prompt)
        SiticonePanel_prompt_action.Controls.Add(SiticonePlayPauseButton_request)
        SiticonePanel_prompt_action.Controls.Add(SiticoneButton_file)
        SiticonePanel_prompt_action.Controls.Add(SiticoneButton_screenshot)
        SiticonePanel_prompt_action.Controls.Add(SiticoneButton_timing)
        SiticonePanel_prompt_action.Controls.Add(SiticoneButton_HTMLtoPDF)
        SiticonePanel_prompt_action.Controls.Add(SiticoneButton_show_thinking)
        SiticonePanel_prompt_action.Controls.Add(SiticoneDropdown_model)
        SiticonePanel_prompt_action.CornerRadiusBottomLeft = 0F
        SiticonePanel_prompt_action.CornerRadiusBottomRight = 0F
        SiticonePanel_prompt_action.CornerRadiusTopLeft = 0F
        SiticonePanel_prompt_action.CornerRadiusTopRight = 0F
        SiticonePanel_prompt_action.Dock = DockStyle.Top
        SiticonePanel_prompt_action.EnableAcrylicEffect = False
        SiticonePanel_prompt_action.EnableMicaEffect = False
        SiticonePanel_prompt_action.EnableRippleEffect = False
        SiticonePanel_prompt_action.FillColor = Color.LightGray
        SiticonePanel_prompt_action.ForeColor = Color.LightGray
        SiticonePanel_prompt_action.GradientColors = New Color() {Color.White, Color.LightGray, Color.Gray}
        SiticonePanel_prompt_action.GradientPositions = New Single() {0F, 0.5F, 1F}
        SiticonePanel_prompt_action.Location = New Point(10, 46)
        SiticonePanel_prompt_action.Name = "SiticonePanel_prompt_action"
        SiticonePanel_prompt_action.PatternStyle = Drawing2D.HatchStyle.Max
        SiticonePanel_prompt_action.RippleAlpha = 50
        SiticonePanel_prompt_action.RippleAlphaDecrement = 3
        SiticonePanel_prompt_action.RippleColor = Color.FromArgb(CByte(50), CByte(255), CByte(255), CByte(255))
        SiticonePanel_prompt_action.RippleMaxSize = 600F
        SiticonePanel_prompt_action.RippleSpeed = 15F
        SiticonePanel_prompt_action.ShowBorder = False
        SiticonePanel_prompt_action.Size = New Size(1513, 41)
        SiticonePanel_prompt_action.TabIndex = 18
        SiticonePanel_prompt_action.TabStop = True
        SiticonePanel_prompt_action.TrackSystemTheme = False
        SiticonePanel_prompt_action.UseBorderGradient = False
        SiticonePanel_prompt_action.UseMultiGradient = False
        SiticonePanel_prompt_action.UsePatternTexture = False
        SiticonePanel_prompt_action.UseRadialGradient = False
        ' 
        ' SiticonehLineProgress_llm_timeout
        ' 
        SiticonehLineProgress_llm_timeout.BackgroundOpacity = 25
        SiticonehLineProgress_llm_timeout.BottomLeftRadius = 0F
        SiticonehLineProgress_llm_timeout.BottomRightRadius = 0F
        SiticonehLineProgress_llm_timeout.Dock = DockStyle.Bottom
        SiticonehLineProgress_llm_timeout.EnableGlow = False
        SiticonehLineProgress_llm_timeout.EnablePulseAnimation = True
        SiticonehLineProgress_llm_timeout.GradientDirection = SiticoneNetCoreUI.Helpers.Enum.GradientDirection.Vertical
        SiticonehLineProgress_llm_timeout.HighlightOpacity = 15
        SiticonehLineProgress_llm_timeout.Location = New Point(0, 36)
        SiticonehLineProgress_llm_timeout.Name = "SiticonehLineProgress_llm_timeout"
        SiticonehLineProgress_llm_timeout.PrimaryColor = Color.FromArgb(CByte(55), CByte(71), CByte(79))
        SiticonehLineProgress_llm_timeout.PulseColor = Color.FromArgb(CByte(144), CByte(164), CByte(174))
        SiticonehLineProgress_llm_timeout.PulseDuration = 1000
        SiticonehLineProgress_llm_timeout.PulseMaxOpacity = 100
        SiticonehLineProgress_llm_timeout.SecondaryColor = Color.FromArgb(CByte(38), CByte(50), CByte(56))
        SiticonehLineProgress_llm_timeout.Size = New Size(1513, 5)
        SiticonehLineProgress_llm_timeout.SyncCornerRadius = False
        SiticonehLineProgress_llm_timeout.TabIndex = 66
        SiticonehLineProgress_llm_timeout.Text = "SiticonehLineProgress1"
        SiticonehLineProgress_llm_timeout.TopLeftRadius = 0F
        SiticonehLineProgress_llm_timeout.TopRightRadius = 0F
        SiticonehLineProgress_llm_timeout.Value = 0R
        ' 
        ' SiticoneButton_wisper
        ' 
        SiticoneButton_wisper.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_wisper.AccessibleName = ""
        SiticoneButton_wisper.AutoSizeBasedOnText = False
        SiticoneButton_wisper.BackColor = Color.Transparent
        SiticoneButton_wisper.BadgeBackColor = Color.Red
        SiticoneButton_wisper.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_wisper.BadgeValue = 0
        SiticoneButton_wisper.BadgeValueForeColor = Color.White
        SiticoneButton_wisper.BorderColor = Color.Transparent
        SiticoneButton_wisper.BorderWidth = 2
        SiticoneButton_wisper.ButtonBackColor = Color.Transparent
        SiticoneButton_wisper.ButtonImage = CType(resources.GetObject("SiticoneButton_wisper.ButtonImage"), Image)
        SiticoneButton_wisper.ButtonTextLeftPadding = 0
        SiticoneButton_wisper.CanBeep = True
        SiticoneButton_wisper.CanGlow = False
        SiticoneButton_wisper.CanShake = True
        SiticoneButton_wisper.ContextMenuStripEx = Nothing
        SiticoneButton_wisper.CornerRadiusBottomLeft = 8
        SiticoneButton_wisper.CornerRadiusBottomRight = 8
        SiticoneButton_wisper.CornerRadiusTopLeft = 8
        SiticoneButton_wisper.CornerRadiusTopRight = 8
        SiticoneButton_wisper.CustomCursor = Cursors.Default
        SiticoneButton_wisper.DisabledTextColor = Color.Transparent
        SiticoneButton_wisper.EnableLongPress = False
        SiticoneButton_wisper.EnablePressAnimation = True
        SiticoneButton_wisper.EnableRippleEffect = True
        SiticoneButton_wisper.EnableShadow = False
        SiticoneButton_wisper.EnableTextWrapping = False
        SiticoneButton_wisper.Font = New Font("Segoe UI", 9F)
        SiticoneButton_wisper.GlowColor = Color.FromArgb(CByte(30), CByte(110), CByte(178), CByte(230))
        SiticoneButton_wisper.GlowIntensity = 100
        SiticoneButton_wisper.GlowRadius = 20F
        SiticoneButton_wisper.GradientBackground = False
        SiticoneButton_wisper.GradientColor = Color.FromArgb(CByte(255), CByte(77), CByte(146))
        SiticoneButton_wisper.GradientMode = Drawing2D.LinearGradientMode.ForwardDiagonal
        SiticoneButton_wisper.HintText = Nothing
        SiticoneButton_wisper.HoverBackColor = Color.WhiteSmoke
        SiticoneButton_wisper.HoverFontStyle = FontStyle.Regular
        SiticoneButton_wisper.HoverTextColor = Color.White
        SiticoneButton_wisper.HoverTransitionDuration = 250
        SiticoneButton_wisper.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_wisper.ImagePadding = 5
        SiticoneButton_wisper.ImageSize = New Size(32, 32)
        SiticoneButton_wisper.IsRadial = False
        SiticoneButton_wisper.IsReadOnly = False
        SiticoneButton_wisper.IsToggleButton = False
        SiticoneButton_wisper.IsToggled = False
        SiticoneButton_wisper.Location = New Point(108, 1)
        SiticoneButton_wisper.LongPressDurationMS = 1000
        SiticoneButton_wisper.Name = "SiticoneButton_wisper"
        SiticoneButton_wisper.NormalFontStyle = FontStyle.Regular
        SiticoneButton_wisper.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_wisper.ParticleCount = 15
        SiticoneButton_wisper.PressAnimationScale = 0.97F
        SiticoneButton_wisper.PressedBackColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_wisper.PressedFontStyle = FontStyle.Regular
        SiticoneButton_wisper.PressTransitionDuration = 150
        SiticoneButton_wisper.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_wisper.RippleColor = Color.White
        SiticoneButton_wisper.RippleOpacity = 0.2F
        SiticoneButton_wisper.RippleRadiusMultiplier = 0.6F
        SiticoneButton_wisper.ShadowBlur = 5
        SiticoneButton_wisper.ShadowColor = Color.FromArgb(CByte(50), CByte(0), CByte(64), CByte(128))
        SiticoneButton_wisper.ShadowOffset = New Point(0, 2)
        SiticoneButton_wisper.ShakeDuration = 500
        SiticoneButton_wisper.ShakeIntensity = 5
        SiticoneButton_wisper.Size = New Size(32, 32)
        SiticoneButton_wisper.TabIndex = 54
        SiticoneButton_wisper.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_wisper.TextColor = Color.White
        SiticoneButton_wisper.TooltipText = "Add Live Audio Transcript to Prompt Content"
        SiticoneButton_wisper.UseAdvancedRendering = True
        SiticoneButton_wisper.UseParticles = False
        ' 
        ' SiticoneButton_audio
        ' 
        SiticoneButton_audio.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_audio.AccessibleName = ""
        SiticoneButton_audio.AutoSizeBasedOnText = False
        SiticoneButton_audio.BackColor = Color.Transparent
        SiticoneButton_audio.BadgeBackColor = Color.Red
        SiticoneButton_audio.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_audio.BadgeValue = 0
        SiticoneButton_audio.BadgeValueForeColor = Color.White
        SiticoneButton_audio.BorderColor = Color.Transparent
        SiticoneButton_audio.BorderWidth = 2
        SiticoneButton_audio.ButtonBackColor = Color.Transparent
        SiticoneButton_audio.ButtonImage = CType(resources.GetObject("SiticoneButton_audio.ButtonImage"), Image)
        SiticoneButton_audio.ButtonTextLeftPadding = 0
        SiticoneButton_audio.CanBeep = True
        SiticoneButton_audio.CanGlow = False
        SiticoneButton_audio.CanShake = True
        SiticoneButton_audio.ContextMenuStripEx = Nothing
        SiticoneButton_audio.CornerRadiusBottomLeft = 8
        SiticoneButton_audio.CornerRadiusBottomRight = 8
        SiticoneButton_audio.CornerRadiusTopLeft = 8
        SiticoneButton_audio.CornerRadiusTopRight = 8
        SiticoneButton_audio.CustomCursor = Cursors.Default
        SiticoneButton_audio.DisabledTextColor = Color.Transparent
        SiticoneButton_audio.EnableLongPress = False
        SiticoneButton_audio.EnablePressAnimation = True
        SiticoneButton_audio.EnableRippleEffect = True
        SiticoneButton_audio.EnableShadow = False
        SiticoneButton_audio.EnableTextWrapping = False
        SiticoneButton_audio.Font = New Font("Segoe UI", 9F)
        SiticoneButton_audio.GlowColor = Color.FromArgb(CByte(30), CByte(110), CByte(178), CByte(230))
        SiticoneButton_audio.GlowIntensity = 100
        SiticoneButton_audio.GlowRadius = 20F
        SiticoneButton_audio.GradientBackground = False
        SiticoneButton_audio.GradientColor = Color.FromArgb(CByte(255), CByte(77), CByte(146))
        SiticoneButton_audio.GradientMode = Drawing2D.LinearGradientMode.ForwardDiagonal
        SiticoneButton_audio.HintText = Nothing
        SiticoneButton_audio.HoverBackColor = Color.WhiteSmoke
        SiticoneButton_audio.HoverFontStyle = FontStyle.Regular
        SiticoneButton_audio.HoverTextColor = Color.White
        SiticoneButton_audio.HoverTransitionDuration = 250
        SiticoneButton_audio.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_audio.ImagePadding = 5
        SiticoneButton_audio.ImageSize = New Size(32, 32)
        SiticoneButton_audio.IsRadial = False
        SiticoneButton_audio.IsReadOnly = False
        SiticoneButton_audio.IsToggleButton = False
        SiticoneButton_audio.IsToggled = False
        SiticoneButton_audio.Location = New Point(70, 1)
        SiticoneButton_audio.LongPressDurationMS = 1000
        SiticoneButton_audio.Name = "SiticoneButton_audio"
        SiticoneButton_audio.NormalFontStyle = FontStyle.Regular
        SiticoneButton_audio.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_audio.ParticleCount = 15
        SiticoneButton_audio.PressAnimationScale = 0.97F
        SiticoneButton_audio.PressedBackColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_audio.PressedFontStyle = FontStyle.Regular
        SiticoneButton_audio.PressTransitionDuration = 150
        SiticoneButton_audio.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_audio.RippleColor = Color.White
        SiticoneButton_audio.RippleOpacity = 0.2F
        SiticoneButton_audio.RippleRadiusMultiplier = 0.6F
        SiticoneButton_audio.ShadowBlur = 5
        SiticoneButton_audio.ShadowColor = Color.FromArgb(CByte(50), CByte(0), CByte(64), CByte(128))
        SiticoneButton_audio.ShadowOffset = New Point(0, 2)
        SiticoneButton_audio.ShakeDuration = 500
        SiticoneButton_audio.ShakeIntensity = 5
        SiticoneButton_audio.Size = New Size(32, 32)
        SiticoneButton_audio.TabIndex = 53
        SiticoneButton_audio.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_audio.TextColor = Color.White
        SiticoneButton_audio.TooltipText = "Add Audio Record to Prompt Content"
        SiticoneButton_audio.UseAdvancedRendering = True
        SiticoneButton_audio.UseParticles = False
        ' 
        ' SiticoneButton_clear_prompt
        ' 
        SiticoneButton_clear_prompt.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_clear_prompt.AccessibleName = ""
        SiticoneButton_clear_prompt.AutoSizeBasedOnText = False
        SiticoneButton_clear_prompt.BackColor = Color.Transparent
        SiticoneButton_clear_prompt.BadgeBackColor = Color.Red
        SiticoneButton_clear_prompt.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_clear_prompt.BadgeValue = 0
        SiticoneButton_clear_prompt.BadgeValueForeColor = Color.White
        SiticoneButton_clear_prompt.BorderColor = Color.Transparent
        SiticoneButton_clear_prompt.BorderWidth = 2
        SiticoneButton_clear_prompt.ButtonBackColor = Color.Transparent
        SiticoneButton_clear_prompt.ButtonImage = CType(resources.GetObject("SiticoneButton_clear_prompt.ButtonImage"), Image)
        SiticoneButton_clear_prompt.ButtonTextLeftPadding = 0
        SiticoneButton_clear_prompt.CanBeep = True
        SiticoneButton_clear_prompt.CanGlow = False
        SiticoneButton_clear_prompt.CanShake = True
        SiticoneButton_clear_prompt.ContextMenuStripEx = Nothing
        SiticoneButton_clear_prompt.CornerRadiusBottomLeft = 8
        SiticoneButton_clear_prompt.CornerRadiusBottomRight = 8
        SiticoneButton_clear_prompt.CornerRadiusTopLeft = 8
        SiticoneButton_clear_prompt.CornerRadiusTopRight = 8
        SiticoneButton_clear_prompt.CustomCursor = Cursors.Default
        SiticoneButton_clear_prompt.DisabledTextColor = Color.Transparent
        SiticoneButton_clear_prompt.EnableLongPress = False
        SiticoneButton_clear_prompt.EnablePressAnimation = True
        SiticoneButton_clear_prompt.EnableRippleEffect = True
        SiticoneButton_clear_prompt.EnableShadow = False
        SiticoneButton_clear_prompt.EnableTextWrapping = False
        SiticoneButton_clear_prompt.Font = New Font("Segoe UI", 9F)
        SiticoneButton_clear_prompt.GlowColor = Color.FromArgb(CByte(30), CByte(110), CByte(178), CByte(230))
        SiticoneButton_clear_prompt.GlowIntensity = 100
        SiticoneButton_clear_prompt.GlowRadius = 20F
        SiticoneButton_clear_prompt.GradientBackground = False
        SiticoneButton_clear_prompt.GradientColor = Color.FromArgb(CByte(255), CByte(77), CByte(146))
        SiticoneButton_clear_prompt.GradientMode = Drawing2D.LinearGradientMode.ForwardDiagonal
        SiticoneButton_clear_prompt.HintText = Nothing
        SiticoneButton_clear_prompt.HoverBackColor = Color.WhiteSmoke
        SiticoneButton_clear_prompt.HoverFontStyle = FontStyle.Regular
        SiticoneButton_clear_prompt.HoverTextColor = Color.White
        SiticoneButton_clear_prompt.HoverTransitionDuration = 250
        SiticoneButton_clear_prompt.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_clear_prompt.ImagePadding = 5
        SiticoneButton_clear_prompt.ImageSize = New Size(32, 32)
        SiticoneButton_clear_prompt.IsRadial = False
        SiticoneButton_clear_prompt.IsReadOnly = False
        SiticoneButton_clear_prompt.IsToggleButton = False
        SiticoneButton_clear_prompt.IsToggled = False
        SiticoneButton_clear_prompt.Location = New Point(146, 1)
        SiticoneButton_clear_prompt.LongPressDurationMS = 1000
        SiticoneButton_clear_prompt.Name = "SiticoneButton_clear_prompt"
        SiticoneButton_clear_prompt.NormalFontStyle = FontStyle.Regular
        SiticoneButton_clear_prompt.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_clear_prompt.ParticleCount = 15
        SiticoneButton_clear_prompt.PressAnimationScale = 0.97F
        SiticoneButton_clear_prompt.PressedBackColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_clear_prompt.PressedFontStyle = FontStyle.Regular
        SiticoneButton_clear_prompt.PressTransitionDuration = 150
        SiticoneButton_clear_prompt.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_clear_prompt.RippleColor = Color.White
        SiticoneButton_clear_prompt.RippleOpacity = 0.2F
        SiticoneButton_clear_prompt.RippleRadiusMultiplier = 0.6F
        SiticoneButton_clear_prompt.ShadowBlur = 5
        SiticoneButton_clear_prompt.ShadowColor = Color.FromArgb(CByte(50), CByte(0), CByte(64), CByte(128))
        SiticoneButton_clear_prompt.ShadowOffset = New Point(0, 2)
        SiticoneButton_clear_prompt.ShakeDuration = 500
        SiticoneButton_clear_prompt.ShakeIntensity = 5
        SiticoneButton_clear_prompt.Size = New Size(32, 32)
        SiticoneButton_clear_prompt.TabIndex = 52
        SiticoneButton_clear_prompt.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_clear_prompt.TextColor = Color.White
        SiticoneButton_clear_prompt.TooltipText = "Clear all Prompt Text and Content"
        SiticoneButton_clear_prompt.UseAdvancedRendering = True
        SiticoneButton_clear_prompt.UseParticles = False
        ' 
        ' SiticonePlayPauseButton_request
        ' 
        SiticonePlayPauseButton_request.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        SiticonePlayPauseButton_request.BackgroundEndColor = Color.LightGray
        SiticonePlayPauseButton_request.BackgroundStartColor = Color.LightGray
        SiticonePlayPauseButton_request.BorderEndColor = Color.LightGray
        SiticonePlayPauseButton_request.BorderStartColor = Color.LightGray
        SiticonePlayPauseButton_request.BorderWidth = 0F
        SiticonePlayPauseButton_request.BottomLeftRadius = 2
        SiticonePlayPauseButton_request.BottomRightRadius = 2
        SiticonePlayPauseButton_request.Enabled = False
        SiticonePlayPauseButton_request.ForeColor = Color.LightGray
        SiticonePlayPauseButton_request.HoverColor = SystemColors.HotTrack
        SiticonePlayPauseButton_request.IconColor = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticonePlayPauseButton_request.IconPadding = 0
        SiticonePlayPauseButton_request.IconScale = 0.6F
        SiticonePlayPauseButton_request.Location = New Point(1477, 0)
        SiticonePlayPauseButton_request.MaximumSize = New Size(200, 200)
        SiticonePlayPauseButton_request.MinimumSize = New Size(10, 10)
        SiticonePlayPauseButton_request.Name = "SiticonePlayPauseButton_request"
        SiticonePlayPauseButton_request.PlayProgress = 0.5F
        SiticonePlayPauseButton_request.ProgressColor = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticonePlayPauseButton_request.RadialBackgroundDesign = True
        SiticonePlayPauseButton_request.Size = New Size(36, 36)
        SiticonePlayPauseButton_request.StrokeWidth = 3F
        SiticonePlayPauseButton_request.TabIndex = 1
        LayoutState2.Location = New Point(3, 3)
        LayoutState2.Size = New Size(36, 36)
        LayoutState2.Visible = True
        SiticonePlayPauseButton_request.Tag = LayoutState2
        SiticonePlayPauseButton_request.TopLeftRadius = 2
        SiticonePlayPauseButton_request.TopRightRadius = 2
        ' 
        ' SiticoneButton_screenshot
        ' 
        SiticoneButton_screenshot.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_screenshot.AccessibleName = ""
        SiticoneButton_screenshot.AutoSizeBasedOnText = False
        SiticoneButton_screenshot.BackColor = Color.Transparent
        SiticoneButton_screenshot.BadgeBackColor = Color.Red
        SiticoneButton_screenshot.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_screenshot.BadgeValue = 0
        SiticoneButton_screenshot.BadgeValueForeColor = Color.White
        SiticoneButton_screenshot.BorderColor = Color.Transparent
        SiticoneButton_screenshot.BorderWidth = 2
        SiticoneButton_screenshot.ButtonBackColor = Color.Transparent
        SiticoneButton_screenshot.ButtonImage = My.Resources.Resource_pic.screenshot_32
        SiticoneButton_screenshot.ButtonTextLeftPadding = 0
        SiticoneButton_screenshot.CanBeep = True
        SiticoneButton_screenshot.CanGlow = False
        SiticoneButton_screenshot.CanShake = True
        SiticoneButton_screenshot.ContextMenuStripEx = Nothing
        SiticoneButton_screenshot.CornerRadiusBottomLeft = 8
        SiticoneButton_screenshot.CornerRadiusBottomRight = 8
        SiticoneButton_screenshot.CornerRadiusTopLeft = 8
        SiticoneButton_screenshot.CornerRadiusTopRight = 8
        SiticoneButton_screenshot.CustomCursor = Cursors.Default
        SiticoneButton_screenshot.DisabledTextColor = Color.Transparent
        SiticoneButton_screenshot.EnableLongPress = False
        SiticoneButton_screenshot.EnablePressAnimation = True
        SiticoneButton_screenshot.EnableRippleEffect = True
        SiticoneButton_screenshot.EnableShadow = False
        SiticoneButton_screenshot.EnableTextWrapping = False
        SiticoneButton_screenshot.Font = New Font("Segoe UI", 9F)
        SiticoneButton_screenshot.GlowColor = Color.FromArgb(CByte(30), CByte(110), CByte(178), CByte(230))
        SiticoneButton_screenshot.GlowIntensity = 100
        SiticoneButton_screenshot.GlowRadius = 20F
        SiticoneButton_screenshot.GradientBackground = False
        SiticoneButton_screenshot.GradientColor = Color.FromArgb(CByte(255), CByte(77), CByte(146))
        SiticoneButton_screenshot.GradientMode = Drawing2D.LinearGradientMode.ForwardDiagonal
        SiticoneButton_screenshot.HintText = Nothing
        SiticoneButton_screenshot.HoverBackColor = Color.WhiteSmoke
        SiticoneButton_screenshot.HoverFontStyle = FontStyle.Regular
        SiticoneButton_screenshot.HoverTextColor = Color.White
        SiticoneButton_screenshot.HoverTransitionDuration = 250
        SiticoneButton_screenshot.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_screenshot.ImagePadding = 5
        SiticoneButton_screenshot.ImageSize = New Size(32, 32)
        SiticoneButton_screenshot.IsRadial = False
        SiticoneButton_screenshot.IsReadOnly = False
        SiticoneButton_screenshot.IsToggleButton = False
        SiticoneButton_screenshot.IsToggled = False
        SiticoneButton_screenshot.Location = New Point(32, 1)
        SiticoneButton_screenshot.LongPressDurationMS = 1000
        SiticoneButton_screenshot.Name = "SiticoneButton_screenshot"
        SiticoneButton_screenshot.NormalFontStyle = FontStyle.Regular
        SiticoneButton_screenshot.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_screenshot.ParticleCount = 15
        SiticoneButton_screenshot.PressAnimationScale = 0.97F
        SiticoneButton_screenshot.PressedBackColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_screenshot.PressedFontStyle = FontStyle.Regular
        SiticoneButton_screenshot.PressTransitionDuration = 150
        SiticoneButton_screenshot.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_screenshot.RippleColor = Color.White
        SiticoneButton_screenshot.RippleOpacity = 0.2F
        SiticoneButton_screenshot.RippleRadiusMultiplier = 0.6F
        SiticoneButton_screenshot.ShadowBlur = 5
        SiticoneButton_screenshot.ShadowColor = Color.FromArgb(CByte(50), CByte(0), CByte(64), CByte(128))
        SiticoneButton_screenshot.ShadowOffset = New Point(0, 2)
        SiticoneButton_screenshot.ShakeDuration = 500
        SiticoneButton_screenshot.ShakeIntensity = 5
        SiticoneButton_screenshot.Size = New Size(32, 32)
        SiticoneButton_screenshot.TabIndex = 16
        SiticoneButton_screenshot.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_screenshot.TextColor = Color.White
        SiticoneButton_screenshot.TooltipText = "Add Screenshot to Prompt Content"
        SiticoneButton_screenshot.UseAdvancedRendering = True
        SiticoneButton_screenshot.UseParticles = False
        ' 
        ' SiticoneButton_timing
        ' 
        SiticoneButton_timing.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_timing.AccessibleName = ""
        SiticoneButton_timing.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        SiticoneButton_timing.AutoSizeBasedOnText = False
        SiticoneButton_timing.BackColor = Color.Transparent
        SiticoneButton_timing.BadgeBackColor = Color.Red
        SiticoneButton_timing.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_timing.BadgeValue = 0
        SiticoneButton_timing.BadgeValueForeColor = Color.White
        SiticoneButton_timing.BorderColor = Color.Transparent
        SiticoneButton_timing.BorderWidth = 2
        SiticoneButton_timing.ButtonBackColor = Color.Transparent
        SiticoneButton_timing.ButtonImage = My.Resources.Resource_pic.statistics_32
        SiticoneButton_timing.ButtonTextLeftPadding = 0
        SiticoneButton_timing.CanBeep = True
        SiticoneButton_timing.CanGlow = False
        SiticoneButton_timing.CanShake = True
        SiticoneButton_timing.ContextMenuStripEx = Nothing
        SiticoneButton_timing.CornerRadiusBottomLeft = 8
        SiticoneButton_timing.CornerRadiusBottomRight = 8
        SiticoneButton_timing.CornerRadiusTopLeft = 8
        SiticoneButton_timing.CornerRadiusTopRight = 8
        SiticoneButton_timing.CustomCursor = Cursors.Default
        SiticoneButton_timing.DisabledTextColor = Color.Transparent
        SiticoneButton_timing.Enabled = False
        SiticoneButton_timing.EnableLongPress = False
        SiticoneButton_timing.EnablePressAnimation = True
        SiticoneButton_timing.EnableRippleEffect = True
        SiticoneButton_timing.EnableShadow = False
        SiticoneButton_timing.EnableTextWrapping = False
        SiticoneButton_timing.Font = New Font("Segoe UI", 9F)
        SiticoneButton_timing.GlowColor = Color.FromArgb(CByte(30), CByte(110), CByte(178), CByte(230))
        SiticoneButton_timing.GlowIntensity = 100
        SiticoneButton_timing.GlowRadius = 20F
        SiticoneButton_timing.GradientBackground = False
        SiticoneButton_timing.GradientColor = Color.FromArgb(CByte(255), CByte(77), CByte(146))
        SiticoneButton_timing.GradientMode = Drawing2D.LinearGradientMode.ForwardDiagonal
        SiticoneButton_timing.HintText = Nothing
        SiticoneButton_timing.HoverBackColor = Color.WhiteSmoke
        SiticoneButton_timing.HoverFontStyle = FontStyle.Regular
        SiticoneButton_timing.HoverTextColor = Color.White
        SiticoneButton_timing.HoverTransitionDuration = 250
        SiticoneButton_timing.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_timing.ImagePadding = 5
        SiticoneButton_timing.ImageSize = New Size(32, 32)
        SiticoneButton_timing.IsRadial = False
        SiticoneButton_timing.IsReadOnly = False
        SiticoneButton_timing.IsToggleButton = False
        SiticoneButton_timing.IsToggled = False
        SiticoneButton_timing.Location = New Point(1353, 1)
        SiticoneButton_timing.LongPressDurationMS = 1000
        SiticoneButton_timing.Name = "SiticoneButton_timing"
        SiticoneButton_timing.NormalFontStyle = FontStyle.Regular
        SiticoneButton_timing.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_timing.ParticleCount = 15
        SiticoneButton_timing.PressAnimationScale = 0.97F
        SiticoneButton_timing.PressedBackColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_timing.PressedFontStyle = FontStyle.Regular
        SiticoneButton_timing.PressTransitionDuration = 150
        SiticoneButton_timing.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_timing.RippleColor = Color.White
        SiticoneButton_timing.RippleOpacity = 0.2F
        SiticoneButton_timing.RippleRadiusMultiplier = 0.6F
        SiticoneButton_timing.ShadowBlur = 5
        SiticoneButton_timing.ShadowColor = Color.FromArgb(CByte(50), CByte(0), CByte(64), CByte(128))
        SiticoneButton_timing.ShadowOffset = New Point(0, 2)
        SiticoneButton_timing.ShakeDuration = 500
        SiticoneButton_timing.ShakeIntensity = 5
        SiticoneButton_timing.Size = New Size(32, 32)
        SiticoneButton_timing.TabIndex = 39
        SiticoneButton_timing.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_timing.TextColor = Color.White
        SiticoneButton_timing.TooltipText = "Show Statistics"
        SiticoneButton_timing.UseAdvancedRendering = True
        SiticoneButton_timing.UseParticles = False
        ' 
        ' SiticoneButton_show_thinking
        ' 
        SiticoneButton_show_thinking.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_show_thinking.AccessibleName = ""
        SiticoneButton_show_thinking.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        SiticoneButton_show_thinking.AutoSizeBasedOnText = False
        SiticoneButton_show_thinking.BackColor = Color.Transparent
        SiticoneButton_show_thinking.BadgeBackColor = Color.Red
        SiticoneButton_show_thinking.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_show_thinking.BadgeValue = 0
        SiticoneButton_show_thinking.BadgeValueForeColor = Color.White
        SiticoneButton_show_thinking.BorderColor = Color.Transparent
        SiticoneButton_show_thinking.BorderWidth = 2
        SiticoneButton_show_thinking.ButtonBackColor = Color.Transparent
        SiticoneButton_show_thinking.ButtonImage = My.Resources.Resource_pic.think_32
        SiticoneButton_show_thinking.ButtonTextLeftPadding = 0
        SiticoneButton_show_thinking.CanBeep = True
        SiticoneButton_show_thinking.CanGlow = False
        SiticoneButton_show_thinking.CanShake = True
        SiticoneButton_show_thinking.ContextMenuStripEx = Nothing
        SiticoneButton_show_thinking.CornerRadiusBottomLeft = 8
        SiticoneButton_show_thinking.CornerRadiusBottomRight = 8
        SiticoneButton_show_thinking.CornerRadiusTopLeft = 8
        SiticoneButton_show_thinking.CornerRadiusTopRight = 8
        SiticoneButton_show_thinking.CustomCursor = Cursors.Default
        SiticoneButton_show_thinking.DisabledTextColor = Color.Transparent
        SiticoneButton_show_thinking.Enabled = False
        SiticoneButton_show_thinking.EnableLongPress = False
        SiticoneButton_show_thinking.EnablePressAnimation = True
        SiticoneButton_show_thinking.EnableRippleEffect = True
        SiticoneButton_show_thinking.EnableShadow = False
        SiticoneButton_show_thinking.EnableTextWrapping = False
        SiticoneButton_show_thinking.Font = New Font("Segoe UI", 9F)
        SiticoneButton_show_thinking.GlowColor = Color.FromArgb(CByte(30), CByte(110), CByte(178), CByte(230))
        SiticoneButton_show_thinking.GlowIntensity = 100
        SiticoneButton_show_thinking.GlowRadius = 20F
        SiticoneButton_show_thinking.GradientBackground = False
        SiticoneButton_show_thinking.GradientColor = Color.FromArgb(CByte(255), CByte(77), CByte(146))
        SiticoneButton_show_thinking.GradientMode = Drawing2D.LinearGradientMode.ForwardDiagonal
        SiticoneButton_show_thinking.HintText = Nothing
        SiticoneButton_show_thinking.HoverBackColor = Color.WhiteSmoke
        SiticoneButton_show_thinking.HoverFontStyle = FontStyle.Regular
        SiticoneButton_show_thinking.HoverTextColor = Color.White
        SiticoneButton_show_thinking.HoverTransitionDuration = 250
        SiticoneButton_show_thinking.ImageAlign = ContentAlignment.MiddleCenter
        SiticoneButton_show_thinking.ImagePadding = 5
        SiticoneButton_show_thinking.ImageSize = New Size(32, 32)
        SiticoneButton_show_thinking.IsRadial = False
        SiticoneButton_show_thinking.IsReadOnly = False
        SiticoneButton_show_thinking.IsToggleButton = False
        SiticoneButton_show_thinking.IsToggled = False
        SiticoneButton_show_thinking.Location = New Point(1389, 1)
        SiticoneButton_show_thinking.LongPressDurationMS = 1000
        SiticoneButton_show_thinking.Name = "SiticoneButton_show_thinking"
        SiticoneButton_show_thinking.NormalFontStyle = FontStyle.Regular
        SiticoneButton_show_thinking.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_show_thinking.ParticleCount = 15
        SiticoneButton_show_thinking.PressAnimationScale = 0.97F
        SiticoneButton_show_thinking.PressedBackColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_show_thinking.PressedFontStyle = FontStyle.Regular
        SiticoneButton_show_thinking.PressTransitionDuration = 150
        SiticoneButton_show_thinking.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_show_thinking.RippleColor = Color.White
        SiticoneButton_show_thinking.RippleOpacity = 0.2F
        SiticoneButton_show_thinking.RippleRadiusMultiplier = 0.6F
        SiticoneButton_show_thinking.ShadowBlur = 5
        SiticoneButton_show_thinking.ShadowColor = Color.FromArgb(CByte(50), CByte(0), CByte(64), CByte(128))
        SiticoneButton_show_thinking.ShadowOffset = New Point(0, 2)
        SiticoneButton_show_thinking.ShakeDuration = 500
        SiticoneButton_show_thinking.ShakeIntensity = 5
        SiticoneButton_show_thinking.Size = New Size(32, 32)
        SiticoneButton_show_thinking.TabIndex = 38
        SiticoneButton_show_thinking.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_show_thinking.TextColor = Color.White
        SiticoneButton_show_thinking.TooltipText = "Show Thinking"
        SiticoneButton_show_thinking.UseAdvancedRendering = True
        SiticoneButton_show_thinking.UseParticles = False
        ' 
        ' SiticoneFlowPanel_prompt_filecontent
        ' 
        SiticoneFlowPanel_prompt_filecontent.AutoSize = True
        SiticoneFlowPanel_prompt_filecontent.Dock = DockStyle.Top
        SiticoneFlowPanel_prompt_filecontent.EnableAnimations = True
        SiticoneFlowPanel_prompt_filecontent.EnableAutoScale = True
        SiticoneFlowPanel_prompt_filecontent.EnableDragDrop = False
        SiticoneFlowPanel_prompt_filecontent.EnableLayoutCaching = True
        SiticoneFlowPanel_prompt_filecontent.EnableSmoothScrolling = True
        SiticoneFlowPanel_prompt_filecontent.EnableSnapToGrid = False
        SiticoneFlowPanel_prompt_filecontent.EnableTransparency = False
        SiticoneFlowPanel_prompt_filecontent.EnableVirtualization = False
        SiticoneFlowPanel_prompt_filecontent.EnableWrapping = True
        SiticoneFlowPanel_prompt_filecontent.GridSize = 8
        SiticoneFlowPanel_prompt_filecontent.IsTrackingTheme = False
        SiticoneFlowPanel_prompt_filecontent.ItemSpacing = 5
        SiticoneFlowPanel_prompt_filecontent.Location = New Point(10, 46)
        SiticoneFlowPanel_prompt_filecontent.Name = "SiticoneFlowPanel_prompt_filecontent"
        SiticoneFlowPanel_prompt_filecontent.Size = New Size(1513, 0)
        SiticoneFlowPanel_prompt_filecontent.TabIndex = 0
        SiticoneFlowPanel_prompt_filecontent.VirtualizationThreshold = 100
        ' 
        ' SiticoneLabel_default
        ' 
        SiticoneLabel_default.BackColor = Color.Transparent
        SiticoneLabel_default.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_default.Location = New Point(1240, 0)
        SiticoneLabel_default.Name = "SiticoneLabel_default"
        SiticoneLabel_default.Size = New Size(146, 21)
        SiticoneLabel_default.TabIndex = 36
        SiticoneLabel_default.Text = "Load Default Setting:"
        ' 
        ' SiticoneLabel_test
        ' 
        SiticoneLabel_test.BackColor = Color.Transparent
        SiticoneLabel_test.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_test.Location = New Point(1133, 0)
        SiticoneLabel_test.Name = "SiticoneLabel_test"
        SiticoneLabel_test.Size = New Size(89, 21)
        SiticoneLabel_test.TabIndex = 52
        SiticoneLabel_test.Text = "Bypass Test:"
        SiticoneLabel_test.Visible = False
        ' 
        ' SiticoneNavbar_tab
        ' 
        SiticoneNavbar_tab.AnimationDuration = 160
        SiticoneNavbar_tab.BackColor = Color.Transparent
        SiticoneNavbar_tab.BackgroundImageLayout = ImageLayout.None
        SiticoneNavbar_tab.ButtonBorderColor = Color.Transparent
        SiticoneNavbar_tab.ButtonBorderWidth = 3
        SiticoneNavbar_tab.ButtonImage = Nothing
        SiticoneNavbar_tab.ButtonInnerMargin = 2
        SiticoneNavbar_tab.ButtonPadding = New Padding(6, 10, 6, 10)
        SiticoneNavbar_tab.ButtonPressColor = Color.FromArgb(CByte(0), CByte(0), CByte(0))
        SiticoneNavbar_tab.ButtonSpacing = 10
        SiticoneNavbar_tab.ButtonStyle = SiticoneNetCoreUI.NavBarStyle.MaterialTabs
        SiticoneNavbar_tab.CollapseButtonBackColor = Color.White
        SiticoneNavbar_tab.CollapseButtonForeColor = SystemColors.Highlight
        SiticoneNavbar_tab.CollapsedIconSize = 32
        SiticoneNavbar_tab.CollapsedWidth = 70
        SiticoneNavbar_tab.DisabledButtonForeColor = Color.DarkGray
        SiticoneNavbar_tab.Dock = DockStyle.Left
        SiticoneNavbar_tab.ExpandedWidth = 170
        SiticoneNavbar_tab.FocusedButtonBorderColor = Color.DodgerBlue
        SiticoneNavbar_tab.Font = New Font("Segoe UI", 9F)
        SiticoneNavbar_tab.GradientEndColor = Color.FromArgb(CByte(0), CByte(180), CByte(240))
        SiticoneNavbar_tab.GradientStartColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        SiticoneNavbar_tab.HeaderTitle = " "
        SiticoneNavbar_tab.HeaderTitleBackColor = Color.Transparent
        SiticoneNavbar_tab.HeaderTitleFont = New Font("Segoe UI Light", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        SiticoneNavbar_tab.HeaderTitleForeColor = Color.Black
        SiticoneNavbar_tab.HeaderTitleHeight = 20
        SiticoneNavbar_tab.HeaderTitlePadding = New Padding(0, 10, 10, 10)
        SiticoneNavbar_tab.HoverButtonBorderColor = Color.Gray
        SiticoneNavbar_tab.IndicatorCornerRadius = 9
        SiticoneNavbar_tab.IndicatorGradientEndColor = Color.FromArgb(CByte(0), CByte(180), CByte(240))
        SiticoneNavbar_tab.IndicatorGradientStartColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        SiticoneNavbar_tab.IsCollapsed = True
        NavBarItem2.BackColor = Color.Empty
        NavBarItem2.BorderColor = Color.Empty
        NavBarItem2.ForeColor = Color.Empty
        NavBarItem2.PressBackColor = Color.Empty
        NavBarItem2.SelectedBackColor = Color.Empty
        NavBarItem2.SelectedBorderColor = Color.Empty
        NavBarItem2.SelectedForeColor = Color.Empty
        NavBarItem2.Text = "Button 1"
        SiticoneNavbar_tab.Items.Add(NavBarItem2)
        SiticoneNavbar_tab.Location = New Point(0, 0)
        SiticoneNavbar_tab.MaterialTabSelectedIndicatorColor = SystemColors.Highlight
        SiticoneNavbar_tab.MaxButtonHeight = 60
        SiticoneNavbar_tab.MinimumHeight = 100
        SiticoneNavbar_tab.Name = "SiticoneNavbar_tab"
        SiticoneNavbar_tab.PreserveButtonSizes = False
        SiticoneNavbar_tab.PressButtonBorderColor = Color.DarkGray
        SiticoneNavbar_tab.RippleEffectNavColor = Color.LightGray
        SiticoneNavbar_tab.SelectedButtonBackColor = Color.FromArgb(CByte(70), CByte(70), CByte(70))
        SiticoneNavbar_tab.SelectedButtonBorderColor = Color.Black
        SiticoneNavbar_tab.SelectedButtonForeColor = Color.Black
        SiticoneNavbar_tab.SelectedIndex = 0
        SiticoneNavbar_tab.SelectedIndicatorSideColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneNavbar_tab.SelectedIndicatorThickness = 3
        SiticoneNavbar_tab.SelectedItem = NavBarItem2
        SiticoneNavbar_tab.ShowHeaderTitle = True
        SiticoneNavbar_tab.ShowTitleSections = False
        SiticoneNavbar_tab.ShowTitleSeparator = True
        SiticoneNavbar_tab.SidebarBackColor = Color.Transparent
        SiticoneNavbar_tab.SidebarCollapseButtonSize = 16
        SiticoneNavbar_tab.Size = New Size(70, 702)
        SiticoneNavbar_tab.TabIndex = 60
        SiticoneNavbar_tab.TitleSeparatorColor = Color.Gray
        SiticoneNavbar_tab.UnselectedButtonBackColor = Color.Transparent
        SiticoneNavbar_tab.UnselectedButtonBorderColor = Color.FromArgb(CByte(10), CByte(215), CByte(79))
        SiticoneNavbar_tab.UnselectedButtonCursor = Cursors.Default
        SiticoneNavbar_tab.UnselectedButtonForeColor = Color.DimGray
        SiticoneNavbar_tab.UnselectedButtonHoverColor = Color.FromArgb(CByte(0), CByte(0), CByte(0))
        SiticoneNavbar_tab.UnselectedTabIndicatorColor = Color.LightGray
        SiticoneNavbar_tab.UseGradientIndicator = True
        ' 
        ' SiticonePanel_dock
        ' 
        SiticonePanel_dock.AcrylicTintColor = Color.FromArgb(CByte(128), CByte(255), CByte(255), CByte(255))
        SiticonePanel_dock.BackColor = Color.Transparent
        SiticonePanel_dock.BorderAlignment = Drawing2D.PenAlignment.Center
        SiticonePanel_dock.BorderDashPattern = Nothing
        SiticonePanel_dock.BorderGradientEndColor = Color.Purple
        SiticonePanel_dock.BorderGradientStartColor = Color.Blue
        SiticonePanel_dock.BorderThickness = 2F
        SiticonePanel_dock.Controls.Add(SiticonePanel_dockright)
        SiticonePanel_dock.Controls.Add(SiticoneNavbar_tab)
        SiticonePanel_dock.CornerRadiusBottomLeft = 10F
        SiticonePanel_dock.CornerRadiusBottomRight = 10F
        SiticonePanel_dock.CornerRadiusTopLeft = 10F
        SiticonePanel_dock.CornerRadiusTopRight = 10F
        SiticonePanel_dock.Dock = DockStyle.Fill
        SiticonePanel_dock.EnableAcrylicEffect = False
        SiticonePanel_dock.EnableMicaEffect = False
        SiticonePanel_dock.EnableRippleEffect = False
        SiticonePanel_dock.FillColor = Color.Transparent
        SiticonePanel_dock.GradientColors = New Color() {Color.White, Color.LightGray, Color.Gray}
        SiticonePanel_dock.GradientPositions = New Single() {0F, 0.5F, 1F}
        SiticonePanel_dock.Location = New Point(5, 106)
        SiticonePanel_dock.Name = "SiticonePanel_dock"
        SiticonePanel_dock.PatternStyle = Drawing2D.HatchStyle.Max
        SiticonePanel_dock.RippleAlpha = 50
        SiticonePanel_dock.RippleAlphaDecrement = 3
        SiticonePanel_dock.RippleColor = Color.FromArgb(CByte(50), CByte(255), CByte(255), CByte(255))
        SiticonePanel_dock.RippleMaxSize = 600F
        SiticonePanel_dock.RippleSpeed = 15F
        SiticonePanel_dock.ShowBorder = False
        SiticonePanel_dock.Size = New Size(1533, 702)
        SiticonePanel_dock.TabIndex = 61
        SiticonePanel_dock.TabStop = True
        SiticonePanel_dock.TrackSystemTheme = False
        SiticonePanel_dock.UseBorderGradient = False
        SiticonePanel_dock.UseMultiGradient = False
        SiticonePanel_dock.UsePatternTexture = False
        SiticonePanel_dock.UseRadialGradient = False
        ' 
        ' SiticonePanel_dockright
        ' 
        SiticonePanel_dockright.AcrylicTintColor = Color.FromArgb(CByte(128), CByte(255), CByte(255), CByte(255))
        SiticonePanel_dockright.BackColor = Color.Transparent
        SiticonePanel_dockright.BorderAlignment = Drawing2D.PenAlignment.Center
        SiticonePanel_dockright.BorderDashPattern = Nothing
        SiticonePanel_dockright.BorderGradientEndColor = Color.Purple
        SiticonePanel_dockright.BorderGradientStartColor = Color.Blue
        SiticonePanel_dockright.BorderThickness = 2F
        SiticonePanel_dockright.Controls.Add(SiticoneTabControl_tab)
        SiticonePanel_dockright.CornerRadiusBottomLeft = 10F
        SiticonePanel_dockright.CornerRadiusBottomRight = 10F
        SiticonePanel_dockright.CornerRadiusTopLeft = 10F
        SiticonePanel_dockright.CornerRadiusTopRight = 10F
        SiticonePanel_dockright.Dock = DockStyle.Fill
        SiticonePanel_dockright.EnableAcrylicEffect = False
        SiticonePanel_dockright.EnableMicaEffect = False
        SiticonePanel_dockright.EnableRippleEffect = False
        SiticonePanel_dockright.FillColor = Color.Transparent
        SiticonePanel_dockright.GradientColors = New Color() {Color.White, Color.LightGray, Color.Gray}
        SiticonePanel_dockright.GradientPositions = New Single() {0F, 0.5F, 1F}
        SiticonePanel_dockright.Location = New Point(70, 0)
        SiticonePanel_dockright.Name = "SiticonePanel_dockright"
        SiticonePanel_dockright.PatternStyle = Drawing2D.HatchStyle.Max
        SiticonePanel_dockright.RippleAlpha = 50
        SiticonePanel_dockright.RippleAlphaDecrement = 3
        SiticonePanel_dockright.RippleColor = Color.FromArgb(CByte(50), CByte(255), CByte(255), CByte(255))
        SiticonePanel_dockright.RippleMaxSize = 600F
        SiticonePanel_dockright.RippleSpeed = 15F
        SiticonePanel_dockright.ShowBorder = False
        SiticonePanel_dockright.Size = New Size(1463, 702)
        SiticonePanel_dockright.TabIndex = 61
        SiticonePanel_dockright.TabStop = True
        SiticonePanel_dockright.TrackSystemTheme = False
        SiticonePanel_dockright.UseBorderGradient = False
        SiticonePanel_dockright.UseMultiGradient = False
        SiticonePanel_dockright.UsePatternTexture = False
        SiticonePanel_dockright.UseRadialGradient = False
        ' 
        ' SiticonePanel_Header
        ' 
        SiticonePanel_Header.AcrylicTintColor = Color.FromArgb(CByte(128), CByte(255), CByte(255), CByte(255))
        SiticonePanel_Header.BackColor = Color.Transparent
        SiticonePanel_Header.BorderAlignment = Drawing2D.PenAlignment.Center
        SiticonePanel_Header.BorderDashPattern = Nothing
        SiticonePanel_Header.BorderGradientEndColor = Color.LightSlateGray
        SiticonePanel_Header.BorderGradientStartColor = Color.SteelBlue
        SiticonePanel_Header.BorderThickness = 2F
        SiticonePanel_Header.Controls.Add(SiticoneButton_chat_save)
        SiticonePanel_Header.Controls.Add(SiticoneButton_chat_load)
        SiticonePanel_Header.Controls.Add(SiticoneButton_nav_clear)
        SiticonePanel_Header.Controls.Add(SiticoneButton_LLM)
        SiticonePanel_Header.Controls.Add(SiticoneButton_nav_r)
        SiticonePanel_Header.Controls.Add(SiticoneButton_nav_l)
        SiticonePanel_Header.Controls.Add(SiticoneButton_hamburg)
        SiticonePanel_Header.Controls.Add(SiticoneButton4_close1)
        SiticonePanel_Header.Controls.Add(SiticoneButton_max1)
        SiticonePanel_Header.Controls.Add(SiticoneButton_min1)
        SiticonePanel_Header.Controls.Add(SiticoneDragForm_Header)
        SiticonePanel_Header.CornerRadiusBottomLeft = 0F
        SiticonePanel_Header.CornerRadiusBottomRight = 0F
        SiticonePanel_Header.CornerRadiusTopLeft = 0F
        SiticonePanel_Header.CornerRadiusTopRight = 0F
        SiticonePanel_Header.Dock = DockStyle.Top
        SiticonePanel_Header.EnableAcrylicEffect = False
        SiticonePanel_Header.EnableMicaEffect = False
        SiticonePanel_Header.EnableRippleEffect = False
        SiticonePanel_Header.FillColor = Color.FromArgb(CByte(13), CByte(110), CByte(253))
        SiticonePanel_Header.GradientColors = New Color() {Color.White, Color.LightGray, Color.Gray}
        SiticonePanel_Header.GradientPositions = New Single() {0F, 0.5F, 1F}
        SiticonePanel_Header.Location = New Point(5, 5)
        SiticonePanel_Header.Margin = New Padding(0)
        SiticonePanel_Header.Name = "SiticonePanel_Header"
        SiticonePanel_Header.PatternStyle = Drawing2D.HatchStyle.Max
        SiticonePanel_Header.RippleAlpha = 50
        SiticonePanel_Header.RippleAlphaDecrement = 3
        SiticonePanel_Header.RippleColor = Color.FromArgb(CByte(50), CByte(255), CByte(255), CByte(255))
        SiticonePanel_Header.RippleMaxSize = 600F
        SiticonePanel_Header.RippleSpeed = 15F
        SiticonePanel_Header.ShowBorder = False
        SiticonePanel_Header.Size = New Size(1533, 40)
        SiticonePanel_Header.TabIndex = 24
        SiticonePanel_Header.TabStop = True
        SiticonePanel_Header.TrackSystemTheme = False
        SiticonePanel_Header.UseBorderGradient = True
        SiticonePanel_Header.UseMultiGradient = False
        SiticonePanel_Header.UsePatternTexture = False
        SiticonePanel_Header.UseRadialGradient = False
        ' 
        ' SiticoneButton_chat_save
        ' 
        SiticoneButton_chat_save.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_chat_save.AccessibleName = "Save Chat"
        SiticoneButton_chat_save.AutoSizeBasedOnText = False
        SiticoneButton_chat_save.BackColor = Color.Transparent
        SiticoneButton_chat_save.BadgeBackColor = Color.Red
        SiticoneButton_chat_save.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_chat_save.BadgeValue = 0
        SiticoneButton_chat_save.BadgeValueForeColor = Color.White
        SiticoneButton_chat_save.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_chat_save.BorderWidth = 2
        SiticoneButton_chat_save.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_chat_save.ButtonImage = Nothing
        SiticoneButton_chat_save.ButtonTextLeftPadding = 0
        SiticoneButton_chat_save.CanBeep = True
        SiticoneButton_chat_save.CanGlow = False
        SiticoneButton_chat_save.CanShake = True
        SiticoneButton_chat_save.ContextMenuStripEx = Nothing
        SiticoneButton_chat_save.CornerRadiusBottomLeft = 8
        SiticoneButton_chat_save.CornerRadiusBottomRight = 8
        SiticoneButton_chat_save.CornerRadiusTopLeft = 8
        SiticoneButton_chat_save.CornerRadiusTopRight = 8
        SiticoneButton_chat_save.CustomCursor = Cursors.Default
        SiticoneButton_chat_save.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_chat_save.EnableLongPress = False
        SiticoneButton_chat_save.EnablePressAnimation = True
        SiticoneButton_chat_save.EnableRippleEffect = True
        SiticoneButton_chat_save.EnableShadow = False
        SiticoneButton_chat_save.EnableTextWrapping = False
        SiticoneButton_chat_save.Font = New Font("Segoe UI", 9F)
        SiticoneButton_chat_save.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_chat_save.GlowIntensity = 100
        SiticoneButton_chat_save.GlowRadius = 20F
        SiticoneButton_chat_save.GradientBackground = False
        SiticoneButton_chat_save.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_chat_save.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_chat_save.HintText = Nothing
        SiticoneButton_chat_save.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_chat_save.HoverFontStyle = FontStyle.Regular
        SiticoneButton_chat_save.HoverTextColor = Color.White
        SiticoneButton_chat_save.HoverTransitionDuration = 250
        SiticoneButton_chat_save.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_chat_save.ImagePadding = 5
        SiticoneButton_chat_save.ImageSize = New Size(16, 16)
        SiticoneButton_chat_save.IsRadial = False
        SiticoneButton_chat_save.IsReadOnly = False
        SiticoneButton_chat_save.IsToggleButton = False
        SiticoneButton_chat_save.IsToggled = False
        SiticoneButton_chat_save.Location = New Point(362, 0)
        SiticoneButton_chat_save.LongPressDurationMS = 1000
        SiticoneButton_chat_save.Name = "SiticoneButton_chat_save"
        SiticoneButton_chat_save.NormalFontStyle = FontStyle.Regular
        SiticoneButton_chat_save.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_chat_save.ParticleCount = 15
        SiticoneButton_chat_save.PressAnimationScale = 0.97F
        SiticoneButton_chat_save.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_chat_save.PressedFontStyle = FontStyle.Regular
        SiticoneButton_chat_save.PressTransitionDuration = 150
        SiticoneButton_chat_save.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_chat_save.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_chat_save.RippleOpacity = 0.3F
        SiticoneButton_chat_save.RippleRadiusMultiplier = 0.6F
        SiticoneButton_chat_save.ShadowBlur = 5
        SiticoneButton_chat_save.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_chat_save.ShadowOffset = New Point(2, 2)
        SiticoneButton_chat_save.ShakeDuration = 500
        SiticoneButton_chat_save.ShakeIntensity = 5
        SiticoneButton_chat_save.Size = New Size(85, 36)
        SiticoneButton_chat_save.TabIndex = 65
        SiticoneButton_chat_save.Text = "Save Chat"
        SiticoneButton_chat_save.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_chat_save.TextColor = Color.White
        SiticoneButton_chat_save.TooltipText = "Save Chat"
        SiticoneButton_chat_save.UseAdvancedRendering = True
        SiticoneButton_chat_save.UseParticles = False
        ' 
        ' SiticoneButton_chat_load
        ' 
        SiticoneButton_chat_load.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_chat_load.AccessibleName = "Load Chat"
        SiticoneButton_chat_load.AutoSizeBasedOnText = False
        SiticoneButton_chat_load.BackColor = Color.Transparent
        SiticoneButton_chat_load.BadgeBackColor = Color.Red
        SiticoneButton_chat_load.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_chat_load.BadgeValue = 0
        SiticoneButton_chat_load.BadgeValueForeColor = Color.White
        SiticoneButton_chat_load.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_chat_load.BorderWidth = 2
        SiticoneButton_chat_load.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_chat_load.ButtonImage = Nothing
        SiticoneButton_chat_load.ButtonTextLeftPadding = 0
        SiticoneButton_chat_load.CanBeep = True
        SiticoneButton_chat_load.CanGlow = False
        SiticoneButton_chat_load.CanShake = True
        SiticoneButton_chat_load.ContextMenuStripEx = Nothing
        SiticoneButton_chat_load.CornerRadiusBottomLeft = 8
        SiticoneButton_chat_load.CornerRadiusBottomRight = 8
        SiticoneButton_chat_load.CornerRadiusTopLeft = 8
        SiticoneButton_chat_load.CornerRadiusTopRight = 8
        SiticoneButton_chat_load.CustomCursor = Cursors.Default
        SiticoneButton_chat_load.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_chat_load.EnableLongPress = False
        SiticoneButton_chat_load.EnablePressAnimation = True
        SiticoneButton_chat_load.EnableRippleEffect = True
        SiticoneButton_chat_load.EnableShadow = False
        SiticoneButton_chat_load.EnableTextWrapping = False
        SiticoneButton_chat_load.Font = New Font("Segoe UI", 9F)
        SiticoneButton_chat_load.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_chat_load.GlowIntensity = 100
        SiticoneButton_chat_load.GlowRadius = 20F
        SiticoneButton_chat_load.GradientBackground = False
        SiticoneButton_chat_load.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_chat_load.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_chat_load.HintText = Nothing
        SiticoneButton_chat_load.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_chat_load.HoverFontStyle = FontStyle.Regular
        SiticoneButton_chat_load.HoverTextColor = Color.White
        SiticoneButton_chat_load.HoverTransitionDuration = 250
        SiticoneButton_chat_load.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_chat_load.ImagePadding = 5
        SiticoneButton_chat_load.ImageSize = New Size(16, 16)
        SiticoneButton_chat_load.IsRadial = False
        SiticoneButton_chat_load.IsReadOnly = False
        SiticoneButton_chat_load.IsToggleButton = False
        SiticoneButton_chat_load.IsToggled = False
        SiticoneButton_chat_load.Location = New Point(271, 0)
        SiticoneButton_chat_load.LongPressDurationMS = 1000
        SiticoneButton_chat_load.Name = "SiticoneButton_chat_load"
        SiticoneButton_chat_load.NormalFontStyle = FontStyle.Regular
        SiticoneButton_chat_load.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_chat_load.ParticleCount = 15
        SiticoneButton_chat_load.PressAnimationScale = 0.97F
        SiticoneButton_chat_load.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_chat_load.PressedFontStyle = FontStyle.Regular
        SiticoneButton_chat_load.PressTransitionDuration = 150
        SiticoneButton_chat_load.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_chat_load.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_chat_load.RippleOpacity = 0.3F
        SiticoneButton_chat_load.RippleRadiusMultiplier = 0.6F
        SiticoneButton_chat_load.ShadowBlur = 5
        SiticoneButton_chat_load.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_chat_load.ShadowOffset = New Point(2, 2)
        SiticoneButton_chat_load.ShakeDuration = 500
        SiticoneButton_chat_load.ShakeIntensity = 5
        SiticoneButton_chat_load.Size = New Size(85, 36)
        SiticoneButton_chat_load.TabIndex = 64
        SiticoneButton_chat_load.Text = "Load Chat"
        SiticoneButton_chat_load.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_chat_load.TextColor = Color.White
        SiticoneButton_chat_load.TooltipText = "Load Chat"
        SiticoneButton_chat_load.UseAdvancedRendering = True
        SiticoneButton_chat_load.UseParticles = False
        ' 
        ' SiticoneButton_nav_clear
        ' 
        SiticoneButton_nav_clear.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_nav_clear.AccessibleName = "Clear"
        SiticoneButton_nav_clear.AutoSizeBasedOnText = False
        SiticoneButton_nav_clear.BackColor = Color.Transparent
        SiticoneButton_nav_clear.BadgeBackColor = Color.Red
        SiticoneButton_nav_clear.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_nav_clear.BadgeValue = 0
        SiticoneButton_nav_clear.BadgeValueForeColor = Color.White
        SiticoneButton_nav_clear.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_nav_clear.BorderWidth = 2
        SiticoneButton_nav_clear.ButtonBackColor = Color.Green
        SiticoneButton_nav_clear.ButtonImage = Nothing
        SiticoneButton_nav_clear.ButtonTextLeftPadding = 0
        SiticoneButton_nav_clear.CanBeep = True
        SiticoneButton_nav_clear.CanGlow = False
        SiticoneButton_nav_clear.CanShake = True
        SiticoneButton_nav_clear.ContextMenuStripEx = Nothing
        SiticoneButton_nav_clear.CornerRadiusBottomLeft = 8
        SiticoneButton_nav_clear.CornerRadiusBottomRight = 8
        SiticoneButton_nav_clear.CornerRadiusTopLeft = 8
        SiticoneButton_nav_clear.CornerRadiusTopRight = 8
        SiticoneButton_nav_clear.CustomCursor = Cursors.Default
        SiticoneButton_nav_clear.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_nav_clear.EnableLongPress = False
        SiticoneButton_nav_clear.EnablePressAnimation = True
        SiticoneButton_nav_clear.EnableRippleEffect = True
        SiticoneButton_nav_clear.EnableShadow = False
        SiticoneButton_nav_clear.EnableTextWrapping = False
        SiticoneButton_nav_clear.Font = New Font("Segoe UI", 9F)
        SiticoneButton_nav_clear.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_nav_clear.GlowIntensity = 100
        SiticoneButton_nav_clear.GlowRadius = 20F
        SiticoneButton_nav_clear.GradientBackground = False
        SiticoneButton_nav_clear.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_nav_clear.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_nav_clear.HintText = Nothing
        SiticoneButton_nav_clear.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_nav_clear.HoverFontStyle = FontStyle.Regular
        SiticoneButton_nav_clear.HoverTextColor = Color.White
        SiticoneButton_nav_clear.HoverTransitionDuration = 250
        SiticoneButton_nav_clear.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_nav_clear.ImagePadding = 5
        SiticoneButton_nav_clear.ImageSize = New Size(16, 16)
        SiticoneButton_nav_clear.IsRadial = False
        SiticoneButton_nav_clear.IsReadOnly = False
        SiticoneButton_nav_clear.IsToggleButton = False
        SiticoneButton_nav_clear.IsToggled = False
        SiticoneButton_nav_clear.Location = New Point(125, 0)
        SiticoneButton_nav_clear.LongPressDurationMS = 1000
        SiticoneButton_nav_clear.Name = "SiticoneButton_nav_clear"
        SiticoneButton_nav_clear.NormalFontStyle = FontStyle.Regular
        SiticoneButton_nav_clear.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_nav_clear.ParticleCount = 15
        SiticoneButton_nav_clear.PressAnimationScale = 0.97F
        SiticoneButton_nav_clear.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_nav_clear.PressedFontStyle = FontStyle.Regular
        SiticoneButton_nav_clear.PressTransitionDuration = 150
        SiticoneButton_nav_clear.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_nav_clear.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_nav_clear.RippleOpacity = 0.3F
        SiticoneButton_nav_clear.RippleRadiusMultiplier = 0.6F
        SiticoneButton_nav_clear.ShadowBlur = 5
        SiticoneButton_nav_clear.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_nav_clear.ShadowOffset = New Point(2, 2)
        SiticoneButton_nav_clear.ShakeDuration = 500
        SiticoneButton_nav_clear.ShakeIntensity = 5
        SiticoneButton_nav_clear.Size = New Size(98, 36)
        SiticoneButton_nav_clear.TabIndex = 63
        SiticoneButton_nav_clear.Text = "Clear"
        SiticoneButton_nav_clear.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_nav_clear.TextColor = Color.White
        SiticoneButton_nav_clear.TooltipText = "delete History and Context Token"
        SiticoneButton_nav_clear.UseAdvancedRendering = True
        SiticoneButton_nav_clear.UseParticles = False
        ' 
        ' SiticoneButton_LLM
        ' 
        SiticoneButton_LLM.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_LLM.AccessibleName = "LLM"
        SiticoneButton_LLM.AutoSizeBasedOnText = False
        SiticoneButton_LLM.BackColor = Color.Transparent
        SiticoneButton_LLM.BadgeBackColor = Color.Red
        SiticoneButton_LLM.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_LLM.BadgeValue = 0
        SiticoneButton_LLM.BadgeValueForeColor = Color.White
        SiticoneButton_LLM.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_LLM.BorderWidth = 2
        SiticoneButton_LLM.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_LLM.ButtonImage = Nothing
        SiticoneButton_LLM.ButtonTextLeftPadding = 0
        SiticoneButton_LLM.CanBeep = True
        SiticoneButton_LLM.CanGlow = False
        SiticoneButton_LLM.CanShake = True
        SiticoneButton_LLM.ContextMenuStripEx = Nothing
        SiticoneButton_LLM.CornerRadiusBottomLeft = 8
        SiticoneButton_LLM.CornerRadiusBottomRight = 8
        SiticoneButton_LLM.CornerRadiusTopLeft = 8
        SiticoneButton_LLM.CornerRadiusTopRight = 8
        SiticoneButton_LLM.CustomCursor = Cursors.Default
        SiticoneButton_LLM.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_LLM.EnableLongPress = False
        SiticoneButton_LLM.EnablePressAnimation = True
        SiticoneButton_LLM.EnableRippleEffect = True
        SiticoneButton_LLM.EnableShadow = False
        SiticoneButton_LLM.EnableTextWrapping = False
        SiticoneButton_LLM.Font = New Font("Segoe UI", 9F)
        SiticoneButton_LLM.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_LLM.GlowIntensity = 100
        SiticoneButton_LLM.GlowRadius = 20F
        SiticoneButton_LLM.GradientBackground = False
        SiticoneButton_LLM.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_LLM.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_LLM.HintText = Nothing
        SiticoneButton_LLM.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_LLM.HoverFontStyle = FontStyle.Regular
        SiticoneButton_LLM.HoverTextColor = Color.White
        SiticoneButton_LLM.HoverTransitionDuration = 250
        SiticoneButton_LLM.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_LLM.ImagePadding = 5
        SiticoneButton_LLM.ImageSize = New Size(16, 16)
        SiticoneButton_LLM.IsRadial = False
        SiticoneButton_LLM.IsReadOnly = False
        SiticoneButton_LLM.IsToggleButton = False
        SiticoneButton_LLM.IsToggled = False
        SiticoneButton_LLM.Location = New Point(42, 0)
        SiticoneButton_LLM.LongPressDurationMS = 1000
        SiticoneButton_LLM.Name = "SiticoneButton_LLM"
        SiticoneButton_LLM.NormalFontStyle = FontStyle.Regular
        SiticoneButton_LLM.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_LLM.ParticleCount = 15
        SiticoneButton_LLM.PressAnimationScale = 0.97F
        SiticoneButton_LLM.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_LLM.PressedFontStyle = FontStyle.Regular
        SiticoneButton_LLM.PressTransitionDuration = 150
        SiticoneButton_LLM.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_LLM.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_LLM.RippleOpacity = 0.3F
        SiticoneButton_LLM.RippleRadiusMultiplier = 0.6F
        SiticoneButton_LLM.ShadowBlur = 5
        SiticoneButton_LLM.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_LLM.ShadowOffset = New Point(2, 2)
        SiticoneButton_LLM.ShakeDuration = 500
        SiticoneButton_LLM.ShakeIntensity = 5
        SiticoneButton_LLM.Size = New Size(36, 36)
        SiticoneButton_LLM.TabIndex = 62
        SiticoneButton_LLM.Text = "LLM"
        SiticoneButton_LLM.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_LLM.TextColor = Color.White
        SiticoneButton_LLM.TooltipText = "show Ollama API LLM Settings"
        SiticoneButton_LLM.UseAdvancedRendering = True
        SiticoneButton_LLM.UseParticles = False
        ' 
        ' SiticoneButton_nav_r
        ' 
        SiticoneButton_nav_r.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_nav_r.AccessibleName = "->"
        SiticoneButton_nav_r.AutoSizeBasedOnText = False
        SiticoneButton_nav_r.BackColor = Color.Transparent
        SiticoneButton_nav_r.BadgeBackColor = Color.Red
        SiticoneButton_nav_r.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_nav_r.BadgeValue = 0
        SiticoneButton_nav_r.BadgeValueForeColor = Color.White
        SiticoneButton_nav_r.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_nav_r.BorderWidth = 2
        SiticoneButton_nav_r.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_nav_r.ButtonImage = Nothing
        SiticoneButton_nav_r.ButtonTextLeftPadding = 0
        SiticoneButton_nav_r.CanBeep = True
        SiticoneButton_nav_r.CanGlow = False
        SiticoneButton_nav_r.CanShake = True
        SiticoneButton_nav_r.ContextMenuStripEx = Nothing
        SiticoneButton_nav_r.CornerRadiusBottomLeft = 8
        SiticoneButton_nav_r.CornerRadiusBottomRight = 8
        SiticoneButton_nav_r.CornerRadiusTopLeft = 8
        SiticoneButton_nav_r.CornerRadiusTopRight = 8
        SiticoneButton_nav_r.CustomCursor = Cursors.Default
        SiticoneButton_nav_r.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_nav_r.Enabled = False
        SiticoneButton_nav_r.EnableLongPress = False
        SiticoneButton_nav_r.EnablePressAnimation = True
        SiticoneButton_nav_r.EnableRippleEffect = True
        SiticoneButton_nav_r.EnableShadow = False
        SiticoneButton_nav_r.EnableTextWrapping = False
        SiticoneButton_nav_r.Font = New Font("Segoe UI", 9F)
        SiticoneButton_nav_r.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_nav_r.GlowIntensity = 100
        SiticoneButton_nav_r.GlowRadius = 20F
        SiticoneButton_nav_r.GradientBackground = False
        SiticoneButton_nav_r.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_nav_r.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_nav_r.HintText = Nothing
        SiticoneButton_nav_r.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_nav_r.HoverFontStyle = FontStyle.Regular
        SiticoneButton_nav_r.HoverTextColor = Color.White
        SiticoneButton_nav_r.HoverTransitionDuration = 250
        SiticoneButton_nav_r.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_nav_r.ImagePadding = 5
        SiticoneButton_nav_r.ImageSize = New Size(16, 16)
        SiticoneButton_nav_r.IsRadial = False
        SiticoneButton_nav_r.IsReadOnly = False
        SiticoneButton_nav_r.IsToggleButton = False
        SiticoneButton_nav_r.IsToggled = False
        SiticoneButton_nav_r.Location = New Point(229, 0)
        SiticoneButton_nav_r.LongPressDurationMS = 1000
        SiticoneButton_nav_r.Name = "SiticoneButton_nav_r"
        SiticoneButton_nav_r.NormalFontStyle = FontStyle.Bold
        SiticoneButton_nav_r.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_nav_r.ParticleCount = 15
        SiticoneButton_nav_r.PressAnimationScale = 0.97F
        SiticoneButton_nav_r.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_nav_r.PressedFontStyle = FontStyle.Regular
        SiticoneButton_nav_r.PressTransitionDuration = 150
        SiticoneButton_nav_r.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_nav_r.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_nav_r.RippleOpacity = 0.3F
        SiticoneButton_nav_r.RippleRadiusMultiplier = 0.6F
        SiticoneButton_nav_r.ShadowBlur = 5
        SiticoneButton_nav_r.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_nav_r.ShadowOffset = New Point(2, 2)
        SiticoneButton_nav_r.ShakeDuration = 500
        SiticoneButton_nav_r.ShakeIntensity = 5
        SiticoneButton_nav_r.Size = New Size(36, 36)
        SiticoneButton_nav_r.TabIndex = 61
        SiticoneButton_nav_r.Text = "->"
        SiticoneButton_nav_r.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_nav_r.TextColor = Color.White
        SiticoneButton_nav_r.TooltipText = "forward in the history"
        SiticoneButton_nav_r.UseAdvancedRendering = True
        SiticoneButton_nav_r.UseParticles = False
        ' 
        ' SiticoneButton_nav_l
        ' 
        SiticoneButton_nav_l.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_nav_l.AccessibleName = "<-"
        SiticoneButton_nav_l.AutoSizeBasedOnText = False
        SiticoneButton_nav_l.BackColor = Color.Transparent
        SiticoneButton_nav_l.BadgeBackColor = Color.Red
        SiticoneButton_nav_l.BadgeFont = New Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        SiticoneButton_nav_l.BadgeValue = 0
        SiticoneButton_nav_l.BadgeValueForeColor = Color.White
        SiticoneButton_nav_l.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_nav_l.BorderWidth = 2
        SiticoneButton_nav_l.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_nav_l.ButtonImage = Nothing
        SiticoneButton_nav_l.ButtonTextLeftPadding = 0
        SiticoneButton_nav_l.CanBeep = True
        SiticoneButton_nav_l.CanGlow = False
        SiticoneButton_nav_l.CanShake = True
        SiticoneButton_nav_l.ContextMenuStripEx = Nothing
        SiticoneButton_nav_l.CornerRadiusBottomLeft = 8
        SiticoneButton_nav_l.CornerRadiusBottomRight = 8
        SiticoneButton_nav_l.CornerRadiusTopLeft = 8
        SiticoneButton_nav_l.CornerRadiusTopRight = 8
        SiticoneButton_nav_l.CustomCursor = Cursors.Default
        SiticoneButton_nav_l.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_nav_l.Enabled = False
        SiticoneButton_nav_l.EnableLongPress = False
        SiticoneButton_nav_l.EnablePressAnimation = True
        SiticoneButton_nav_l.EnableRippleEffect = True
        SiticoneButton_nav_l.EnableShadow = False
        SiticoneButton_nav_l.EnableTextWrapping = False
        SiticoneButton_nav_l.Font = New Font("Segoe UI", 9F)
        SiticoneButton_nav_l.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_nav_l.GlowIntensity = 100
        SiticoneButton_nav_l.GlowRadius = 20F
        SiticoneButton_nav_l.GradientBackground = False
        SiticoneButton_nav_l.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_nav_l.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_nav_l.HintText = Nothing
        SiticoneButton_nav_l.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_nav_l.HoverFontStyle = FontStyle.Regular
        SiticoneButton_nav_l.HoverTextColor = Color.White
        SiticoneButton_nav_l.HoverTransitionDuration = 250
        SiticoneButton_nav_l.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_nav_l.ImagePadding = 5
        SiticoneButton_nav_l.ImageSize = New Size(16, 16)
        SiticoneButton_nav_l.IsRadial = False
        SiticoneButton_nav_l.IsReadOnly = False
        SiticoneButton_nav_l.IsToggleButton = False
        SiticoneButton_nav_l.IsToggled = False
        SiticoneButton_nav_l.Location = New Point(84, 0)
        SiticoneButton_nav_l.LongPressDurationMS = 1000
        SiticoneButton_nav_l.Name = "SiticoneButton_nav_l"
        SiticoneButton_nav_l.NormalFontStyle = FontStyle.Bold
        SiticoneButton_nav_l.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_nav_l.ParticleCount = 15
        SiticoneButton_nav_l.PressAnimationScale = 0.97F
        SiticoneButton_nav_l.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_nav_l.PressedFontStyle = FontStyle.Regular
        SiticoneButton_nav_l.PressTransitionDuration = 150
        SiticoneButton_nav_l.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_nav_l.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_nav_l.RippleOpacity = 0.3F
        SiticoneButton_nav_l.RippleRadiusMultiplier = 0.6F
        SiticoneButton_nav_l.ShadowBlur = 5
        SiticoneButton_nav_l.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_nav_l.ShadowOffset = New Point(2, 2)
        SiticoneButton_nav_l.ShakeDuration = 500
        SiticoneButton_nav_l.ShakeIntensity = 5
        SiticoneButton_nav_l.Size = New Size(36, 36)
        SiticoneButton_nav_l.TabIndex = 60
        SiticoneButton_nav_l.Text = "<-"
        SiticoneButton_nav_l.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_nav_l.TextColor = Color.White
        SiticoneButton_nav_l.TooltipText = "back in the history"
        SiticoneButton_nav_l.UseAdvancedRendering = True
        SiticoneButton_nav_l.UseParticles = False
        ' 
        ' SiticoneButton_hamburg
        ' 
        SiticoneButton_hamburg.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_hamburg.AccessibleName = "☰"
        SiticoneButton_hamburg.AutoSizeBasedOnText = False
        SiticoneButton_hamburg.BackColor = Color.Transparent
        SiticoneButton_hamburg.BadgeBackColor = Color.Red
        SiticoneButton_hamburg.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_hamburg.BadgeValue = 0
        SiticoneButton_hamburg.BadgeValueForeColor = Color.White
        SiticoneButton_hamburg.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_hamburg.BorderWidth = 2
        SiticoneButton_hamburg.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_hamburg.ButtonImage = Nothing
        SiticoneButton_hamburg.ButtonTextLeftPadding = 0
        SiticoneButton_hamburg.CanBeep = True
        SiticoneButton_hamburg.CanGlow = False
        SiticoneButton_hamburg.CanShake = True
        SiticoneButton_hamburg.ContextMenuStripEx = Nothing
        SiticoneButton_hamburg.CornerRadiusBottomLeft = 8
        SiticoneButton_hamburg.CornerRadiusBottomRight = 8
        SiticoneButton_hamburg.CornerRadiusTopLeft = 8
        SiticoneButton_hamburg.CornerRadiusTopRight = 8
        SiticoneButton_hamburg.CustomCursor = Cursors.Default
        SiticoneButton_hamburg.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_hamburg.EnableLongPress = False
        SiticoneButton_hamburg.EnablePressAnimation = True
        SiticoneButton_hamburg.EnableRippleEffect = True
        SiticoneButton_hamburg.EnableShadow = False
        SiticoneButton_hamburg.EnableTextWrapping = False
        SiticoneButton_hamburg.Font = New Font("Segoe UI", 9F)
        SiticoneButton_hamburg.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_hamburg.GlowIntensity = 100
        SiticoneButton_hamburg.GlowRadius = 20F
        SiticoneButton_hamburg.GradientBackground = False
        SiticoneButton_hamburg.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_hamburg.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_hamburg.HintText = Nothing
        SiticoneButton_hamburg.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_hamburg.HoverFontStyle = FontStyle.Regular
        SiticoneButton_hamburg.HoverTextColor = Color.White
        SiticoneButton_hamburg.HoverTransitionDuration = 250
        SiticoneButton_hamburg.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_hamburg.ImagePadding = 5
        SiticoneButton_hamburg.ImageSize = New Size(16, 16)
        SiticoneButton_hamburg.IsRadial = False
        SiticoneButton_hamburg.IsReadOnly = False
        SiticoneButton_hamburg.IsToggleButton = False
        SiticoneButton_hamburg.IsToggled = False
        SiticoneButton_hamburg.Location = New Point(0, 0)
        SiticoneButton_hamburg.LongPressDurationMS = 1000
        SiticoneButton_hamburg.Name = "SiticoneButton_hamburg"
        SiticoneButton_hamburg.NormalFontStyle = FontStyle.Regular
        SiticoneButton_hamburg.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_hamburg.ParticleCount = 15
        SiticoneButton_hamburg.PressAnimationScale = 0.97F
        SiticoneButton_hamburg.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_hamburg.PressedFontStyle = FontStyle.Regular
        SiticoneButton_hamburg.PressTransitionDuration = 150
        SiticoneButton_hamburg.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_hamburg.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_hamburg.RippleOpacity = 0.3F
        SiticoneButton_hamburg.RippleRadiusMultiplier = 0.6F
        SiticoneButton_hamburg.ShadowBlur = 5
        SiticoneButton_hamburg.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_hamburg.ShadowOffset = New Point(2, 2)
        SiticoneButton_hamburg.ShakeDuration = 500
        SiticoneButton_hamburg.ShakeIntensity = 5
        SiticoneButton_hamburg.Size = New Size(36, 36)
        SiticoneButton_hamburg.TabIndex = 59
        SiticoneButton_hamburg.Text = "☰"
        SiticoneButton_hamburg.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_hamburg.TextColor = Color.White
        SiticoneButton_hamburg.TooltipText = "show menu"
        SiticoneButton_hamburg.UseAdvancedRendering = True
        SiticoneButton_hamburg.UseParticles = False
        ' 
        ' SiticoneButton4_close1
        ' 
        SiticoneButton4_close1.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton4_close1.AccessibleName = "X"
        SiticoneButton4_close1.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        SiticoneButton4_close1.AutoSizeBasedOnText = False
        SiticoneButton4_close1.BackColor = Color.Transparent
        SiticoneButton4_close1.BadgeBackColor = Color.Red
        SiticoneButton4_close1.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton4_close1.BadgeValue = 0
        SiticoneButton4_close1.BadgeValueForeColor = Color.White
        SiticoneButton4_close1.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton4_close1.BorderWidth = 2
        SiticoneButton4_close1.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton4_close1.ButtonImage = Nothing
        SiticoneButton4_close1.ButtonTextLeftPadding = 0
        SiticoneButton4_close1.CanBeep = True
        SiticoneButton4_close1.CanGlow = False
        SiticoneButton4_close1.CanShake = True
        SiticoneButton4_close1.ContextMenuStripEx = Nothing
        SiticoneButton4_close1.CornerRadiusBottomLeft = 8
        SiticoneButton4_close1.CornerRadiusBottomRight = 8
        SiticoneButton4_close1.CornerRadiusTopLeft = 8
        SiticoneButton4_close1.CornerRadiusTopRight = 8
        SiticoneButton4_close1.CustomCursor = Cursors.Default
        SiticoneButton4_close1.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton4_close1.EnableLongPress = False
        SiticoneButton4_close1.EnablePressAnimation = True
        SiticoneButton4_close1.EnableRippleEffect = True
        SiticoneButton4_close1.EnableShadow = False
        SiticoneButton4_close1.EnableTextWrapping = False
        SiticoneButton4_close1.Font = New Font("Segoe UI", 9F)
        SiticoneButton4_close1.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton4_close1.GlowIntensity = 100
        SiticoneButton4_close1.GlowRadius = 20F
        SiticoneButton4_close1.GradientBackground = False
        SiticoneButton4_close1.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton4_close1.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton4_close1.HintText = Nothing
        SiticoneButton4_close1.HoverBackColor = Color.Coral
        SiticoneButton4_close1.HoverFontStyle = FontStyle.Regular
        SiticoneButton4_close1.HoverTextColor = Color.White
        SiticoneButton4_close1.HoverTransitionDuration = 250
        SiticoneButton4_close1.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton4_close1.ImagePadding = 5
        SiticoneButton4_close1.ImageSize = New Size(16, 16)
        SiticoneButton4_close1.IsRadial = False
        SiticoneButton4_close1.IsReadOnly = False
        SiticoneButton4_close1.IsToggleButton = False
        SiticoneButton4_close1.IsToggled = False
        SiticoneButton4_close1.Location = New Point(1496, 0)
        SiticoneButton4_close1.LongPressDurationMS = 1000
        SiticoneButton4_close1.Name = "SiticoneButton4_close1"
        SiticoneButton4_close1.NormalFontStyle = FontStyle.Regular
        SiticoneButton4_close1.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton4_close1.ParticleCount = 15
        SiticoneButton4_close1.PressAnimationScale = 0.97F
        SiticoneButton4_close1.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton4_close1.PressedFontStyle = FontStyle.Regular
        SiticoneButton4_close1.PressTransitionDuration = 150
        SiticoneButton4_close1.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton4_close1.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton4_close1.RippleOpacity = 0.3F
        SiticoneButton4_close1.RippleRadiusMultiplier = 0.6F
        SiticoneButton4_close1.ShadowBlur = 5
        SiticoneButton4_close1.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton4_close1.ShadowOffset = New Point(2, 2)
        SiticoneButton4_close1.ShakeDuration = 500
        SiticoneButton4_close1.ShakeIntensity = 5
        SiticoneButton4_close1.Size = New Size(36, 36)
        SiticoneButton4_close1.TabIndex = 58
        SiticoneButton4_close1.Text = "X"
        SiticoneButton4_close1.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton4_close1.TextColor = Color.White
        SiticoneButton4_close1.TooltipText = Nothing
        SiticoneButton4_close1.UseAdvancedRendering = True
        SiticoneButton4_close1.UseParticles = False
        ' 
        ' SiticoneButton_max1
        ' 
        SiticoneButton_max1.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_max1.AccessibleName = "☐"
        SiticoneButton_max1.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        SiticoneButton_max1.AutoSizeBasedOnText = False
        SiticoneButton_max1.BackColor = Color.Transparent
        SiticoneButton_max1.BadgeBackColor = Color.Red
        SiticoneButton_max1.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_max1.BadgeValue = 0
        SiticoneButton_max1.BadgeValueForeColor = Color.White
        SiticoneButton_max1.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_max1.BorderWidth = 2
        SiticoneButton_max1.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_max1.ButtonImage = Nothing
        SiticoneButton_max1.ButtonTextLeftPadding = 0
        SiticoneButton_max1.CanBeep = True
        SiticoneButton_max1.CanGlow = False
        SiticoneButton_max1.CanShake = True
        SiticoneButton_max1.ContextMenuStripEx = Nothing
        SiticoneButton_max1.CornerRadiusBottomLeft = 8
        SiticoneButton_max1.CornerRadiusBottomRight = 8
        SiticoneButton_max1.CornerRadiusTopLeft = 8
        SiticoneButton_max1.CornerRadiusTopRight = 8
        SiticoneButton_max1.CustomCursor = Cursors.Default
        SiticoneButton_max1.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_max1.EnableLongPress = False
        SiticoneButton_max1.EnablePressAnimation = True
        SiticoneButton_max1.EnableRippleEffect = True
        SiticoneButton_max1.EnableShadow = False
        SiticoneButton_max1.EnableTextWrapping = False
        SiticoneButton_max1.Font = New Font("Segoe UI", 9F)
        SiticoneButton_max1.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_max1.GlowIntensity = 100
        SiticoneButton_max1.GlowRadius = 20F
        SiticoneButton_max1.GradientBackground = False
        SiticoneButton_max1.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_max1.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_max1.HintText = Nothing
        SiticoneButton_max1.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_max1.HoverFontStyle = FontStyle.Regular
        SiticoneButton_max1.HoverTextColor = Color.White
        SiticoneButton_max1.HoverTransitionDuration = 250
        SiticoneButton_max1.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_max1.ImagePadding = 5
        SiticoneButton_max1.ImageSize = New Size(16, 16)
        SiticoneButton_max1.IsRadial = False
        SiticoneButton_max1.IsReadOnly = False
        SiticoneButton_max1.IsToggleButton = False
        SiticoneButton_max1.IsToggled = False
        SiticoneButton_max1.Location = New Point(1454, 0)
        SiticoneButton_max1.LongPressDurationMS = 1000
        SiticoneButton_max1.Name = "SiticoneButton_max1"
        SiticoneButton_max1.NormalFontStyle = FontStyle.Regular
        SiticoneButton_max1.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_max1.ParticleCount = 15
        SiticoneButton_max1.PressAnimationScale = 0.97F
        SiticoneButton_max1.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_max1.PressedFontStyle = FontStyle.Regular
        SiticoneButton_max1.PressTransitionDuration = 150
        SiticoneButton_max1.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_max1.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_max1.RippleOpacity = 0.3F
        SiticoneButton_max1.RippleRadiusMultiplier = 0.6F
        SiticoneButton_max1.ShadowBlur = 5
        SiticoneButton_max1.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_max1.ShadowOffset = New Point(2, 2)
        SiticoneButton_max1.ShakeDuration = 500
        SiticoneButton_max1.ShakeIntensity = 5
        SiticoneButton_max1.Size = New Size(36, 36)
        SiticoneButton_max1.TabIndex = 57
        SiticoneButton_max1.Text = "☐"
        SiticoneButton_max1.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_max1.TextColor = Color.White
        SiticoneButton_max1.TooltipText = Nothing
        SiticoneButton_max1.UseAdvancedRendering = True
        SiticoneButton_max1.UseParticles = False
        ' 
        ' SiticoneButton_min1
        ' 
        SiticoneButton_min1.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_min1.AccessibleName = "_"
        SiticoneButton_min1.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        SiticoneButton_min1.AutoSizeBasedOnText = False
        SiticoneButton_min1.BackColor = Color.Transparent
        SiticoneButton_min1.BadgeBackColor = Color.Red
        SiticoneButton_min1.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_min1.BadgeValue = 0
        SiticoneButton_min1.BadgeValueForeColor = Color.White
        SiticoneButton_min1.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_min1.BorderWidth = 2
        SiticoneButton_min1.ButtonBackColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        SiticoneButton_min1.ButtonImage = Nothing
        SiticoneButton_min1.ButtonTextLeftPadding = 0
        SiticoneButton_min1.CanBeep = True
        SiticoneButton_min1.CanGlow = False
        SiticoneButton_min1.CanShake = True
        SiticoneButton_min1.ContextMenuStripEx = Nothing
        SiticoneButton_min1.CornerRadiusBottomLeft = 8
        SiticoneButton_min1.CornerRadiusBottomRight = 8
        SiticoneButton_min1.CornerRadiusTopLeft = 8
        SiticoneButton_min1.CornerRadiusTopRight = 8
        SiticoneButton_min1.CustomCursor = Cursors.Default
        SiticoneButton_min1.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_min1.EnableLongPress = False
        SiticoneButton_min1.EnablePressAnimation = True
        SiticoneButton_min1.EnableRippleEffect = True
        SiticoneButton_min1.EnableShadow = False
        SiticoneButton_min1.EnableTextWrapping = False
        SiticoneButton_min1.Font = New Font("Segoe UI", 9F)
        SiticoneButton_min1.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneButton_min1.GlowIntensity = 100
        SiticoneButton_min1.GlowRadius = 20F
        SiticoneButton_min1.GradientBackground = False
        SiticoneButton_min1.GradientColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_min1.GradientMode = Drawing2D.LinearGradientMode.Vertical
        SiticoneButton_min1.HintText = Nothing
        SiticoneButton_min1.HoverBackColor = Color.FromArgb(CByte(114), CByte(168), CByte(255))
        SiticoneButton_min1.HoverFontStyle = FontStyle.Regular
        SiticoneButton_min1.HoverTextColor = Color.White
        SiticoneButton_min1.HoverTransitionDuration = 250
        SiticoneButton_min1.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_min1.ImagePadding = 5
        SiticoneButton_min1.ImageSize = New Size(16, 16)
        SiticoneButton_min1.IsRadial = False
        SiticoneButton_min1.IsReadOnly = False
        SiticoneButton_min1.IsToggleButton = False
        SiticoneButton_min1.IsToggled = False
        SiticoneButton_min1.Location = New Point(1412, 0)
        SiticoneButton_min1.LongPressDurationMS = 1000
        SiticoneButton_min1.Name = "SiticoneButton_min1"
        SiticoneButton_min1.NormalFontStyle = FontStyle.Regular
        SiticoneButton_min1.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_min1.ParticleCount = 15
        SiticoneButton_min1.PressAnimationScale = 0.97F
        SiticoneButton_min1.PressedBackColor = Color.FromArgb(CByte(74), CByte(128), CByte(235))
        SiticoneButton_min1.PressedFontStyle = FontStyle.Regular
        SiticoneButton_min1.PressTransitionDuration = 150
        SiticoneButton_min1.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_min1.RippleColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        SiticoneButton_min1.RippleOpacity = 0.3F
        SiticoneButton_min1.RippleRadiusMultiplier = 0.6F
        SiticoneButton_min1.ShadowBlur = 5
        SiticoneButton_min1.ShadowColor = Color.FromArgb(CByte(100), CByte(0), CByte(0), CByte(0))
        SiticoneButton_min1.ShadowOffset = New Point(2, 2)
        SiticoneButton_min1.ShakeDuration = 500
        SiticoneButton_min1.ShakeIntensity = 5
        SiticoneButton_min1.Size = New Size(36, 36)
        SiticoneButton_min1.TabIndex = 56
        SiticoneButton_min1.Text = "_"
        SiticoneButton_min1.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_min1.TextColor = Color.White
        SiticoneButton_min1.TooltipText = Nothing
        SiticoneButton_min1.UseAdvancedRendering = True
        SiticoneButton_min1.UseParticles = False
        ' 
        ' SiticoneDragForm_Header
        ' 
        SiticoneDragForm_Header.AccessibleDescription = "A panel that allows dragging the parent form."
        SiticoneDragForm_Header.AccessibleName = "Ollama Desktop"
        SiticoneDragForm_Header.AccessibleRole = AccessibleRole.TitleBar
        SiticoneDragForm_Header.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        SiticoneDragForm_Header.AnimateGradient = True
        SiticoneDragForm_Header.BackColor = Color.Transparent
        SiticoneDragForm_Header.BorderColor = Color.FromArgb(CByte(155), CByte(89), CByte(182))
        SiticoneDragForm_Header.EnableGlowOnHover = True
        SiticoneDragForm_Header.EnablePerformanceOptimizations = True
        SiticoneDragForm_Header.EnableShadow = True
        SiticoneDragForm_Header.EnableTextShadow = True
        SiticoneDragForm_Header.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        SiticoneDragForm_Header.GlowColor = Color.FromArgb(CByte(100), CByte(255), CByte(255), CByte(255))
        SiticoneDragForm_Header.GradientEndColor = Color.FromArgb(CByte(13), CByte(110), CByte(253))
        SiticoneDragForm_Header.GradientMode = Drawing2D.LinearGradientMode.ForwardDiagonal
        SiticoneDragForm_Header.GradientStartColor = Color.FromArgb(CByte(13), CByte(110), CByte(253))
        SiticoneDragForm_Header.Location = New Point(453, 2)
        SiticoneDragForm_Header.Name = "SiticoneDragForm_Header"
        SiticoneDragForm_Header.ShadowColor = Color.FromArgb(CByte(50), CByte(0), CByte(0), CByte(0))
        SiticoneDragForm_Header.ShadowOffset = New Point(0, 2)
        SiticoneDragForm_Header.Size = New Size(953, 33)
        SiticoneDragForm_Header.TabIndex = 54
        SiticoneDragForm_Header.TabStop = True
        SiticoneDragForm_Header.TargetForm = Me
        SiticoneDragForm_Header.TextShadowColor = Color.FromArgb(CByte(125), CByte(0), CByte(0), CByte(0))
        SiticoneDragForm_Header.TextShadowOffset = New Point(1, 1)
        SiticoneDragForm_Header.Title = "Ollama Desktop"
        SiticoneDragForm_Header.TitleFont = New Font("Segoe UI", 9F, FontStyle.Bold)
        ' 
        ' SiticoneBorderlessForm1
        ' 
        SiticoneBorderlessForm1.CornerRadius = 14
        SiticoneBorderlessForm1.NavBarColor = Color.FromArgb(CByte(13), CByte(110), CByte(253))
        SiticoneBorderlessForm1.NavBarHeight = 45
        SiticoneBorderlessForm1.TargetForm = Me
        ' 
        ' SiticonePanel_llm_setting
        ' 
        SiticonePanel_llm_setting.AcrylicTintColor = Color.FromArgb(CByte(128), CByte(255), CByte(255), CByte(255))
        SiticonePanel_llm_setting.BackColor = Color.Transparent
        SiticonePanel_llm_setting.BorderAlignment = Drawing2D.PenAlignment.Center
        SiticonePanel_llm_setting.BorderDashPattern = Nothing
        SiticonePanel_llm_setting.BorderGradientEndColor = Color.Purple
        SiticonePanel_llm_setting.BorderGradientStartColor = Color.Blue
        SiticonePanel_llm_setting.BorderThickness = 2F
        SiticonePanel_llm_setting.Controls.Add(SiticoneButton_manage_servers)
        SiticonePanel_llm_setting.Controls.Add(SiticoneLabel29)
        SiticonePanel_llm_setting.Controls.Add(SiticoneTextBox_apikey)
        SiticonePanel_llm_setting.Controls.Add(SiticoneButton_show_ollama_ps)
        SiticonePanel_llm_setting.Controls.Add(SiticoneDropdown_wisperlang)
        SiticonePanel_llm_setting.Controls.Add(SiticoneLabel_whisperlang)
        SiticonePanel_llm_setting.Controls.Add(SiticoneLabel_test)
        SiticonePanel_llm_setting.Controls.Add(SiticoneLabel_host)
        SiticonePanel_llm_setting.Controls.Add(SiticoneDropdown_default)
        SiticonePanel_llm_setting.Controls.Add(SiticoneToggleSwitch_test)
        SiticonePanel_llm_setting.Controls.Add(SiticoneLabel_default)
        SiticonePanel_llm_setting.Controls.Add(SiticoneButton_get_llm)
        SiticonePanel_llm_setting.Controls.Add(SiticoneButton_preload)
        SiticonePanel_llm_setting.Controls.Add(SiticoneTextBox_host)
        SiticonePanel_llm_setting.CornerRadiusBottomLeft = 20F
        SiticonePanel_llm_setting.CornerRadiusBottomRight = 20F
        SiticonePanel_llm_setting.CornerRadiusTopLeft = 20F
        SiticonePanel_llm_setting.CornerRadiusTopRight = 20F
        SiticonePanel_llm_setting.Dock = DockStyle.Top
        SiticonePanel_llm_setting.EnableAcrylicEffect = False
        SiticonePanel_llm_setting.EnableMicaEffect = False
        SiticonePanel_llm_setting.EnableRippleEffect = False
        SiticonePanel_llm_setting.FillColor = Color.LightGray
        SiticonePanel_llm_setting.GradientColors = New Color() {Color.White, Color.LightGray, Color.Gray}
        SiticonePanel_llm_setting.GradientPositions = New Single() {0F, 0.5F, 1F}
        SiticonePanel_llm_setting.Location = New Point(5, 45)
        SiticonePanel_llm_setting.Name = "SiticonePanel_llm_setting"
        SiticonePanel_llm_setting.PatternStyle = Drawing2D.HatchStyle.Max
        SiticonePanel_llm_setting.RippleAlpha = 50
        SiticonePanel_llm_setting.RippleAlphaDecrement = 3
        SiticonePanel_llm_setting.RippleColor = Color.FromArgb(CByte(50), CByte(255), CByte(255), CByte(255))
        SiticonePanel_llm_setting.RippleMaxSize = 600F
        SiticonePanel_llm_setting.RippleSpeed = 15F
        SiticonePanel_llm_setting.ShowBorder = False
        SiticonePanel_llm_setting.Size = New Size(1533, 61)
        SiticonePanel_llm_setting.TabIndex = 62
        SiticonePanel_llm_setting.TabStop = True
        SiticonePanel_llm_setting.TrackSystemTheme = False
        SiticonePanel_llm_setting.UseBorderGradient = False
        SiticonePanel_llm_setting.UseMultiGradient = False
        SiticonePanel_llm_setting.UsePatternTexture = False
        SiticonePanel_llm_setting.UseRadialGradient = False
        ' 
        ' SiticoneLabel29
        ' 
        SiticoneLabel29.BackColor = Color.Transparent
        SiticoneLabel29.Font = New Font("Segoe UI", 10F)
        SiticoneLabel29.Location = New Point(282, 0)
        SiticoneLabel29.Name = "SiticoneLabel29"
        SiticoneLabel29.Size = New Size(116, 21)
        SiticoneLabel29.TabIndex = 57
        SiticoneLabel29.Text = "API Key:"
        ' 
        ' SiticoneButton_show_ollama_ps
        ' 
        SiticoneButton_show_ollama_ps.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard"
        SiticoneButton_show_ollama_ps.AccessibleName = "Show Ollama PS"
        SiticoneButton_show_ollama_ps.AutoSizeBasedOnText = False
        SiticoneButton_show_ollama_ps.BackColor = Color.Transparent
        SiticoneButton_show_ollama_ps.BadgeBackColor = Color.Red
        SiticoneButton_show_ollama_ps.BadgeFont = New Font("Segoe UI", 8F, FontStyle.Bold)
        SiticoneButton_show_ollama_ps.BadgeValue = 0
        SiticoneButton_show_ollama_ps.BadgeValueForeColor = Color.White
        SiticoneButton_show_ollama_ps.BorderColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_show_ollama_ps.BorderWidth = 2
        SiticoneButton_show_ollama_ps.ButtonBackColor = Color.FromArgb(CByte(26), CByte(115), CByte(232))
        SiticoneButton_show_ollama_ps.ButtonImage = Nothing
        SiticoneButton_show_ollama_ps.ButtonTextLeftPadding = 0
        SiticoneButton_show_ollama_ps.CanBeep = True
        SiticoneButton_show_ollama_ps.CanGlow = True
        SiticoneButton_show_ollama_ps.CanShake = True
        SiticoneButton_show_ollama_ps.ContextMenuStripEx = Nothing
        SiticoneButton_show_ollama_ps.CornerRadiusBottomLeft = 8
        SiticoneButton_show_ollama_ps.CornerRadiusBottomRight = 8
        SiticoneButton_show_ollama_ps.CornerRadiusTopLeft = 8
        SiticoneButton_show_ollama_ps.CornerRadiusTopRight = 8
        SiticoneButton_show_ollama_ps.CustomCursor = Cursors.Default
        SiticoneButton_show_ollama_ps.DisabledTextColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        SiticoneButton_show_ollama_ps.EnableLongPress = False
        SiticoneButton_show_ollama_ps.EnablePressAnimation = True
        SiticoneButton_show_ollama_ps.EnableRippleEffect = True
        SiticoneButton_show_ollama_ps.EnableShadow = True
        SiticoneButton_show_ollama_ps.EnableTextWrapping = False
        SiticoneButton_show_ollama_ps.Font = New Font("Segoe UI", 9F)
        SiticoneButton_show_ollama_ps.GlowColor = Color.FromArgb(CByte(30), CByte(110), CByte(178), CByte(230))
        SiticoneButton_show_ollama_ps.GlowIntensity = 100
        SiticoneButton_show_ollama_ps.GlowRadius = 20F
        SiticoneButton_show_ollama_ps.GradientBackground = False
        SiticoneButton_show_ollama_ps.GradientColor = Color.FromArgb(CByte(255), CByte(77), CByte(146))
        SiticoneButton_show_ollama_ps.GradientMode = Drawing2D.LinearGradientMode.ForwardDiagonal
        SiticoneButton_show_ollama_ps.HintText = Nothing
        SiticoneButton_show_ollama_ps.HoverBackColor = Color.FromArgb(CByte(40), CByte(130), CByte(240))
        SiticoneButton_show_ollama_ps.HoverFontStyle = FontStyle.Regular
        SiticoneButton_show_ollama_ps.HoverTextColor = Color.White
        SiticoneButton_show_ollama_ps.HoverTransitionDuration = 250
        SiticoneButton_show_ollama_ps.ImageAlign = ContentAlignment.MiddleLeft
        SiticoneButton_show_ollama_ps.ImagePadding = 5
        SiticoneButton_show_ollama_ps.ImageSize = New Size(16, 16)
        SiticoneButton_show_ollama_ps.IsRadial = False
        SiticoneButton_show_ollama_ps.IsReadOnly = False
        SiticoneButton_show_ollama_ps.IsToggleButton = False
        SiticoneButton_show_ollama_ps.IsToggled = False
        SiticoneButton_show_ollama_ps.Location = New Point(809, 24)
        SiticoneButton_show_ollama_ps.LongPressDurationMS = 1000
        SiticoneButton_show_ollama_ps.Name = "SiticoneButton_show_ollama_ps"
        SiticoneButton_show_ollama_ps.NormalFontStyle = FontStyle.Regular
        SiticoneButton_show_ollama_ps.ParticleColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        SiticoneButton_show_ollama_ps.ParticleCount = 15
        SiticoneButton_show_ollama_ps.PressAnimationScale = 0.97F
        SiticoneButton_show_ollama_ps.PressedBackColor = Color.FromArgb(CByte(16), CByte(100), CByte(220))
        SiticoneButton_show_ollama_ps.PressedFontStyle = FontStyle.Regular
        SiticoneButton_show_ollama_ps.PressTransitionDuration = 150
        SiticoneButton_show_ollama_ps.ReadOnlyTextColor = Color.FromArgb(CByte(100), CByte(100), CByte(100))
        SiticoneButton_show_ollama_ps.RippleColor = Color.White
        SiticoneButton_show_ollama_ps.RippleOpacity = 0.2F
        SiticoneButton_show_ollama_ps.RippleRadiusMultiplier = 0.6F
        SiticoneButton_show_ollama_ps.ShadowBlur = 5
        SiticoneButton_show_ollama_ps.ShadowColor = Color.FromArgb(CByte(50), CByte(0), CByte(64), CByte(128))
        SiticoneButton_show_ollama_ps.ShadowOffset = New Point(0, 2)
        SiticoneButton_show_ollama_ps.ShakeDuration = 500
        SiticoneButton_show_ollama_ps.ShakeIntensity = 5
        SiticoneButton_show_ollama_ps.Size = New Size(107, 30)
        SiticoneButton_show_ollama_ps.TabIndex = 55
        SiticoneButton_show_ollama_ps.Text = "Show Ollama PS"
        SiticoneButton_show_ollama_ps.TextAlign = ContentAlignment.MiddleCenter
        SiticoneButton_show_ollama_ps.TextColor = Color.White
        SiticoneButton_show_ollama_ps.TooltipText = "Shows currently running models on the Ollama server, including memory usage and expiration time (/api/ps)."
        SiticoneButton_show_ollama_ps.UseAdvancedRendering = True
        SiticoneButton_show_ollama_ps.UseParticles = False
        ' 
        ' SiticoneLabel_whisperlang
        ' 
        SiticoneLabel_whisperlang.BackColor = Color.Transparent
        SiticoneLabel_whisperlang.Font = New Font("Segoe UI", 10F)
        SiticoneLabel_whisperlang.Location = New Point(1380, 0)
        SiticoneLabel_whisperlang.Name = "SiticoneLabel_whisperlang"
        SiticoneLabel_whisperlang.Size = New Size(146, 21)
        SiticoneLabel_whisperlang.TabIndex = 54
        SiticoneLabel_whisperlang.Text = "Whisper Language:"
        ' 
        ' Timer_LLM_progress
        ' 
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1543, 905)
        Controls.Add(SiticonePanel_dock)
        Controls.Add(SiticonePanel_llm_setting)
        Controls.Add(SiticonePanel_Header)
        Controls.Add(SiticonePanel_prompt)
        FormBorderStyle = FormBorderStyle.None
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        KeyPreview = True
        MinimumSize = New Size(1543, 905)
        Name = "Form1"
        Padding = New Padding(5)
        Text = "Ollama Desktop"
        CType(WebView21, ComponentModel.ISupportInitialize).EndInit()
        SiticoneTabControl_tab.ResumeLayout(False)
        TabPage_modelinfo.ResumeLayout(False)
        SiticoneAuraGroupBox_vram_calc.ResumeLayout(False)
        CType(PictureBox_vram_bar, ComponentModel.ISupportInitialize).EndInit()
        SiticoneFlatPanel4.ResumeLayout(False)
        SiticoneAuraGroupBox_chip_model_out.ResumeLayout(False)
        SiticoneAuraGroupBox_chip_model_in.ResumeLayout(False)
        SiticoneAuraGroupBox_chip_model.ResumeLayout(False)
        SplitContainer_model_info.Panel1.ResumeLayout(False)
        SplitContainer_model_info.Panel2.ResumeLayout(False)
        CType(SplitContainer_model_info, ComponentModel.ISupportInitialize).EndInit()
        SplitContainer_model_info.ResumeLayout(False)
        TabPage_modelparameter.ResumeLayout(False)
        TabPage_modelparameter.PerformLayout()
        SiticoneFlatPanel6.ResumeLayout(False)
        SiticoneFlatPanel_trenn4.ResumeLayout(False)
        SiticoneFlatPanel5.ResumeLayout(False)
        SiticoneFlatPanel_trenn3.ResumeLayout(False)
        SiticoneFlatPanel_thinking_use.ResumeLayout(False)
        SiticoneFlatPanel_trenn2.ResumeLayout(False)
        SiticoneFlatPanel_trenn1.ResumeLayout(False)
        SiticoneFlatPanel_last_context.ResumeLayout(False)
        SiticoneFlatPanel_format_use.ResumeLayout(False)
        SiticoneFlatPanel_system_use.ResumeLayout(False)
        CType(dgv_option, ComponentModel.ISupportInitialize).EndInit()
        TabPage_tool.ResumeLayout(False)
        TabPage_tool.PerformLayout()
        SiticoneFlatPanel_tools.ResumeLayout(False)
        TabPage_ragtool.ResumeLayout(False)
        TabPage_ragtool.PerformLayout()
        SiticoneFlatPanel_ragtools.ResumeLayout(False)
        TabPage_decision.ResumeLayout(False)
        SiticoneFlatPanel_decisiontools.ResumeLayout(False)
        TabPage_requestjson.ResumeLayout(False)
        TabPage_responsejson.ResumeLayout(False)
        TabPage_responsemd.ResumeLayout(False)
        TabPage_responsehtml.ResumeLayout(False)
        TabPage_codeparameter.ResumeLayout(False)
        CType(dvg_execute, ComponentModel.ISupportInitialize).EndInit()
        TabPage_codeblock.ResumeLayout(False)
        SiticoneFlatPanel_UseShellExecute.ResumeLayout(False)
        SiticoneSplitContainer_runcont.Panel1.ResumeLayout(False)
        SiticoneSplitContainer_runcont.Panel2.ResumeLayout(False)
        SiticoneSplitContainer_runcont.Panel2.PerformLayout()
        CType(SiticoneSplitContainer_runcont, ComponentModel.ISupportInitialize).EndInit()
        SiticoneSplitContainer_runcont.ResumeLayout(False)
        TabPage_sshbot.ResumeLayout(False)
        TabPage_sshbot.PerformLayout()
        SiticoneFlatPanel3.ResumeLayout(False)
        SiticoneFlatPanel2.ResumeLayout(False)
        CType(WebViewTerminal, ComponentModel.ISupportInitialize).EndInit()
        SiticoneFlatPanel1.ResumeLayout(False)
        SiticonePanel_prompt.ResumeLayout(False)
        SiticonePanel_prompt.PerformLayout()
        SiticonePanel_prompt_action.ResumeLayout(False)
        SiticonePanel_dock.ResumeLayout(False)
        SiticonePanel_dockright.ResumeLayout(False)
        SiticonePanel_Header.ResumeLayout(False)
        SiticonePanel_llm_setting.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
    Friend WithEvents WebView21 As Microsoft.Web.WebView2.WinForms.WebView2
    Friend WithEvents SiticoneTextBox_num_predict As SiticoneNetCoreUI.SiticoneTextBox
    Friend WithEvents SiticoneTextBox_host As SiticoneNetCoreUI.SiticoneTextBox
    Friend WithEvents SiticoneDropdown_model As SiticoneNetCoreUI.SiticoneDropdown
    Friend WithEvents SiticoneButton_get_llm As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneTextArea_prompt As SiticoneNetCoreUI.SiticoneTextArea
    Friend WithEvents SiticoneButton_file As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticonehProgressBar1 As SiticoneNetCoreUI.SiticoneHProgressBar
    Friend WithEvents SiticoneTabControl_tab As SiticoneNetCoreUI.SiticoneTabControl
    Friend WithEvents TabPage_modelparameter As TabPage
    Friend WithEvents TabPage_requestjson As TabPage
    Friend WithEvents TabPage_responsejson As TabPage
    Friend WithEvents TabPage_responsemd As TabPage
    Friend WithEvents TabPage_responsehtml As TabPage
    Friend WithEvents SiticoneTextArea_system As SiticoneNetCoreUI.SiticoneTextArea
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents TabPage_modelinfo As TabPage
    Friend WithEvents SiticoneLabel_host As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel4 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents TabPage_codeblock As TabPage
    Friend WithEvents SiticoneDropdown_language As SiticoneNetCoreUI.SiticoneDropdown
    Friend WithEvents SiticoneButton_code_run As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneSplitContainer_runcont As SiticoneNetCoreUI.SiticoneSplitContainer
    Friend WithEvents SiticoneTextArea_run_output As SiticoneNetCoreUI.SiticoneTextArea
    Friend WithEvents SiticoneLabel_runpath As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneButton_HTMLtoPDF As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_code_save As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticonePlayPauseButton_request As SiticoneNetCoreUI.SiticonePlayPauseButton
    Friend WithEvents dgv_option As DataGridView
    Friend WithEvents SiticoneLabel1 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents TabPage_codeparameter As TabPage
    Friend WithEvents dvg_execute As DataGridView
    Friend WithEvents SiticoneLabel2 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents MySiticoneLicenseSettings1 As SiticoneNetCoreUI.MySiticoneLicenseSettings
    Friend WithEvents SiticoneButton_save_parameter As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_load_parameter As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_ssh_par As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_load_execute As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_save_execute As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneTextBox_timeout As SiticoneNetCoreUI.SiticoneTextBox
    Friend WithEvents SiticoneLabel5 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel6 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents TabPage_tool As TabPage
    Friend WithEvents SiticoneLabel8 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneTextArea_Tools_system As SiticoneNetCoreUI.SiticoneTextArea
    Friend WithEvents SiticoneLabel9 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneButton_load_tools As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_save_tools As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_resp_clp As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_screenshot As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneLabel1_model_info_description As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneChip_model_info_Vision As SiticoneNetCoreUI.SiticoneChip
    Friend WithEvents SiticoneChip_model_info_Tools As SiticoneNetCoreUI.SiticoneChip
    Friend WithEvents SiticoneChip_model_info_Context As SiticoneNetCoreUI.SiticoneChip
    Friend WithEvents SiticoneChip_model_info_Embedding As SiticoneNetCoreUI.SiticoneChip
    Friend WithEvents SiticoneChip_model_info_Thinking As SiticoneNetCoreUI.SiticoneChip
    Friend WithEvents TabPage_ragtool As TabPage
    Friend WithEvents SiticoneLabel1_ragpath As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneTextBox_ragpath As SiticoneNetCoreUI.SiticoneTextBox
    Friend WithEvents SiticoneLabel_SentencesCount As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel_SentencesCountVal As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel_HitCountVal As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel_HitCount As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneButton_resp_clp_rag As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneDropdown_delta_val As SiticoneNetCoreUI.SiticoneDropdown
    Friend WithEvents SiticoneLabel1_delta As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneDropdown_thinking_use As SiticoneNetCoreUI.SiticoneDropdown
    Friend WithEvents SiticoneButton_show_thinking As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_link_options_parameter As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_show_licence As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_timing As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneTextArea_Rag_system As SiticoneNetCoreUI.SiticoneTextArea
    Friend WithEvents SiticoneLabel11 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneButton_load_rag As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_save_rag As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneLabel_default As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneDropdown_default As SiticoneNetCoreUI.SiticoneDropdown
    Friend WithEvents SiticoneButton_link_system_prompt As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_link_output_format As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_link_tool_system_prompt As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_link_tool_python_code As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneTextArea_content_prompt As SiticoneNetCoreUI.SiticoneTextArea
    Friend WithEvents SiticoneLabel13 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneButton_link_content_prompt As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_link_rag_tool_system_prompt As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_link_execute_list As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents Scintilla_model_info_request As ScintillaNET.Scintilla
    Friend WithEvents Scintilla_model_info As ScintillaNET.Scintilla
    Friend WithEvents Scintilla_format As ScintillaNET.Scintilla
    Friend WithEvents Scintilla_Tools_pythoncode As ScintillaNET.Scintilla
    Friend WithEvents Scintilla_Request_JSON As ScintillaNET.Scintilla
    Friend WithEvents Scintilla_Response_JSON As ScintillaNET.Scintilla
    Friend WithEvents Scintilla_response As ScintillaNET.Scintilla
    Friend WithEvents Scintilla_code_block As ScintillaNET.Scintilla
    Friend WithEvents SiticoneButton_execute_run As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_preload As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticonePanel_prompt As SiticoneNetCoreUI.SiticonePanel
    Friend WithEvents SiticoneFlowPanel_prompt_filecontent As SiticoneNetCoreUI.SiticoneFlowPanel
    Friend WithEvents SiticonePanel_prompt_action As SiticoneNetCoreUI.SiticonePanel
    Friend WithEvents SiticonePanel_llm_load As SiticoneNetCoreUI.SiticonePanel
    Friend WithEvents SiticoneToggleSwitch_test As SiticoneNetCoreUI.SiticoneToggleSwitch
    Friend WithEvents SiticoneLabel_test As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneToggleSwitch_system_use As SiticoneNetCoreUI.SiticoneToggleSwitch
    Friend WithEvents SiticoneFlatPanel_system_use As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneLabel_system_use As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneFlatPanel_format_use As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneLabel_format_use As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneToggleSwitch_format_use As SiticoneNetCoreUI.SiticoneToggleSwitch
    Friend WithEvents SiticoneFlatPanel_thinking_use As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneLabel_thinking_use As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneToggleSwitch_thinking_use As SiticoneNetCoreUI.SiticoneToggleSwitch
    Friend WithEvents SiticoneFlatPanel_last_context As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneFlatPanel_tools As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneLabel_tools As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneToggleSwitch_tools As SiticoneNetCoreUI.SiticoneToggleSwitch
    Friend WithEvents SiticoneFlatPanel_ragtools As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneLabel_ragtools As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneToggleSwitch_ragtools As SiticoneNetCoreUI.SiticoneToggleSwitch
    Friend WithEvents SiticoneFlatPanel_UseShellExecute As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneLabel_UseShellExecute As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneToggleSwitch_UseShellExecute As SiticoneNetCoreUI.SiticoneToggleSwitch
    Friend WithEvents SiticoneFlatPanel_trenn1 As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneLabel_last_context As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneToggleSwitch_last_context As SiticoneNetCoreUI.SiticoneToggleSwitch
    Friend WithEvents SiticoneButton_save_context As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_load_context As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneFlatPanel_trenn3 As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneFlatPanel_trenn2 As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneNavbar_tab As SiticoneNetCoreUI.SiticoneNavbar
    Friend WithEvents SiticonePanel_dock As SiticoneNetCoreUI.SiticonePanel
    Friend WithEvents SiticoneChip_model_info_Diffusion As SiticoneNetCoreUI.SiticoneChip
    Friend WithEvents SiticonePanel_Header As SiticoneNetCoreUI.SiticonePanel
    Friend WithEvents SiticoneButton_ragpath As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_close As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_min As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_max As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticonePanel_dockright As SiticoneNetCoreUI.SiticonePanel
    Friend WithEvents SiticoneDragForm_Header As SiticoneNetCoreUI.SiticoneDragForm
    Friend WithEvents SiticoneButton4_close1 As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_max1 As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_min1 As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_hamburg As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneBorderlessForm1 As SiticoneNetCoreUI.SiticoneBorderlessForm
    Friend WithEvents SiticoneButton_nav_r As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_nav_l As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticonePanel_llm_setting As SiticoneNetCoreUI.SiticonePanel
    Friend WithEvents SiticoneButton_LLM As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_nav_clear As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents Timer_LLM_progress As Timer
    Friend WithEvents TabPage_sshbot As TabPage
    Friend WithEvents SiticoneFlatPanel1 As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneLabel15 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneToggleSwitch_sshbot As SiticoneNetCoreUI.SiticoneToggleSwitch
    Friend WithEvents SiticoneButton_ssh_system As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneLabel3 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneTextArea_ssh_system As SiticoneNetCoreUI.SiticoneTextArea
    Friend WithEvents WebViewTerminal As Microsoft.Web.WebView2.WinForms.WebView2
    Friend WithEvents SiticoneButton_connectssh As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneTextBox_ssh_address As SiticoneNetCoreUI.SiticoneTextBox
    Friend WithEvents SiticoneTextBox_ssh_user As SiticoneNetCoreUI.SiticoneTextBox
    Friend WithEvents SiticoneTextBox_ssh_pw As SiticoneNetCoreUI.SiticoneTextBox
    Friend WithEvents SiticoneButton_test As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneTextBox_ssh_regex As SiticoneNetCoreUI.SiticoneTextBox
    Friend WithEvents SiticoneTextBox_ssh_pwrequest As SiticoneNetCoreUI.SiticoneTextBox
    Friend WithEvents SiticoneTextBox_ssh_sudopw As SiticoneNetCoreUI.SiticoneTextBox
    Friend WithEvents SiticoneTextBox_ssh_timeout As SiticoneNetCoreUI.SiticoneTextBox
    Friend WithEvents SiticoneFlatPanel2 As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneLabel14 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneToggleSwitch_sshautoexecute As SiticoneNetCoreUI.SiticoneToggleSwitch
    Friend WithEvents SiticoneTextBox_ssh_maxi As SiticoneNetCoreUI.SiticoneTextBox
    Friend WithEvents SiticoneFlatPanel3 As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneLabel16 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneToggleSwitch_sshreinsert As SiticoneNetCoreUI.SiticoneToggleSwitch
    Friend WithEvents SiticoneTextArea_ssh_response As SiticoneNetCoreUI.SiticoneTextArea
    Friend WithEvents SiticoneButton_ssh_response As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneLabel17 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel18 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel21 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel20 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel19 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel23 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel22 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel24 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel25 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneButton_load_ssh As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_save_ssh As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_clear_prompt As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_audio As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneChip_model_info_Audio As SiticoneNetCoreUI.SiticoneChip
    Friend WithEvents SiticoneButton_wisper As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneDropdown_wisperlang As SiticoneNetCoreUI.SiticoneDropdown
    Friend WithEvents SiticoneLabel_whisperlang As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents TabPage_decision As TabPage
    Friend WithEvents SiticoneFlatPanel_decisiontools As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneLabel_decisiontools As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneToggleSwitch_decisiontools As SiticoneNetCoreUI.SiticoneToggleSwitch
    Friend WithEvents SiticoneLabel26 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents Scintilla_Decision_Json As ScintillaNET.Scintilla
    Friend WithEvents SiticoneChip_model_info_Decision As SiticoneNetCoreUI.SiticoneChip
    Friend WithEvents SiticoneButton_link_decition_tool As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_load_decision As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_save_decision As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneDropdown_vram As SiticoneNetCoreUI.SiticoneDropdown
    Friend WithEvents SiticoneDropdown_calc_ctx As SiticoneNetCoreUI.SiticoneDropdown
    Friend WithEvents PictureBox_vram_bar As PictureBox
    Friend WithEvents SiticoneLabel_num_ctx As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel_vram As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel_vram_base As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneDropdown_vram_base As SiticoneNetCoreUI.SiticoneDropdown
    Friend WithEvents SiticoneChip_model_info_Completion As SiticoneNetCoreUI.SiticoneChip
    Friend WithEvents SiticoneChip_model_info_Rerank As SiticoneNetCoreUI.SiticoneChip
    Friend WithEvents SiticoneChip_model_info_insert As SiticoneNetCoreUI.SiticoneChip
    Friend WithEvents SiticoneButton_show_ollama_ps As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneLabel_model_info_tags As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel_model_info_show As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneChip_model_info_Speech As SiticoneNetCoreUI.SiticoneChip
    Friend WithEvents SiticoneDropdown_voice As SiticoneNetCoreUI.SiticoneDropdown
    Friend WithEvents SiticoneLabel27 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneButton_chat_save As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneButton_chat_load As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneFlatPanel4 As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneLabel28 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneToggleSwitch_use_num_ctx As SiticoneNetCoreUI.SiticoneToggleSwitch
    Friend WithEvents SiticoneLabel29 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneTextBox_apikey As SiticoneNetCoreUI.SiticoneTextBox
    Friend WithEvents SiticonehLineProgress_llm_timeout As SiticoneNetCoreUI.SiticoneHLineProgress
    Friend WithEvents SiticoneButton_manage_servers As SiticoneNetCoreUI.SiticoneButton
    Friend WithEvents SiticoneToggleSwitch_stream_use As SiticoneNetCoreUI.SiticoneToggleSwitch
    Friend WithEvents SiticoneFlatPanel5 As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneLabel10 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneFlatPanel_trenn4 As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneFlatPanel6 As SiticoneNetCoreUI.SiticoneFlatPanel
    Friend WithEvents SiticoneLabel7 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneToggleSwitch_speech_api_use As SiticoneNetCoreUI.SiticoneToggleSwitch
    Friend WithEvents SplitContainer_model_info As SplitContainer
    Friend WithEvents SiticoneAuraGroupBox_chip_model As SiticoneNetCoreUI.SiticoneAuraGroupBox
    Friend WithEvents SiticoneAuraGroupBox_chip_model_in As SiticoneNetCoreUI.SiticoneAuraGroupBox
    Friend WithEvents SiticoneAuraGroupBox_chip_model_out As SiticoneNetCoreUI.SiticoneAuraGroupBox
    Friend WithEvents SiticoneAuraGroupBox_vram_calc As SiticoneNetCoreUI.SiticoneAuraGroupBox
    Friend WithEvents SiticoneLabel_vram1 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneDropdown_vram1 As SiticoneNetCoreUI.SiticoneDropdown
    Friend WithEvents SiticoneDropdown_vram_base1 As SiticoneNetCoreUI.SiticoneDropdown
    Friend WithEvents SiticoneLabel_vram_base1 As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneLabel_kv_cache_type As SiticoneNetCoreUI.SiticoneLabel
    Friend WithEvents SiticoneDropdown_kv_cache_type As SiticoneNetCoreUI.SiticoneDropdown

End Class
