# ClearDay

ClearDay is a small **console application for organizing daily tasks**, built with **C# and .NET**.

I started this project to practice C# fundamentals and to apply concepts like code organization, separation of responsibilities, and clean structure — the kind of things that matter in real-world development, even in simple applications.

---

## What the application does

ClearDay allows you to manage tasks directly from the terminal. The focus is not on having many features, but on having **clear, readable, and well-structured code**.

Current features:

* Create tasks
* View all tasks
* Mark tasks as completed
* Simple text-based menu

---

## Tech choices

* **C# / .NET 10** – core language and runtime
* **Console Application** – keeps the project focused on logic and structure
* **JetBrains Rider** – development environment
* **Git & GitHub** – version control and project history

---

## Project structure

```text
ClearDay.App
├── Models        # Domain models
├── Interfaces    # Service contracts
├── Services      # Application logic
├── Utils         # Menu and helper classes
└── Program.cs    # Entry point
```

The project is structured this way to keep concerns separated and to make future changes (such as moving to a Web API) easier.

---

## How to run the project

You need the **.NET 10 SDK** installed.

```bash
git clone https://github.com/juhsuedde/clearday.git
cd clearday
dotnet run --project ClearDay.App
```

---

## What I practiced with this project

* Object-Oriented Programming in C#
* Interfaces and abstractions
* Separation of concerns
* Basic error handling
* Writing small, focused classes
* Using Git with meaningful commits

---

## Possible next steps

Some improvements I plan to work on:

* Better input validation and user feedback
* Persisting tasks (file or database)
* Refactoring the project into an ASP.NET Web API
* Adding automated tests

---

## About me

**Juliana Suedde**

IT / Computer Science student

Interested in backend development with C#

---

This project is part of my learning process and portfolio, and it will continue to evolve as I improve my skills.
