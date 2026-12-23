# Ollama Desktop

---

> **Languages:** [English](README.md) | [Deutsch](README.de.md)

---

> [!WARNING]
> **Development Discontinued:** Active development for **Ollama Desktop** has been discontinued. Going forward, only bug fixes will be provided for this application.
> Further development now takes place in the new project **[Ollama Web Client](https://github.com/barni007-pro/ollama-web-client)**.

**Ollama Desktop** is a Windows Graphical User Interface (GUI) for **Ollama** (built with .NET 8 / Windows Forms). It allows you to comfortably control local and remote AI models, fine-tune parameters, stream responses in real time, monitor VRAM and running models, and run autonomous workflows.

---

![Ollama Desktop Screenshot](./screenshots/response_html.png)

---

### ✨ Highlights
* **🤖 SSH Bot (Autonomous AI Agent):** Exclusive feature! Transforms the app into an autonomous system administrator that manages servers via SSH (with integrated xterm.js terminal), executes commands, and independently reacts to terminal outputs.
* **⚡ Real-Time Streaming & Live Status Updates:** Stream model responses token-by-token with granular lifecycle status indicators (model loading check via `/api/ps`, prompt prefill, thinking phase, generation, and a completion summary with tokens/sec metrics).
* **📊 Universal VRAM Calculator (Dual-GPU & KV Cache Quantization):** Architecture-aware VRAM estimation based on GGUF tensor metadata (`/api/show`), supporting hybrid architectures (e.g., Gemma 3/4 sliding windows, Qwen 3.5 SSM layers), **Dual-GPU** placement/splitting, configurable base system overhead, and **KV Cache Quantization** (`f16`, `q8_0`, `q4_0`).
* **🌐 Ollama Server Manager & Cloud / Remote Support:** Connect to local Ollama servers (`http://`) as well as Ollama Cloud, remote instances, and reverse proxies (`https://`) with Bearer API key authentication. Manage, switch, import, and export (`*.server.json`) multiple server profiles.
* **🖥️ Live Process Monitor (`/api/ps`):** Non-modal window showing models currently loaded in memory, including active context length, actual model size (`/api/tags`), memory usage, GPU/VRAM vs. CPU/RAM offload percentage, and local expiration timestamps.
* **🔊 Native Text-to-Speech (TTS):** Full support for speech-capable models (e.g., `lfm3-audio`, `lfm3-omni`, `phonon`) via `/v1/audio/speech` with a dedicated Speech API toggle, dynamic voice profile selector, and embedded HTML5 audio player.
* **🎙️ Live Voice Transcription (Whisper AI):** Offline real-time voice dictation directly into your prompt area. Powered by Whisper AI with Voice Activity Detection (VAD) that filters out background noise and trims silent pauses to prevent hallucinations.
* **🎧 Persistent Audio Device Config:** Dynamically switch between multiple microphones or input devices via a quick right-click context menu synchronized across both audio buttons. Your selection is saved automatically.
* **👁️ Multimodal Vision & Audio Support:** Attach images (`.jpg`, `.png`), screenshots, audio files (`.wav`, `.mp3`), or live microphone recordings directly in conversations (e.g., with `llava` or `gemma4`).
* **🔍 Automatic Capability Detection & Validation:** Dynamically reads model capabilities (`completion`, `vision`, `audio`, `speech`, `diffusion`, `tools`, `thinking`, `embedding`, `rerank`, `decision`, `insert`) and native `context_length` from Ollama metadata and warns if an active toggle or attachment is unsupported.
* **💾 Save/Load Chats, Contexts & Branching:** Step back and forward (`<-` / `->`) through conversation turns, branch from any earlier turn with model-aware context preservation, export/reload full sessions (`*.chat.json`) or raw context files (`*.cnt`), and export responses as **PDF**, **HTML**, or **Markdown**.
* **📄 Read Files & 📚 RAG Tool:** Import text files (`.pdf`, `.txt`, `.json`) directly into your prompt context, or chat with large documents (`.pdf`/`.txt`) via local keyword/synonym extraction.
* **🎯 Decision Tool (`/v1/systemone`):** Support for specialized classification and decision models (e.g., `tev1`, `clef`, `clef-flash`, `nimble`, `laya`) using structured `questions` JSON schemas (`noul`, `choice`, `score`) with optional vision inputs.
* **🧠 Thinking Mode & ⏱️ Performance Analysis:** Control reasoning/thinking models with a dedicated thinking viewer, inspect detailed timing statistics (load time, prompt & response tokens/sec), and track elapsed request time with a live timeout progress bar.
* **🛠️ Tools & Function Calling:** Local Python code execution triggered automatically by the model.
* **📦 JSON Mode:** Enforce structured responses using a custom JSON Schema.
* **💻 Code Execution:** Automatic extraction and direct execution of Python, PowerShell, Batch, or HTML/JavaScript code blocks (step-synchronized with chat history).
* **🧮 Formula Output:** Render mathematical formulas cleanly (LaTeX support).
* **🎨 Image Generation:** Support for diffusion/image generation models such as `x/z-image-turbo` and `x/flux2-klein`.

---

### 📥 [Download Latest Version](https://github.com/barni007-pro/ollama_desktop_client/releases/latest)

You have the choice between the **Portable** version (no installation required) and the **Setup** version (standard installation).

## 📦 Installation & Setup

### 🚀 Option 1: Portable Version
1. **Download:** Download `Ollama_Desktop_Portable_x.x.x.x.zip` from the [Releases](https://github.com/barni007-pro/ollama_desktop_client/releases) page.
2. **Extract:** Extract the archive into a folder of your choice.
3. **Start:** Run `Ollama_Desktop.exe` directly from the extracted folder.

### 💻 Option 2: Setup Version (Installer)
1. **Download:** Download `Ollama_Desktop_Setup_x.x.x.x.zip` from the [Releases](https://github.com/barni007-pro/ollama_desktop_client/releases) page.
2. **Extract:** Extract the installation file from the ZIP archive.
3. **Install:** Run the setup file and follow the on-screen instructions.
4. **Start:** Open the application after installation via the Start menu or the desktop shortcut.

---

> [!IMPORTANT]
> **Ollama Server:** Ensure that your local Ollama server is running (Terminal: `ollama serve`) or configure a remote/cloud Ollama endpoint via the **Server Manager**.
> **Whisper Model:** For the Live Voice Transcription feature, the application loads `ggml-base.bin` from the application startup folder. If you prefer another multilingual GGML Whisper model (e.g., `ggml-tiny.bin`), place it in the startup folder and rename it to `ggml-base.bin`.

---

## 🖼️ UI Overview

<details>
  <summary><b>Click here: View screenshots of all tabs (Click images to enlarge)</b></summary>

| Tab: Model Info | Tab: Model Parameter |
| :---: | :---: |
| [![Model Info](./screenshots/model_info.png)](./screenshots/model_info.png) | [![Model Parameter](./screenshots/model_parameter.png)](./screenshots/model_parameter.png) |
| **Tab: Tools** | **Tab: RAG Tool** |
| [![Tools](./screenshots/tools.png)](./screenshots/tools.png) | [![RAG Tool](./screenshots/rag_tool.png)](./screenshots/rag_tool.png) |
| **Tab: Decision Tool** | **Tab: Request JSON** |
| [![Decision Tool](./screenshots/decision_tool.png)](./screenshots/decision_tool.png) | [![Request JSON](./screenshots/request_json.png)](./screenshots/request_json.png) |
| **Tab: Response JSON** | **Tab: Response MarkDown** |
| [![Response JSON](./screenshots/response_json.png)](./screenshots/response_json.png) | [![Response MarkDown](./screenshots/response_markdown.png)](./screenshots/response_markdown.png) |
| **Tab: Response HTML** | **Tab: Code Parameter** |
| [![Response HTML](./screenshots/response_html.png)](./screenshots/response_html.png) | [![Code Parameter](./screenshots/code_parameter.png)](./screenshots/code_parameter.png) |
| **Tab: Code Block** | **Tab: SSH Bot** |
| [![Code Block](./screenshots/code_block.png)](./screenshots/code_block.png) | [![SSH Bot](./screenshots/ssh_bot.png)](./screenshots/ssh_bot.png) |

</details>

---

## 🚀 Quickstart

1. **Start Ollama Server:** Start the Ollama server in the background (Terminal: `ollama serve`), or select a remote server in the **Server Manager**.
2. **Load LLM List:** Click **Get LLM List** in the top left of the app to load your available models.
3. **Select Model:** Choose a model from the dropdown menu in the prompt area (e.g., `llama3`, `gemma4`, or `qwen3.5`).
4. **Execute Prompt:** Enter your question and press **Enter** (or the **Play Button ▶**). Use **Shift + Enter** for a line break.

*Tip: Make sure the server address in the top left is correct (Default: `localhost:11434`). Remote HTTPS servers and API keys can also be stored in the Server Manager. Press `Shift + F12` to open a live PowerShell debug log monitor.*

---

## 💬 Conversation Mode, Multimodal Support & History Branching

All chat and conversation functionality is fully integrated into **Generate Mode**, giving you full access to multimodal inputs (images, screenshots, audio files, and voice recordings) even during ongoing multi-turn conversations.

* **Integrated Conversation History:** Enable **Use Last Context** to carry the conversation context forward with each new prompt. The **Response HTML** tab renders the complete dialogue with user prompts displayed as speech bubbles.
* **Multimodal Inputs (Vision & Audio):** Attach images (`.jpg`, `.png`), screenshots, audio files (`.wav`, `.mp3`), or microphone recordings directly to any prompt using the prompt toolbar buttons.
* **History Navigation & Instant Branching:** Use the navigation buttons (`<-` / `->`) to step through previous turns. Metrics, token counts, and extracted code blocks update dynamically for each turn. Submitting a new prompt from an earlier turn automatically branches the conversation from that exact point.
* **Model-Aware Context Preservation:** Context tokens are bound to the model that generated them. Switching models temporarily does not discard your previous model's context, and the context status indicator visually reflects whether the active context matches the currently selected model.
* **Save & Load Sessions:** Export complete conversations to `*.chat.json` files or save/preload raw model context files (`*.cnt`) to resume sessions later.

---

## 📊 VRAM Calculator & Live Process Monitor

### VRAM Calculator (Tab: Model Info)
The built-in **VRAM Calculator** inspects GGUF tensor metadata via `/api/show` to estimate real memory usage before you run a model:
* **Architecture-Aware KV Cache:** Accurately accounts for hybrid architectures (such as Gemma 3/4 sliding-window attention and Qwen 3.5 SSM/recurrent layers) as well as compute-graph overhead.
* **Dual-GPU Simulation:** Configure VRAM capacity and base system overhead for both **GPU 1** (`VRAM` / `VRAM Base`) and **GPU 2** (`VRAM1` / `VRAM1 Base`). Simulates Ollama's placement logic (single GPU if it fits, proportional split across both GPUs otherwise) with per-GPU usage bars and system RAM offload warnings.
* **KV Cache Quantization:** Select your `OLLAMA_KV_CACHE_TYPE` (`f16`, `q8_0`, or `q4_0`) for exact GGML block-size calculations.
* **Context Size Sync (`num_ctx`):** Toggle **Use num_ctx** directly and choose context sizes up to 2M tokens, bidirectionally synchronized with the Model Parameters options table.

### Live Process Monitor (`/api/ps`)
Open the non-modal **Ollama Running Models** window to monitor active models in real time, including active context length, actual model file size (`/api/tags`), allocated memory, GPU/VRAM offload percentage, and local expiration time.

---

## 🤖 SSH Bot (Autonomous AI Agent) — 🌟 Unique Selling Proposition

The integrated SSH Bot transforms Ollama Desktop into a **fully automated Linux system administrator**. Unlike other clients that only generate code, this app can connect directly to your server via SSH (with an embedded **xterm.js** terminal), analyze problems, and resolve them autonomously!

* **Autonomous Execution:** Provide a goal (e.g., "Analyze the web server and fix the error"). The AI connects via SSH, executes commands, reads the terminal response (including intelligent RegEx detection for the shell prompt), and independently plans the next logical step.
* **Sudo Support:** The app seamlessly intercepts password requests (`sudo`) and automatically submits the stored password without interrupting the agent's flow.
* **Security Guardrails:** You maintain full control. Limit the maximum agent steps (infinite loop protection) and choose whether the bot can act **fully autonomously (Auto-Execute)** or if it should propose each command for manual approval first.
* **Custom Roles:** Customize the Response and System Prompts to assign specific profiles to the bot (e.g., Security Auditor, Network Admin), and save/load server profiles (`*.ssh.json`).

---

## 🛠 Model Parameters & Operating Switches

### 1. Streaming, Thinking & Speech API
* **Streaming Mode:** Enable real-time token streaming with live status headers/footers and performance metrics.
* **Thinking Mode:** Enable reasoning output for thinking-capable models, configure the thinking level, and inspect the model's reasoning via the **Thinking** viewer button.
* **Speech API (`/v1/audio/speech`):** Toggle native Text-to-Speech generation. Automatically pre-selected for models reporting the `speech` capability, with dynamic voice selection and an embedded HTML5 audio player.

### 2. System Prompt
Define the "personality" of the AI (e.g., "You are an experienced developer"). Enable **Use System Prompt** to send this instruction with your requests.

### 3. Output Format (JSON Mode)
Force the model to respond strictly in a defined **JSON Schema** format — ideal for developers who need structured data.

### 4. Content Prompt
Expands your prompt with attached text-based files such as `.txt`, `.json`, or `.pdf`.

### 5. Options Parameters
| Parameter | Description |
| :--- | :--- |
| `temperature` | **Creativity.** `0.0` is deterministic; `0.7-0.8` is natural (default); `1.2+` is experimental. |
| `top_p` | **Nucleus Sampling.** Considers words that reach a cumulative probability `P`. |
| `num_ctx` | **Context Window.** Determines how many tokens the model can process simultaneously. `2048` is default; `4096-8192+` for documents. |
| `repeat_penalty` | Prevents the model from repeating words (recommended: `1.1-1.2`). |
| `seed` | A fixed value (e.g., `42`) ensures that the same prompt with the same parameters always returns the same answer. |

*You can manually add custom parameters (including diffusion parameters like `width`, `height`, `num_steps`, `cfg_scale`) by clicking on the empty row (marked with `*`) in the table. All parameter profiles can be saved and loaded as `*.model.json`.*

---

## 🛠 Tools & Function Calling
The **Tools** tab turns the LLM into an agent that can automatically perform tasks like weather queries or calculations.
* **Tool JSON:** Define your tool interface schema here as reference documentation for the model.
* **Python Code:** Store the logic that should be executed locally. The app automatically runs this code when the model requests the tool and feeds the result back into the final response.

---

## 📄 RAG Tool (Chat with Documents)
Upload `.txt` or `.pdf` files to use them as a local knowledge base.
* **Workflow:** The app splits the file into sentences, extracts keywords/synonyms from your request, and provides the LLM with the matching text passages as background knowledge.
* **Delta Parameter:** Controls how much surrounding context (`0–9` sentences before and after a hit) is sent to the model.

---

## 🎯 Decision Tool (`/v1/systemone`)
Integrate specialized classification and decision models (e.g., `tev1`, `clef`, `clef-flash`, `nimble`, `laya`) using Ollama's `/v1/systemone` endpoint.
* **State & Vision Input:** Your main prompt serves as the `state` to evaluate; attached images are automatically included for vision-capable decision models.
* **Questions JSON:** Define structured decision questions supporting `noul` (boolean/probability classification), `choice` (multi-option categorization), and `score` (numerical rating/scaling).

---

## 💻 Code Generation & Execution
Extract and execute code in Python, PowerShell, Batch, or HTML/JavaScript directly in the app.
* **Execute List:** Define your interpreter paths (e.g., `python.exe`) in the **Code Parameter** tab.
* **Code Block Tab:** Numbered dropdown of all extracted code blocks (automatically synced with the currently viewed chat turn), syntax highlighting, save-to-file support, and **UseShellExecute** toggle to choose between captured background output or an external terminal window.

---

## ⚖️ Licenses & Third-Party Components

Ollama Desktop utilizes several open-source third-party libraries and components:

* **Ollama_Desktop:** [MIT License](https://opensource.org/licenses/MIT)
* **Newtonsoft.Json:** [MIT License](https://opensource.org/licenses/MIT)
* **Scintilla5.NET:** [MIT License](https://opensource.org/licenses/MIT)
* **SSH.NET:** [MIT License](https://opensource.org/licenses/MIT)
* **xterm.js:** [MIT License](https://github.com/xtermjs/xterm.js/blob/master/LICENSE) (Integrated terminal emulator for SSH Bot).
* **Whisper.net & Whisper.net.Runtime:** [MIT License](https://github.com/sandrohanea/whisper.net/blob/main/LICENSE) (Wrapper around ggerganov's whisper.cpp).
* **NAudio:** [MIT License](https://github.com/naudio/NAudio/blob/master/license.txt) (Audio playback and recording capabilities).
* **WebView2:** Microsoft Corporation Desktop Extension Utilities.
* **Markdig:** [BSD 2-Clause "Simplified" License](https://github.com/xoofx/markdig/blob/master/license.txt).
* **PdfPig:** [Apache License 2.0](http://www.apache.org/licenses/LICENSE-2.0).
* **Siticone.NetCore.UI:** Proprietary UI Component License.

---

## ☕ Support
Ollama Desktop is free and open-source. If you would like to support the development, you can donate via PayPal:

**[Donate via PayPal](https://www.paypal.com/cgi-bin/webscr?cmd=_donations&business=r.barnstorf@online.de&currency_code=EUR&source=url)**

Recipient: `r.barnstorf@online.de`
