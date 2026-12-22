# Kutuphanem

![build](https://github.com/kemalsucu175/KutuphanemProject/actions/workflows/build.yml/badge.svg)

A personal library tracker for Android, built with .NET MAUI for CET 301 (Boğaziçi University, Fall 2026). You use it to record the books you own: title, author, page count, reading status, and which shelf at home it sits on.

## What it does

| Screen | What you can do |
|---|---|
| **Ekle / Düzenle** (Add / Edit) | Add a new book or edit an existing one. The Save button stays disabled until title, author and a valid page count are filled in. |
| **Kitaplığım** (My Library) | See all books, search by title or author, edit or delete a book. |
| **Raflar** (Shelves) | Add your own shelves and delete empty ones. A shelf that still holds books cannot be deleted. See how many books are on each shelf and tap a shelf to list its books. |

Books and shelves are stored in a local SQLite database, so they are still there after the app is closed. The first time the app runs it creates three default shelves, which you can delete like any other.

## How it is built

The app follows MVVM with CommunityToolkit.Mvvm.

| Folder | Role |
|---|---|
| `Models` | `Book`, `Shelf`, `ReadingStatus`, `ShelfSummary` and the default shelf names |
| `Services` | `IBookRepository` and `SqliteBookRepository` (books and shelves) |
| `ViewModels` | `BooksViewModel` (add, edit, delete, search) and `ShelvesViewModel` (add and delete shelves, books grouped by shelf) |
| `Views` | `EditPage`, `LibraryPage`, `ShelvesPage` |

Pages talk only to a ViewModel, and a ViewModel talks only to `IBookRepository`. Which repository is used is decided in one place, `MauiProgram.cs`.

## Running it

You need the .NET 10 SDK, the MAUI Android workload (`dotnet workload install maui-android`), JDK 21 and an Android emulator or phone. Open `Kutuphanem.sln` in Rider, pick a device and press Run. To only build: `dotnet build Kutuphanem.csproj`.

## Known issues

- A shelf can be added or deleted, but not renamed.
- Only the Android target is built.
- If the database tables change during development, uninstall the app from the device first so it starts with a clean database. Test data is lost on purpose.