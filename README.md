# Oracle PL/SQL + ASP.NET Core API Lab

Proyecto de aprendizaje y práctica enfocado en integración entre Oracle Database y ASP.NET Core utilizando Oracle Managed Data Access (ODP.NET).

## Objetivos

* Aprender Oracle SQL y PL/SQL.
* Implementar procedimientos almacenados.
* Consumir procedimientos desde ASP.NET Core.
* Aplicar transacciones de negocio.
* Implementar manejo centralizado de errores.
* Utilizar el patrón Result para errores funcionales.
* Separar reglas de negocio de errores técnicos.

## Tecnologías

* .NET 8
* ASP.NET Core Web API
* Oracle Database XE 21c
* Oracle SQL Developer
* Oracle Managed Data Access (ODP.NET)
* Swagger / OpenAPI

## Arquitectura

```text
Controller
    ↓
Repository
    ↓
Oracle Stored Procedures
    ↓
Oracle Database
```

### Manejo de errores

```text
Validación HTTP
    ↓
FluentValidation (próximamente)

Errores de negocio
    ↓
Result Pattern

Errores técnicos
    ↓
Global Exception Middleware
```

## Funcionalidades implementadas

### Clientes

* Consulta de clientes mediante procedimientos almacenados.
* Manejo de parámetros IN y OUT.

### Cuentas

* Consulta de cuentas.
* Transferencias entre cuentas.

### Transferencias

Procedimiento almacenado:

```sql
TRANSFERIR_DINERO
```

Reglas implementadas:

* Monto inválido.
* Saldo insuficiente.
* Validación de cuentas.

## Casos de prueba

### Transferencia exitosa

```http
POST /transferir?origen=1&destino=2&monto=100
```

### Saldo insuficiente

```http
POST /transferir?origen=1&destino=2&monto=100000
```

### Monto inválido

```http
POST /transferir?origen=1&destino=2&monto=0
```

## Próximos pasos

* Implementar REF CURSOR.
* Integrar Dapper para consultas simples.
* Agregar FluentValidation.
* Implementar auditoría de transacciones.
* Implementar logging estructurado con Serilog.
* Dockerizar Oracle XE y la API.
* Implementar pruebas de integración.

## Aprendizajes

Este proyecto sirve como laboratorio para comprender escenarios empresariales donde Oracle continúa siendo una plataforma predominante en sectores como:

* Banca
* Seguros
* Telecomunicaciones
* Gobierno
* Sistemas financieros

## Autor

Juan Gutierrez
Backend Developer | .NET | Microservices | Docker | Kubernetes
