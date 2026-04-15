# Bug Report — Petstore API

Bugs found while working on the test assignment. 
Sharing these separately since they came up naturally during automation 
and felt wrong to just ignore.

---

## BUG-001: Wrong status code for invalid pet ID format

**Endpoints:** `GET /pet/{petId}`, `DELETE /pet/{petId}`

If you pass a string like `abc` as petId, the API returns **404** instead of **400**.
These mean completely different things — 404 is "I looked for it and didn't find it",
400 is "your request doesn't even make sense". Mixing these up makes client-side 
error handling a nightmare. Any decent REST API should validate the ID format first 
and return 400 before even attempting a lookup.

---

## BUG-002: POST /pet accepts literally any request body

**Endpoint:** `POST /pet`

Tried sending `{ "foo": "bar", "invalid": 123 }` — got back 200 OK.
No name, no photoUrls, nothing from the actual Pet schema. The API just accepted it.
Zero input validation. You could flood the store with garbage data and the API 
wouldn't bat an eye. Should be 400 or 422 at minimum.

---

## BUG-003: API returns long.MaxValue as pet ID under concurrent load

**Endpoint:** `POST /pet`

This one's actually pretty serious. When multiple POST requests hit the API 
simultaneously, it starts returning `9223372036854775807` (long.MaxValue) 
as the ID for all of them. So you end up with multiple completely different pets 
sharing the same ID. GET requests then just return whoever got there first — 
wrong data, wrong pet, no error.

Discovered this while running parallel tests — created "Kitty" with status "pending" 
and "Parrot" with status "sold" concurrently, both got the same ID, 
and GET returned "Doggo" with status "available" for both. 
Classic sign of broken ID generation under concurrent writes.
Would be catastrophic in any real production scenario with actual load.

---

## BUG-004: Newly created pets aren't immediately accessible via GET

**Endpoints:** `POST /pet` → `GET /pet/{petId}`

Create a pet, immediately GET it by the ID you just received — sometimes 404.
No read-after-write consistency guarantee. Had to implement retry logic with 
polling just to make the tests stable enough to run.

This is a fundamental REST expectation — if I just created a resource and got 
a 200 back with an ID, that resource should be immediately accessible. 
"Eventually consistent" is fine for some distributed systems but not for a 
synchronous REST API that returns 200 OK on creation.

---

## Quick summary

| # | Endpoint | What's broken | Severity |
|---|----------|---------------|----------|
| BUG-001 | GET/DELETE /pet/{id} | Returns 404 instead of 400 for invalid ID format | Medium |
| BUG-002 | POST /pet | Accepts any request body, no schema validation | Medium |
| BUG-003 | POST /pet | Returns long.MaxValue as ID under concurrent load | Critical |
| BUG-004 | POST → GET /pet | No read-after-write consistency | High |

All bugs are caught and reported automatically by the test suite on every run.