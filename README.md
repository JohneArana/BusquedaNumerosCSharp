Tarea 1: Comparación de Estructuras de Datos en C#

Este proyecto genera números aleatorios y compara el rendimiento de distintas estructuras de datos utilizando búsquedas.

Las estructuras evaluadas fueron las siguientes:

- Arreglo (Que es una búsqueda lineal).
- Árbol Binario de Búsqueda
- Tabla Hash (En el documento como HashSet)

Se realizaron búsquedas manuales y 1000 búsquedas automáticas midiendo el tiempo promedio utilizando `Stopwatch`.


Ahora les presento la Tabla Comparativa de Rendimiento:

_________________________________________________________________________________
| Cantidad de Datos | Arreglo (ticks) | Árbol Binario (ticks) | HashSet (ticks) |
|-------------------|-----------------|-----------------------|-----------------|
| 5,000 	          | 125	            | 5 		                | 1 	          	|
| 100,000 	        | 2381 	          | 15		                | 3		            |
| 10,000,000 	      | 262169 	        | 45 		                | 11           		|
| 50,000,000 	      | 1145814 	      | 66 		                | 15 	          	|
_________________________________________________________________________________


Ahora viene el Análisis de Complejidad (Big-O)

Arreglo
La búsqueda lineal requiere recorrer todos los elementos hasta encontrar el valor.

Complejidad:
O(n)

Como podemos ver, el tiempo aumenta proporcionalmente a la cantidad de datos.


Es el turno del Árbol Binario de Búsqueda
El árbol divide el espacio de búsqueda en cada comparación.

Complejidad promedio:
O(log n)

Aunque no es auto-balanceado, mantiene buen rendimiento en la mayoría de casos.


Por último el HashSet
Utiliza funciones hash para acceder directamente a posiciones en memoria.

Complejidad:
O(1)

El tiempo de búsqueda permanece prácticamente constante sin importar la cantidad de datos.



En Conclusión

La estructura más eficiente fue el HashSet, ya que mantuvo tiempos de búsqueda extremadamente bajos incluso con 50 millones de datos.
El arreglo presentó el peor rendimiento debido a que es de un carácter lineal.
El árbol binario ofreció un equilibrio entre memoria y velocidad, mostrando mejoras significativas contra el arreglo.


Johne Geremy Arana Ramírez - - - - 7690-22-6640
Ingeniería en Sistemas de Información y Ciencias de la Computación - - - Programación 3
