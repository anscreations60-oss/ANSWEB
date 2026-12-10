# REST API Reference

Base URL: `/api` (Swagger UI available in Development at `/swagger`)

## Public Endpoints (`/api/public`)

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/public/stats` | Returns active theatres, cities, states, formats, and total screen counts. |
| `GET` | `/api/public/states` | Lists active states with city and theatre counts. |
| `GET` | `/api/public/cities?stateId={id}` | Lists active cities filtered by state. |
| `GET` | `/api/public/cinema-chains` | Lists distinct cinema chains for active theatres. |
| `GET` | `/api/public/formats` | Lists active advertising formats. |
| `GET` | `/api/public/theatres` | Paginated theatre search (`stateId`, `cityId`, `search`, `cinemaChain`, `formatId`, `page`, `pageSize`). |
| `POST` | `/api/public/enquiries` | Validates and saves a customer rate enquiry, calculates duration, and sends admin/customer emails. |

## Authentication (`/api/auth`)

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `POST` | `/api/auth/login` | Public | Authenticates `AdminUsers` or `StaffUsers` and returns JWT token. |
| `GET` | `/api/auth/me` | Bearer | Returns the current authenticated user's profile. |
| `POST` | `/api/auth/change-password` | Bearer | Updates password for the authenticated user. |

## Admin Endpoints (`/api/admin` — Bearer JWT Required)

### Dashboard & Enquiries
- `GET /api/admin/dashboard`
- `GET /api/admin/enquiries` (filters: `search`, `status`, `stateId`, `cityId`, `fromDate`, `toDate`, `page`, `pageSize`)
- `GET /api/admin/enquiries/export` (Excel `.xlsx`)
- `GET /api/admin/enquiries/{id}`
- `PATCH /api/admin/enquiries/{id}/status`
- `PATCH /api/admin/enquiries/{id}/assign`
- `POST /api/admin/enquiries/{id}/remarks`
- `POST /api/admin/enquiries/{id}/quotations`
- `POST /api/admin/quotations/{quotationId}/pdf`
- `POST /api/admin/quotations/{quotationId}/send`

### Theatres, Screens, Formats & Locations
- `GET /api/admin/theatres`, `POST`, `PUT /{id}`, `PATCH /{id}/toggle-status`, `DELETE /{id}`
- `POST /api/admin/theatres/{id}/image`
- `GET /api/admin/theatres/{id}/screens`, `POST`, `DELETE /{id}/screens/{screenId}`
- `GET /api/admin/theatres/export`, `GET /api/admin/theatres/template`, `POST /api/admin/theatres/bulk-upload`
- `GET /api/admin/states`, `POST`, `PUT /{id}`, `DELETE /{id}`
- `GET /api/admin/cities`, `POST`, `PUT /{id}`, `DELETE /{id}`
- `GET /api/admin/formats`, `POST`, `PUT /{id}`

### Reports, Users, SMTP & System
- `GET /api/admin/reports/{reportType}` (`state-theatres`, `city-theatres`, `theatre-enquiries`, `monthly-enquiries`, `campaign-dates`, `enquiry-conversion`, `customer-enquiries`)
- `GET /api/admin/reports/{reportType}/excel`
- `GET /api/admin/reports/{reportType}/pdf`
- `GET /api/admin/staff`, `POST`, `PUT /{id}`
- `GET /api/admin/admins`, `POST` (`SuperAdmin`)
- `GET /api/admin/email-settings`, `PUT`, `POST /test`
- `GET /api/admin/activity-logs`
- `POST /api/admin/system/backup`
