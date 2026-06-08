# Todo

A small to-do task manager — an ASP.NET Core (.NET 10) API and a Vue 3 Web App.
Users register, log in, and manage their own tasks (create, edit, complete, delete).

## Projects

- `backend/` — ASP.NET Core API . See [backend/README.md](backend/README.md).
- `frontend/` — Vue 3 web app. See [frontend/README.md](frontend/README.md).

## Run it 

```bash
# 1. Backend  → http://localhost:5123
cd backend
dotnet run --project TodoApi

# 2. Frontend → http://localhost:5173
cd frontend
cp .env.example .env      # set VITE_API_BASE_URL if the backend isn't on :5123
npm install
npm run dev
```

Then open http://localhost:5173 and register an account.

Each project's README covers its prerequisites, tests, assumptions, and notes.
