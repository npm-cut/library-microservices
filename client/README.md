# Web client

React 19 + Vite single-page app for the library system. It talks to the six APIs through a Vite dev proxy (`/svc/<api>` → `http://localhost:<port>`), so the APIs do not need CORS.

```bash
npm ci
npm run dev      # http://localhost:5173
npm run build
npm run lint
```

Screens: catalog, loans, reservations, fines and notifications for readers; book, loan, reservation, fine and user management for administrators. The session token is kept in `sessionStorage` (see ADR-003).
