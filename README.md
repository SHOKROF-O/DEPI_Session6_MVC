# Session 6 - Edit / Delete with files + Error pages

Builds on Session 5 and adds:
- Books Edit (new image replaces the old one and the old file is deleted)
- Books Delete (the cover file is deleted too)
- Error handling: UseExceptionHandler("/Home/ServerError") + UseStatusCodePagesWithReExecute("/Home/StatusCode")
- NotFound (404) and InternalServerError (500) views

## Run
`Update-Database` then run LibrarySystem.PL
(the 500 page shows in Production, in Development you get the developer exception page)
