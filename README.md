# 🏥 CarePulse - Enterprise Hospital Management System (HMS)

CarePulse is a full-stack, enterprise-grade Hospital Management System built with an **ASP.NET Core 8 Web API** backend and a responsive, interactive **HTML5/Bootstrap 5/Chart.js** single-page frontend dashboard. It features Role-Based Access Control (RBAC), JWT authentication, dynamic Electronic Health Record (EHR) management, automated patient profile creation, customizable consultation billing in Indian Rupees (₹), and browser-native digital prescription and invoice printing.

---

## 🌟 Key Features

### 📊 **Executive Dashboard & Analytics**
* **Live KPI Counters:** Real-time tracking of Total Doctors, Active Patients, Pending Appointments, and Collected Revenue.
* **Financial Analytics:** Dynamic Chart.js visualizations tracking total revenue collections calculated strictly from paid invoices.

### 🩺 **Clinical & EHR Management**
* **Searchable Doctors Directory:** Instant client-side filtering by name or medical specialization.
* **Electronic Health Records (EHR):** Complete medical history drawer displaying patient diagnoses, prescriptions, and notes.
* **OPD Prescription Creator:** Authorized doctors and admins can write and append clinical notes directly to patient profiles.
* **Digital Prescription Generator (`Print Rx`):** One-click generation of branded, printable OPD prescription slips with doctor signature lines.

### 📅 **Appointment & Patient Automation**
* **Guest Booking Portal:** Public appointment booking form capturing patient demographics (**Name, Contact, Age, City, State, Country**).
* **Doctor Review & Custom Billing:** Doctors can set confirmed appointment time slots and charge **custom consultation fees** per request.
* **Automated Patient Sync:** Approving an appointment automatically checks and registers new patients into the **Patients Registry**.
* **Automated Invoice Generation:** Automatically generates a `Pending` invoice in the billing ledger upon appointment approval.

### 💳 **Billing & Revenue System**
* **Rupee (₹) Currency Localization:** Formatted financial ledger customized for Indian Rupee transactions.
* **Instant Payment Processing:** Staff can mark pending invoices as `Paid`, instantly updating SQLite records and executive revenue KPIs.
* **Printable Tax Invoices:** Generates branded, printable tax invoice receipts directly from the web drawer.

---

## 🛠️ Tech Stack

* **Backend Framework:** ASP.NET Core 8 Web API
* **Database ORM:** Entity Framework Core 8
* **Database Engine:** SQLite (`Hospital.db`)
* **Authentication & Authorization:** ASP.NET Core Identity + JWT Bearer Tokens (Role-Based Access Control)
* **Frontend:** HTML5, CSS3, JavaScript (ES6+), Bootstrap 5, FontAwesome 6, Chart.js
* **API Documentation:** Swagger / OpenAPI 3.0

---

## 🔐 Role-Based Access Control (RBAC) Matrix

| User Role | View Dashboard | Request Appointment | Approve & Set Fee | Add Doctor / Patient | Manage Billing | Write EHR Notes |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| **Guest / Public** | Yes | Yes | ❌ | ❌ | ❌ | ❌ |
| **Admin** | Yes | Yes | Yes | Yes | Yes | Yes |
| **Doctor** | Yes | Yes | Yes | Yes | ❌ | Yes |
| **Receptionist / Nurse** | Yes | Yes | Yes | Yes | Yes | ❌ |
| **Billing Staff** | Yes | Yes | ❌ | ❌ | Yes | ❌ |

---

## 🚀 Getting Started

### **Prerequisites**
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
* [EF Core CLI Tools](https://learn.microsoft.com/en-us/ef/core/cli/dotnet) (`dotnet tool install --global dotnet-ef`)

### **Installation & Setup**

1. **Clone the Repository:**
   ```bash
   git clone [https://github.com/your-username/HospitalManagementSystem.git](https://github.com/your-username/HospitalManagementSystem.git)
   cd HospitalManagementSystem/HMS.API