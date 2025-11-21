# Media Library Management System

> A console-based digital media library for Sønderborg's library  
> OOP(E25) Workshop Project - Fall 2025

## 😌 Team Name
College Dropouts

## 👥 Team Members
- Peter Valach
- Natanael Feješ

## 🎶 Inspirational Music
College Dropout by Kanye West

## 📖 About
This project simulates a digital library management system where users can browse, borrow, rate, and interact with different types of media. Built using C# with proper object-oriented programming principles including inheritance, polymorphism, and interface-based design. Data persists to SQLite database. AI tools were used for C# syntax assistance, brainstorming, and documentation.

## 📋 Requirements Analysis

### Functional Requirements
- FR1: Support 7 media types (E-Books, Movies, Songs, Video Games, Apps, Podcasts, Images)
- FR2: Support 3 user roles (Borrower, Employee, Admin) with different permissions
- FR3: Rating system (1-5 stars) with average calculation - **only for borrowed items**
- FR4: Browse and filter media by type
- FR5: Data persistence with SQLite database
- FR6: Borrow/return functionality with availability tracking
- FR7: Employee can add/remove media
- FR8: Admin can manage users
- FR9: CSV import for initial data

### Non-Functional Requirements
- NFR1: Input validation with error handling
- NFR2: Extensible design using interfaces and polymorphism
- NFR3: 3-layer architecture (Presentation, Domain, Persistence)
- NFR4: Unit test coverage (35+ tests)
- NFR5: Data persistence - changes saved automatically to database

## 🔍 Design Process

### Verb-Noun Analysis
**Nouns → Classes**: Media, EBook, Movie, Song, VideoGame, App, Podcast, Image, User, Borrower, Employee, Admin, Library, DatabaseManager  
**Verbs → Interfaces**: Download → IDownloadable, Play → IPlayable, View → IViewable, Rate → IRatable, Borrow → Borrower methods

## 📇 CRC Cards

### Media Classes

| Class | Responsibilities | Collaborators |
|-------|-----------------|---------------|
| **Media** (Abstract) | Store common properties (Title, Genre, Year)<br>Manage rating system & calculate averages<br>Track borrow status & borrower<br>Define abstract display method | IRatable<br>All media types |
| **Image** | Store image properties (Resolution, FileFormat, **FileSize**, DateTaken)<br>Download & view capabilities | Media, IDownloadable, IViewable, IRatable |

### User Classes

| Class | Responsibilities | Collaborators |
|-------|-----------------|---------------|
| **Borrower** | Browse & list media<br>**Borrow & return media**<br>View details & rate **borrowed items**<br>Track borrowed items<br>Perform media actions | User, Library, Media, MenuSystem |

### System Classes

| Class | Responsibilities | Collaborators |
|-------|-----------------|---------------|
| **Library** | Store media & user collections<br>Add/remove media & users<br>**Handle borrow/return operations**<br>Filter media by type (generics)<br>**Persist changes to database** | Media, User, MenuSystem, **DatabaseManager** |
| **DatabaseManager** | **Initialize SQLite database**<br>**Save/load media & users**<br>**Update ratings & borrow status**<br>**Handle database transactions** | Media types, User types, Library |

### Interfaces

| Interface | Responsibilities | Implementers |
|-----------|-----------------|--------------|
| **IDownloadable** | Define download capability contract | EBook, Movie, Song, VideoGame, App, Podcast, Image |
| **IPlayable** | Define play capability contract | Movie, Song, VideoGame, Podcast |
| **IViewable** | Define view capability contract | EBook, Image |
| **IRatable** | Define rating capability contract<br>Ensure rating storage & average calculation | All Media types |

## 📊 UML Class Diagram

