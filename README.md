# Clinic Management API — Documentación Técnica

> **Proyecto:** ClinicManagmentAPIPSQL  
> **Framework:** ASP.NET Core  
> **Base de datos:** PostgreSQL  
> **Arquitectura:** Clean Architecture (API / Application / Domain / Infrastructure)  
> **Fecha:** 2026-03-24

---

## Tabla de Contenidos

1. [Visión General](#1-visión-general)
2. [Arquitectura](#2-arquitectura)
3. [Modelos de Dominio](#3-modelos-de-dominio)
4. [Guía de Instalación y Configuración](#4-guía-de-instalación-y-configuración)
5. [Convenciones de la API](#5-convenciones-de-la-api)
6. [Endpoints](#6-endpoints)
    - [Admins](#61-admins)
    - [Users](#62-users)
    - [Roles](#63-roles)
    - [Patients](#64-patients)
    - [Doctors](#65-doctors)
    - [Employees](#66-employees)
    - [Specialities](#67-specialities)
    - [ConsultingRooms](#68-consultingrooms)
    - [Appointments](#69-appointments)
    - [Billings](#610-billings)
    - [Diagnostics](#611-diagnostics)
    - [Prescriptions](#612-prescriptions)
    - [MedicalHistories](#613-medicalhistories)
    - [DoctorSchedules](#614-doctorschedules)
    - [Insurances](#615-insurances)
    - [Nominas](#616-nominas)

---

## 1. Visión General

La **Clinic Management API** es un sistema RESTful para la gestión integral de una clínica médica. Permite administrar pacientes, médicos, empleados, citas, diagnósticos, prescripciones, facturación, historiales médicos, horarios de doctores y más.

### Características principales

- CRUD completo para todas las entidades del dominio clínico.
- Soft delete y control de estado activo/inactivo en entidades críticas.
- Relaciones ricas entre entidades (Doctor → Empleado → Usuario, Paciente → Usuario, etc.).
- Soporte para múltiples métodos de pago y estados de citas.
- Gestión de nóminas y seguros médicos.

---

## 2. Arquitectura

El proyecto sigue los principios de **Clean Architecture**, separando responsabilidades en cuatro capas:

```
ClinicManagmentAPIPSQL/          ← Capa API
│   Controllers/                 ← Controladores HTTP (entrada/salida)
│
Application/                     ← Capa de Aplicación
│   DTOs/                        ← Objetos de transferencia de datos
│   Services/Interfaces/         ← Contratos de servicios
│
Domain/                          ← Capa de Dominio
│   Entities/                    ← Entidades de negocio
│   Enums/                       ← Enumeraciones del dominio
│
Infrastructure/                  ← Capa de Infraestructura
    Repositories/                ← Acceso a datos (PostgreSQL)
    Persistence/                 ← DbContext y migraciones
```

### Flujo de una petición

```
Cliente HTTP
    │
    ▼
Controller (API)
    │  recibe DTO de request
    ▼
Service (Application)
    │  aplica lógica de negocio
    ▼
Repository (Infrastructure)
    │  consulta/persiste datos
    ▼
Base de datos (PostgreSQL)
    │
    ▼ (respuesta)
Service → mapea a DTO de response
    │
Controller → retorna HTTP response
    │
Cliente HTTP
```

### Herencia de entidades base

Todas las entidades heredan de una de estas dos clases base:

**`SimpleBaseEntity`** — entidades sin control de eliminación:
- `Id` (int), `CreatedAt` (DateTime), `UpdatedAt` (DateTime?)

**`BaseEntity`** (extiende `SimpleBaseEntity`) — entidades con soft delete:
- Agrega: `IsDeleted` (bool), `IsActive` (bool), `DesactivationReason` (string?)

Los DTOs de respuesta siguen la misma jerarquía con `SimpleBaseResponseDto` y `BaseResponseDto`.

---

## 3. Modelos de Dominio

### User

Entidad central del sistema. Todo actor (Admin, Empleado, Paciente) se vincula a un User.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| Username | string? | Nombre de usuario |
| Email | string | Correo electrónico |
| PasswordHash | string | Contraseña hasheada |
| FirstName | string | Nombre(s) |
| LastName | string | Apellido(s) |
| IsAssigned | bool | Indica si ya fue asignado a un perfil |
| RoleId | int | FK → Role |
| IsDeleted | bool | Soft delete |
| IsActive | bool | Estado activo |
| DesactivationReason | string? | Razón de desactivación |

---

### Role

Define el rol de acceso de un usuario en el sistema.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| Name | string | Nombre del rol (Administrador, Paciente, Empleado) |
| IsDeleted | bool | Soft delete |
| IsActive | bool | Estado activo |

---

### Admin

Perfil de administrador vinculado a un User.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| UserId | int | FK → User |
| IsDeleted | bool | Soft delete |
| IsActive | bool | Estado activo |

---

### Patient

Paciente de la clínica, vinculado a un User.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| Curp | string | CURP del paciente |
| BirthDate | DateTime | Fecha de nacimiento |
| BloodGroup | string | Tipo de sangre (ej. A+, O-) |
| Allergies | string | Alergias conocidas |
| UserId | int | FK → User |

---

### Employee

Empleado de la clínica. Puede ser también Doctor.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| EmployeeType | EmployeeType (enum) | Tipo de empleado |
| BaseSalary | decimal | Salario base |
| HiredDate | DateTime | Fecha de contratación |
| UserId | int | FK → User |

---

### Doctor

Médico de la clínica. Extiende de un Employee.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| LicenseNumber | string | Número de cédula profesional |
| EmployeeId | int | FK → Employee |
| SpecialityId | int | FK → Speciality |
| ConsultingRoomId | int | FK → ConsultingRoom |

---

### Speciality

Especialidad médica.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| Name | string | Nombre de la especialidad |
| Description | string? | Descripción opcional |

---

### ConsultingRoom

Consultorio físico de la clínica.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| RoomNumber | int | Número de consultorio |
| Floor | int | Piso |
| IsAvailable | bool | Disponibilidad actual |
| IsDeleted | bool | Soft delete |
| IsActive | bool | Estado activo |

---

### Appointment

Cita médica entre un paciente y un doctor.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| Date | DateTime | Fecha y hora de la cita |
| Status | AppointmentStatus (enum) | Estado de la cita |
| PatientId | int | FK → Patient |
| DoctorId | int | FK → Doctor |
| SpecialtyId | int | FK → Speciality |
| ConsultingRoomId | int | FK → ConsultingRoom |

**Enumeración `AppointmentStatus`:** valores posibles incluyen estados como `Scheduled`, `Completed`, `Cancelled`, etc.

---

### Billing

Facturación vinculada a una cita.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| Amount | int | Monto cobrado |
| PaymentMethod | PaymentMethods (enum) | Método de pago |
| InvoiceNumber | Guid | Número de factura único |
| AppointmentId | int | FK → Appointment |
| PatientId | int | FK → Patient |

**Enumeración `PaymentMethods`:** valores posibles incluyen `Cash`, `Card`, `Insurance`, etc.

---

### Diagnostic

Diagnóstico generado en una cita.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| Diagnosis | string | Descripción del diagnóstico |
| Treatment | string | Tratamiento indicado |
| AppointmentId | int | FK → Appointment |

---

### Prescription

Prescripción médica asociada a un diagnóstico.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| Medicament | string | Nombre del medicamento |
| Dosage | string | Dosis indicada |
| Duration | string | Duración del tratamiento |
| Frequency | string | Frecuencia de administración |
| DiagnosticId | int | FK → Diagnostic |
| MedicalHistoryId | int | FK → MedicalHistory |

---

### MedicalHistory

Historial médico de un paciente atendido por un doctor.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| Type | string | Tipo de historial |
| Description | string | Descripción detallada |
| PatientId | int | FK → Patient |
| DoctorId | int | FK → Doctor |

---

### DoctorSchedule

Horario semanal de un doctor.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| DayOfWeek | DayOfWeek (enum) | Día de la semana (0=Sunday … 6=Saturday) |
| StartTime | TimeSpan | Hora de inicio |
| EndTime | TimeSpan | Hora de fin |
| DoctorId | int | FK → Doctor |

---

### Insurance

Seguro médico de un paciente.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| Provider | string | Aseguradora |
| PolicyNumber | string | Número de póliza |
| ExpiresAt | DateTime | Fecha de vencimiento |
| Coverage | string | Cobertura |
| PatientId | int | FK → Patient |

---

### Nomina

Registro de pago de nómina de un empleado.

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Identificador único |
| PaymentDate | DateTime | Fecha de pago |
| Amount | decimal | Monto pagado |
| PaymentStatus | PaymentStatus (enum) | Estado del pago |
| EmployeeId | int | FK → Employee |

**Enumeración `PaymentStatus`:** valores posibles incluyen `Pending`, `Paid`, `Cancelled`, etc.

---

## 4. Guía de Instalación y Configuración

### Requisitos previos

- .NET 8 SDK o superior
- PostgreSQL 14+
- Entity Framework Core CLI (`dotnet tool install --global dotnet-ef`)

### Clonar el repositorio

```bash
git clone https://github.com/tu-org/ClinicManagmentAPIPSQL.git
cd ClinicManagmentAPIPSQL
```

### Configurar la cadena de conexión

Edita `appsettings.json` en el proyecto `ClinicManagmentAPIPSQL`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=ClinicDB;Username=postgres;Password=tu_password"
  }
}
```

### Aplicar migraciones

```bash
dotnet ef database update --project Infrastructure --startup-project ClinicManagmentAPIPSQL
```

### Ejecutar la API

```bash
cd ClinicManagmentAPIPSQL
dotnet run
```

La API estará disponible en: `https://localhost:7000` (o el puerto configurado en `launchSettings.json`).

### Swagger UI

En ambiente de desarrollo, la documentación interactiva Swagger está disponible en:

```
https://localhost:7000/swagger
```

---

## 5. Convenciones de la API

### URL Base

```
https://localhost:{PORT}/api
```

### Formato de respuesta

Todas las respuestas exitosas retornan JSON. Los campos de fecha siguen el formato ISO 8601:

```
2024-06-15T10:30:00
```

### Códigos HTTP utilizados

| Código | Significado |
|--------|-------------|
| 200 OK | Operación exitosa (GET, PUT, DELETE) |
| 201 Created | Recurso creado exitosamente (POST) |
| 400 Bad Request | Datos inválidos en la petición |
| 404 Not Found | Recurso no encontrado |
| 500 Internal Server Error | Error del servidor |

### Campos base en todas las respuestas (`SimpleBaseResponseDto`)

```json
{
  "id": 1,
  "createdAt": "2024-06-15T10:00:00",
  "updatedAt": null
}
```

### Campos adicionales en entidades con soft delete (`BaseResponseDto`)

```json
{
  "id": 1,
  "createdAt": "2024-06-15T10:00:00",
  "updatedAt": null,
  "isDeleted": false,
  "isActive": true,
  "desactivationReason": null
}
```

---

## 6. Endpoints

---

### 6.1 Admins

**Base URL:** `/api/Admins`

#### GET /api/Admins
Retorna la lista de todos los administradores.

**Response 200:**
```json
[
  {
    "id": 1,
    "createdAt": "2024-01-10T09:00:00",
    "updatedAt": null,
    "isDeleted": false,
    "isActive": true,
    "desactivationReason": null,
    "user": {
      "id": 1,
      "username": "jdoe",
      "email": "jdoe@clinic.com",
      "firstName": "John",
      "lastName": "Doe",
      "isAssigned": true,
      "role": {
        "id": 1,
        "name": "Administrador"
      }
    }
  }
]
```

---

#### GET /api/Admins/{id}
Retorna un administrador por su ID.

**Parámetros de ruta:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| id | int | ID del administrador |

**Response 200:**
```json
{
  "id": 1,
  "createdAt": "2024-01-10T09:00:00",
  "updatedAt": null,
  "isDeleted": false,
  "isActive": true,
  "desactivationReason": null,
  "user": {
    "id": 1,
    "username": "jdoe",
    "email": "jdoe@clinic.com",
    "firstName": "John",
    "lastName": "Doe",
    "isAssigned": true,
    "role": { "id": 1, "name": "Administrador" }
  }
}
```

---

#### POST /api/Admins
Crea un nuevo administrador asignando un usuario existente.

**Request Body:**
```json
{
  "userId": 5
}
```

**Response 201:**
```json
{
  "id": 2,
  "createdAt": "2024-06-15T10:00:00",
  "updatedAt": null,
  "isDeleted": false,
  "isActive": true,
  "desactivationReason": null,
  "user": {
    "id": 5,
    "username": "msmith",
    "email": "msmith@clinic.com",
    "firstName": "Mary",
    "lastName": "Smith",
    "isAssigned": true,
    "role": { "id": 1, "name": "Administrador" }
  }
}
```

---

#### PUT /api/Admins/{id}
Actualiza el usuario asignado a un administrador.

**Parámetros de ruta:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| id | int | ID del administrador |

**Request Body:**
```json
{
  "userId": 7
}
```

**Response 200:** Retorna el objeto `AdminResponseDto` actualizado.

---

#### DELETE /api/Admins/{id}
Elimina (soft delete) un administrador.

**Parámetros de ruta:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| id | int | ID del administrador |

**Response 200:** Retorna el objeto `AdminResponseDto` eliminado.

---

### 6.2 Users

**Base URL:** `/api/Users`

#### GET /api/Users
Retorna todos los usuarios del sistema.

**Response 200:**
```json
[
  {
    "id": 1,
    "username": "jdoe",
    "email": "jdoe@clinic.com",
    "firstName": "John",
    "lastName": "Doe",
    "isAssigned": true,
    "isDeleted": false,
    "isActive": true,
    "desactivationReason": null,
    "createdAt": "2024-01-10T09:00:00",
    "updatedAt": null,
    "role": {
      "id": 1,
      "name": "Administrador"
    }
  }
]
```

---

#### GET /api/Users/{id}
Retorna un usuario por ID.

**Parámetros de ruta:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| id | int | ID del usuario |

---

#### GET /api/Users/unassigned
Retorna todos los usuarios que aún no han sido asignados a un perfil (Admin, Empleado o Paciente).

**Response 200:** Lista de `UserResponseDto` donde `isAssigned = false`.

---

#### POST /api/Users
Crea un nuevo usuario.

**Request Body:**
```json
{
  "username": "jdoe",
  "email": "jdoe@clinic.com",
  "passwordHash": "hashed_password_string",
  "firstName": "John",
  "lastName": "Doe",
  "roleId": 1
}
```

**Response 201:** Retorna el `UserResponseDto` creado.

---

#### PUT /api/Users/{id}
Actualiza los datos de un usuario.

**Request Body:**
```json
{
  "username": "jdoe_updated",
  "email": "jdoe_new@clinic.com",
  "firstName": "Jonathan",
  "lastName": "Doe"
}
```

**Response 200:** Retorna el `UserResponseDto` actualizado.

---

#### DELETE /api/Users/{id}?DesactivationReason={reason}
Desactiva (soft delete) un usuario con razón de desactivación.

**Parámetros de ruta:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| id | int | ID del usuario |

**Query params:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| DesactivationReason | string | Motivo de la desactivación |

**Ejemplo:**
```
DELETE /api/Users/3?DesactivationReason=Renuncia%20voluntaria
```

**Response 200:** Retorna el `UserResponseDto` desactivado.

---

### 6.3 Roles

**Base URL:** `/api/Roles`

Roles disponibles en el sistema: `Administrador`, `Paciente`, `Empleado`.

#### GET /api/Roles
```json
[
  { "id": 1, "name": "Administrador", "isDeleted": false, "isActive": true, "createdAt": "2024-01-01T00:00:00" }
]
```

#### GET /api/Roles/{id}
Retorna un rol por ID.

#### POST /api/Roles
```json
{ "name": "Administrador" }
```

#### PUT /api/Roles/{id}
```json
{ "name": "Supervisor" }
```

#### DELETE /api/Roles/{id}
Soft delete del rol.

---

### 6.4 Patients

**Base URL:** `/api/Patient`

#### GET /api/Patient
Retorna todos los pacientes.

**Response 200:**
```json
[
  {
    "id": 1,
    "curp": "GARC900101HDFRRN09",
    "birthDate": "1990-01-01T00:00:00",
    "bloodGroup": "O+",
    "allergies": "Penicilina",
    "isDeleted": false,
    "isActive": true,
    "desactivationReason": null,
    "createdAt": "2024-03-01T08:00:00",
    "updatedAt": null,
    "user": {
      "id": 10,
      "username": "pac_garcia",
      "email": "garcia@mail.com",
      "firstName": "Carlos",
      "lastName": "García",
      "isAssigned": true,
      "role": { "id": 2, "name": "Paciente" }
    }
  }
]
```

---

#### GET /api/Patient/{id}
Retorna un paciente por ID.

---

#### POST /api/Patient
Crea un nuevo paciente.

**Request Body:**
```json
{
  "curp": "GARC900101HDFRRN09",
  "birthDate": "1990-01-01T00:00:00",
  "bloodGroup": "O+",
  "allergies": "Penicilina",
  "userId": 10
}
```

**Response 201:** Retorna el `PatientResponseDto` creado.

---

#### PUT /api/Patient/{id}
Actualiza datos médicos del paciente.

**Request Body:**
```json
{
  "bloodGroup": "A+",
  "allergies": "Aspirina, Penicilina"
}
```

---

#### DELETE /api/Patient/{id}
Soft delete del paciente.

---

### 6.5 Doctors

**Base URL:** `/api/Doctors`

#### GET /api/Doctors
Retorna todos los doctores.

**Response 200:**
```json
[
  {
    "id": 1,
    "licenseNumber": "MED-2024-001",
    "isDeleted": false,
    "isActive": true,
    "createdAt": "2024-02-10T00:00:00",
    "updatedAt": null,
    "speciality": {
      "id": 3,
      "name": "Cardiología",
      "description": "Especialidad del corazón"
    }
  }
]
```

---

#### GET /api/Doctors/{id}
Retorna un doctor por ID.

---

#### POST /api/Doctors
Crea un nuevo doctor. El empleado asociado debe existir previamente.

**Request Body:**
```json
{
  "licenseNumber": "MED-2024-001",
  "employeeId": 2,
  "specialityId": 3,
  "consultingRoomId": 1
}
```

---

#### PUT /api/Doctors/{id}
Actualiza datos del doctor.

**Request Body:**
```json
{
  "licenseNumber": "MED-2024-002",
  "specialityId": 4,
  "consultingRoomId": 2
}
```

---

#### DELETE /api/Doctors/{id}
Soft delete del doctor.

---

### 6.6 Employees

**Base URL:** `/api/Employees`

#### GET /api/Employees
Retorna todos los empleados con su usuario, nóminas y doctor (si aplica).

**Response 200:**
```json
[
  {
    "id": 1,
    "employeeType": 1,
    "baseSalary": 15000.00,
    "hiredDate": "2022-05-01T00:00:00",
    "createdAt": "2022-05-01T08:00:00",
    "updatedAt": null,
    "user": {
      "id": 3,
      "username": "dr_lopez",
      "email": "lopez@clinic.com",
      "firstName": "Andrés",
      "lastName": "López",
      "isAssigned": true,
      "role": { "id": 3, "name": "Empleado" }
    },
    "nominas": [],
    "doctor": null
  }
]
```

---

#### POST /api/Employees
Crea un empleado. Opcionalmente puede incluir nómina y perfil de doctor al mismo tiempo.

**Request Body (empleado básico):**
```json
{
  "employeeType": 1,
  "baseSalary": 15000,
  "hiredDate": "2024-06-01T00:00:00",
  "userId": 3,
  "nomina": null,
  "doctor": null
}
```

**Request Body (empleado + doctor):**
```json
{
  "employeeType": 1,
  "baseSalary": 20000,
  "hiredDate": "2024-06-01T00:00:00",
  "userId": 4,
  "nomina": {
    "paymentDate": "2024-06-30T00:00:00",
    "amount": 20000,
    "paymentStatus": 1,
    "employeeId": 0
  },
  "doctor": {
    "licenseNumber": "MED-2024-010",
    "employeeId": 0,
    "specialityId": 2,
    "consultingRoomId": 3
  }
}
```

---

#### PUT /api/Employees/{id}
Actualiza tipo y salario de un empleado.

**Request Body:**
```json
{
  "employeeType": 2,
  "baseSalary": 18000.00
}
```

---

#### DELETE /api/Employees/{id}
Soft delete del empleado.

---

### 6.7 Specialities

**Base URL:** `/api/Specialities`

#### GET /api/Specialities
```json
[
  { "id": 1, "name": "Medicina General", "description": null, "createdAt": "2024-01-01T00:00:00" }
]
```

#### POST /api/Specialities
```json
{
  "name": "Cardiología",
  "description": "Diagnóstico y tratamiento de enfermedades del corazón"
}
```

#### PUT /api/Specialities/{id}
```json
{
  "name": "Cardiología Intervencionista",
  "description": "Cardiología con procedimientos invasivos"
}
```

#### DELETE /api/Specialities/{id}
Elimina la especialidad.

---

### 6.8 ConsultingRooms

**Base URL:** `/api/ConsultingRooms`

#### GET /api/ConsultingRooms
```json
[
  {
    "id": 1,
    "roomNumber": 101,
    "floor": 1,
    "isAvailable": true,
    "isDeleted": false,
    "isActive": true,
    "createdAt": "2024-01-01T00:00:00",
    "updatedAt": null,
    "desactivationReason": null
  }
]
```

#### POST /api/ConsultingRooms
```json
{
  "roomNumber": 205,
  "floor": 2,
  "isAvailable": true
}
```

#### PUT /api/ConsultingRooms/{id}
```json
{
  "roomNumber": 205,
  "floor": 2,
  "isAvailable": false
}
```

#### DELETE /api/ConsultingRooms/{id}
Soft delete del consultorio.

---

### 6.9 Appointments

**Base URL:** `/api/Appointments`

#### GET /api/Appointments
Retorna todas las citas con detalle completo de paciente, doctor, especialidad, consultorio, facturación y diagnóstico.

**Response 200:**
```json
[
  {
    "id": 1,
    "date": "2024-06-20T10:00:00",
    "status": 0,
    "createdAt": "2024-06-15T08:00:00",
    "updatedAt": null,
    "patient": {
      "id": 1,
      "curp": "GARC900101HDFRRN09",
      "birthDate": "1990-01-01T00:00:00",
      "bloodGroup": "O+",
      "allergies": "Penicilina",
      "user": { "id": 10, "firstName": "Carlos", "lastName": "García" }
    },
    "doctor": {
      "id": 1,
      "licenseNumber": "MED-2024-001",
      "speciality": { "id": 3, "name": "Cardiología" }
    },
    "speciality": { "id": 3, "name": "Cardiología", "description": null },
    "consultingRoom": {
      "id": 1,
      "roomNumber": 101,
      "floor": 1,
      "isAvailable": false
    },
    "billing": null,
    "diagnostic": null
  }
]
```

---

#### POST /api/Appointments
Crea una cita. Puede incluir facturación y diagnóstico opcionales.

**Request Body:**
```json
{
  "date": "2024-06-20T10:00:00",
  "status": 0,
  "patientId": 1,
  "doctorId": 1,
  "specialtyId": 3,
  "consultingRoomId": 1,
  "billing": null,
  "diagnostic": null
}
```

**Request Body (con facturación y diagnóstico):**
```json
{
  "date": "2024-06-20T10:00:00",
  "status": 1,
  "patientId": 1,
  "doctorId": 1,
  "specialtyId": 3,
  "consultingRoomId": 1,
  "billing": {
    "amount": 800,
    "paymentMethod": 0,
    "invoiceNumber": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "appointmentId": 0,
    "patientId": 1
  },
  "diagnostic": {
    "diagnosis": "Hipertensión arterial leve",
    "treatment": "Dieta baja en sodio y ejercicio moderado",
    "appointmentId": 0
  }
}
```

---

#### PUT /api/Appointments/{id}
Actualiza una cita existente (misma estructura que el request de creación).

#### DELETE /api/Appointments/{id}
Elimina una cita.

---

### 6.10 Billings

**Base URL:** `/api/Billings`

#### GET /api/Billings
Retorna todas las facturas con detalle del paciente.

**Response 200:**
```json
[
  {
    "id": 1,
    "amount": 800,
    "paymentMethod": 0,
    "invoiceNumber": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "createdAt": "2024-06-20T10:30:00",
    "updatedAt": null,
    "patient": {
      "id": 1,
      "curp": "GARC900101HDFRRN09",
      "bloodGroup": "O+",
      "allergies": "Penicilina",
      "user": { "id": 10, "firstName": "Carlos", "lastName": "García" }
    }
  }
]
```

---

#### POST /api/Billings
```json
{
  "amount": 1500,
  "paymentMethod": 1,
  "invoiceNumber": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "appointmentId": 3,
  "patientId": 1
}
```

#### PUT /api/Billings/{id}
Mismos campos que el request de creación.

#### DELETE /api/Billings/{id}
Elimina la factura.

---

### 6.11 Diagnostics

**Base URL:** `/api/Diagnostics`

#### GET /api/Diagnostics
```json
[
  {
    "id": 1,
    "diagnosis": "Hipertensión arterial leve",
    "treatment": "Dieta baja en sodio y ejercicio moderado",
    "createdAt": "2024-06-20T11:00:00",
    "updatedAt": null
  }
]
```

#### POST /api/Diagnostics
```json
{
  "diagnosis": "Diabetes tipo 2",
  "treatment": "Metformina 500mg cada 12 horas",
  "appointmentId": 5
}
```

#### PUT /api/Diagnostics/{id}
```json
{
  "diagnosis": "Diabetes tipo 2 controlada",
  "treatment": "Metformina 850mg cada 24 horas",
  "appointmentId": 5
}
```

#### DELETE /api/Diagnostics/{id}
Elimina el diagnóstico.

---

### 6.12 Prescriptions

**Base URL:** `/api/Prescription`

#### GET /api/Prescription
```json
[
  {
    "id": 1,
    "medicament": "Metformina",
    "dosage": "850mg",
    "duration": "3 meses",
    "createdAt": "2024-06-20T11:05:00",
    "updatedAt": null
  }
]
```

#### POST /api/Prescription
```json
{
  "medicament": "Enalapril",
  "dosage": "10mg",
  "duration": "Indefinido",
  "diagnosticId": 1,
  "medicalHistoryId": 2
}
```

#### PUT /api/Prescription/{id}
```json
{
  "medicament": "Enalapril",
  "dosage": "20mg",
  "frequency": "Cada 24 horas",
  "duration": "Indefinido"
}
```

#### DELETE /api/Prescription/{id}
Elimina la prescripción.

---

### 6.13 MedicalHistories

**Base URL:** `/api/MedicalHistories`

#### GET /api/MedicalHistories
```json
[
  {
    "id": 1,
    "type": "Crónico",
    "description": "Paciente con historial de hipertensión desde 2018",
    "createdAt": "2024-01-15T00:00:00",
    "updatedAt": null
  }
]
```

#### POST /api/MedicalHistories
```json
{
  "type": "Alérgico",
  "description": "Reacción anafiláctica a la Penicilina confirmada en 2020",
  "patientId": 1,
  "doctorId": 1
}
```

#### PUT /api/MedicalHistories/{id}
```json
{
  "type": "Alérgico",
  "description": "Reacción anafiláctica a Penicilina y Amoxicilina"
}
```

#### DELETE /api/MedicalHistories/{id}
Elimina el historial médico.

---

### 6.14 DoctorSchedules

**Base URL:** `/api/DoctorSchedules`

#### GET /api/DoctorSchedules
```json
[
  {
    "id": 1,
    "dayOfWeek": 1,
    "startTime": "08:00:00",
    "endTime": "14:00:00",
    "createdAt": "2024-02-01T00:00:00",
    "updatedAt": null
  }
]
```

> `dayOfWeek`: 0 = Sunday, 1 = Monday, ..., 6 = Saturday

#### POST /api/DoctorSchedules
```json
{
  "dayOfWeek": 1,
  "startTime": "08:00:00",
  "endTime": "14:00:00",
  "doctorId": 1
}
```

#### PUT /api/DoctorSchedules/{id}
```json
{
  "dayOfWeek": 2,
  "startTime": "09:00:00",
  "endTime": "15:00:00",
  "doctorId": 1
}
```

#### DELETE /api/DoctorSchedules/{id}
Elimina el horario.

---

### 6.15 Insurances

**Base URL:** `/api/Insurances`

#### GET /api/Insurances
```json
[
  {
    "id": 1,
    "provider": "IMSS",
    "policyNumber": "IMSS-2024-00123",
    "expiresAt": "2025-12-31T00:00:00",
    "coverage": "Hospitalización, cirugía, consultas generales",
    "createdAt": "2024-01-01T00:00:00",
    "updatedAt": null
  }
]
```

#### POST /api/Insurances
```json
{
  "provider": "ISSSTE",
  "policyNumber": "ISSSTE-2024-99001",
  "expiresAt": "2026-06-30T00:00:00",
  "coverage": "Consultas, laboratorio y medicamentos",
  "patientId": 1
}
```

#### PUT /api/Insurances/{id}
```json
{
  "provider": "ISSSTE",
  "policyNumber": "ISSSTE-2025-99001",
  "expiresAt": "2027-06-30T00:00:00",
  "coverage": "Cobertura ampliada: consultas, cirugía, laboratorio y medicamentos"
}
```

#### DELETE /api/Insurances/{id}
Elimina el seguro.

---

### 6.16 Nominas

**Base URL:** `/api/Nominas`

#### GET /api/Nominas
```json
[
  {
    "id": 1,
    "paymentDate": "2024-06-30T00:00:00",
    "amount": 15000.00,
    "paymentStatus": 1,
    "createdAt": "2024-06-30T08:00:00",
    "updatedAt": null
  }
]
```

> `paymentStatus`: valores del enum `PaymentStatus` (ej. 0 = Pending, 1 = Paid, 2 = Cancelled)

#### POST /api/Nominas
```json
{
  "paymentDate": "2024-07-31T00:00:00",
  "amount": 15000.00,
  "paymentStatus": 0,
  "employeeId": 1
}
```

#### PUT /api/Nominas/{id}
```json
{
  "paymentDate": "2024-07-31T00:00:00",
  "amount": 15000.00,
  "paymentStatus": 1
}
```

#### DELETE /api/Nominas/{id}
Elimina el registro de nómina.

---

*Documentación generada automáticamente a partir del código fuente de ClinicManagmentAPIPSQL — 2026-03-24*
