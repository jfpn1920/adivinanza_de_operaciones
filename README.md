<img width="100%" src="https://capsule-render.vercel.app/api?type=waving&color=0:512BD4,100:512BD4&height=260&section=header&text=Adivinanza%20de%20operaciones&desc=Bienvenidos%20usuarios%20a%20mi%20proyecto&fontSize=43&fontColor=ffffff&descSize=18&fontAlignY=38&descAlignY=58&animation=fadeIn"/>

<p align="justify">Este proyecto, llamado <b>adivinanza de operaciones</b>, fue desarrollado en <b>visual basic .net</b> como un ejercicio práctico para fortalecer la lógica de programación mediante la creación de un sistema de preguntas y respuestas matemáticas desde la consola. El programa cuenta con un menú principal de siete opciones que permite <b>registrar, editar, eliminar, buscar, listar y consultar el resumen</b> de las partidas realizadas por los jugadores. Cada partida almacena datos como el nombre del jugador, dos números, la operación matemática, el resultado correcto, la respuesta proporcionada, los puntos obtenidos, el nivel de dificultad y el estado de la respuesta, utilizando arreglos con una capacidad máxima de <b>10 partidas durante la ejecución</b>. Durante su desarrollo se aplicaron conceptos fundamentales de programación, como variables, arreglos, estructuras condicionales, ciclos repetitivos y estructuras de selección, además de operaciones matemáticas, comparaciones decimales, asignación de puntuaciones y procesos para buscar, modificar, eliminar y organizar registros. Este proyecto permite poner en práctica los conocimientos adquiridos en Visual Basic .NET y sirve como base para desarrollar sistemas interactivos más avanzados.</p>

<h2 align="center">⚙️ Funcionamiento del menú principal</h2>

### ➕ Registrar partida

<p align="justify">La opción <b>1) registrar partida</b> permite almacenar una nueva partida realizada por un jugador. Antes de comenzar el registro, el sistema comprueba que la cantidad de partidas almacenadas sea menor a la capacidad máxima de los arreglos, utilizando la condición <b>cantidad &gt;= ids.Length</b>. Si existe espacio disponible, genera un identificador mediante la asignación <b>ids(cantidad) = cantidad + 1</b> y solicita el <b>nombre del jugador, primer número, segundo número, operación matemática, respuesta y nivel de dificultad</b>. Después, utiliza una estructura <b>Select Case</b> para calcular el resultado correcto según la operación seleccionada: suma, resta, multiplicación o división. En el caso de la división, comprueba que el segundo número sea diferente de cero mediante la condición <b>segundosNumeros(cantidad) &lt;&gt; 0</b>. Posteriormente, compara la respuesta del jugador con el resultado correcto utilizando <b>Math.Abs()</b> y una tolerancia inferior a <b>0.01</b>. Si la respuesta es correcta, asigna el estado <b>"Correcto"</b> y establece los puntos según el nivel seleccionado: <b>10 puntos para fácil, 20 para medio y 30 para difícil</b>. Si la respuesta es incorrecta, asigna el estado <b>"Incorrecto"</b> y establece los puntos en cero. Finalmente, aumenta la variable <b>cantidad</b> en uno y muestra el resultado de la partida junto con los puntos obtenidos. Si se alcanza la capacidad máxima, presenta el mensaje <b>"No hay espacio para registrar mas partidas."</b>.</p>

### ✏️ Editar partida

<p align="justify">La opción <b>2) editar partida</b> permite modificar la información de una partida registrada. Primero, el programa comprueba si existen partidas almacenadas mediante la variable <b>cantidad</b>. Si no hay registros, muestra el mensaje <b>"No existen partidas registradas."</b>. En caso contrario, utiliza un ciclo <b>For...Next</b> para mostrar las partidas existentes con sus respectivos datos. Después, solicita el identificador de la partida que se desea editar y comprueba que se encuentre dentro del rango permitido mediante la condición <b>idEditar &gt;= 1 And idEditar &lt;= cantidad</b>. Si el identificador es válido, calcula su posición utilizando <b>posicion = idEditar - 1</b> y solicita los nuevos datos del jugador, primer número, segundo número, operación, respuesta y nivel de dificultad. A continuación, vuelve a calcular el resultado correcto mediante una estructura <b>Select Case</b> y compara la nueva respuesta utilizando <b>Math.Abs()</b> con una tolerancia inferior a <b>0.01</b>. Si la respuesta coincide con el resultado, actualiza el estado a <b>"Correcto"</b> y asigna los puntos correspondientes al nivel; de lo contrario, establece el estado <b>"Incorrecto"</b> y asigna cero puntos. Finalmente, muestra el mensaje <b>"Partida actualizada correctamente."</b>. Si el identificador no se encuentra dentro del rango permitido, presenta el mensaje <b>"ID no encontrada."</b>.</p>