```mermaid
classDiagram

%% Interfaces
class IDownloadable {
    <>
    +Download() void
}
class IPlayable {
    <>
+Play() void
}
class IViewable {
    <>
    +View() void
}
class IRatable {
    <>
    +AverageRating double
    +AddRating(rating) void
    +GetRatings() Listdouble
}

%% Abstract Classes
class Media {
    <<abstract>>
    +Title string
    +Genre string
    +Year int
    +IsBorrowed bool
    +BorrowedBy string
    -ratings List~double~
    +AverageRating double
    +AddRating(rating, userName) void
    +DisplayDetails()* void
}

class User {
    <<abstract>>
    +Name string
    +Age int
    +CPR string
    #Role string
    +DisplayInfo() void
}

%% Media Types
class EBook {
    +Author string
    +Language string
    +Pages int
    +ISBN string
    +Download() void
    +View() void
}
class Movie {
    +Director string
    +Duration int
    +Download() void
    +Play() void
}
class Song {
    +Singer string
    +Composer string
    +Duration int
    +FileType string
    +Download() void
    +Play() void
}
class VideoGame {
    +Publisher string
    +Platform string
    +Download() void
    +Play() void
}
class App {
    +Version string
    +FileSize double
    +Download() void
}
class Podcast {
    +Host string
    +Episode int
    +Download() void
    +Play() void
}
class Image {
    +Resolution string
    +FileFormat string
    +FileSize double
    +Download() void
    +View() void
}

%% User Types
class Borrower {
    +BorrowedItems List~string~
    +BorrowItem(itemTitle) void
    +ReturnItem(itemTitle) void
    +HasBorrowed(itemTitle) bool
}
class Employee
class Admin

%% Library
class Library {
    -mediaItems List~Media~
    -users List~User~
    -dbManager DatabaseManager
    +AddMedia(media) void
    +RemoveMedia(media) void
    +BorrowMedia(media, userName) void
    +ReturnMedia(media, userName) void
    +GetMediaByType~T~() List~T~
    +AddUser(user) void
    +RemoveUser(user) void
}

class DatabaseManager {
    +SaveMedia(media) void
    +LoadAllMedia() List~Media~
    +SaveUser(user) void
    +LoadAllUsers() List~User~
    +UpdateMediaRatings(title, ratings) void
    +UpdateMediaBorrowStatus(title, status, user) void
}

%% Relationships
Media <|-- EBook
Media <|-- Movie
Media <|-- Song
Media <|-- VideoGame
Media <|-- App
Media <|-- Podcast
Media <|-- Image
Library --> DatabaseManager

Media ..|> IRatable
EBook ..|> IDownloadable
EBook ..|> IViewable
Movie ..|> IDownloadable
Movie ..|> IPlayable
Song ..|> IDownloadable
Song ..|> IPlayable
VideoGame ..|> IDownloadable
VideoGame ..|> IPlayable
App ..|> IDownloadable
Podcast ..|> IDownloadable
Podcast ..|> IPlayable
Image ..|> IDownloadable
Image ..|> IViewable

User <|-- Borrower
User <|-- Employee
User <|-- Admin

Library o-- Media
Library o-- User
```

## 🏗️ Architecture

**Layers**:
- **Presentation**: Console UI, menus, input validation
- **Domain**: Media models, user types, interfaces, library logic, borrow/return operations
- **Persistence**: SQLite database with automatic save/load

## ✨ Features
- **7 Media Types**: E-Books, Movies, Songs, Video Games, Apps, Podcasts, Images
- **3 User Roles**: Borrower (browse/borrow/rate), Employee (manage media), Admin (full access)
- **Borrow/Return System**: Track availability, enforce one borrower per item
- **Rating System**: 1-5 stars - **only for items you've borrowed**
- **SQLite Persistence**: All changes automatically saved to database
- **Interface-Based Design**: Flexible capability system
- **CSV Import**: Load initial data from CSV file

## 🚀 Getting Started

### Prerequisites
- .NET 8.0+ SDK

### Installation
git clone
cd MediaLibrary
dotnet add package Microsoft.Data.Sqlite
dotnet build
cd src/MediaLibrary
dotnet run


### First Time Setup
On first run, choose option 2 to import from CSV:

=== Database Loading ===
	1.	Load from database
	2.	Import from CSV (clears database)
		2

## 💻 Usage

**Borrower Menu**:
- List all media / Filter by type
- **Borrow media** (only available items)
- **Return media** (your borrowed items)
- **Rate media** (only your borrowed items)
- Download/Play/View actions

**Employee**: Manage collection (add/remove) + Borrower permissions  
**Admin**: Full access (users + media) + Employee permissions

## 💾 Database

The system uses **SQLite** (`medialibrary.db`) to persist:
- All media items with properties and ratings
- Borrow status (who borrowed what)
- All users with their roles and borrowed items

Changes are automatically saved on:
- Adding/removing media or users
- Borrowing/returning items
- Adding ratings

## 🧪 Testing

35+ unit tests covering:
- Media constructors & rating system
- Boundary values (rating: 1.0-5.0, age: 1-120)
- Library operations (add/remove/filter)
- Borrow/return enforcement
- Database save/load operations

cd tests/MediaLibrary.Tests
dotnet test –verbosity normal

## 🎯 Design Decisions

**Interfaces over inheritance**: Flexible capability mixing (Song is both IPlayable + IDownloadable)  
**Abstract base classes**: Shared state (Media) and behavior (User)  
**SQLite for persistence**: Lightweight, serverless, file-based database  
**Borrow-before-rate rule**: Ensures ratings come from actual users of the media  
**3-layer separation**: Easy to swap database implementation later

## 📊 Sprint Progress
- ✅ Sprint 1: Git setup
- ✅ Sprint 2: Requirements, UML diagram
- ✅ Sprint 3: Implementation
- ✅ Sprint 4: Testing (35+ unit tests)
- ✅ Sprint 5.3: SQLite database persistence
- ⚠️ Sprint 5.4: Borrow/return (partially complete)

## 🛠️ Technologies
C# 12, .NET 9.0, xUnit, LINQ, SQLite

---

**Made with ☕ by College Dropouts**