INICIO

//Definir variables 

    Definir energia ← 100
    Definir fuerza ← 30
    Definir resistencia ← 20
    Definir velocidad ← 26
    Definir inteligencia ← 50
    Definir nivel ← 0
    Definir experiencia ← 0
    Definir salir ← FALSO
    
    //utilizar mientras para bucle principal del juego
    Mientras salir = FALSO hacer
        Escribir menú principal:
            1. Ver estado
            2. Entrenar fuerza
            3. Entrenar resistencia
            4. Entrenar inteligencia
            5. Entrenar velocidad
            6. Descansar
            7. Pelear con enemigo
            8. Salir

        Leer opcion

     //agregar un segun dentro del mientras 
        Segun opcion hacer
            Caso 1: MostrarEstado()
            Caso 2: MejorarFuerza()
            Caso 3: MejorarResistencia()
            Caso 4: MejorarInteligencia()
            Caso 5: MejorarVelocidad()
            Caso 6: RecargarEnergia()
            Caso 7: ModoBatalla()
            Caso 8: TerminarJuego()
            Otro: Escribir "Opción inválida"
        FinSegun

        Si energia <= 0 entonces
            Escribir "¡Tu energía se ha agotado! Debes descansar."
            energia ← 0
        FinSi
    FinMientra

 //procedimiento para terminar el juego
    Procedimiento TerminarJuego()
        Preguntar al usuario si desea salir (s/n)
        Si respuesta = "s" o "si" entonces
            salir ← VERDADERO
            Escribir "¡Gracias por jugar!"
        Sino
            Escribir "Continuando el juego..."
        FinSi
    FinProcedimiento

 //metodo para mostrar estado
     Procedimiento MostrarEstado()
        Escribir estado actual (nivel, experiencia, atributos)
        Llamar VerificarNivel()
        Esperar tecla
        Limpiar pantalla
    FinProcedimiento

 //Método para mejorar fuerza
    Procedimiento MejorarFuerza()
        maxHoras ← Mínimo(5, energia / 7)
        Pedir horas de entrenamiento (hasta maxHoras)
        Si horas inválidas → Salir

        Repetir horas veces
            fuerza ← fuerza + 3
            energia ← energia - 7
        FinRepetir

        experiencia ← experiencia + 23
        Llamar VerificarNivel()
        Llamar VerificarEnergia()
        Limitar fuerza a 150
        Escribir fuerza actual y energía restante
        Esperar tecla
        Limpiar pantalla
    FinProcedimiento

 //Método para mejorar resistencia
    Procedimiento Mejorarresistencia()
        maxHoras ← Mínimo(4, energia / 5)
        Pedir horas de entrenamiento (hasta maxHoras)
        Si horas inválidas → Salir

        Repetir horas veces
            resistencia ← resistencia + 4
            energia ← energia - 5
        FinRepetir

        experiencia ← experiencia + 15
        Llamar VerificarNivel()
        Llamar VerificarEnergia()
        Limitar resistencia a 150
        Escribir resistencia actual y energía restante
        Esperar tecla
        Limpiar pantalla
    FinProcedimiento

 //Método para mejorar velocidad 
    Procedimiento Mejorarvelocidad()
        maxHoras ← Mínimo(3, energia / 6)
        Pedir horas de entrenamiento (hasta maxHoras)
        Si horas inválidas → Salir

        Repetir horas veces
            velocidad ← velocidad + 3
            energia ← energia - 6
        FinRepetir

        experiencia ← experiencia + 19
        Llamar VerificarNivel()
        Llamar VerificarEnergia()
        Limitar velocidad a 150
        Escribir velocidad actual y energía restante
        Esperar tecla
        Limpiar pantalla
    FinProcedimiento

 //Método para mejorar la inteligencia
    Procedimiento MejorarInteliegncia()
        maxHoras ← Mínimo(6, energia / 6)
        Pedir horas de entrenamiento (hasta maxHoras)
        Si horas inválidas → Salir

        Repetir horas veces
            inteligencia ← inteligencia + 2
            energia ← energia - 6
        FinRepetir

        experiencia ← experiencia + 20
        Llamar VerificarNivel()
        Llamar VerificarEnergia()
        Limitar fuerza a 150
        Escribir fuerza actual y energía restante
        Esperar tecla
        Limpiar pantalla
    FinProcedimiento

 //Método para vericicar la energía 
    Procedimiento VerificarEnergia()
        Si energia <= 0 entonces
            Escribir mensaje y llamar RecargarEnergia()
        Sino si energia < 10 entonces
            Escribir advertencia
        FinSi
        Esperar tecla
        Limpiar pantalla
    FinProcedimiento

 //Método para recargar la energía 
    Procedimiento RecargarEnergia()
        Pedir horas de sueño (máximo 8)
        Si horas inválidas → Salir

        energia ← energia + (horas * 12.5)
        Limitar energia a 100
        experiencia ← experiencia + (horas * 10)

        Llamar VerificarNivel()
        Escribir mensaje
        Esperar tecla
        Limpiar pantalla
    FinProcedimiento

 //Método para verificar el nivel del jugador
    Procedimiento VerificarNivel()
        Mientras experiencia >= (100 + nivel * 50)
            experiencia ← experiencia - (100 + nivel * 50)
            nivel ← nivel + 1

            Incrementar atributos (fuerza +5, resistencia +5, etc.)
            energia ← 100
            Limitar atributos a 150
            Escribir mensaje de subida de nivel

            Si nivel >= 20 entonces
                Escribir "¡Has alcanzado el nivel máximo!"
                salir ← VERDADERO
                Salir del procedimiento
            FinSi
        FinMientras
    FinProcedimiento

 //Método para la batalla
    Procedimiento ModoBatalla()
        Generar atributos aleatorios para el enemigo (entre 20 y 100)
        jugadorVida ← 100
        enemigoVida ← 100

        Mientras jugadorVida > 0 Y enemigoVida > 0
            dañoJugador ← fórmula de daño
            dañoEnemigo ← fórmula de daño

            enemigoVida ← enemigoVida - dañoJugador
            jugadorVida ← jugadorVida - dañoEnemigo

            Escribir vida actual de ambos
        FinMientras

        Si jugadorVida > 0 entonces
            Escribir "¡Has ganado la batalla!"
            experiencia ← experiencia + 50
            Llamar VerificarNivel()
        Sino
            Escribir "Has sido derrotado"
            energia ← energia - 30
            Si energia < 0 entonces energia ← 0
        FinSi
    FinProcedimiento

 //Función para leero las horas 
    Función LeerHoras(max)
         Leer horas
        Si horas < 1 o horas > max entonces
             Escribir "Cantidad inválida"
            Retornar -1
        FinSi
        Retornar horas
    FinFunción
FIN