### 📋 Listar partidas

<p align="justify">La opción <b>3) listar partidas</b> permite visualizar todas las partidas registradas actualmente. Antes de mostrar la información, el programa comprueba si la variable <b>cantidad</b> es igual a cero. Si no existen partidas, presenta el mensaje <b>"No existen partidas registradas."</b>. Si hay registros disponibles, muestra el título <b>"lista de partidas"</b> y utiliza un ciclo <b>For...Next</b> para recorrer los arreglos desde la primera posición hasta la última partida registrada. Durante el recorrido, presenta el identificador, nombre del jugador, primer número, segundo número, operación matemática, resultado correcto, respuesta proporcionada, puntos obtenidos, nivel de dificultad y estado de cada partida. Esta función facilita consultar los registros existentes sin necesidad de buscar cada partida individualmente.</p>

### 🔎 Buscar partida

<p align="justify">La opción <b>4) buscar partida</b> permite localizar una partida mediante su identificador. Primero, el programa comprueba si existen partidas registradas. Si no hay información almacenada, muestra el mensaje <b>"No existen partidas registradas."</b>. En caso contrario, solicita el identificador de la partida que se desea buscar y comprueba que esté dentro del rango permitido mediante la condición <b>idBuscar &gt;= 1 And idBuscar &lt;= cantidad</b>. Si el identificador es válido, calcula la posición correspondiente utilizando <b>posicion = idBuscar - 1</b> y muestra el mensaje <b>"partida encontrada"</b>, seguido de todos los datos almacenados: <b>jugador, números, operación, resultado correcto, respuesta, puntos, nivel y estado</b>. Si el identificador introducido no corresponde a una posición dentro del rango de partidas registradas, presenta el mensaje <b>"ID no encontrada."</b>.</p>

### 🗑️ Eliminar partida

<p align="justify">La opción <b>5) eliminar partida</b> permite eliminar una partida registrada mediante su identificador. Antes de comenzar, el programa comprueba que existan partidas almacenadas. Si no hay registros, muestra el mensaje <b>"No existen partidas registradas."</b>. Si existen partidas disponibles, presenta una lista con todos sus datos utilizando un ciclo <b>For...Next</b>. Después, solicita el identificador de la partida que se desea eliminar y verifica que esté dentro del rango válido mediante la condición <b>idEliminar &gt;= 1 And idEliminar &lt;= cantidad</b>. Si la selección es válida, calcula la posición utilizando <b>posicion = idEliminar - 1</b> y comienza el proceso de eliminación. Para mantener los registros organizados, utiliza un ciclo <b>For...Next</b> controlado por la variable <b>i</b>, que desplaza una posición hacia atrás los datos de las partidas posteriores en los diez arreglos: <b>ids, jugadores, primerosNumeros, segundosNumeros, operaciones, resultadosCorrectos, respuestas, puntos, niveles y estados</b>. Posteriormente, disminuye la variable <b>cantidad</b> en uno y muestra el mensaje <b>"Partida eliminada correctamente."</b>. Si el identificador seleccionado no corresponde a una partida dentro del rango permitido, informa mediante el mensaje <b>"ID no encontrada."</b>.</p>

### 📊 Mostrar resumen

