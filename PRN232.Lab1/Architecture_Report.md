# Architecture Report: LMS Microservices Refactoring

This report documents the architectural design, database modeling, and service communication flows for the refactored Learning Management System (LMS).

---

## 1. Service Decomposition

The monolithic LMS application has been decomposed into four independent, decoupled services, ensuring clean separation of concerns and database isolation.

```mermaid
graph TD
    Client[Client / Postman] -->|HTTP| Gateway[API Gateway - YARP]
    Gateway -->|JWT Auth & Route| Identity[Identity Service]
    Gateway -->|JWT Auth & Route| Student[Student Service]
    Gateway -->|JWT Auth & Route| Course[Course Service]
    
    Course -->|gRPC| Student
```

### Decomposed Services:
1. **API Gateway (YARP)**:
   - **Role**: Acts as the single entry point for all API requests.
   - **Port**: `8080` (replaces the original monolithic API endpoint).
   - **Responsibilities**: Routes incoming requests to the appropriate microservice based on URL path matches, and validates JWT access tokens for protected resources before proxying.
2. **Identity Service**:
   - **Role**: Handles user credentials and access tokens.
   - **Internal Address**: `http://identity-service:8080`
   - **Responsibilities**: Performs user authentication, manages user roles ("Admin", "User"), issues short-lived JWT access tokens and long-lived refresh tokens, and validates refresh requests.
3. **Student Service**:
   - **Role**: Manages student profiles.
   - **Internal Address**: `http://student-service:8080`
   - **Responsibilities**: Exposes REST endpoints for student CRUD operations. Also hosts a gRPC server to provide query endpoints for course details.
4. **Course Service**:
   - **Role**: Manages academic courses, subjects, semesters, and enrollments.
   - **Internal Address**: `http://course-service:8080`
   - **Responsibilities**: Exposes REST endpoints. Connects to `StudentService` via gRPC to fetch student details dynamically when requested.

---

## 2. Database Design

Each microservice is assigned its own dedicated database running in an isolated container. Direct cross-database access is prohibited.

```mermaid
classDiagram
    class IdentityDB {
        +User Table
    }
    class StudentDB {
        +Student Table
    }
    class CourseDB {
        +Semester Table
        +Subject Table
        +Course Table
        +Enrollment Table (StudentId as FK reference only)
    }
```

### Database Partitioning:
- **identity-db** (SQL Server, Port `14331`):
  - Contains only the `User` table, storing credentials, hashing values, roles, and refresh tokens.
- **student-db** (SQL Server, Port `14332`):
  - Contains only the `Student` table, storing student codes, full names, emails, and dates of birth.
- **course-db** (SQL Server, Port `14333`):
  - Contains `Semester`, `Subject`, `Course`, and `Enrollment` tables.
  - Decoupling detail: The `Enrollment` table references `StudentId` as a plain integer column. There is no foreign key constraint pointing to the `Student` table, ensuring complete data boundary isolation.

---

## 3. API Gateway Configuration

The API Gateway is built using **YARP (Yet Another Reverse Proxy)**.

### Routing Configuration Summary:
Requests are inspected and routed using YARP clusters and routes defined in `appsettings.json`:
- **Auth Cluster**:
  - Routes `/api/auth/{**catch-all}` and `/api/v1/auth/{**catch-all}` to `http://identity-service:8080`.
  - Configured with no authentication requirements to allow user login.
- **Student Cluster**:
  - Routes `/api/students/{**catch-all}` and versioned routes to `http://student-service:8080`.
  - Configured with `Default` authorization policy to validate JWT signatures at the gateway boundary.
- **Course Cluster**:
  - Routes `/api/courses/{**catch-all}`, `/api/enrollments/{**catch-all}`, `/api/semesters/{**catch-all}`, and `/api/subjects/{**catch-all}` to `http://course-service:8080`.
  - Configured with `Default` authorization policy to require JWT validation.

---

## 4. gRPC Communication Flow

Service-to-service communication occurs via high-performance, strongly typed gRPC queries.

```mermaid
sequenceDiagram
    participant Client
    participant Gateway
    participant CourseService
    participant StudentService
    
    Client->>Gateway: GET /api/v1/courses/1?expand=student (with JWT)
    Gateway->>Gateway: Validate JWT Token
    Gateway->>CourseService: Proxy GET /api/v1/courses/1?expand=student
    CourseService->>CourseService: Load Course & Enrollments from course-db
    CourseService->>StudentService: gRPC: GetStudentsByIds([student_id_1])
    StudentService->>StudentService: Load Students from student-db
    StudentService-->>CourseService: Return student profile details
    CourseService->>CourseService: Map student details to response model
    CourseService-->>Gateway: Return course response with student info
    Gateway-->>Client: Return 200 OK Response
```

### RPC Operations (student.proto):
1. **`CheckStudentExists`**:
   - Course Service invokes this before adding or updating an enrollment to guarantee that the student ID is valid, raising a 400 Bad Request error if not found.
2. **`GetStudentById`**:
   - Fetches individual student profiles.
3. **`GetStudentsByIds` (Batch Mode)**:
   - Fetches multiple student profiles in a single query. This is designed to optimize latency when retrieving paginated courses or enrollments with expanded student details.
