using System;

class Programa
{
    static int energia = 100; // Energía inicial del jugador
    static int fuerza = 30; // Fuerza inicial del jugador
    static int resistencia = 20; // Resistencia inicial del jugador
    static int velocidad = 26; // Velocidad inicial del jugador
    static int inteligencia = 50; // Inteligencia inicial del jugador
    static int nivel = 0; // Nivel inicial del jugador
    static int experiencia = 0; // Experiencia inicial del jugador
    static bool salir = false; // Controla la salida del juego
    static Random random = new Random(); // Generador de números aleatorios

    static void Main()
    {
        while (!salir) // Bucle principal del juego
        {
            Console.WriteLine("\nMENÚ PRINCIPAL:");
            Console.WriteLine("1. Ver estado");
            Console.WriteLine("2. Entrenar Fuerza");
            Console.WriteLine("3. Entrenar Resistencia");
            Console.WriteLine("4. Entrenar Inteligencia");
            Console.WriteLine("5. Entrenar Velocidad");
            Console.WriteLine("6. Descansar");
            Console.WriteLine("7. Pelear con enemigo");
            Console.WriteLine("8. Salir");
            Console.Write("Elige una opción: ");

            int opcion;
            if (!int.TryParse(Console.ReadLine(), out opcion)) // Validación de entrada
            {
                Console.WriteLine("Entrada inválida.");
                continue; // Volver al inicio del bucle
            }

            switch (opcion) // Manejo de opciones del menú
            {
                case 1: MostrarEstado(); break;
                case 2: MejorarFuerza(); break;
                case 3: MejorarResistencia(); break;
                case 4: MejorarInteligencia(); break;
                case 5: MejorarVelocidad(); break;
                case 6: RecargarEnergia(); break;
                case 7: ModoBatalla(); break;
                case 8: TerminarJuego(); break;
                default: Console.WriteLine("Opción inválida."); break;
            }

            if (energia <= 0) // Verifica si la energía se ha agotado
            {
                Console.WriteLine("¡Tu energía se ha agotado! Debes descansar.");
                energia = 0; // Asegurarse de que la energía no sea negativa
            }

         
        }

        
    }

    //terminar el juego solo si el jugador lo decide
    static void TerminarJuego() // Método para terminar el juego
    {
        Console.WriteLine("¿Estás seguro de que quieres salir del juego? (s/n)");
        string respuesta = Console.ReadLine().ToLower();
        if (respuesta == "s" || respuesta == "si")
        {
            salir = true; // Cambiar la variable de control para salir del bucle principal
            Console.WriteLine("¡Gracias por jugar!"); // Mensaje de despedida
        }
        else
        {
            Console.WriteLine("Continuando el juego..."); // Mensaje de continuación
        }
    }

    static void MostrarEstado() // Muestra el estado actual del jugador
    {
        Console.WriteLine("\n--- ESTADO DEL JUGADOR ---");
        Console.WriteLine($"Nivel: {nivel}");
        Console.WriteLine($"Experiencia: {experiencia}");
        Console.WriteLine($"Energía: {energia}");
        Console.WriteLine($"Fuerza: {fuerza}");
        Console.WriteLine($"Resistencia: {resistencia}");
        Console.WriteLine($"Velocidad: {velocidad}");
        Console.WriteLine($"Inteligencia: {inteligencia}");
        Console.WriteLine("---------------------------");
        Console.WriteLine("Recuerda que cada entrenamiento consume energía y puede mejorar tus atributos.");
        Console.WriteLine("Puedes descansar para recargar energía.");
        Console.WriteLine("Si tu energía llega a 0, no podrás entrenar ni pelear.");
        VerificarNivel(); // Verifica si el jugador ha subido de nivel
        Console.WriteLine("Presiona cualquier tecla para continuar...");
        Console.ReadKey(); // Espera a que el jugador presione una tecla
        Console.Clear(); // Limpiar la consola después de mostrar el estado
    }

