# CodeMentorAI – AI-Assisted Code Review and Skill Tracking Platform

CodeMentorAI is an AI-powered web application designed to help students improve their programming skills through automated code reviews, code execution, personalized feedback, and skill tracking.

The platform integrates Google's Gemini AI to analyze programming submissions, identify errors, suggest improvements, and generate corrected code with explanations. It also provides a code execution environment using Judge0.

## 🚀 Key Features

### 1. AI-Powered Code Review
- Automatically analyzes submitted programming code using Google Gemini AI.
- Identifies syntax errors, logical errors, and runtime issues.
- Evaluates code readability, efficiency, and best practices.
- Generates a score between 0 and 100.
- Provides strengths, improvements, corrected code, and detailed explanations.

### 2. Online Code Execution
- Execute programming code through the Judge0 API.
- View program output and compilation errors.
- Get execution time and memory usage.
- Receive execution status.

### 3. User Authentication and Security
- Student registration and login.
- JWT-based authentication and authorization.
- Secure password hashing.
- Email verification.
- Forgot password and password reset functionality.
- Rate limiting for authentication and password reset endpoints.

### 4. Student Dashboard
- View student dashboard information.
- Update student profile.
- Change account password.
- Track programming submissions and activities.

### 5. Skill Tracking
- Track student programming skills.
- Maintain student skill information.
- Analyze learning progress.

### 6. Practice History and Analytics
- Maintain programming submission history.
- View code review and practice-related information.
- Access student analytics and dashboard statistics.

### 7. Email Notifications
- Gmail SMTP integration.
- Email verification links.
- Password reset emails.

## 🛠️ Technologies Used

| Category | Technologies |
|---|---|
| Backend | C#, ASP.NET Core Web API |
| Framework | .NET 10 |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Authentication | JWT |
| AI Integration | Google Gemini API |
| Code Execution | Judge0 API |
| API Documentation | Swagger / OpenAPI |
| Logging | Serilog |
| Testing | xUnit, Moq |
| Frontend | HTML, CSS, JavaScript |
| Version Control | Git and GitHub |

## 🏗️ Project Structure

```text
CodeMentorAI/
│
├── CodeMentorAI.slnx
│
├── CodeMentorAI.Tests/
│   ├── Controllers/
│   ├── Integration/
│   ├── Middleware/
│   ├── Services/
│   └── AuthControllerTests.cs
│
├── WebApplication1/
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Middleware/
│   ├── Migrations/
│   ├── Models/
│   ├── Properties/
│   ├── Services/
│   ├── wwwroot/
│   ├── Program.cs
│   ├── appsettings.json
│   └── CodeMentorAI.csproj
│
└── .gitignore
```

## ⚙️ Installation and Setup

### Prerequisites

Make sure you have installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Visual Studio 2022 / VS Code](https://code.visualstudio.com/)
- [SQL Server / SQL Server LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb)
- [Git](https://git-scm.com/)
- Google Gemini API Key

### Step 1: Clone the Repository

```bash
git clone https://github.com/SabhyataSingh/CodeMentorAI.git
```

Navigate to the project directory:

```bash
cd CodeMentorAI
```

### Step 2: Configure Application Secrets

The application requires configuration values for JWT authentication, Gemini AI, Gmail SMTP, and the application URL.

Use .NET User Secrets to store sensitive configuration locally.

```bash
dotnet user-secrets set "Jwt:Key" "YOUR_STRONG_JWT_SECRET" --project WebApplication1/CodeMentorAI.csproj

dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY" --project WebApplication1/CodeMentorAI.csproj

dotnet user-secrets set "EmailSettings:SmtpServer" "smtp.gmail.com" --project WebApplication1/CodeMentorAI.csproj

dotnet user-secrets set "EmailSettings:SmtpPort" "587" --project WebApplication1/CodeMentorAI.csproj

dotnet user-secrets set "EmailSettings:SenderName" "CodeMentorAI" --project WebApplication1/CodeMentorAI.csproj

dotnet user-secrets set "EmailSettings:SenderEmail" "YOUR_EMAIL" --project WebApplication1/CodeMentorAI.csproj

dotnet user-secrets set "EmailSettings:Username" "YOUR_EMAIL" --project WebApplication1/CodeMentorAI.csproj

dotnet user-secrets set "EmailSettings:AppPassword" "YOUR_GMAIL_APP_PASSWORD" --project WebApplication1/CodeMentorAI.csproj

dotnet user-secrets set "AppSettings:BaseUrl" "https://localhost:YOUR_PORT" --project WebApplication1/CodeMentorAI.csproj
```

Replace the placeholder values with your actual credentials.

**Important:** Never upload API keys, passwords, JWT secrets, or other private credentials to GitHub.

### Step 3: Configure the Database

Update the connection string in `WebApplication1/appsettings.json` according to your SQL Server configuration.

The default configuration uses SQL Server LocalDB:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=CodeMentorAIDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
  }
}
```

### Step 4: Apply Database Migrations

Run:

```bash
dotnet ef database update --project WebApplication1/CodeMentorAI.csproj
```

If the EF CLI is not installed:

```bash
dotnet tool install --global dotnet-ef
```

### Step 5: Run the Application

```bash
dotnet restore CodeMentorAI.slnx
```

```bash
dotnet run --project WebApplication1/CodeMentorAI.csproj
```

Open the localhost URL displayed in your terminal.

Swagger API documentation is available in the Development environment.

## 🧪 Running Tests

The project includes unit and integration tests using xUnit.

Run all tests with:

```bash
dotnet test CodeMentorAI.slnx
```

## 🔗 API Modules

| Controller | Functionality |
|---|---|
| AuthController | Registration and login |
| CodeReviewController | AI-powered code review |
| CodeExecutionController | Online code execution |
| DashboardController | Student dashboard and profile |
| StudentSkillsController | Skill tracking |
| SubmissionsController | Programming submissions |
| PracticeHistoryController | Practice history |
| AnalyticsController | Student analytics |
| EmailVerificationController | Email verification |
| PasswordResetController | Password recovery |

## 🔐 Security

- JWT-based authentication.
- Password hashing.
- Protected student APIs.
- Authentication rate limiting.
- Password reset rate limiting.
- Secure storage of application secrets using .NET User Secrets.

## 🎯 Project Objective

The main objective of CodeMentorAI is to make programming practice more effective and accessible by combining artificial intelligence with automated code execution and student progress tracking.

It aims to help students understand their coding mistakes, improve programming logic, learn best practices, and continuously develop their technical skills.

## 👩‍💻 Author

**Sabhyata Singh**

B.Tech – Computer Science and Engineering (Data Science & AI)

GitHub: [SabhyataSingh](https://github.com/SabhyataSingh)

