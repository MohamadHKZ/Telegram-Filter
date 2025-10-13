# 📡 Telegram Filter App

## 🚀 Overview

The **Telegram Filter App** is a C#/.NET application that monitors messages and photos from your chosen Telegram group(s).\
It automatically checks incoming messages against your skills using AI filtering and forwards the relevant content to your saved messages.

This tool is perfect for filtering opportunities, job posts, or content from Telegram and keeping everything organized in one place.

---

## ✨ Features

- 🔔 Continuously listens to messages and photos from one or more Telegram groups.
- 🤖 Filters content using AI to match your CV or skills.
- 📲 Automatically forwards relevant content to your saved messages.
- ⚡ Runs in the background seamlessly.

---

## 🛠️ Tech Stack

- **Windows Forms**
- **C# / .NET**
- **Telegram API**
- **Open Router Aggregator**

---

## ⚙️ Setup & Installation

1. **Clone the repository:**

   ```bash
   git clone https://github.com/yourusername/telegram-listener.git
   ```

2. **Set the required environment variables:**

   - `OpenRouterSettings__ApiKey`
   - `TelegramListnerServiceSettings__ApiHash`
   - `TelegramListnerServiceSettings__ApiId`

3. **Navigate to the TelegramFilterUi project:**

   ```bash
   cd TelegramFilterUi
   ```

4. **Run the project:**

   ```bash
   dotnet run
   ```

---

## 📄 Usage

Once the app is running:

1. It will automatically start listening to messages and photos in the configured Telegram groups.
2. Messages that match your skills will be filtered by the AI engine.
3. Relevant messages will be forwarded to your saved messages in Telegram.

You can leave the app running in the background while it continuously monitors your chosen groups.

---

## 📝 Notes

- Ensure your API keys and credentials are correctly set before running the app.
- The app requires an active internet connection to interact with Telegram and the AI filtering service.
- Only the configured Telegram groups will be monitored; make sure you have access to them.

---
