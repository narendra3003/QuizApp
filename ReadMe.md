# Quiz App (MCQ Style)

A web-based quiz application built using **.NET Core** and **MySQL**, featuring randomized multiple-choice questions with difficulty-based selection. The app provides a simple and interactive UI, real-time scoring, and result display.  

---

## 🚀 Features
- **Randomized Questions** – Each quiz session pulls random questions from the database.  
- **Difficulty-Based Selection** – Questions are tagged with difficulty scores, and quizzes balance average difficulty.  
- **Real-Time Scoring** – Score is calculated dynamically as the user answers.  
- **Result Display** – Final score and performance summary shown at the end.  
- **Simple API Layer** – REST APIs built with .NET Core for question retrieval and scoring.  
- **Clean UI** – Minimal front-end for easy navigation and user interaction.  

---

## 🛠 Tech Stack
- **Backend:** ASP.NET Core Web API  
- **Database:** MySQL (questions, difficulty levels, user scores)  
- **Frontend:** HTML/CSS/JavaScript

---

## ⚙️ Installation & Setup

### Prerequisites
- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)  
- [MySQL Server](https://dev.mysql.com/downloads/mysql/)  
- Node.js (if using React/Angular frontend)  

### Steps
1. **Clone the repository**
   ```bash
   git clone https://github.com/your-username/quiz-app.git
   cd quiz-app
    ```

2. **Configure the Database**
   * Create a new MySQL database (e.g., `quizdb`)
   * Update `appsettings.json` with your MySQL credentials

3. **Run Backend**

   ```bash
   cd QuizApp.API
   dotnet restore
   dotnet run
   ```

4. **Run Frontend (if React/Angular)**

   ```bash
   cd QuizApp.UI
   npm install
   npm start
   ```

5. **Access the App**

   * API: `http://localhost:5000/api/quiz`
   * Frontend: `http://localhost:3000/`

---

## 📊 Database Schema (Basic)

**Questions Table**

* `id` (PK)
* `question_text`
* `options` (JSON or separate table)
* `correct_answer`
* `difficulty` (int)

**Scores Table**

* `id` (PK)
* `user_id`
* `score`
* `date`

---

## 🎯 Future Enhancements

* User authentication & profiles
* Leaderboard & analytics
* Timer-based quizzes
* Adaptive difficulty adjustment
* Mobile-friendly responsive UI

---

## 📌 Scope

This project demonstrates:

* **Full-stack development** with .NET Core & MySQL
* **API-driven architecture** for scalable quiz apps
* **Frontend-backend integration** with real-time updates

---

## 🧑‍💻 Author

Developed by [Narendra Dukhande](https://github.com/narendra3003)

```