<p align="justify">La opción <b>6) mostrar resumen</b> permite consultar estadísticas generales de las partidas registradas. Primero, el programa comprueba si existen registros mediante la variable <b>cantidad</b>. Si no hay partidas, muestra el mensaje <b>"No existen partidas registradas."</b>. En caso contrario, inicializa diferentes contadores para almacenar las respuestas correctas e incorrectas, los puntos totales, los niveles de dificultad y las operaciones matemáticas. Después, utiliza un ciclo <b>For...Next</b> para recorrer todas las partidas registradas. Durante el recorrido, emplea estructuras condicionales <b>If...ElseIf</b> para contar los estados <b>correcto e incorrecto</b>, clasificar las partidas según los niveles <b>fácil, medio y difícil</b> y contabilizar las operaciones de <b>suma, resta, multiplicación y división</b>. También acumula los puntos obtenidos en la variable <b>puntosTotales</b>. Al finalizar el recorrido, calcula el promedio de puntos mediante <b>puntosTotales / cantidad</b> y el porcentaje de respuestas correctas mediante <b>(correctas * 100) / cantidad</b>. Finalmente, utiliza <b>Math.Round()</b> para redondear ambos resultados a dos decimales y muestra un resumen con todas las estadísticas calculadas.</p>

### 🚪 Salir del menú principal

<p align="justify">La opción <b>7) salir</b> está destinada a finalizar la ejecución del programa y muestra el mensaje <b>"Gracias por utilizar Adivinanza de Operaciones."</b>. El menú principal se encuentra dentro de una estructura repetitiva <b>Do...Loop While</b>, que mantiene el programa en funcionamiento mientras la opción seleccionada sea diferente de <b>7</b>. Cuando el usuario selecciona esta opción, se ejecuta el bloque correspondiente al <b>Case 7</b> y la condición <b>opcion &lt;&gt; 7</b> permite finalizar el ciclo. De esta manera, el programa termina su ejecución después de mostrar el mensaje de despedida.</p>

<h2 align="center">🧠 Temas aplicados en el proyecto</h2>

### 📦 Variables

<p align="justify">En este proyecto se utilizan variables para almacenar la opción seleccionada en el menú, controlar la cantidad de partidas registradas, recorrer los arreglos, identificar las partidas que se desean editar, eliminar o buscar, y calcular los resultados y las estadísticas generales. También se utilizan variables auxiliares para almacenar los contadores de respuestas correctas e incorrectas, puntos totales, niveles de dificultad y operaciones matemáticas. Cada variable cumple una función específica dentro de las diferentes operaciones del sistema.</p>

🔢 **Opcion:** Almacena la opción seleccionada por el usuario en el menú principal.

📊 **Cantidad:** Controla la cantidad actual de partidas registradas.

🔄 **I:** Funciona como contador en los ciclos `For...Next` y permite recorrer las posiciones de los arreglos.

📌 **IdEditar:** Almacena el identificador de la partida que se desea editar.

🔎 **IdBuscar:** Almacena el identificador de la partida que se desea buscar.

🗑️ **IdEliminar:** Almacena el identificador de la partida que se desea eliminar.

📍 **Posicion:** Determina la posición del arreglo correspondiente al identificador seleccionado.

🧮 **Correctas:** Cuenta la cantidad de respuestas correctas.

❌ **Incorrectas:** Cuenta la cantidad de respuestas incorrectas.

🏆 **PuntosTotales:** Acumula los puntos obtenidos en todas las partidas.

🎮 **Faciles, Medios y Dificiles:** Almacenan la cantidad de partidas correspondientes a cada nivel de dificultad.

➕ **Sumas, Restas, Multiplicaciones y Divisiones:** Cuentan las partidas realizadas según la operación matemática seleccionada.

📈 **Promedio:** Almacena el promedio de puntos obtenidos por partida.

📊 **PorcentajeCorrectas:** Calcula el porcentaje de respuestas correctas respecto al total de partidas.

### 🗃️ Arreglos

<p align="justify">En este proyecto se utilizan diez arreglos relacionados con la información de cada partida. Cada arreglo tiene una capacidad de <b>10 posiciones</b> y utiliza el mismo índice para representar los datos correspondientes a un mismo jugador y su partida. Por ejemplo, los datos de una partida almacenada en la posición <b>0</b> se encuentran distribuidos entre <b>ids(0), jugadores(0), primerosNumeros(0), segundosNumeros(0), operaciones(0), resultadosCorrectos(0), respuestas(0), puntos(0), niveles(0) y estados(0)</b>. Esta organización permite registrar, recorrer, buscar, modificar, mostrar y eliminar las partidas mediante arreglos paralelos.</p>

🆔 **Ids(10):** Almacena los identificadores de las partidas registradas.

👤 **Jugadores(10):** Almacena los nombres de los jugadores.

🔢 **PrimerosNumeros(10):** Guarda el primer número de cada operación matemática.

