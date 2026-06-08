# Todo — Frontend

Vue 3 web app for the Todo API: register / log in, then manage your
own tasks (create, edit, complete, delete). Built with Vue 3 + TypeScript, Vite,
Pinia, Vue Router, and Tailwind CSS.

## Prerequisites

- **Node.js 20.19+ or 22.12+** 
- **The backend API running** — by default this app expects it at
  `http://localhost:5123` (see `../backend/README.MD`).

## Setup

From this `frontend/` directory:

```bash
cp .env.example .env     # set VITE_API_BASE_URL if the backend isn't on :5123
npm install
npm run dev              # serves http://localhost:5173
```

Open http://localhost:5173 and register an account.

Other commands:

```bash
npm run test:unit -- run   # unit tests
npm run build              # production build
```

## What it does

- **Auth** — The app allows a user to register and log in. A simple JWT is created
for a user after log in. A route guard is in place to ensure a user is authenticated to
access tasks. A simple store is used to keep the user data.
- **Tasks** — A user can manage a single list of all their task splt into active and coimpleted.
A user can create, edit, toggle complete,and delete their own tasks only. Form validation is
in place on the UI when managing tasks. A simple store is used to keep the data to be consitent with auth.

## Project structure

```text
frontend/src/
- api/          fetch wrapper + endpoint modules
- stores/       Pinia state 
- views/        routed pages 
- components/   View component breakdown
- router/       routes + auth guard + tests
- types/        API DTO types
- utils/        date helpers + tests
- assets/       base CSS
```

## Trade-offs/Assumptions

- The backend owns all validation and ownership rules but frontend also has validation that mirrors it
for a better UI expereince, but the server's response is the source of truth.
- Due dates are a calendar day with no time. They're sent/read as midnight UTC
so the date never shifts across timezones.
- No limit to dates, keeping it simple.
- There is no user management, keeping it simple.
- Logout is client side only to keep it simple its just a basic JWT with the needed user claim.
- Localstorage was used for the token for simplicity, no cookies or server side refresh token.
- Tests were kept basic just cover a few important scenarios.

## Scalability

- List updates happen in place, no refetching.
- Client validation is hit first, reduces server calls.
- The full task list is loaded into memory at once, we might want to introduce
  pagination, filtering, search and load incrementally, also some form of better organzation
  not a simple flat list.


## What could be added in the future

- Localstorage for the token survives refreshes but it not the best option to use. Could
move to in memory plus an httpOnly cookie with refresh-token rotation or use a session cookie.
- General session improvements for user timeout/refresh/intgeraction.
- Better mobile experience, not use modals for managing tasks.
- User management.
- List folders, pagination, filtering, sorting, and search.
- Introduce playwright with a few end-to-end tests on top of the current unit tests.
- Accessibility pass.
- CI/CD Actions for GitHub.
- Add a dockerfile.
