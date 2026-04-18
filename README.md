# Pearlie — Setup & Installation Guide

Pearlie is a dental provider search app with a natural language search feature powered by GLiNER. It consists of two components that both need to be running:

- **ASP.NET backend** — serves the frontend and handles API requests
- **Python NER microservice** — extracts entities from natural language input using GLiNER

---

## Prerequisites

### 1. .NET 8 SDK

Check if you already have it:
```bash
dotnet --version
```

If not, download it from https://dotnet.microsoft.com/en-us/download/dotnet/8.0 and follow the installer for your OS.

---

### 2. Python 3.10+

Check if you already have it:
```bash
python3 --version
```

If not, download it from https://www.python.org/downloads/.

---

### 3. uv (recommended — much faster than pip)

`uv` is a Rust-based Python package manager that is significantly faster than pip for installing large ML dependencies like GLiNER and PyTorch.

**Linux / macOS:**
```bash
curl -Lsf https://astral.sh/uv/install.sh | sh
```

Then add it to your PATH (or restart your terminal):
```bash
source $HOME/.local/bin/env
```

Verify it works:
```bash
uv --version
```

**Windows:**
```powershell
powershell -ExecutionPolicy ByPass -c "irm https://astral.sh/uv/install.ps1 | iex"
```

> If you skip `uv`, you can use `pip` instead — just replace `uv venv` with `python3 -m venv .venv` and `uv pip install` with `pip install`. Expect the install to take significantly longer.

---

## Installation

### 1. Clone the repository

```bash
git clone <your-repo-url>
cd group_project
```

---

### 2. Set up the Python NER microservice

```bash
cd NerService
uv venv
source .venv/bin/activate
uv pip install -r requirements.txt
```

> **Note:** This installs GLiNER, PyTorch, and related dependencies — around 4-5GB total. Even with `uv` this will take a few minutes on the first install. Subsequent installs will be faster due to caching.

> **Windows:** Replace `source .venv/bin/activate` with `.venv\Scripts\activate`

---

### 3. Set up the ASP.NET backend

From the repo root:
```bash
cd Pearlie
dotnet restore
```

---

## Running the App

Both services need to be running at the same time. Open two terminals.

### Terminal 1 — NER microservice

```bash
cd NerService
source .venv/bin/activate
uvicorn main:app --host 0.0.0.0 --port 9167 
```

You should see:
```
INFO:     Uvicorn running on http://0.0.0.0:9167
```

> The first search request will be slow as GLiNER loads the model into memory. Subsequent requests will be fast.

---

### Terminal 2 — ASP.NET backend

```bash
cd Pearlie
dotnet run
```

You should see:
```
Now listening on: http://localhost:5167
```

Open your browser and go to http://localhost:5167.

---

## Using the App

There are two ways to search:

- **Search** — enter a state code (e.g. `FL`) and click Search for the original direct search
- **Ask Pearlie** — enter a natural language query and click Ask Pearlie

### Example natural language queries
```
find a dentist in Miami
pediatric dentist in Orlando FL
show me providers in zip 33101
individual providers in Florida
providers named Johnson in Miami
```

---

## Troubleshooting

**`uv` not found after install**
```bash
export PATH="$HOME/.local/bin:$PATH"
```

**NER service returns 502 from the ASP.NET app**
Make sure the Python service is running on port 8000 before starting the ASP.NET app.

**GLiNER model not downloading**
The model (`urchade/gliner_medium-v2.1`) is downloaded from HuggingFace on the first request. Make sure you have an internet connection when running the service for the first time.

**`dotnet run` fails with database errors**
The SQLite database is regenerated automatically on startup. If you see errors, try deleting `Pearlie/providers.db` and restarting.
