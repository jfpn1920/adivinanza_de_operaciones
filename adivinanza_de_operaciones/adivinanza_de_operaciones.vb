Imports System
Module adivinanza_de_operaciones
    Sub Main(args As String())
        Dim ids(9) As Integer
        Dim jugadores(9) As String
        Dim primerosNumeros(9) As Double
        Dim segundosNumeros(9) As Double
        Dim operaciones(9) As String
        Dim resultadosCorrectos(9) As Double
        Dim respuestas(9) As Double
        Dim puntos(9) As Integer
        Dim niveles(9) As String
        Dim estados(9) As String
        Dim cantidad As Integer = 0
        Dim opcion As Integer
        '----------------------------------------------//
        '--|menu_principal_adivinanza_de_operaciones|--//
        '----------------------------------------------//
        Do
            Console.WriteLine("menu principal adivinanza de operaciones")
            Console.WriteLine("1) Registrar partida")
            Console.WriteLine("2) Editar partida")
            Console.WriteLine("3) Listar partidas")
            Console.WriteLine("4) Buscar partida")
            Console.WriteLine("5) Eliminar partida")
            Console.WriteLine("6) Mostrar resumen")
            Console.WriteLine("7) Salir")
            Console.Write("Seleccione una opcion: ")
            opcion = Convert.ToInt32(Console.ReadLine())
            Select Case opcion
                '-----------------------//
                '--|registrar_partida|--//
                '-----------------------//
                Case 1
                    If cantidad >= ids.Length Then
                        Console.WriteLine("No hay espacio para registrar mas partidas.")
                    Else
                        ids(cantidad) = cantidad + 1
                        Console.WriteLine("registro de partida")
                        Console.Write("Jugador: ")
                        jugadores(cantidad) = Console.ReadLine()
                        Console.Write("Primer numero: ")
                        primerosNumeros(cantidad) = Convert.ToDouble(Console.ReadLine())
                        Console.Write("Segundo numero: ")
                        segundosNumeros(cantidad) = Convert.ToDouble(Console.ReadLine())
                        Console.Write("Operacion (suma, resta, multiplicacion, division): ")
                        operaciones(cantidad) = Console.ReadLine().ToLower()
                        Select Case operaciones(cantidad)
                            Case "suma"
                                resultadosCorrectos(cantidad) = primerosNumeros(cantidad) + segundosNumeros(cantidad)
                            Case "resta"
                                resultadosCorrectos(cantidad) = primerosNumeros(cantidad) - segundosNumeros(cantidad)
                            Case "multiplicacion"
                                resultadosCorrectos(cantidad) = primerosNumeros(cantidad) * segundosNumeros(cantidad)
                            Case "division"
                                If segundosNumeros(cantidad) <> 0 Then
                                    resultadosCorrectos(cantidad) = primerosNumeros(cantidad) / segundosNumeros(cantidad)
                                Else
                                    Console.WriteLine("No se puede dividir entre cero.")
                                    resultadosCorrectos(cantidad) = 0
                                End If
                            Case Else
                                Console.WriteLine("Operacion no valida.")
                        End Select
                        Console.Write("Respuesta: ")
                        respuestas(cantidad) = Convert.ToDouble(Console.ReadLine())
                        Console.Write("Nivel (facil, medio, dificil): ")
                        niveles(cantidad) = Console.ReadLine().ToLower()
                        If Math.Abs(respuestas(cantidad) - resultadosCorrectos(cantidad)) < 0.01 Then
                            estados(cantidad) = "Correcto"
                            Select Case niveles(cantidad)
                                Case "facil"
                                    puntos(cantidad) = 10
                                Case "medio"
                                    puntos(cantidad) = 20
                                Case "dificil"
                                    puntos(cantidad) = 30
                                Case Else
                                    puntos(cantidad) = 10
                            End Select
                        Else
                            estados(cantidad) = "Incorrecto"
                            puntos(cantidad) = 0
                        End If
                        cantidad += 1
                        Console.WriteLine("Resultado: " & estados(cantidad - 1) & " | Puntos: " & puntos(cantidad - 1))
                    End If
                '--------------------//
                '--|editar_partida|--//
                '--------------------//
                Case 2
                    If cantidad = 0 Then
                        Console.WriteLine("No existen partidas registradas.")
                    Else
                        For i As Integer = 0 To cantidad - 1
                            Console.WriteLine("ID: " & ids(i) & " | Jugador: " & jugadores(i) & " | Primer numero: " & primerosNumeros(i) & " | Segundo numero: " & segundosNumeros(i) & " | Operacion: " & operaciones(i) & " | Resultado correcto: " & resultadosCorrectos(i) & " | Respuesta: " & respuestas(i) & " | Puntos: " & puntos(i) & " | Nivel: " & niveles(i) & " | Estado: " & estados(i))
                        Next
                        Console.Write("Ingrese el ID de la partida a editar: ")
                        Dim idEditar As Integer = Convert.ToInt32(Console.ReadLine())
                        If idEditar >= 1 And idEditar <= cantidad Then
                            Dim posicion As Integer = idEditar - 1
                            Console.Write("Nuevo jugador: ")
                            jugadores(posicion) = Console.ReadLine()
                            Console.Write("Nuevo primer numero: ")
                            primerosNumeros(posicion) = Convert.ToDouble(Console.ReadLine())
                            Console.Write("Nuevo segundo numero: ")
                            segundosNumeros(posicion) = Convert.ToDouble(Console.ReadLine())
                            Console.Write("Nueva operacion: ")
                            operaciones(posicion) = Console.ReadLine().ToLower()
                            Select Case operaciones(posicion)
                                Case "suma"
                                    resultadosCorrectos(posicion) = primerosNumeros(posicion) + segundosNumeros(posicion)
                                Case "resta"
                                    resultadosCorrectos(posicion) = primerosNumeros(posicion) - segundosNumeros(posicion)
                                Case "multiplicacion"
                                    resultadosCorrectos(posicion) = primerosNumeros(posicion) * segundosNumeros(posicion)
                                Case "division"
                                    If segundosNumeros(posicion) <> 0 Then
                                        resultadosCorrectos(posicion) = primerosNumeros(posicion) / segundosNumeros(posicion)
                                    Else
                                        resultadosCorrectos(posicion) = 0
                                    End If
                            End Select
                            Console.Write("Nueva respuesta: ")
                            respuestas(posicion) = Convert.ToDouble(Console.ReadLine())
                            Console.Write("Nuevo nivel: ")
                            niveles(posicion) = Console.ReadLine().ToLower()
                            If Math.Abs(respuestas(posicion) - resultadosCorrectos(posicion)) < 0.01 Then
                                estados(posicion) = "Correcto"

                                Select Case niveles(posicion)
                                    Case "facil"
                                        puntos(posicion) = 10
                                    Case "medio"
                                        puntos(posicion) = 20
                                    Case "dificil"
                                        puntos(posicion) = 30
                                    Case Else
                                        puntos(posicion) = 10
                                End Select
                            Else
                                estados(posicion) = "Incorrecto"
                                puntos(posicion) = 0
                            End If
                            Console.WriteLine("Partida actualizada correctamente.")
                        Else
                            Console.WriteLine("ID no encontrada.")
                        End If
                    End If
                '---------------------//
                '--|listar_partidas|--//
                '---------------------//
                Case 3
                    If cantidad = 0 Then
                        Console.WriteLine("No existen partidas registradas.")
                    Else
                        Console.WriteLine("lista de partidas")
                        For i As Integer = 0 To cantidad - 1
                            Console.WriteLine("ID: " & ids(i) & " | Jugador: " & jugadores(i) & " | Primer numero: " & primerosNumeros(i) & " | Segundo numero: " & segundosNumeros(i) & " | Operacion: " & operaciones(i) & " | Resultado correcto: " & resultadosCorrectos(i) & " | Respuesta: " & respuestas(i) & " | Puntos: " & puntos(i) & " | Nivel: " & niveles(i) & " | Estado: " & estados(i))
                        Next
                    End If
                '--------------------//
                '--|buscar_partida|--//
                '--------------------//
                Case 4
                    If cantidad = 0 Then
                        Console.WriteLine("No existen partidas registradas.")
                    Else
                        Console.Write("Ingrese el ID de la partida a buscar: ")
                        Dim idBuscar As Integer = Convert.ToInt32(Console.ReadLine())
                        If idBuscar >= 1 And idBuscar <= cantidad Then
                            Dim posicion As Integer = idBuscar - 1
                            Console.WriteLine("partida encontrada")
                            Console.WriteLine("ID: " & ids(posicion) & " | Jugador: " & jugadores(posicion) & " | Primer numero: " & primerosNumeros(posicion) & " | Segundo numero: " & segundosNumeros(posicion) & " | Operacion: " & operaciones(posicion) & " | Resultado correcto: " & resultadosCorrectos(posicion) & " | Respuesta: " & respuestas(posicion) & " | Puntos: " & puntos(posicion) & " | Nivel: " & niveles(posicion) & " | Estado: " & estados(posicion))
                        Else
                            Console.WriteLine("ID no encontrada.")
                        End If
                    End If
                '----------------------//
                '--|eliminar_partida|--//
                '----------------------//
                Case 5
                    If cantidad = 0 Then
                        Console.WriteLine("No existen partidas registradas.")
                    Else
                        For i As Integer = 0 To cantidad - 1
                            Console.WriteLine("ID: " & ids(i) & " | Jugador: " & jugadores(i) & " | Primer numero: " & primerosNumeros(i) & " | Segundo numero: " & segundosNumeros(i) & " | Operacion: " & operaciones(i) & " | Resultado correcto: " & resultadosCorrectos(i) & " | Respuesta: " & respuestas(i) & " | Puntos: " & puntos(i) & " | Nivel: " & niveles(i) & " | Estado: " & estados(i))
                        Next
                        Console.Write("Ingrese el ID de la partida a eliminar: ")
                        Dim idEliminar As Integer = Convert.ToInt32(Console.ReadLine())
                        If idEliminar >= 1 And idEliminar <= cantidad Then
                            Dim posicion As Integer = idEliminar - 1
                            For i As Integer = posicion To cantidad - 2
                                ids(i) = ids(i + 1)
                                jugadores(i) = jugadores(i + 1)
                                primerosNumeros(i) = primerosNumeros(i + 1)
                                segundosNumeros(i) = segundosNumeros(i + 1)
                                operaciones(i) = operaciones(i + 1)
                                resultadosCorrectos(i) = resultadosCorrectos(i + 1)
                                respuestas(i) = respuestas(i + 1)
                                puntos(i) = puntos(i + 1)
                                niveles(i) = niveles(i + 1)
                                estados(i) = estados(i + 1)
                            Next
                            cantidad -= 1
                            Console.WriteLine("Partida eliminada correctamente.")
                        Else
                            Console.WriteLine("ID no encontrada.")
                        End If
                    End If
                '---------------------//
                '--|mostrar_resumen|--//
                '---------------------//
                Case 6
                    If cantidad = 0 Then
                        Console.WriteLine("No existen partidas registradas.")
                    Else
                        Dim correctas As Integer = 0
                        Dim incorrectas As Integer = 0
                        Dim puntosTotales As Integer = 0
                        Dim faciles As Integer = 0
                        Dim medios As Integer = 0
                        Dim dificiles As Integer = 0
                        Dim sumas As Integer = 0
                        Dim restas As Integer = 0
                        Dim multiplicaciones As Integer = 0
                        Dim divisiones As Integer = 0
                        For i As Integer = 0 To cantidad - 1
                            If estados(i).ToLower() = "correcto" Then
                                correctas += 1
                            ElseIf estados(i).ToLower() = "incorrecto" Then
                                incorrectas += 1
                            End If
                            puntosTotales += puntos(i)
                            If niveles(i).ToLower() = "facil" Then
                                faciles += 1
                            ElseIf niveles(i).ToLower() = "medio" Then
                                medios += 1
                            ElseIf niveles(i).ToLower() = "dificil" Then
                                dificiles += 1
                            End If
                            If operaciones(i).ToLower() = "suma" Then
                                sumas += 1
                            ElseIf operaciones(i).ToLower() = "resta" Then
                                restas += 1
                            ElseIf operaciones(i).ToLower() = "multiplicacion" Then
                                multiplicaciones += 1
                            ElseIf operaciones(i).ToLower() = "division" Then
                                divisiones += 1
                            End If
                        Next
                        Dim promedio As Double = puntosTotales / cantidad
                        Dim porcentajeCorrectas As Double = (correctas * 100) / cantidad
                        Console.WriteLine("resumen de adivinanza de operaciones")
                        Console.WriteLine("Partidas: " & cantidad & " | Correctas: " & correctas & " | Incorrectas: " & incorrectas & " | Puntos totales: " & puntosTotales & " | Promedio: " & Math.Round(promedio, 2) & " | Faciles: " & faciles & " | Medios: " & medios & " | Dificiles: " & dificiles & " | Sumas: " & sumas & " | Restas: " & restas & " | Multiplicaciones: " & multiplicaciones & " | Divisiones: " & divisiones & " | Porcentaje correctas: " & Math.Round(porcentajeCorrectas, 2) & "%")
                    End If
                '------------------------------//
                '--|salir_del_menu_principal|--//
                '------------------------------//
                Case 7
                    Console.WriteLine("Gracias por utilizar Adivinanza de Operaciones.")
                Case Else
                    Console.WriteLine("Opcion no valida.")
            End Select
        Loop While opcion <> 7
    End Sub
End Module