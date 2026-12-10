# Entorno VR — Casa 4x4 Interactiva en Primera Persona

| Campo | Detalle |
| :--- | :--- |
| **Materia** | Computación Gráfica / Virtual and Augmented Reality |
| **Nombre** | Manuel Alejandro Aragón Martínez |
| **Grupo** | 7CV1 |

Práctica de **Realidad Virtual / Entorno 3D Interactivo en Primera Persona** desarrollada en **Unity 6 (URP)** y **3ds Max 2027**. El usuario puede recorrer una casa 4×4 texturizada en piedra, caminar y correr con sonido de pasos, encender o apagar luces mediante interruptores interactivos con audio y verse reflejado en tiempo real en un espejo funcional.

---

## Herramientas Utilizadas

- **Modelado y Texturizado 3D:** Autodesk 3ds Max 2027 (`Casa_4x4.fbx`, mapeo UV tipo *Box*)
- **Motor:** Unity `6000.6.8f1` (Universal Render Pipeline - URP)
- **Entrada:** Unity New Input System (`WASD` / Flechas, `Left Shift`, `Mouse`, `E`)
- **Lenguaje:** C#

---

## Elementos Implementados

- **Casa 4×4 Texturizada (`Assets/Models/Casa_4x4.fbx`):** Modelo simple de 4×4 metros con textura de piedra (`textura_casa_piedra.jpg`), marcos en tono madera, puertas abiertas y `BoxCollider` sólidos en muros, piso, techo y marcos.
- **Jugador en Primera Persona (`Player`):** `CharacterController` + `Main Camera` + `AudioSource` para caminar, correr y mirar alrededor.
- **Interruptores y Luces (`Interruptor_Principal`, `Interruptor_Trasero`):** Zonas `BoxCollider (Is Trigger)` que muestran un aviso en pantalla (`Canvas_Interaccion`) y permiten prender/apagar las luces interiores con la tecla **`E`** reproduciendo un sonido de apagador.
- **Espejo Funcional (`Espejo_Funcional`):** Cámara secundaria (`MirrorCamera`) que proyecta el reflejo en tiempo real sobre un `RenderTexture` (`MirrorRenderTexture`) invertido horizontalmente, incluyendo un cuerpo visual del jugador en la capa `PlayerBody`.

---

## Resumen de Scripts (`Assets/Scripts/`)

| Script | Función Principal |
| :--- | :--- |
| `Script_Moves.cs` | Controla el movimiento en primera persona (`WASD` para caminar, `Shift` para correr), rotación de cámara con el mouse, gravedad y reproducción dinámica del audio de pasos (`WalkStepsSound.mp3`) ajustando el `pitch` al correr. |
| `lightSwitch.cs` | Detecta la entrada/salida del jugador en el `BoxCollider (Is Trigger)`, activa el `Canvas` de aviso, alterna el estado de las luces asignadas al presionar **`E`** y reproduce el sonido del interruptor (`LightSwitchSound.mp3`). |
| `MirrorController.cs` | Calcula en `LateUpdate()` la dirección reflejada respecto a la normal del espejo y orienta la `MirrorCamera` para generar un reflejo en tiempo real sin obstrucciones. |
| `Editor/BuildCasaScene.cs` | Script de editor que ensambla automáticamente la escena `CasaPractica.unity`, aplica materiales URP, añade `BoxCollider`, configura el espejo, luces, interruptores y jugador. |

---

## Capturas de Pantalla

| Vista | Descripción |
| :--- | :--- |
| ![Casa 4x4 texturizada en Unity](casa_texturizada_unity.png) | **Casa 4×4 Texturizada en Unity:** Modelo importado desde 3ds Max con textura de piedra, marcos de madera, puertas abiertas y `BoxCollider` sólidos. |
| ![Espejo funcional en tiempo real](espejo_funcional.png) | **Espejo Funcional:** Reflejo en tiempo real mediante `MirrorCamera` + `RenderTexture` mostrando el interior de la casa y al jugador. |
| ![Fuentes de luz interiores](fuentes_luz_unity.png) | **Fuentes de Luz:** Iluminación interior (`Point Light` principal y trasera) controlada por los interruptores de la escena. |
| ![Interruptores de luz interactivos](interruptores_luz.png) | **Interruptores Interactivos:** Apagadores con `BoxCollider (Is Trigger)`, aviso en pantalla y sonido al presionar la tecla `E`. |

---

## Controles

- **`W A S D` / Flechas:** Caminar
- **`Shift` izquierdo:** Correr
- **`Mouse`:** Mirar alrededor (`Esc` para liberar cursor / clic para bloquear)
- **`E`:** Encender o apagar luces (cerca de un interruptor)
