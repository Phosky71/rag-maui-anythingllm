# RAG MAUI App — AnythingLLM + LM Studio

A cross-platform mobile and desktop application built with **.NET MAUI** that enables interaction with a local **Retrieval-Augmented Generation (RAG)** system. It uses **AnythingLLM** as the document management and RAG engine, and **LM Studio** as the local LLM provider. The application follows the **MVVM** architectural pattern using **CommunityToolkit.Mvvm**.

---

## Features

- Full **Workspace** management (create, rename, delete)
- Document upload to the RAG system (PDF, TXT, DOCX, Markdown, and more)
- Document assignment and movement between workspaces
- Embedding updates via LM Studio
- **Chat Mode**: multi-turn conversation with full message history
- **Query Mode**: single-turn queries without session context
- Persistent **System Prompt** configuration
- **Source traceability (chunks)**: displays the source document, similarity score, and the exact text fragment used to build each response

---

## Prerequisites

| Tool | Recommended Version | Link |
|---|---|---|
| .NET MAUI | .NET 8 or higher | https://learn.microsoft.com/dotnet/maui |
| Visual Studio | 2022 v17.8+ with MAUI workload | https://visualstudio.microsoft.com |
| AnythingLLM Desktop | Latest stable version | https://anythingllm.com |
| LM Studio | 0.2.x or higher | https://lmstudio.ai |

---

## Installation & Setup

### 1. Clone the repository

```bash
git clone https://github.com/Phosky71/rag-maui-anythingllm.git
cd rag-maui-anythingllm
```

### 2. Open the solution in Visual Studio

- Open the `RagMauiApp.sln` file
- Ensure the **.NET MAUI** workload is installed

### 3. Configure the AnythingLLM connection

- Open **AnythingLLM Desktop**
- Navigate to `Settings > Developer API` and generate a new API Key
- In the MAUI app, go to the **Settings** screen and enter:
  - Server URL (default: `http://localhost:3001`)
  - Your API Key

### 4. Configure the LLM model in AnythingLLM

- In AnythingLLM Desktop, go to `Settings > AI Providers > LLM`
- Select **LM Studio** as the provider
- Ensure LM Studio is running with a model loaded

### 5. Build and run

- Select the target platform (Windows, Android, iOS, or macOS)
- Press `F5` or click the **Run** button in Visual Studio

---

## User Guide

### 1. Workspace Management

Workspaces are independent containers that group documents together. Each workspace maintains its own vector database.

- **Create workspace**: Type the name in the text field on the Workspaces tab and press **Create**.
- **Rename workspace**: Select the workspace from the list, enter the new name, and press **Rename**.
- **Delete workspace**: Swipe left on the item or use the context menu and select **Delete**. A confirmation prompt will appear.

### 2. Document Management

- **Select target workspace**: Choose the destination workspace using the picker at the top before uploading.
- **Upload document**: Tap the **Upload Document** button and select a file from your device. Supported formats include PDF, TXT, DOCX, Markdown, and others.
- **View documents**: The list displays all documents in the selected workspace with their name and internal path.
- **Move document**: Left-click a document to select it, then right-click and choose **Move**. Enter the target workspace slug.
- **Delete document**: Left-click to select, then right-click and choose **Delete**. A confirmation prompt will appear.

### 3. Chat & Queries

- **Select a workspace**: Use the picker at the top to choose which document set to query.
- **Chat Mode** (toggle on): Maintains conversation history. Best for follow-up questions.
- **Query Mode** (toggle off): Each question is independent with no prior context. Best for one-off lookups.
- **Send a message**: Type your question in the input field at the bottom and press **Send**.
- **Source chunks**: Below each bot response, green cards will display:
  - The source document name
  - The similarity confidence score
  - The exact text fragment used to generate the response

### 4. System Prompt

The system prompt is an initial instruction injected into the model before each conversation begins.

- Edit the text in the **System Prompt** field at the top of the Chat screen.
- Press **Save** to persist the prompt across sessions.
- Example: `You are an expert software engineering assistant. Always answer in English and cite the document from which you extract the information.`

---

## Project Structure

```
RagMauiApp/
|-- Models/       # Data classes: Workspace, Document, ChatMessage, SourceChunk
|-- ViewModels/   # MVVM presentation logic: WorkspacesViewModel, DocumentsViewModel, ChatViewModel
|-- Views/        # XAML pages: WorkspacesPage, DocumentsPage, ChatPage, SettingsPage
|-- Services/     # Services: AnythingLlmService, SettingsService
|-- MauiProgram.cs  # Dependency injection configuration
```

---

## Technologies

- **.NET MAUI** — Cross-platform UI framework
- **CommunityToolkit.Mvvm** — MVVM pattern implementation
- **AnythingLLM API v1** — Workspace, document, and RAG chat management
- **LM Studio** — Local LLM server compatible with the OpenAI API
- **System.Text.Json** — API response serialization/deserialization

---

## Important Notes

- AnythingLLM must be running before launching the app.
- The LLM model must be loaded in LM Studio for chat to function correctly.
- If chat returns a 500 error, verify that a LLM provider is configured in AnythingLLM under `Settings > AI Providers > LLM`.
- Documents are first uploaded to the global AnythingLLM repository and automatically assigned to the selected workspace.
- To ensure the RAG uses documents when generating responses, make sure the similarity threshold in AnythingLLM is not set too high (`Settings > Vector Database > Document similarity threshold`).

---

## Author

Developed as a university project for the Information and Data Retrieval Systems course.

**Phosky71** — University of Cartagena, Murcia, Spain
