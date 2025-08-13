# 🛡️ Hoja de Observación - Prueba cruzada de guerreros

**Nombre del equipo que prueba:** Fátima Lugo___________________
**Nombre del equipo dueño del código:** __Fatima Lugo___________
**Fecha:** ____9/08/25__________

---

## 1. Datos generales del guerrero evaluado

| Atributo             | Valor |
|----------------------|-------|
| Nombre del guerrero  |  N/A  |
| Vida base            |  100  |
| fuerza base          |  30   |
| inteligencia base    |  50   |
| Velocidad base       |  26   |
| resistecia base      |  20   |

---

## 2. Pruebas de combate con enemigos personalizados

Prueba el guerrero con enemigos que tengan distintos niveles de fuerza, vida y velocidad.

| Enemigo # | Vida | Fuerza | Velocidad | Inteligencia | Resistencia |¿Ganó el guerrero? | Observaciones |
|-----------|------|--------|-----------|--------------|-------------|-------------------|---------------|
| 1         |  62  |   70   |    46     |     74       |     78      |       si          |               |
| 2         |  31  |   30   |    26     |     50       |     20      |       no          |               |
| 3         |  23  |   55   |    61     |     70       |     74      |       no          | creo que aplicaria mas un empate, ya que ambos terminaron con vida negativa, aunque la del guerrero estuvo por encima de la del enemigo.                |
| 4         |  15  |   55   |    61     |     70       |     74      |       no          |               |
| 5         |  31  |   90   |    92     |     90       |     111     |       si          |               |

---

## 3. Evaluación del sistema de entrenamiento

### A. Entrenar fuerza

- ¿Aumenta la fuerza después de entrenar? ✅ / ❌                      sí    
- ¿Consume energía de forma proporcional a las horas? ✅ / ❌          sí
- ¿El entrenamiento respeta el límite de 6 horas? ✅ / ❌              sí
- Observaciones:  
  _Escribe aquí..._

### B. Entrenar resistencia

- ¿Aumenta la resistencia? ✅ / ❌                                     sí
- ¿Afecta otras estadísticas? (por ejemplo, menos energía) ✅ / ❌     sí
- ¿Tiene sentido el impacto por hora entrenada? ✅ / ❌                sí
- Observaciones:  
  _Escribe aquí..._

### C. Dormir / Descansar

- ¿Recupera energía al descansar? ✅ / ❌                                    sí
- ¿Se evita sobrecargar la energía (por ejemplo, pasar de 100)? ✅ / ❌      sí
- Observaciones:  
  _Escribe aquí..._

---

## 4. Progresión y balance

- ¿El personaje sube de nivel correctamente con la experiencia acumulada? ✅ / ❌          sí
- ¿Se siente balanceado el avance del personaje? ✅ / ❌                                   más o menos
- ¿Hay consecuencias claras si no tiene energía (por ejemplo, no puede entrenar)? ✅ / ❌  sí  
- Observaciones:  
  _Escribe aquí..._  solo la velocidad se siente que se queda algo atrás en comparación con el avance de las demás estadíticas 

---

## 5. Revisión de requisitos técnicos del código

| Requisito                                                        | Cumple ✅ / ❌ | Comentarios |
|------------------------------------------------------------------|-----------------|-------------|
| Menú interactivo con `switch` que se repite                      |      sí         |             |
| Al menos una función por actividad (Ej: `EntrenarFuerza()`)      |      sí         |             |
| Uso de operadores aritméticos, lógicos y de comparación          |      sí         |             |
| Condiciones para subir de nivel, agotarse o perder una batalla   |      sí         |             |
| Validaciones de energía y límites                                |      sí         |             |
| Decisión del usuario sobre cuántas horas invertir por acción     |      sí         |             |
| Uso de estructuras de control (`if`, `for`, `do-while`, etc.)    |      sí         |             |

---

## 6. Retroalimentación general

_Escribe aquí recomendaciones, mejoras o errores encontrados en la lógica del juego o en la estructura del código._  

-  podría agregarse otro elemento como la defensa, para que combinado con la inteligencia, pueda ser una combinación para que el daño sea menor y "aguante" más tanto el jugador, como el enemigo 
-  otro seria que tanto el enemigo como el jugador suban sus estadísticas a 150 (esto solo lo puede hacer el jugador)
-
