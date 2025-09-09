# TextManager

TextManager es una aplicación de consola en C# (.NET) que funciona como un gestor de archivos sencillo.  
Permite realizar operaciones básicas sobre archivos de texto y además incluye funciones de codificación y decodificación en Base64.

## Funcionalidades

1. Leer archivo → Muestra en consola el contenido de un archivo existente.  
2. Escribir archivo nuevo → Crea un archivo con el contenido que introduzca el usuario.  
3. Sobrescribir archivo → Sustituye completamente el contenido de un archivo existente.  
4. Modificar un archivo (apéndice) → Añade texto al final de un archivo existente sin borrar lo previo.  
5. Codificar archivo → Convierte el contenido de un archivo a Base64.  
6. Decodificar archivo → Recupera el contenido original de un archivo codificado en Base64.
5. Borrar archivo → Elimina un archivo tras confirmación del usuario.  

## Ejecución

1. Clonar este repositorio:  
   ```bash
   git clone https://github.com/tuusuario/TextManager.git
Abrir la solución en Visual Studio o VS Code.

Compilar el proyecto (Ctrl+Shift+B en Visual Studio).

Ejecutar desde la consola:

bash
Copiar código
dotnet run
Estructura
bash
Copiar código
TextManager/
 ├── Functions/           # Funciones independientes
 │    ├── FileWriter.cs
 │    ├── FileReader.cs
 │    ├── FileOverwriter.cs
 │    ├── FileAppender.cs
 │    ├── FileDeleter.cs
 │    ├── FileEncoder.cs
 │    └── FileDecoder.cs
 ├── FileManag.cs         # Menú principal
 ├── Storage.cs           # Gestión de la carpeta de datos
 ├── Program.cs           # Punto de entrada
 ├── TextManager.csproj
 └── README.md
Notas
Los archivos se guardan en la carpeta:

Copiar código
Documentos/TextManager
Para terminar de escribir contenido, escriba END en una nueva línea.

Para cancelar la operación, escriba CANCEL.

==============================================================================================================================================================================================================

# TextManager

TextManager is a simple console application in C# (.NET) that works as a file manager.  
It provides basic operations for text files and also includes functions for Base64 encoding and decoding.

## Features

1. **Leer archivo** → Displays the content of an existing file in the console.  
2. **Escribir archivo nuevo (Write new file)** → Creates a file with the content entered by the user.  
3. **Sobrescribir archivo(Overwrite file)** → Completely replaces the content of an existing file.  
4. **Modificar un archivo (Append) (modify)** → Adds text at the end of an existing file without deleting its current content.  
5. **Codificar archivo (Encode file)** → Converts the content of a file into Base64 format.  
6. **Decodificar archivo (Decode file)** → Restores the original content from a Base64 encoded file.  
7. **Borrar archivo (Delete file)** → Deletes a file after user confirmation.  
## Usage

1. Clone this repository:  
   ```bash
   git clone https://github.com/yourusername/TextManager.git
Open the solution in Visual Studio or VS Code.

Build the project (Ctrl+Shift+B in Visual Studio).

Run from the console:

bash
Copiar código
dotnet run
Project structure
bash
Copiar código
TextManager/
 ├── Functions/           # Independent functions
 │    ├── FileWriter.cs
 │    ├── FileReader.cs
 │    ├── FileOverwriter.cs
 │    ├── FileAppender.cs
 │    ├── FileDeleter.cs
 │    ├── FileEncoder.cs
 │    └── FileDecoder.cs
 ├── FileManag.cs         # Main menu
 ├── Storage.cs           # Data folder management
 ├── Program.cs           # Entry point
 ├── TextManager.csproj
 └── README.md
Notes
Files are stored in the following folder:

Copiar código
Documents/TextManager
To finish writing content, type END on a new line.

To cancel an operation, type CANCEL.
