# Sistema de Tareas Pendientes - Windows Forms

Materia: Desarrollo de Aplicaciones  
Programa No. 1  
Actividad: CRUD sencillo en C# usando POO, Entity Framework, Windows Forms, Git y GitHub.

## Funcionalidades

- Login y registro de usuarios.
- Cada usuario administra solamente sus propias tareas.
- CRUD completo de tareas: crear, consultar, editar y eliminar.
- Modelo Tarea con descripción, estado y fecha límite.
- Filtro por estado: Pendiente, En Proceso y Realizado.
- Reporte de tareas agrupadas por estado:
  - Tareas Listas
  - Tareas En Proceso
  - Tareas Finalizadas
- Exportación del reporte a archivo TXT.
- Persistencia de datos con Entity Framework Core y SQLite.

## Requisitos

- Windows 10 o Windows 11.
- Visual Studio 2022.
- Workload: .NET Desktop Development.
- SDK de .NET 8.

## Ejecución

1. Abrir el archivo `ToDoList_WindowsForms.csproj` en Visual Studio.
2. Restaurar paquetes NuGet.
3. Ejecutar el proyecto con F5.

> Nota: La base de datos SQLite se crea automáticamente al iniciar mediante `Database.EnsureCreated()`. Si el profesor solicita migraciones, puede crear una migración inicial desde Visual Studio con `Add-Migration Inicial` y luego `Update-Database`.

## Git y GitHub

```bash
git init
git add .
git commit -m "Proyecto inicial ToDoList Windows Forms"
git branch -M main
git remote add origin https://github.com/usuario/ToDoList_WindowsForms.git
git push -u origin main
```