    static void MejorarFuerza() // Entrena la fuerza del jugador
    {
        int maxHoras = Math.Min(5, energia / 7); // Cada hora de entrenamiento consume 5 de energía
        Console.Write($"¿Cuántas horas vas a entrenar fuerza? (máximo {maxHoras}): "); // Validación de horas
        int horas = LeerHoras(maxHoras);
        if (horas == -1) return; // Si la entrada es inválida, salir del método

        for (int i = 0; i < horas; i++)
        {
            fuerza += 3; // Incrementar fuerza por cada hora de entrenamiento
            energia -= 7; // Reducir energía por cada hora de entrenamiento
        }

        experiencia += 23; // Incrementar experiencia por entrenar fuerza
        VerificarNivel(); // Verifica si el jugador ha subido de nivel
        VerificarEnergia(); // Verifica si la energía es suficiente para continuar

        Console.WriteLine($"Has entrenado fuerza durante {horas} horas. Fuerza actual: {fuerza}, Energía restante: {energia}");
        if (fuerza > 150) fuerza = 150; // Asegurarse de que la fuerza no exceda 150
        Console.WriteLine($"Fuerza máxima alcanzada: {fuerza}"); // Mensaje de confirmación
        Console.WriteLine("Recuerda que entrenar consume energía, ¡así que descansa cuando lo necesites!");
        Console.WriteLine("Presiona cualquier tecla para continuar...");
        Console.ReadKey(); // Espera a que el jugador presione una tecla
        Console.Clear(); // Limpiar la consola después de entrenar
    }

    static void MejorarResistencia() // Entrena la resistencia del jugador
    {
        int maxHoras = Math.Min(4, energia / 5); // Cada hora de entrenamiento consume 5 de energía
        Console.Write($"¿Cuántas horas vas a entrenar resistencia? (máximo {maxHoras}): ");
        int horas = LeerHoras(maxHoras);
        if (horas == -1) return;

        for (int i = 0; i < horas; i++)
        {
            resistencia += 4; // Incrementar resistencia por cada hora de entrenamiento
            energia -= 5;  // Reducir energía por cada hora de entrenamiento
        }

        experiencia += 15; // Incrementar experiencia por entrenar resistencia
        VerificarNivel(); // Verifica si el jugador ha subido de nivel
        VerificarEnergia(); // Verifica si la energía es suficiente para continuar

        Console.WriteLine($"Has entrenado resistencia durante {horas} horas. Resistencia actual: {resistencia}, Energía restante: {energia}");
        if (resistencia > 150) resistencia = 150; // Asegurarse de que la resistencia no exceda 150
        Console.WriteLine($"Resistencia máxima alcanzada: {resistencia}"); // Mensaje de confirmación
        Console.WriteLine("Recuerda que entrenar consume energía, ¡así que descansa cuando lo necesites!");
        Console.WriteLine("Presiona cualquier tecla para continuar...");
        Console.ReadKey(); // Espera a que el jugador presione una tecla
        Console.Clear(); // Limpiar la consola después de entrenar
    }

    static void MejorarVelocidad() // Entrena la velocidad del jugador
    {
        int maxHoras = Math.Min(3, energia / 6); // Cada hora de entrenamiento consume 5 de energía
        Console.Write($"¿Cuántas horas vas a entrenar velocidad? (máximo {maxHoras}): ");
        int horas = LeerHoras(maxHoras);
        if (horas == -1) return;

        for (int i = 0; i < horas; i++)
        {
            velocidad += 3; // Incrementar velocidad por cada hora de entrenamiento
            energia -= 6; // Reducir energía por cada hora de entrenamiento
        }

        experiencia += 19; // Incrementar experiencia por entrenar velocidad
        VerificarNivel(); // Verifica si el jugador ha subido de nivel
        VerificarEnergia(); // Verifica si la energía es suficiente para continuar

        Console.WriteLine($"Has entrenado velocidad durante {horas} horas. Velocidad actual: {velocidad}, Energía restante: {energia}");
        if (velocidad > 150) velocidad = 150; // Asegurarse de que la velocidad no exceda 150
        Console.WriteLine($"Velocidad máxima alcanzada: {velocidad}"); // Mensaje de confirmación
        Console.WriteLine("Recuerda que entrenar consume energía, ¡así que descansa cuando lo necesites!");
        Console.WriteLine("Presiona cualquier tecla para continuar...");
        Console.ReadKey(); // Espera a que el jugador presione una tecla
        Console.Clear(); // Limpiar la consola después de entrenar
    }

