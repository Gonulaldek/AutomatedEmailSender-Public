# Automated Email Sender

Automated Email Sender is a C# desktop application prototype developed to practice email automation, basic Windows Forms development, SMTP usage, and scheduled task logic.

The project allows users to prepare an email with sender, receiver, subject, and message content. It was built as a personal learning project while practicing C#, .NET, desktop UI development, and automation workflows.

## Project Status

**Status:** Prototype

The project is functional as a learning prototype. It demonstrates the core idea of preparing and sending emails through a desktop interface. Scheduling logic and UI improvements are part of the development process.

## Features

- Desktop interface built with C#
- Email sender input
- Receiver email input
- Subject input
- Message body input
- SMTP-based email sending logic
- Basic form validation
- Date and time selection experiments for scheduled sending
- Simple Windows Forms workflow

## Technologies

- C#
- .NET
- Windows Forms
- SMTP
- Visual Studio
- Git / GitHub

## Why I Built This

I built this project to practice real automation logic with C# instead of only writing small console examples.

The project helped me understand how desktop applications collect user input, validate form data, use external services such as SMTP, and structure basic automation behavior.

## Main Learning Goals

The main goals of this project were:

- Practicing C# syntax and structure
- Building a Windows Forms interface
- Handling user input from textboxes
- Sending email through SMTP
- Understanding application passwords and email security
- Testing scheduled sending logic
- Preparing a project for GitHub without exposing sensitive data

## Security Notice

This repository does **not** include any personal email password, app password, token, or private credential.

Sensitive information should never be committed to GitHub.

If you want to test this project, use your own email configuration and keep credentials outside the public repository.

Recommended sensitive values to avoid committing:

```txt
Email address
SMTP password
App password
API key
Access token
```

## Project Structure

```txt
AutomatedEmailSender-Public/
├── AutomatedEmailSender.sln
├── AutomatedEmailSender/
│   ├── Form1.cs
│   ├── Form1.Designer.cs
│   ├── Program.cs
│   └── AutomatedEmailSender.csproj
├── .gitignore
└── README.md
```

> The exact structure may vary depending on the Visual Studio project setup.

## How to Run

1. Clone the repository:

```bash
git clone https://github.com/Gonulaldek/AutomatedEmailSender-Public.git
```

2. Open the solution file in Visual Studio:

```txt
AutomatedEmailSender.sln
```

3. Restore dependencies if Visual Studio asks for it.

4. Build the project.

5. Run the application.

## SMTP Configuration

To send emails, SMTP settings must be configured correctly.

Example SMTP values for Gmail:

```txt
SMTP Server: smtp.gmail.com
Port: 587
SSL/TLS: Enabled
```

For Gmail, a normal account password should not be used directly. An application password should be used instead.

Do not upload real credentials to GitHub.

## What I Learned

While building this project, I practiced:

- C# Windows Forms development
- Working with textboxes, buttons, and events
- SMTP mail sending logic
- Basic form validation
- Handling user input
- Timer and DateTimePicker usage
- GitHub repository cleanup
- Writing safer public project documentation

## Current Limitations

This project is a learning prototype, so it has some limitations:

- It is not a production email service
- It does not include a database
- It does not include advanced error logging
- It does not include user account management
- Scheduling logic may require further improvement before real use

## Planned Improvements

Possible future improvements:

- Better error messages
- Cleaner UI design
- Safer credential handling
- `.env` or config-based SMTP settings
- Email template support
- Scheduled email queue
- Log panel for sent emails
- Exportable sending history

## Turkish Summary

Bu proje, C# ve Windows Forms kullanılarak geliştirilmiş basit bir masaüstü mail otomasyon prototipidir.

Amaç; kullanıcıdan alıcı, konu ve mesaj bilgilerini alarak SMTP üzerinden mail gönderme mantığını öğrenmek ve temel masaüstü uygulama geliştirme pratiği kazanmaktır.

Proje kişisel öğrenme ve portfolyo amacıyla hazırlanmıştır. Gerçek mail şifresi, uygulama şifresi veya gizli bilgi repoda bulunmamalıdır.

## Author

**Melih Gönülal**  
Junior Software Developer Candidate

- GitHub: [Gonulaldek](https://github.com/Gonulaldek)
- LinkedIn: [melihgonulal](https://linkedin.com/in/melihgonulal)

  
### Kişisel Not

Bu proje, gelişim sürecimin erken dönemlerinde üzerinde uzun süre uğraştığım çalışmalardan biridir. Bugün aynı işi daha kısa sürede yapabilecek olmak güzel, ama bu proje bana sabrı, uğraşmayı ve süreç içinde gelişmeyi öğrettiği için benim için ayrı bir anlam taşır.
