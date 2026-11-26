# Leaving the Lockup

**Una celda, una torta misteriosa y cinco planes de fuga. ¿Cuál puede salir bien?**

![Menú principal de Leaving the Lockup con el Stickman en su celda](docs/images/portada.jpg)

**Aventura 2D de decisiones y comedia** · **Proyecto independiente en desarrollo**

[La fuga](#la-fuga-empieza-con-una-torta) · [Capturas](#capturas) · [Estado del desarrollo](#estado-del-desarrollo) · [Probar el juego](#probar-el-juego)

## La fuga empieza con una torta

El Stickman está encerrado en una celda de la comisaría cuando aparece una torta misteriosa. Lo que parece una visita de la suerte pronto se convierte en una colección de ideas dudosas. ¿Forzar la cerradura con una horquilla? ¿Probar un teletransportador experimental? ¿Intentar escurrirse entre los barrotes con jabón?

En **Leaving the Lockup**, tú eliges el plan y ves cómo se desarrolla. Un intento fallido puede ser tan memorable como una fuga exitosa. Si las cosas salen mal, puedes reintentar y descubrir qué ocurre al elegir otra opción.

## Qué encontrarás en la comisaría

- **Decisiones ilustradas.** Elige el objeto o la acción que quieras probar. Las opciones abren cinemáticas, cambian el recorrido o muestran un desenlace.
- **Rutas Día y Noche.** La comisaría cambia con la iluminación y también cambian las oportunidades de escape. Ambas rutas tienen sus propias decisiones, desde el pasillo hasta la entrada.
- **Cinemáticas de comedia física.** El jabón y el escudo antidisturbios convierten ideas aparentemente razonables en situaciones absurdas. En la entrada diurna, la detección del guardia abre una ventana de siete segundos para elegir.
- **Coleccionables escondidos.** Encuentra el gorro de policía y la polera naranja de preso. Equípalos por separado o juntos desde la vitrina de **Coleccionables**. El juego guarda localmente los hallazgos y el equipamiento.

## Capturas

| Una celda, cinco decisiones | La ruta nocturna |
| :---: | :---: |
| ![Las cinco tarjetas de decisión de la celda inicial](docs/images/decisiones.jpg) | ![La entrada de la comisaría de noche con cuatro opciones](docs/images/ruta-nocturna.jpg) |
| **El plan del escudo** | **La vitrina de coleccionables** |
| ![El protagonista sostiene un escudo en el pasillo de la comisaría](docs/images/escudo.jpg) | ![Vitrina de coleccionables con el gorro de policía seleccionado](docs/images/coleccionables.jpg) |

## Propuesta para Kickstarter

El objetivo es llevar el prototipo jugable a una aventura donde cada elección tenga su propio remate visual y las dos rutas merezcan explorarse. Una posible campaña de financiación colectiva se centraría en completar las cinemáticas pendientes, pulir la continuidad entre escenas y dedicar más tiempo a las pruebas de juego y a la preparación de una compilación para Windows.

Esta presentación está preparada con vistas a Kickstarter. La campaña todavía no está publicada.

## Estado del desarrollo

| Ya implementado | Por desarrollar |
| --- | --- |
| Introducción en la celda, tarjetas de decisión, rutas Día y Noche y desenlaces de victoria o derrota. | Completar las cinemáticas de decisiones que ya tienen resultado pero todavía lo presentan mediante texto, como Uber o la máquina de café. |
| Secuencias animadas como jabón, plátano y escudo. Temporizador en la entrada diurna. | Pulir las transiciones y revisar el ritmo de ambas rutas de principio a fin. |
| Gorro de policía y polera naranja equipables, con guardado local. | Ampliar las pruebas del ajuste de los accesorios en las poses secundarias y preparar una compilación actualizada. |

## Probar el juego

1. Descarga o clona el repositorio y ábrelo desde **Unity Hub** con **Unity 6 (6000.6.2f1)**.
2. Abre la escena [`menuPrincipal`](Assets/Scenes/menuPrincipal.unity) y presiona **Play** en el Editor.
3. Usa el ratón para elegir opciones y recoger objetos del escenario.

El proyecto utiliza **C#**, **Unity UI**, **TextMeshPro** y animación 2D. La forma de probar el estado actual de esta copia es desde Unity, ya que aquí no hay un ejecutable de Windows disponible.
