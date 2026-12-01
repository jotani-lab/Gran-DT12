## TO DO:

30/11
### Lo que hice (sebas)
Se realizaron las correcciones pendientes:

Respuestas claras al borrar equipos, jugadores y plantillas.
POST y PUT de puntuaciones devuelven el nombre del jugador.
PUT /api/Puntuacion/{id} admite actualizaciones parciales.
Login admite email o nombre y apellido junto con contraseña.
Respuestas mejoradas para suplentes y posiciones.
Cifrado SHA-256 validado con las pruebas existentes.
Las fechas continúan usando DateOnly con formato AAAA-MM-DD

--------------------------------------------------

(juan)
puestos mas claros los nombres de cada endpoint y otros cambios. ver en los commit de jotani-lab



### Endpoints de:
**Crear jugador** / resumir la informacion que devuelve y poner solo relevante
Crear plantilla / esta se puede dejar como esta porque te explica almenos y si se entiende
GET posicion por id / esta tambien. no hay problema si te muestra el id que acabas de poner
**Devuelven informacion irrelevante o no entendible facilmente**


### Endpoints de:
GET puntuacion de jugador cuando no tiene
**Devuelve [] y tendria que ser algo como "jugador no existente" o "sin puntuaciones"**


### Endpoint de:
Post puntuacion con nombre "Poner puntaje"
**esta hecha medio rara, ver si hay que borrar porque "Registrar puntuacion" ya cumple su mismo proposito y funciona mejor**


ver si todos los errores de controller se siguen poniendo en la misma bolsa, con los mismos codigos de error aunque sean diferentes tipos de. 
(TRY CATCH)