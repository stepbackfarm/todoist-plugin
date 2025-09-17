# Prep Work Checklist for Productive Life Manager

This document tracks the necessary setup tasks to complete before starting development.

## 1. Google Cloud Platform (GCP) Setup
- [ ] **Create GCP Account & Project**: Sign up for a GCP account and create a new project for the Productive Life Manager.
- [ ] **Install Google Cloud CLI**: Download and install the `gcloud CLI` on your local machine.
- [ ] **Authenticate gcloud**: Run `gcloud auth login` and `gcloud config set project [YOUR_PROJECT_ID]` to authenticate and set your project.
- [ ] **Enable APIs**: In your GCP project, enable the necessary APIs:
  - [ ] Cloud Functions API
  - [ ] Cloud Run API
  - [ ] Cloud Firestore API
  - [ ] Secret Manager API
  - [ ] Cloud Scheduler API
- [ ] **Set up Billing**: Ensure billing is enabled for your GCP project (free tier is available for many services, but billing needs to be active).

## 2. Vercel Setup
- [ ] **Create Vercel Account**: Sign up for a Vercel account.
- [ ] **Connect Git Repository**: Integrate your GitHub repository with Vercel for automatic deployments.

## 3. Local Development Environment Setup
- [ ] **Install .NET SDK**: Ensure you have the latest .NET SDK installed (e.g., .NET 6 or newer).
- [ ] **Install VS Code or Visual Studio**: (Optional but Recommended) Set up your preferred IDE for C# development.
- [ ] **Clone Repository**: Clone this Git repository to your local machine.
- [ ] **Restore Project Dependencies**: Navigate to the project root and run `dotnet restore` once the project structure is in place.
