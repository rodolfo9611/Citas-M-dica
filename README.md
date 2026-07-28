# Sistema de Citas Médicas (Medical Appointments)

Base técnica del sistema de gestión de citas médicas, desarrollado con **.NET 9** bajo el patrón de **Arquitectura Hexagonal (Puertos y Adaptadores)**.

## Estructura de la solución

```
MedicalAppointments.sln
└── src/
    ├── MedicalAppointments.Domain/           # Núcleo: entidades, objetos de valor, excepciones de dominio. Sin dependencias externas.
    ├── MedicalAppointments.Core/              # Casos de uso y puertos (interfaces) de entrada (In) y salida (Out).
    ├── MedicalAppointments.Persistence/       # Adaptador de salida: acceso a datos (EF Core, repositorios).
    ├── MedicalAppointments.Infrastructure/    # Adaptador de salida: servicios externos transversales (correo, notificaciones, almacenamiento, etc.).
    └── MedicalAppointments.Api/               # Adaptador de entrada: controladores HTTP y punto de arranque (Program.cs).
```

### Regla de dependencia

```
Api ──┬──> Core ──> Domain
      ├──> Persistence ──> Core ──> Domain
      └──> Infrastructure ──> Core ──> Domain
```

`Domain` no depende de ningún otro proyecto. `Core` concentra la lógica de aplicación y define los puertos que `Persistence` e `Infrastructure` implementan como adaptadores de salida. `Api` es el único proyecto que compone todas las capas y expone el adaptador de entrada HTTP.

## Requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- SQL Server (para la etapa de persistencia)

## Cómo compilar

```bash
dotnet restore
dotnet build
```

## Estado del proyecto

- [x] Repositorio Git inicializado (rama `main`)
- [x] `.gitignore` configurado para proyectos .NET/Visual Studio
- [x] Solución con 5 proyectos según Arquitectura Hexagonal (Domain, Core, Persistence, Infrastructure, Api)
- [ ] Entidades de dominio
- [ ] Casos de uso y puertos en Core
- [ ] Repositorios EF Core en Persistence
- [ ] Servicios externos en Infrastructure
- [ ] Controladores en Api
