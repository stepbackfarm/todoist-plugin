# Prep Work Checklist for Productive Life Manager

This document tracks the necessary setup tasks to complete before starting development.

## 1. Google Cloud Platform (GCP) Setup
- [x] **Create GCP Account & Project**: Sign up for a GCP account and create a new project for the Productive Life Manager.
  - **PROJECT_ID**: `productive-life-manager`
- [x] **Install Google Cloud CLI**: Download and install the `gcloud CLI` on your local machine.
- [x] **Authenticate gcloud**: Run `gcloud auth login` and `gcloud config set project productive-life-manager` to authenticate and set your project.
- [x] **Enable APIs**: In your GCP project, enable the necessary APIs:
  - [x] Cloud Functions API
  - [x] Cloud Run API
  - [x] Cloud Firestore API
  - [x] Secret Manager API
  - [x] Cloud Scheduler API
- [ ] **Set up Billing**: Ensure billing is enabled for your GCP project (free tier is available for many services, but billing needs to be active).

## 2. Vercel Setup
- [x] **Create Vercel Account**: Sign up for a Vercel account.
- [ ] **Connect Git Repository**: Integrate your GitHub repository with Vercel for automatic deployments.
  - ⏸️ **Deferred**: Will connect after frontend implementation (Phase 1)
  - 📝 **Note**: Use "Other" framework preset when connecting later

## 3. Local Development Environment Setup
- [x] **Install .NET SDK**: Ensure you have the latest .NET SDK installed (e.g., .NET 6 or newer).
  - ✅ .NET 8.0.413 installed
- [x] **Install VS Code or Visual Studio**: (Optional but Recommended) Set up your preferred IDE for C# development.
  - ✅ VS Code 1.103.1 installed
- [x] **Clone Repository**: Clone this Git repository to your local machine.
- [x] **Restore Project Dependencies**: Navigate to the project root and run `dotnet restore` once the project structure is in place.
  - ✅ .NET solution with Core and Functions projects created
  - ✅ Google Cloud Functions and Firestore packages installed
  - ✅ Project builds successfully
