# InventoryHub

A full-stack inventory application built for the **Full-Stack Integration** project:
an ASP.NET Core (.NET 8) back-end that serves a JSON API and a vanilla
HTML/CSS/JavaScript front-end that consumes it with `fetch`.

## Features

- **Back-end API** (`/api/products`):
  - `GET /api/products?search=&page=&pageSize=` - paged, searchable list
  - `GET /api/products/{id}` - single product (404 when missing)
  - `POST /api/products` - create (400 with validation messages)
  - `PUT /api/products/{id}` - update
  - `DELETE /api/products/{id}` - delete
- **Uniform JSON envelope** for every response:
  `{ "success": true, "data": ..., "error": null, "page": 1, "pageSize": 5, "total": 12 }`
- **Front-end** (`wwwroot/`): live product table, debounced search, pagination,
  add/edit/delete through the same JSON API, and inline error display.
- **Performance**: response compression (Brotli/Gzip), pagination, `Cache-Control`
  + `ETag` on the list endpoint, debounced search, async I/O.
- **Validation** on the model and the input DTO (name length, price/stock ranges).

## Run

```bash
dotnet run --urls http://127.0.0.1:5000
```

Open http://127.0.0.1:5000 - the front-end is served by the same back-end.

## Verified manually

- list, search (`?search=elec` returns only Electronics), pagination
- create (201), invalid create (400 with messages), update (200), delete (200 then 404)
- the UI: table renders 5 products, search filters to 2, a new product is created from the form

## How Copilot assisted in each step

1. **Integration code**: Copilot generated the first version of the `fetch`
   wrapper that parses the JSON envelope and surfaces `error` messages.
2. **Debugging**: Copilot suggested guarding `res.json()` with try/catch for
   non-JSON responses and pointed out that paginated results hide a new record
   on page 2 - fixed by showing the total count in the pager.
3. **JSON structures**: Copilot proposed the uniform `ApiResponse<T>` envelope
   used by every endpoint, keeping the front-end parsing in one place.
4. **Optimization**: Copilot recommended response compression, `ETag` caching
   headers and debouncing the search input; all were implemented and verified.

## Structure

```
Program.cs                 # minimal API endpoints + compression
Models/Product.cs          # Product, ProductInput, ApiResponse<T>
Services/ProductService.cs # thread-safe store with search/pagination/ETag
wwwroot/index.html         # front-end
wwwroot/app.js             # fetch-based integration
wwwroot/styles.css
```