    static void MejorarInteligencia() // Entrena la inteligencia del jugador
    {
        int maxHoras = Math.Min(6, energia / 6); // Cada hora de entrenamiento consume 5 de energía
        Console.Write($"¿Cuántas horas vas a entrenar inteligencia? (máximo {maxHoras}): ");
        int horas = LeerHoras(maxHoras);
        if (horas == -1) return;

        for (int i = 0; i < horas; i++)
        {
            inteligencia += 2; // Incrementar inteligencia por cada hora de entrenamiento
            energia -= 6; // Reducir energía por cada hora de entrenamiento
        }

        experiencia += 20; // Incrementar experiencia por entrenar inteligencia
        VerificarNivel(); // Verifica si el jugador ha subido de nivel
        VerificarEnergia(); // Verifica si la energía es suficiente para continuar

        Console.WriteLine($"Has entrenado inteligencia durante {horas} horas. Inteligencia actual: {inteligencia}, Energía restante: {energia}");
        if (inteligencia > 150) inteligencia = 150; // Asegurarse de que la inteligencia no exceda 150
        Console.WriteLine($"Inteligencia máxima alcanzada: {inteligencia}"); // Mensaje de confirmación
        Console.WriteLine("Recuerda que entrenar consume energía, ¡así que descansa cuando lo necesites!");
        Console.WriteLine("Presiona cualquier tecla para continuar...");
        Console.ReadKey(); // Espera a que el jugador presione una tecla
        Console.Clear(); // Limpiar la consola después de entrenar
    }

    //verificar la energía del jugador y recargarla si es necesario
    static void VerificarEnergia() // Verifica si la energía del jugador es suficiente para entrenar o pelear
    {
        if (energia <= 0)
        {
            Console.WriteLine("Tu energía se ha agotado. Debes descansar para recargarla.");
            energia = 0; // Asegurarse de que la energía no sea negativa
            //mandar al jugador a descansar
            RecargarEnergia(); // Llamar al método para recargar energía
        }
        else
        {
            Console.WriteLine($"Energía actual: {energia}");
        }
        if (energia < 10) // Si la energía es menor a 10, notificar al jugador
        {
            Console.WriteLine("Te estas quedando sin energía, para continuar entrenando o peleando. Descansa primero.");
            Console.WriteLine("Presiona cualquier tecla para continuar...");
            Console.ReadKey(); // Espera a que el jugador presione una tecla
            Console.Clear(); // Limpiar la consola después de verificar la energía
        }

    }

    
    static void RecargarEnergia() // Permite al jugador descansar y recargar energía
    {
        Console.Write("¿Cuántas horas deseas dormir? (máximo 8): ");
        int horas;
        if (!int.TryParse(Console.ReadLine(), out horas) || horas < 1)
        {
            Console.WriteLine("Entrada inválida.");
            return;
        }

        if (horas > 8) horas = 8;
        energia += (int)(horas * 12.5);
        if (energia > 100) energia = 100;
        experiencia += horas * 10; // Gana experiencia por cada hora de descanso
        Console.WriteLine($"Has descansado durante {horas} horas.");

        Console.WriteLine($"Has recargado energía. Energía actual: {energia}");

        VerificarNivel(); // Verifica si el jugador ha subido de nivel
        Console.WriteLine("Recuerda que descansar es importante para mantener tus atributos en óptimas condiciones.");
        Console.WriteLine("Presiona cualquier tecla para continuar...");
        Console.ReadKey(); // Espera a que el jugador presione una tecla
        Console.Clear(); // Limpiar la consola después de descansar
    }