🔢 **SegundosNumeros(10):** Guarda el segundo número de cada operación matemática.

🧮 **Operaciones(10):** Almacena las operaciones matemáticas seleccionadas: suma, resta, multiplicación y división.

✅ **ResultadosCorrectos(10):** Almacena los resultados correctos calculados por el programa.

✏️ **Respuestas(10):** Guarda las respuestas proporcionadas por los jugadores.

🏆 **Puntos(10):** Almacena los puntos obtenidos en cada partida.

🎮 **Niveles(10):** Guarda los niveles de dificultad: fácil, medio y difícil.

📋 **Estados(10):** Almacena el estado de cada respuesta: correcto o incorrecto.

### 🔀 Estructuras condicionales

<p align="justify">En este proyecto se utilizan las estructuras <b>If, ElseIf y Else</b> para comprobar si existe espacio disponible antes de registrar una partida, verificar si hay registros almacenados antes de realizar determinadas operaciones, validar los identificadores seleccionados para editar, buscar o eliminar partidas, comprobar que el segundo número no sea cero antes de realizar una división y determinar si la respuesta del jugador coincide con el resultado correcto. También se utilizan para asignar los puntos según el nivel de dificultad y clasificar las partidas durante la generación del resumen. Estas condiciones permiten que el programa responda de manera diferente según los datos introducidos y el resultado de cada operación.</p>

### 🔄 Estructuras repetitivas

<p align="justify">En este proyecto se utilizan los ciclos <b>For...Next</b> y <b>Do...Loop While</b>. Los ciclos <b>For...Next</b> permiten recorrer los arreglos para mostrar las partidas registradas, consultar sus datos y calcular las estadísticas generales. Durante la eliminación, también se utilizan para desplazar los datos de las partidas posteriores una posición hacia atrás y mantener organizados los registros. Por otro lado, el ciclo <b>Do...Loop While</b> mantiene activo el menú principal para que el usuario pueda ejecutar las diferentes operaciones disponibles hasta seleccionar la opción <b>7) salir</b>.</p>

### 🎯 Estructura según

<p align="justify">El programa utiliza la estructura <b>Select Case</b> para evaluar el valor almacenado en la variable <b>opcion</b> y ejecutar el bloque de instrucciones correspondiente. Cada caso representa una operación específica del sistema: <b>registrar, editar, listar, buscar, eliminar, mostrar resumen o salir</b>. También se utiliza una estructura <b>Select Case</b> para identificar la operación matemática seleccionada y calcular el resultado correcto mediante suma, resta, multiplicación o división. Asimismo, otra estructura de selección permite asignar los puntos correspondientes según el nivel de dificultad de cada partida. En el menú principal se incluye <b>Case Else</b> para mostrar el mensaje <b>"Opcion no valida."</b> cuando el usuario introduce un número que no corresponde a ninguna de las opciones definidas.</p>

### 🔢 Dimensionamiento de arreglos

<p align="justify">El programa utiliza la declaración <b>Dim</b> para establecer la capacidad de los arreglos que almacenan la información de las partidas. Se definieron <b>10 arreglos con 10 posiciones cada uno</b>, utilizando índices del <b>0 al 9</b>. Esto permite administrar hasta 10 partidas durante la ejecución del programa. La cantidad de posiciones ocupadas se controla mediante la variable <b>cantidad</b>, mientras que la propiedad <b>ids.Length</b> permite comprobar la capacidad máxima disponible antes de registrar una nueva partida. De esta manera, las operaciones recorren únicamente los registros comprendidos entre la primera posición y la cantidad actual de partidas.</p>

### 🔄 Reorganización de registros

<p align="justify">Cuando se selecciona una partida para eliminarla, el programa utiliza un ciclo <b>For...Next</b> que comienza en la posición seleccionada y llega hasta <b>cantidad - 2</b>. En cada repetición, los datos de la posición siguiente se copian sobre la posición actual en los diez arreglos: <b>ids, jugadores, primerosNumeros, segundosNumeros, operaciones, resultadosCorrectos, respuestas, puntos, niveles y estados</b>. Después, la variable <b>cantidad</b> disminuye en uno. De esta manera, las partidas posteriores ocupan las posiciones disponibles sin dejar espacios vacíos entre los registros activos. Sin embargo, los identificadores originales no se renumeran después de la eliminación, aunque las operaciones de edición, búsqueda y eliminación calculan la posición utilizando el identificador menos uno.</p>

