### SecuTrack
### Sistema de Seguimiento de Incidentes y Activos de Ciberseguridad (SSIC)

> Aplicación de escritorio en C# para registrar, consultar y dar seguimiento a los eventos de seguridad de una organización, desde una sola pantalla y sin necesidad de base de datos.

---

## 1. Introducción

Los equipos de ciberseguridad manejan información dispersa: incidentes, alertas, activos afectados, indicadores de compromiso, evidencias y vulnerabilidades. Cuando esa información vive en hojas sueltas o correos, se pierde trazabilidad y se responde más lento.

**SecuTrack** centraliza ese registro en una aplicación sencilla: cada analista inicia sesión, registra eventos de seguridad en pantallas dedicadas y consulta en un panel principal todo lo que se ha registrado, ordenado por fecha.

## 2. Objetivos

**Objetivo general**
Desarrollar un sistema que permita registrar y dar seguimiento a incidentes y activos de ciberseguridad, aplicando buenas prácticas de diseño de software.

**Objetivos específicos**
- Controlar el acceso mediante inicio de sesión con dos roles de usuario.
- Registrar 10 tipos de información de seguridad en pantallas independientes.
- Consolidar todos los registros en un listado único en la pantalla principal.
- Guardar la información de forma persistente sin usar base de datos.
- Aplicar los cinco principios SOLID en toda la arquitectura.

## 3. Tecnologías

| Elemento | Detalle |
|---|---|
| Lenguaje | C# |
| Plataforma | .NET 8 (LTS) |
| Interfaz | Windows Forms |
| Persistencia | Archivos JSON (`System.Text.Json`) |
| Seguridad | Hash SHA-256 con salt aleatorio |
| Pruebas (opcional) | xUnit |

## 4. Funcionalidades

### 4.1 Inicio de sesión
Dos usuarios precargados, con rol distinto:

| Usuario | Contraseña | Rol |
|---|---|---|
| `admin` | `Admin123!` | Administrador |
| `analista` | `Analista123!` | Analista |

Las contraseñas **no se guardan en texto plano**: se almacenan como `salt:hash` (SHA-256 con salt de 16 bytes) y se comparan con `FixedTimeEquals` para evitar ataques de tiempo.

### 4.2 Pantalla principal
- Menú superior con acceso a cada módulo de registro.
- Indicador del usuario y rol activos.
- Tabla (`DataGridView`) que lista **todos** los registros de los 10 módulos, del más reciente al más antiguo.

### 4.3 Los 10 módulos de registro

| # | Módulo | Dato propio que registra |
|---|---|---|
| 1 | Incidentes | Tipo de incidente, activo afectado |
| 2 | Alertas | Fuente |
| 3 | Activos | Tipo de activo, IP/host |
| 4 | IOC (indicadores de compromiso) | Tipo de IOC, valor |
| 5 | Evidencias | Hash SHA-256, ruta del archivo |
| 6 | Acciones de contención | Medida aplicada |
| 7 | Vulnerabilidades | Código CVE |
| 8 | Cuentas comprometidas | Cuenta afectada |
| 9 | Escalamientos | Destino |
| 10 | Lecciones de cierre | Causa raíz |

Todos comparten: título, severidad (Baja, Media, Alta, Crítica), estado (Abierto, En proceso, Cerrado), fecha, observaciones y el usuario que lo registró. Cada formulario valida que el título no esté vacío antes de guardar.

## 5. Arquitectura

El sistema se organiza en capas, cada una con una sola responsabilidad:

```
SecuTrack/
├── Enums/          Roles, severidad y estados
├── Entities/       Entidades del dominio (Usuario + 10 registros)
├── Security/       Servicio de hash con salt
├── Persistence/    Lectura y escritura de archivos JSON
├── Repositories/   Acceso a datos (genérico y de usuarios)
├── Services/       Lógica de negocio (login, registros, consolidado)
├── Forms/          Pantallas de la interfaz
└── Utils/          Sesión y validaciones
```

**Flujo de una operación:**
`Form` → `Service` → `Repository` → `JsonStorage` → archivo `.json`

**Jerarquía de entidades:** `IEntidad` → `RegistroSeguridad` (clase abstracta) → las 10 entidades de registro. `Usuario` implementa `IEntidad` directamente, porque no tiene título ni severidad.

## 6. Aplicación de los principios SOLID

| Principio | Dónde se aplica |
|---|---|
| **S**: Responsabilidad única | Cada clase hace una sola cosa: `JsonStorage` guarda archivos, `Sha256HashService` calcula hashes, `AuthService` valida credenciales, los repositorios acceden a datos. |
| **O**: Abierto/cerrado | `RegistroRepository<T>`, `RegistroService<T>` y `FormRegistroBase<T>` son genéricos: agregar una entidad nueva no obliga a modificarlos. |
| **L**: Sustitución de Liskov | Cualquiera de las 10 entidades puede usarse donde se espera un `RegistroSeguridad` (por ejemplo, en el consolidado) sin romper el comportamiento. |
| **I**: Segregación de interfaces | El acceso a datos se divide en `ILecturaRepo<T>` e `IEscrituraRepo<T>`; `IRepositorio<T>` solo las combina. |
| **D**: Inversión de dependencias | Los servicios dependen de interfaces (`IRepositorio<T>`, `IUsuarioRepository`, `IHashService`, `IJsonStorage`), no de clases concretas. Las dependencias se arman en un único punto: `Program.cs`. |

## 7. Persistencia sin base de datos

Cada entidad se guarda en su propio archivo dentro de la carpeta `data/`, junto al ejecutable:

```
data/
├── Usuarios.json
├── Incidente.json
├── Alerta.json
└── ...
```

La carpeta se crea automáticamente en la primera ejecución. Los datos se cargan al iniciar y se guardan tras cada alta, edición o eliminación. Esto mantiene el proyecto liviano y fácil de portar.

---

**SecuTrack (SSIC)**: seguimiento claro de incidentes y activos de ciberseguridad, con una arquitectura limpia y fácil de defender.
