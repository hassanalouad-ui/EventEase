# EventEase - Event Management Application

EventEase is a modern web application built with Blazor that enables users to browse, view details, and register for corporate and social events. The project now includes advanced validation, session tracking, virtualization for large lists, and robust error handling.

## 🎯 Project Overview

This application was created across three activities:
- **Activity 1:** Foundation (components, routing, data binding)
- **Activity 2:** Debugging & performance hardening (validation, graceful routing errors, virtualization)
- **Activity 3:** Advanced features (session tracking, richer validation, attendance awareness)

## ✨ Features

### 1. Event Card Component
- Reusable `EventCard` component displaying event information
- Shows event name, date, location, and attendance statistics
- Visual capacity indicator with progress bar
- Action buttons for viewing details and registration
- Responsive design with hover effects

### 2. Two-Way Data Binding & Validation
- Interactive search functionality with debounced, real-time filtering
- Category dropdown with dynamic event filtering
- Registration form with bound input fields and inline validation messages:
   - First Name, Last Name (required)
   - Email Address with validation (required)
   - Phone Number (optional)
   - Company/Organization (optional)
   - Special Requirements/Comments (optional)
   - Terms and Conditions checkbox (required)
### 3. State Management & Attendance Awareness
- `UserSessionService` tracks user name/email and registered event IDs for the session
- Event cards show “registered” badge and disable registration when already registered
- Event details show per-user status and disable actions appropriately

### 4. Page Navigation & Routing
- **Home Page** (`/`) - Welcome page with feature highlights
- **Event List** (`/events`) - Browse all events with search and filter
- **Event Details** (`/events/{id}`) - Detailed view of a specific event (with loading/not-found states)
- **Event Registration** (`/events/{id}/register`) - Registration form with validation and session prefill
- **Not Found** (`/error/404`) - Friendly 404 page surfaced via router `<NotFound>` fallback
- Navigation menu with Bootstrap icons and active state

## 🏗️ Project Structure

```
EventEase/
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor
│   │   └── NavMenu.razor
│   ├── Pages/
│   │   ├── Home.razor
│   │   ├── EventList.razor
│   │   ├── EventDetails.razor
│   │   └── EventRegistration.razor
│   ├── EventCard.razor          # Reusable event card component
│   └── _Imports.razor
├── Models/
│   └── Event.cs                 # Event data model
├── Services/
│   ├── EventService.cs          # Event data service with mock data
│   └── UserSessionService.cs    # Session-scoped user state (profile + registrations)
├── wwwroot/                     # Static files (CSS, JS, images)
├── Program.cs                   # Application configuration
└── EventEase.csproj
```

## 🔧 Technical Implementation

### Event Model
The `Event` class includes:
- `Id` - Unique identifier
- `Name` - Event name
- `Date` - Event date and time
- `Location` - Event venue
- `Description` - Detailed description
- `Category` - Event type (Conference, Corporate, Social)
- `Capacity` - Maximum attendees
- `RegisteredAttendees` - Current registration count

### Services
- **EventService** (singleton): mock data, lookup by ID/category, search, registration with capacity checks
- **UserSessionService** (scoped): stores user profile (name/email) and registered event IDs for the session

### Data Binding Examples

**One-Way Binding:**
```razor
<h3>@EventItem.Name</h3>
<p>@EventItem.Date.ToString("MMMM dd, yyyy")</p>
```

**Two-Way Binding:**
```razor
<input type="text" @bind="firstName" @bind:event="oninput" />
<select @bind="selectedCategory" @bind:after="FilterEvents">
```

**Inline Validation Messages (Registration):**
```razor
@if (fieldErrors.TryGetValue("email", out var emailError))
{
   <div class="field-error">@emailError</div>
}
```

### Routing Configuration
- `@page` directives define routes
- Route parameters: `/events/{id:int}`
- `NavigationManager` service for programmatic navigation
- Router `<NotFound>` renders `NotFound.razor` for invalid paths

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio 2022, VS Code, or Rider

### Running the Application

1. **Navigate to the project directory:**
   ```bash
   cd /home/hassan/Documents/Projects/EventEase
   ```

2. **Build the project:**
   ```bash
   dotnet build
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```

4. **Open your browser:**
   - Navigate to `https://localhost:[port]` (port number shown in terminal)
   - Or `http://localhost:[port]` for HTTP

### Development

Watch mode for automatic reloading during development:
```bash
dotnet watch run
```

## 📱 Usage Guide

### Browsing Events
1. Click "Events" in the navigation menu or "Browse Events" button on home page
2. View all available events in card format; large lists render via virtualization for smooth scrolling
3. Use the search box to filter by event name, description, or location (debounced)
4. Use the category dropdown to filter by event type

### Viewing Event Details
1. Click "View Details" button on any event card
2. See comprehensive event information including:
   - Full description
   - Date, time, and location
   - Availability status
   - Capacity visualization
   - Per-user registration status
3. Click "Register Now" to proceed to registration (disabled if already registered or full)

### Registering for an Event
1. From event details page, click "Register Now"
2. Fill out the registration form:
   - Required: first name, last name, email, agree to terms
   - Optional: phone, company, comments
   - Inline validation messages guide corrections
3. On first successful registration, session is saved (name/email) and future forms prefill
4. Registered events are tracked per session; cards/buttons reflect status

## 🎨 Styling

The application uses:
- Custom CSS with scoped component styles
- Responsive design with media queries
- Modern color scheme featuring purple accent (`#512bd4`)
- Bootstrap Icons for navigation
- Smooth transitions and hover effects

## 🔄 Mock Data

The application includes 5 sample events:
1. Annual Tech Conference 2025
2. Corporate Team Building Retreat
3. Holiday Gala 2025
4. Product Launch Event
5. Community Fundraiser

## 🔜 Future Enhancements (Activities 2 & 3)

This foundation will support:
- **Activity 2:** Debugging and optimization tasks
- **Activity 3:** Feature expansion and enhancements

## 📝 Key Concepts Demonstrated

1. **Component-Based Architecture**
   - Reusable EventCard component
   - Separation of concerns with layout components

2. **Data Binding**
   - One-way binding for display
   - Two-way binding for forms and filters
   - Event callbacks between components

3. **Routing & Navigation**
   - Route parameters
   - Programmatic navigation
   - NavLink with active state

4. **Services & Dependency Injection**
   - EventService registered as singleton
   - Injected into components with `@inject`

5. **State Management**
   - Component-level state with `@code` blocks
   - Form validation logic

## 🛠️ Technologies Used

- **Framework:** ASP.NET Core Blazor (.NET 8.0)
- **Language:** C#
- **Styling:** CSS3 with scoped styles
- **Icons:** Bootstrap Icons (SVG)
- **Architecture:** Server-side rendering with interactive components

## 📄 License

This is a learning project created as part of a training activity.

## 👤 Author

Hassan - EventEase Development Team

---

**Note:** This is Activity 1 of a 3-part series. The application structure and components created here will serve as the foundation for debugging exercises in Activity 2 and feature expansion in Activity 3.
