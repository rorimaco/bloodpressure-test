# Blood Pressure Monitoring App
## Project Overview
This is a Blood Pressure Monitoring App which accepts Systolic and Disatolic blood pressure which then determines the blood pressure category

The app itself has a CI and CD pipeline using Github Actions, has successful automated testing, security scanning, code analysis, deployed via Azure and telemetry monitoring
## Live Application

| Environment | URL |
| --- | --- |
| Production | https://bloodpressure-test-app.wonderfulsea-1708b438.francecentral.azurecontainerapps.io/ |

## Original Source

The original application was provided by Gary Clynch and has been extended throughout this assignment.

Original repository: https://github.com/gclynch/bp

## Here is Technologies and Frameworks used at this app and the functions

| Technology | Function |
| --- | --- |
| C# | Application programming language |
| .NET 10 | Application framework |
| ASP.NET Core Razor Pages | For web application and UI experience |
| GitHub Actions | CI/CD Work |
| Git and GitHub | Version control |
| xUnit | Unit + integration tests |
| Reqnroll | BDD Testing|
| ReportGenerator | Create a code coverage report |
| Coverlet | Code coverage analysis |
| SonarQube Cloud | Static code analysis |
| NuGet | .NET dependency management and scanning for vulnerabilites |
| npm | JavaScript dependency management and vulnerability scanning |
| GitHub Container Registry | Storing docker images |
| Docker | App containers |
| Playwright | E2E Testing |
| Grafana k6 | Performance testing |
| OWASP ZAP | App security scanning |
| Azure Container Apps | Cloud deployment |
| Azure Application Insights | Telemetry work |
| Azure Workbooks | Continuous dashboard monitoring |
| Azure Monitor | Gets email alerts for many issues |

## Blood Pressure Classification

The original application had incomplete logic for the blood pressure. This logic has been completed and tested.

N.B: The systolic pressure must also be greater than the diastolic pressure.

The following classification rules are implemented:

| Types of BP | What does it mean |
| --- | --- |
| Low | Systolic < 90 AND diastolic < 60 |
| High | Systolic >= 140 OR diastolic >= 90 |
| Pre-High | Systolic >= 120 OR diastolic >=  80 |
| Ideal | Valid readings that do not meet the other categories |

Invalid readings are rejected and a validation message is displayed to the user.

## Application Features
- Blood pressure category monitoring.
- Validation for systolic and diastolic input readings.
- A blood pressure readings graphical visualisation.
- Colour gradient with markers for systolic and diastolic.
- Telemetry available with Application Insights.
- Continuous dashboard monitoring.

## CI/CD Pipeline
The Continuous Integration pipeline runs on pushes and manually staggering it with pull requests and pulling masters. It also has a minimum coverage of 80% before going into CD Pipelines

**Scanning -> Build -> Unit, BDD and Integration Testing -> SonarQube -> Coverage Gate**

The Continuous Deployment is the next result after a successful CI check. Once a successful push to master is done the Docker image and the app will be deployed to production within the repo.

**Docker Build -> Container Check -> npm audit -> Playwright and k6 -> OWASP -> Manual Approval -> Azure Deployment -> Smoke tests**

## Test Coverage

| Test Type | Tool |
| --- | --- |
| Unit Testing | xUnit |
| Integration Testing | ASP.NET Core and xUnit |
| BDD Testing | Reqnroll |
| E2E Testing | Playwright |
| Performance Testing | Grafana k6 |
| Security Testing | OWASP ZAP |

### Code Coverage Results

| Coverage | Result |
| --- | --- |
| Line Coverage | 86.3% |
| Branch Coverage | 83.8% |
| Minimum Required Line Coverage | 80% |