    static void VerificarNivel() // Verifica si el jugador ha ganado suficiente experiencia para subir de nivel
    {
        int expNecesaria = 100 + (nivel * 50); // Experiencia necesaria para el siguiente nivel
        while (experiencia >= expNecesaria) // Bucle para subir de nivel
        {
            experiencia -= expNecesaria; // Restar la experiencia necesaria
            nivel++; // Incrementar el nivel
            Console.WriteLine($"¡Subiste al nivel {nivel}!"); // Notificar al jugador
            expNecesaria = 100 + (nivel * 50); // Actualizar la experiencia necesaria para el siguiente nivel

            // Mejoras al subir de nivel
            fuerza += 5;
            resistencia += 5;
            velocidad += 4;
            inteligencia += 6;
            energia = 100; // Restaurar energía al máximo
            Console.WriteLine("Tus atributos han mejorado y tu energía se ha restaurado.");
            Console.WriteLine($"Nuevo estado - Fuerza: {fuerza}, Resistencia: {resistencia}, Velocidad: {velocidad}, Inteligencia: {inteligencia}, Energía: {energia}");

            // Asegurarse de que los atributos no excedan 150
            if (fuerza > 150) fuerza = 150;
            if (resistencia > 150) resistencia = 150;
            if (velocidad > 150) velocidad = 150;
            if (inteligencia > 150) inteligencia = 150;
            if (energia > 100) energia = 100;

            //revisar si el jugador ha alcanzado el nivel máximo

             if (nivel < 20)
                return; // Continuar el juego
            else if (nivel >= 20)
                Console.WriteLine("¡Has alcanzado el nivel máximo! ¡Felicidades, eres un guerrero legendario!");
            salir = true; // Terminar el juego
            break; // Salir del bucle
           
        }
    }

    static void ModoBatalla() // Modo de batalla contra un enemigo
    {
        int enemigoFuerza = random.Next(20, 101); // Atributos aleatorios del enemigo
        int enemigoVelocidad = random.Next(20, 101);
        int enemigoInteligencia = random.Next(20, 101);
        int enemigoResistencia = random.Next(20, 101);
        int enemigoVida = 100;
        int jugadorVida = 100;

        Console.WriteLine("\n¡Te enfrentas a un enemigo!");
        Console.WriteLine($"Enemigo - Fuerza: {enemigoFuerza}, Velocidad: {enemigoVelocidad}, Inteligencia: {enemigoInteligencia}, Resistencia: {enemigoResistencia}");
        Console.WriteLine($"Tu - Fuerza: {fuerza}, Velocidad: {velocidad}, Inteligencia: {inteligencia}, Resistencia: {resistencia}");

        while (jugadorVida > 0 && enemigoVida > 0) // Bucle de batalla
        {
            double dañoJugador = Math.Max(0, (fuerza * 0.4 + velocidad * 0.3 + inteligencia * 0.3 + resistencia * 0.4) - (enemigoInteligencia * 0.2)); // Cálculo de daño
            double dañoEnemigo = Math.Max(0, (enemigoFuerza * 0.4 + enemigoVelocidad * 0.3 + enemigoInteligencia * 0.3 + enemigoResistencia * 0.4) - (inteligencia * 0.2)); // Cálculo de daño

            enemigoVida -= (int)dañoJugador; // Aplicar daño
            jugadorVida -= (int)dañoEnemigo; // Aplicar daño

            Console.WriteLine($"Tu vida: {jugadorVida} | Vida del enemigo: {enemigoVida}"); // Mostrar vidas actuales
        }

        if (jugadorVida > 0)
        {
            Console.WriteLine("¡Has ganado la batalla!");
            experiencia += 50;
            VerificarNivel();
        }
        else
        {
            Console.WriteLine("Has sido derrotado. ¡Debes entrenar más!");
            energia -= 30;
            if (energia < 0) energia = 0;
        }
    }

    static int LeerHoras(int max) // Lee y valida la cantidad de horas ingresadas por el usuario
    {
        int horas; // Variable para almacenar las horas
        if (!int.TryParse(Console.ReadLine(), out horas) || horas < 1 || horas > max) 
        {
            Console.WriteLine("Cantidad inválida de horas.");
            return -1;
        }
        return horas;
    }
}

