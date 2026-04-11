# SmartTasks

SmartTasks is a .NET MAUI mobile application designed to help users manage personal tasks in a simple and organised way. The project was developed as part of the 6004CMD Mobile App Development module.

## Background and Motivation
The motivation behind this project was to create a practical productivity app that demonstrates the key mobile development skills covered in the module. A task management application was chosen because it is realistic, easy to test, and suitable for showcasing MVVM architecture, database integration, authentication, UI design, custom controls, and cloud services in one project.

## Main Features
- User registration and login with Firebase Authentication
- Secure session storage using SecureStorage
- Local task management with SQLite
- Create, read, update, and delete task functionality
- Search and filter tasks
- Task statistics dashboard
- Custom task statistics control on the Home page
- Theme settings with persistent app theme switching
- Dedicated Cloud Sync page for Firestore upload and download
- About page with project summary
- Authentication-aware UI behaviour

## Technologies Used
- C#
- .NET MAUI
- SQLite
- Firebase Authentication REST API
- Firebase Firestore REST API
- SecureStorage
- MVVM pattern with ViewModels and Services

## App Structure
The project follows a layered structure with separate folders for:
- Models
- ViewModels
- Services
- Interfaces
- Views
- Controls

This was done to improve separation of concerns, maintainability, and code clarity. The application also includes dedicated pages and view models for login, registration, cloud synchronisation, settings, and task management.

## Cloud and API Integration
The application integrates Firebase Authentication for email/password login and Firestore for cloud task synchronisation. This demonstrates how cloud computing can enhance mobile applications through secure authentication and cloud-based persistence alongside local SQLite storage.

## How to Use
1. Register a new account or sign in with an existing account.
2. Create and manage tasks locally.
3. Search tasks and view task statistics on the Home page.
4. Edit and delete tasks as needed.
5. Use the Cloud Sync page to upload local tasks to Firestore or download tasks from Firestore.
6. Change the app theme in Settings.

## Project Aim
The main aim of SmartTasks is to demonstrate a complete mobile app that combines local usability, secure access, structured architecture, and cloud-enhanced functionality in one project.