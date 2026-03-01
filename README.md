# RAG MAUI App — AnythingLLM + LM Studio

Aplicacion multiplataforma (.NET MAUI) que permite interactuar con un sistema **Retrieval-Augmented Generation (RAG)** local, usando **AnythingLLM** como motor de documentos y **LM Studio** como proveedor de LLM local. Desarrollada con arquitectura **MVVM** usando CommunityToolkit.Mvvm.

---

## Caracteristicas principales

- Gestion completa de **Workspaces** (crear, renombrar, eliminar)
- Subida de documentos (PDF, TXT, DOCX, Markdown, etc.) al RAG
- Asignacion y movimiento de documentos entre workspaces
- Actualizacion de embeddings en LM Studio
- **Modo Chat**: conversacion con historial de usuario/asistente
- **Modo Query**: consulta puntual sin contexto de sesion
- Configuracion del **System Prompt** persistente
- Visualizacion de **trazabilidad (chunks)**: documento origen, texto recortado y score de similitud

---

## Requisitos previos

| Herramienta | Version recomendada | Enlace |
|---|---|---|
| .NET MAUI | .NET 8 o superior | https://learn.microsoft.com/dotnet/maui |
| Visual Studio | 2022 v17.8+ con workload MAUI | https://visualstudio.microsoft.com |
| AnythingLLM Desktop | Ultima version estable | https://anythingllm.com |
| LM Studio | 0.2.x o superior | https://lmstudio.ai |

---

## Instalacion y compilacion

1. **Clona el repositorio**
```bash
git clone https://github.com/Phosky71/rag-maui-anythingllm.git
cd rag-maui-anythingllm
```

2. **Abre la solucion en Visual Studio**
   - Abre el archivo `RagMauiApp.sln`
   - Asegurate de tener instalado el workload de **.NET MAUI**

3. **Configura la conexion con AnythingLLM**
   - Abre AnythingLLM Desktop
   - Ve a `Settings > Developer API` y genera una nueva API Key
   - En la app MAUI, accede a la pantalla de **Configuracion** e introduce:
     - URL del servidor (por defecto: `http://localhost:3001`)
     - Tu API Key

4. **Configura el modelo LLM en AnythingLLM**
   - En AnythingLLM Desktop, ve a `Settings > AI Providers > LLM`
   - Selecciona **LM Studio** como proveedor
   - Asegurate de que LM Studio esta en ejecucion con un modelo cargado

5. **Compila y ejecuta**
   - Selecciona la plataforma destino (Windows, Android, iOS, macOS)
   - Pulsa `F5` o el boton **Ejecutar** en Visual Studio

---

## Guia de usuario

### 1. Gestion de Workspaces

Los workspaces son espacios independientes donde se agrupan documentos. Cada workspace tiene su propia base de datos vectorial.

- **Crear workspace**: Escribe el nombre en el campo de texto de la pestana *Workspaces* y pulsa **Crear**.
- **Renombrar workspace**: Selecciona el workspace de la lista, introduce el nuevo nombre y pulsa **Renombrar**.
- **Eliminar workspace**: Desliza el elemento hacia la izquierda (swipe) o usa el menu contextual y selecciona **Eliminar**. Se pedira confirmacion.

### 2. Gestion de Documentos

- **Seleccionar workspace destino**: Antes de subir un documento, selecciona el workspace en el selector de la parte superior.
- **Subir documento**: Pulsa el boton **Subir Documento** y selecciona el archivo desde tu dispositivo. Los formatos soportados son: PDF, TXT, DOCX, Markdown, entre otros.
- **Ver documentos**: La lista muestra todos los documentos del workspace seleccionado con su nombre y ruta interna.
- **Mover documento**: Haz clic izquierdo sobre el documento para seleccionarlo, luego clic derecho y elige **Mover**. Introduce el slug del workspace destino.
- **Eliminar documento**: Haz clic izquierdo para seleccionar, luego clic derecho y elige **Eliminar**. Se pedira confirmacion.

### 3. Chat y Consultas

- **Selecciona el workspace**: Usa el selector de la parte superior para elegir sobre que documentos quieres preguntar.
- **Modo Chat** (palanca activada): Mantiene el historial de conversacion. Ideal para preguntas encadenadas.
- **Modo Query** (palanca desactivada): Cada pregunta es independiente, sin contexto previo. Ideal para consultas puntuales.
- **Escribe tu pregunta**: En el campo de texto inferior escribe tu consulta y pulsa **Enviar**.
- **Trazabilidad (chunks)**: Debajo de cada respuesta del bot apareceran tarjetas verdes con:
  - Nombre del documento de origen
  - Score o nivel de confianza de similitud
  - Fragmento de texto exacto usado para construir la respuesta

### 4. System Prompt

El system prompt es la instruccion inicial que se inyecta al modelo antes de cada conversacion.

- Edita el texto en el cuadro **System Prompt** en la parte superior de la pantalla de Chat.
- Pulsa **Guardar** para que persista entre sesiones.
- Ejemplo: `Eres un asistente experto en programacion. Responde siempre en espanol y cita el documento del que extraes la informacion.`

---

## Estructura del proyecto

```
RagMauiApp/
|-- Models/           # Clases de datos: Workspace, Document, ChatMessage, SourceChunk
|-- ViewModels/       # Logica de presentacion MVVM: WorkspacesViewModel, DocumentsViewModel, ChatViewModel
|-- Views/            # Paginas XAML: WorkspacesPage, DocumentsPage, ChatPage, SettingsPage
|-- Services/         # Servicios: AnythingLlmService, SettingsService
|-- MauiProgram.cs    # Configuracion de inyeccion de dependencias
```

---

## Tecnologias utilizadas

- **.NET MAUI** — Framework multiplataforma
- **CommunityToolkit.Mvvm** — Implementacion del patron MVVM
- **AnythingLLM API v1** — Gestion de workspaces, documentos y chat RAG
- **LM Studio** — Servidor LLM local compatible con OpenAI API
- **System.Text.Json** — Serializacion/deserializacion de respuestas de la API

---

## Notas importantes

- AnythingLLM debe estar en ejecucion antes de abrir la app.
- El modelo LLM debe estar cargado en LM Studio para que el chat funcione correctamente.
- Si el chat devuelve un error 500, verifica en AnythingLLM Desktop que tienes un proveedor LLM configurado en `Settings > AI Providers > LLM`.
- Los documentos se suben primero al repositorio global de AnythingLLM y automaticamente se asignan al workspace seleccionado.
- Para que el RAG use los documentos al responder, asegurate de que el umbral de similitud en AnythingLLM no sea demasiado alto (`Settings > Vector Database > Document similarity threshold`).

---

## Autor

Desarrollado como practica universitaria para la asignatura de Sistemas de Informacion y Recuperacion de Datos.

**Phosky71** — Universidad / Cartagena, Murcia