<h2 align="center">¿Cómo se implementaron las operaciones crud en el proyecto?</h2>

<p align="justify">Las operaciones <b>crud</b> se implementaron mediante las opciones del menú principal, permitiendo administrar las partidas registradas. La operación <b>crear</b> corresponde a <b>registrar partida</b>, donde se introducen los datos del jugador, los números, la operación matemática, la respuesta y el nivel de dificultad; <b>leer</b> se realiza mediante las opciones <b>buscar partida, listar partidas y mostrar resumen</b>, que permiten consultar la información almacenada y sus estadísticas; <b>actualizar</b> corresponde a <b>editar partida</b>, donde se modifican los datos de una partida y se vuelven a calcular el resultado, el estado y los puntos; y <b>eliminar</b> se realiza mediante la opción <b>eliminar partida</b>, que desplaza los registros posteriores para reorganizar los arreglos. Estas operaciones utilizan variables, arreglos, estructuras condicionales y ciclos para gestionar la información almacenada temporalmente durante la ejecución del programa.</p>

<h2 align="center">Diagrama de flujo del proyecto</h2>

<img src="./adivinanza_de_operaciones.png" alt="diagrama de flujo de adivinanza de operaciones" width="100%">

<h2 align="center">🛡️ Validaciones del programa</h2>

### 📭 No existen partidas registradas

<p align="justify">Esta validación se utiliza en las opciones de <b>editar, listar, buscar, eliminar y mostrar resumen</b>. El programa comprueba si la variable <b>cantidad</b> es igual a <b>0</b> y, si no existen partidas registradas, muestra el mensaje <b>"No existen partidas registradas."</b>. Esta comprobación evita continuar con las operaciones que necesitan información almacenada cuando no hay registros disponibles.</p>

### ⚠️ Capacidad máxima de partidas

<p align="justify">Esta validación se utiliza durante el registro de nuevas partidas para controlar la capacidad máxima de los arreglos. El programa comprueba si <b>cantidad &gt;= ids.Length</b> antes de permitir agregar un nuevo registro. Como los arreglos tienen una capacidad de <b>10 posiciones</b>, la condición impide registrar más partidas cuando se alcanza ese límite. Si existe espacio disponible, el programa continúa con el registro y aumenta la variable <b>cantidad</b> en uno. En caso contrario, muestra el mensaje <b>"No hay espacio para registrar mas partidas."</b>.</p>

### ➗ División entre cero

<p align="justify">Esta validación se utiliza durante el cálculo de una operación de división, tanto al registrar como al editar una partida. El programa comprueba que el segundo número sea diferente de <b>0</b> mediante la condición <b>segundosNumeros(cantidad) &lt;&gt; 0</b> o <b>segundosNumeros(posicion) &lt;&gt; 0</b>, según la operación que se esté realizando. Si el segundo número es diferente de cero, efectúa la división y almacena el resultado. En caso contrario, durante el registro muestra el mensaje <b>"No se puede dividir entre cero."</b> y establece el resultado correcto en cero; durante la edición, establece el resultado en cero sin mostrar ese mensaje. El programa continúa con el registro o la edición de la partida.</p>

### 🧮 Comparación de respuestas

<p align="justify">Esta validación permite determinar si la respuesta proporcionada por el jugador coincide con el resultado correcto de la operación matemática. Para realizar la comparación, el programa utiliza la función <b>Math.Abs()</b>, que obtiene el valor absoluto de la diferencia entre la respuesta y el resultado correcto. Después, comprueba si esa diferencia es inferior a <b>0.01</b>. Si se cumple la condición, establece el estado de la partida como <b>"Correcto"</b> y continúa con la asignación de puntos según el nivel de dificultad. Si no se cumple, establece el estado como <b>"Incorrecto"</b> y asigna cero puntos. Esta comparación permite aceptar pequeñas diferencias en los resultados decimales.</p>

### 🏆 Asignación de puntos según el nivel

