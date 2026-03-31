# COMPONENTE PRÁCTICO EXPERIMENTAL #04
# Sistema de Búsqueda de Vuelos Económicos – C#

## Datos del proyecto
**Asignatura:** Estructura de Datos  
**Carrera:** Tecnologías de la Información  
**Período académico:** 2025–2026  
**Tema:** CPE#04 – Implementación y representación de árboles y grafos  

## Integrantes del grupo
- **Mendieta López Stalin Gabriel**
- **Quijije Coral Lilian Paulina**

## Descripción del programa
Programa desarrollado en C# que simula un sistema de vuelos entre ciudades utilizando una aplicación de consola.  
A partir de un archivo de texto, el sistema construye una red de rutas y permite visualizar vuelos disponibles, consultar conexiones desde una ciudad y calcular la ruta más económica entre dos destinos.  
El programa también incluye validaciones para manejar entradas incorrectas y casos donde no existen rutas disponibles.  

## Estructuras de datos utilizadas
- **Dictionary:** utilizado para representar el grafo, donde cada ciudad (clave) se asocia a una lista de destinos con sus respectivos costos.  
- **List:** utilizada para almacenar las conexiones (vuelos) de cada ciudad.  
  Estas estructuras permiten modelar un grafo ponderado no dirigido, donde:  
  - Cada ciudad representa un nodo  
  - Cada vuelo representa una arista con un peso (precio)  

### Clase implementada
- **Program:** Contiene la lógica principal del sistema, incluyendo la lectura del archivo, construcción del grafo, menú interactivo y funcionalidades de consulta y búsqueda de rutas.  

## Funcionalidades del programa
- Carga de datos desde archivo de texto (vuelos.txt).  
- Visualización de todas las rutas disponibles.  
- Consulta de vuelos desde una ciudad específica.  
- Búsqueda de la ruta más económica entre dos ciudades.  
- Visualización de la ruta completa junto con el costo total.  
- Validación de entradas incorrectas.  
- Manejo de ciudades inexistentes o rutas no disponibles.
- Interfaz interactiva mediante menú en consola.  
