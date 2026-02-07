# SmartClient AI

> **AI-Powered Customer Relationship Management System**
> 
> A production-ready CRM application built with .NET 8, MongoDB, and Groq AI for intelligent client analysis and prioritization.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=.net)
![MongoDB](https://img.shields.io/badge/MongoDB-4EA94B?logo=mongodb&logoColor=white)
![Groq AI](https://img.shields.io/badge/Groq-AI-orange)

---

## 📋 Table of Contents

- [Project Overview](#-project-overview)
- [Features](#-features)
- [Technology Stack](#-technology-stack)
- [Architecture](#-architecture)
- [Database Schema](#-database-schema)
- [AI Integration](#-ai-integration)
- [Setup Instructions](#-setup-instructions)
- [API Endpoints](#-api-endpoints)
- [Usage Guide](#-usage-guide)
- [Academic Context](#-academic-context)

---

## 🎯 Project Overview

**SmartClient AI** is a lightweight Customer Relationship Management (CRM) system designed for organizations to efficiently manage client information while leveraging Artificial Intelligence to analyze, prioritize, and extract insights from client data.

### Main Objectives

- Store and manage client information efficiently
- Perform full CRUD operations on client records
- Automatically analyze client notes/CVs using AI
- Classify clients by priority (High/Medium/Low)
- Extract keywords and generate professional summaries
- Display AI-driven insights in an intuitive dashboard

This project demonstrates the integration of modern .NET development with AI capabilities, making it ideal for:
- University evaluation and oral defense
- Data science & AI integration demonstration
- Learning .NET, MongoDB, and AI API integration
- Portfolio showcase

---

## ✨ Features

### Core Functionality

- ✅ **Complete CRUD Operations** - Create, Read, Update, Delete clients
- 🔍 **Advanced Search & Filtering** - Search by name, company, keywords, or priority
- 🤖 **AI-Powered Analysis** - Automatic priority classification and insight generation
- 📊 **Interactive Dashboard** - Real-time statistics and client overview
- 📱 **Responsive Design** - Works seamlessly on desktop and mobile devices
- 🎨 **Modern UI** - Clean, professional interface with intuitive navigation

### AI Capabilities

When a client is created or updated, the system automatically:

1. **Classifies Priority** → Analyzes client value and assigns High/Medium/Low priority
2. **Generates Summary** → Creates a professional 3-5 line client summary
3. **Extracts Keywords** → Identifies important skills, technologies, and terms

---

## 🛠️ Technology Stack

### Backend

- **.NET 8** - Latest ASP.NET Core framework
- **C#** - Primary programming language
- **ASP.NET Core Web API** - RESTful API endpoints
- **ASP.NET Core Razor Pages** - Server-side rendering

### Database

- **MongoDB** - NoSQL document database
- **MongoDB.Driver** - Official .NET driver for MongoDB

### AI Integration

- **Groq AI API** - Fast LLM inference
- **Model**: `llama-3.1-70b-versatile` - Advanced language model for text analysis

### Frontend

- **Razor Pages** - Server-side HTML generation
- **HTML5 / CSS3** - Modern web standards
- **Vanilla JavaScript** - Minimal client-side scripting

---

## 🏗️ Architecture

```
SmartClient AI
│
├── Controllers/             # API Controllers
│   ├── ClientsController.cs      # Client CRUD endpoints
│   └── DashboardController.cs    # Dashboard statistics
│
├── Models/                  # Data Models
│   ├── Client.cs                 # Client document model
│   ├── ClientCreateDto.cs        # Create DTO
│   ├── ClientUpdateDto.cs        # Update DTO
│   └── DashboardStats.cs         # Dashboard model
│
├── Services/                # Business Logic
│   ├── MongoDbService.cs         # Database connection
│   ├── GroqAiService.cs          # AI analysis
│   └── ClientService.cs          # Client operations
│
├── Pages/                   # Razor Pages UI
│   ├── Index.cshtml              # Dashboard
│   └── Clients/
│       ├── Create.cshtml         # Create client form
│       ├── Edit.cshtml           # Edit client form
│       └── Details.cshtml        # Client details view
│
├── wwwroot/                 # Static Files
│   └── css/
│       └── site.css              # Application styles
│
├── Program.cs               # Application entry point
└── appsettings.json         # Configuration
```

### Design Patterns

- **Repository Pattern** - Data access abstraction via services
- **Dependency Injection** - Service lifetime management
- **DTO Pattern** - Separate models for API input/output
- **Service Layer** - Business logic separation

---

## 🗄️ Database Schema

### MongoDB Collection: `SmartClient_AI`

Each client document contains:

```json
{
  "_id": "ObjectId",
  "name": "string",
  "email": "string",
  "phone": "string",
  "company": "string",
  "notes": "string",
  "aiAnalysis": {
    "priority": "High|Medium|Low",
    "summary": "string",
    "keywords": ["string"]
  },
  "createdAt": "DateTime",
  "updatedAt": "DateTime"
}
```

### Field Descriptions

| Field | Type | Description |
|-------|------|-------------|
| `_id` | ObjectId | Unique identifier |
| `name` | String | Client full name |
| `email` | String | Contact email |
| `phone` | String | Phone number |
| `company` | String | Company name |
| `notes` | String | Client notes or CV text (AI input) |
| `aiAnalysis.priority` | String | AI-determined priority level |
| `aiAnalysis.summary` | String | AI-generated professional summary |
| `aiAnalysis.keywords` | Array | AI-extracted keywords |
| `createdAt` | DateTime | Record creation timestamp |
| `updatedAt` | DateTime | Last update timestamp |

---

## 🤖 AI Integration

### Groq AI Implementation

The system uses **Groq AI's LLM API** with the `llama-3.1-70b-versatile` model for high-performance text analysis.

### Analysis Process

1. **Input**: Client notes or CV text
2. **Prompt Engineering**: Structured prompt requesting JSON output
3. **AI Processing**: Model analyzes text and generates insights
4. **Output Parsing**: JSON response extracted and validated
5. **Storage**: Results saved in client document

### Prompt Structure

The AI receives a detailed prompt that specifies:

- Classification criteria for priority levels
- Summary format and length requirements
- Keyword extraction guidelines
- Required JSON output format

### Error Handling

- **API Failures**: Graceful degradation with default values
- **Invalid Responses**: JSON parsing with fallback
- **Rate Limiting**: Retry logic and error logging
- **Empty Input**: Intelligent handling of missing data

---

## 🚀 Setup Instructions

### Prerequisites

1. **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
2. **MongoDB** - Local installation or MongoDB Atlas account
3. **Groq AI API Key** - Sign up at [console.groq.com](https://console.groq.com)

### Installation Steps

#### 1. Clone or Download the Project

```bash
cd "c:\Users\victus\Desktop\SmartClient AI"
```

#### 2. Configure MongoDB

**Option A: Local MongoDB**

- Install MongoDB Community Edition
- Start MongoDB service: `mongod`
- Connection string: `mongodb://localhost:27017`

**Option B: MongoDB Atlas (Recommended)**

- Create free cluster at [mongodb.com/cloud/atlas](https://www.mongodb.com/cloud/atlas)
- Get connection string from Atlas dashboard

#### 3. Configure Application Settings

Edit `appsettings.json`:

```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "SmartClient_AI",
    "CollectionName": "SmartClient_AI"
  },
  "GroqAI": {
    "ApiKey": "YOUR_GROQ_API_KEY_HERE",
    "Model": "llama-3.1-70b-versatile"
  }
}
```

> ⚠️ **Security Note**: Never commit API keys to version control. Use environment variables in production.

#### 4. Restore Dependencies

```bash
dotnet restore
```

#### 5. Build the Application

```bash
dotnet build
```

#### 6. Run the Application

```bash
dotnet run
```

The application will start at: `https://localhost:5001` or `http://localhost:5000`

#### 7. Access the Application

- **Dashboard**: https://localhost:5001/
- **Swagger API Docs**: https://localhost:5001/swagger

---

## 📡 API Endpoints

### Client Management

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/clients` | Get all clients |
| `GET` | `/api/clients/{id}` | Get client by ID |
| `POST` | `/api/clients` | Create new client (with AI analysis) |
| `PUT` | `/api/clients/{id}` | Update client (re-run AI if notes changed) |
| `DELETE` | `/api/clients/{id}` | Delete client |
| `GET` | `/api/clients/search?query={q}&priority={p}` | Search and filter clients |

### Dashboard

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/dashboard` | Get dashboard statistics |

### Example: Create Client

**Request:**

```http
POST /api/clients
Content-Type: application/json

{
  "name": "John Doe",
  "email": "john.doe@example.com",
  "phone": "+1 234 567 8900",
  "company": "TechCorp",
  "notes": "Senior software engineer with 10 years of experience in cloud architecture and microservices. Expertise in AWS, Kubernetes, Python, and Java."
}
```

**Response:**

```json
{
  "id": "65abc123def456789",
  "name": "John Doe",
  "email": "john.doe@example.com",
  "phone": "+1 234 567 8900",
  "company": "TechCorp",
  "notes": "Senior software engineer...",
  "aiAnalysis": {
    "priority": "High",
    "summary": "Highly experienced senior software engineer with a decade of expertise in cloud architecture and microservices. Strong technical background in modern DevOps practices and enterprise-scale systems.",
    "keywords": ["cloud architecture", "microservices", "AWS", "Kubernetes", "Python", "Java", "senior engineer"]
  },
  "createdAt": "2025-12-31T22:00:00Z",
  "updatedAt": "2025-12-31T22:00:00Z"
}
```

---

## 📖 Usage Guide

### Adding a Client

1. Navigate to the dashboard
2. Click "➕ Add New Client"
3. Fill in client information:
   - Name (required)
   - Email (required)
   - Phone
   - Company
   - Notes/CV text (for AI analysis)
4. Click "✨ Create Client & Analyze"
5. AI automatically analyzes and assigns priority

### Viewing Clients

- **Dashboard**: See all clients with statistics
- **Search**: Use the search bar to find clients by name, company, or keywords
- **Filter**: Filter by priority level (High/Medium/Low)
- **Details**: Click the 👁️ icon to view full client details

### Editing a Client

1. Click the ✏️ icon on a client row
2. Update information
3. If you modify the notes, AI will re-analyze
4. Click "💾 Save Changes"

### Deleting a Client

1. Click the 🗑️ icon on a client row
2. Confirm deletion

---

## 🎓 Academic Context

### Project Suitability

This project is designed for academic evaluation and demonstrates:

- **Software Engineering**: Clean architecture, design patterns, CRUD operations
- **Data Science & AI**: Integration of LLM for automated classification and NLP
- **Database Design**: NoSQL document modeling with MongoDB
- **Web Development**: Full-stack .NET application with modern UI
- **API Development**: RESTful services with proper HTTP semantics

### Oral Defense Talking Points

1. **Architecture Decision**: Why MongoDB over relational databases for this use case
2. **AI Integration**: How Groq AI enhances traditional CRM functionality
3. **Prompt Engineering**: The importance of structured prompts for consistent AI output
4. **Scalability**: How the service layer pattern enables horizontal scaling
5. **Error Handling**: Graceful degradation when AI services are unavailable
6. **Data Validation**: Both client-side and server-side validation strategies

### Future Enhancements

- User authentication and authorization
- Email notifications for high-priority clients
- Advanced analytics and reporting
- Export functionality (PDF, CSV)
- Multi-language support
- Integration with external CRM systems

---

## 📝 Development Notes

### Code Quality

- ✅ Dependency Injection throughout
- ✅ Async/await for all I/O operations
- ✅ Exception handling and logging
- ✅ Input validation with Data Annotations
- ✅ Clear separation of concerns
- ✅ Comprehensive code comments

### Testing Recommendations

While automated tests are not included in this version, recommended testing approaches:

1. **Unit Tests**: Test service methods independently
2. **Integration Tests**: Test MongoDB operations
3. **AI Mock Tests**: Test with mocked AI responses
4. **API Tests**: Use Swagger UI or Postman

---

## 👤 Author

**Academic Project - SmartClient AI**

Developed as a comprehensive demonstration of:
- .NET 8 development
- MongoDB integration
- AI/ML API integration
- Modern web application architecture

---

## 📄 License

This is an academic project for educational purposes.

---

## 🙏 Acknowledgments

- **Groq** for providing fast LLM inference API
- **MongoDB** for flexible document database
- **Microsoft** for the .NET framework

---

## 📞 Support

For questions about this project:
- Review the code comments
- Check the Swagger API documentation at `/swagger`
- Examine the service layer for business logic

---

**Built with ❤️ using .NET 8, MongoDB, and Groq AI**