<p align="justify">Esta validación se utiliza después de comprobar que la respuesta del jugador es correcta. El programa evalúa el nivel de dificultad almacenado en el arreglo <b>niveles</b> mediante una estructura <b>Select Case</b>. Si el nivel es <b>"facil"</b>, asigna <b>10 puntos</b>; si es <b>"medio"</b>, asigna <b>20 puntos</b>; y si es <b>"dificil"</b>, asigna <b>30 puntos</b>. Si el nivel introducido no coincide con ninguno de los valores establecidos, asigna <b>10 puntos</b> como valor predeterminado. Cuando la respuesta es incorrecta, el programa asigna cero puntos independientemente del nivel seleccionado.</p>

### ❌ Operaciones matemáticas no válidas

<p align="justify">Durante el registro de una partida, el programa utiliza una estructura <b>Select Case</b> para reconocer las operaciones <b>suma, resta, multiplicacion y division</b>. Si el usuario introduce una operación diferente, se ejecuta el bloque <b>Case Else</b> y se muestra el mensaje <b>"Operacion no valida."</b>. Sin embargo, el programa no cancela el registro ni solicita nuevamente una operación válida, por lo que continúa con la captura de la respuesta y la evaluación de la partida. Durante la edición, la estructura <b>Select Case</b> no incluye un bloque <b>Case Else</b>, por lo que una operación no reconocida puede conservar el resultado correcto que tenía almacenado anteriormente.</p>

### 🔢 Selección de partidas

<p align="justify">El programa utiliza los identificadores almacenados en el arreglo <b>ids</b> para seleccionar las partidas que se desean editar, buscar o eliminar. Antes de realizar estas operaciones, comprueba que el identificador introducido sea mayor o igual a <b>1</b> y menor o igual al valor de <b>cantidad</b>. Si se encuentra dentro de ese rango, calcula la posición correspondiente mediante la operación <b>id - 1</b>. Si el identificador está fuera del rango permitido, muestra el mensaje <b>"ID no encontrada."</b>. Sin embargo, como los identificadores no se renumeran después de eliminar una partida, esta forma de calcular la posición puede provocar que se seleccione un registro diferente al esperado después de eliminar una partida intermedia.</p>

### ⚠️ Opción inválida

<p align="justify">La estructura <b>Select Case</b> del menú principal incluye el bloque <b>Case Else</b>, que muestra el mensaje <b>"Opcion no valida."</b> cuando el usuario introduce un número que no corresponde a ninguna de las opciones definidas. Esta condición permite informar al usuario cuando selecciona una opción fuera del menú principal, manteniendo el programa en funcionamiento para que pueda realizar una nueva selección.</p>

### 🔢 Conversión de datos numéricos

<p align="justify">El programa utiliza <b>Convert.ToInt32()</b> para convertir la opción del menú y los identificadores introducidos por el usuario a números enteros. También utiliza <b>Convert.ToDouble()</b> para convertir los números de las operaciones matemáticas y las respuestas de los jugadores a valores decimales. Estas conversiones permiten realizar cálculos matemáticos y comparaciones numéricas. Sin embargo, si el usuario introduce un valor que no puede convertirse al tipo de dato correspondiente, el programa puede generar un error durante la ejecución, ya que no se utiliza una validación mediante <b>TryParse()</b>.</p>

<h2 align="center">🎯 Objetivo del proyecto</h2>

<p align="justify">El objetivo principal de este proyecto es fortalecer la <b>lógica de programación</b> mediante el desarrollo de un sistema de adivinanza de operaciones matemáticas en <b>visual basic .net</b>. A través de su construcción se busca aplicar los conocimientos adquiridos sobre variables, arreglos, estructuras condicionales, ciclos repetitivos y estructuras de selección, integrándolos para resolver problemas matemáticos y gestionar los resultados de cada jugador. Además, el proyecto permite comprender cómo realizar operaciones aritméticas, comparar respuestas decimales, asignar puntuaciones según diferentes niveles de dificultad y generar estadísticas mediante el procesamiento de registros. De esta manera, se establece una base para desarrollar aplicaciones interactivas y sistemas de gestión más completos utilizando otros lenguajes y tecnologías.</p>

<img width="100%" src="https://capsule-render.vercel.app/api?type=waving&color=0:512BD4,100:512BD4&height=110&section=footer&text=%C2%A9%202026%20%7C%20L%C3%B3gica%20de%20programaci%C3%B3n%20hecha%20en%20visual%20basic%20.net%20%7C%20adivinanza%20de%20operaciones&fontSize=14&fontColor=FFFFFF&fontAlignY=87.5"/>