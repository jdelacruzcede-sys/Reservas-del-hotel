Caso  Reservas de Hotel

Nombre: Jhorbell cedeño

Matrícula: 2025-2792

Profesor: Gamalier

Descripción:

Es una aplicación de Windows Forms hecha en C# para el hotel "Brisas del Este", que tiene habitaciones del 101 al 120. Calcula el costo de cada reserva según el tipo de habitación y las noches. Todo está en un solo formulario (frmReservas) y usa ErrorProvider para validar y MessageBox para los mensajes.

Las tarifas por noche son: Sencilla 2,000, Doble 3,200 y Suite 5,500. El importe es la tarifa por las noches, con 10% de descuento desde 5 noches. El ITBIS es el 18% del importe y el total es importe más ITBIS.

Datos de entrada:

Huésped (txtHuesped): nombre, solo letras
Teléfono (txtTelefono): 10 dígitos, se permiten guiones
Habitación (txtHabitacion): número entre 101 y 120
Tipo (cboTipo): Sencilla, Doble o Suite
Noches (txtNoches): entero entre 1 y 30

Proceso:

Primero armé el formulario con los controles y el ErrorProvider. Después declaré un contador de reservas y un acumulador de ingresos.

Hice un método Validar() que revisa cada campo y muestra el error con el ErrorProvider si algo está mal. Si hay campos inválidos sale un MessageBox de Error.

Al darle a Registrar, si las noches son más de 15 sale un Warning pidiendo confirmación de gerencia. Luego busco la tarifa, calculo el importe, el descuento, el ITBIS y el total, y los muestro. Después actualizo el contador y el acumulador, desactivo el botón Registrar y sale un MessageBox de Information con la habitación y el total.

El botón Nueva reserva limpia los campos y activa otra vez Registrar, sin borrar el contador ni el acumulador. El botón Salir muestra un MessageBox Question (Sí/No) para confirmar y salir.

Salida:

Importe: RD$ 14,400.00 ITBIS: RD$ 2,592.00 Total: RD$ 16,992.00 Reservas: 2 Ingresos: RD$ 21,712.00

Caso de prueba:

Registré la 101 Sencilla por 2 noches (total 4,720.00) y la 105 Doble por 5 noches (total 16,992.00). El resultado acumulado fue 2 reservas e ingresos de RD$ 21,712.00.

Capturas:

Primera reserva
<img width="1920" height="1080" alt="Screenshot (338)" src="https://github.com/user-attachments/assets/8bdff1f1-93ff-46ab-9f19-51f5355f3c4f" />


Segunda reserva
<img width="1920" height="1080" alt="Screenshot (339)" src="https://github.com/user-attachments/assets/36ad4a3c-b261-4c05-a816-2d6f5889998d" />

Total de las 2 reserva
<img width="1920" height="1080" alt="Screenshot (340)" src="https://github.com/user-attachments/assets/8cb23b90-4339-409d-a09d-3a4c435e98bb" />


Errores de validación
<img width="1920" height="1080" alt="Screenshot (341)" src="https://github.com/user-attachments/assets/6b79835d-ee6e-4e09-b3d5-d33e3b88224a" />


Conclusión:

Con este proyecto practiqué las validaciones con ErrorProvider y los diferentes tipos de MessageBox. También entendí mejor cómo funcionan un contador y un acumulador que se mantienen aunque limpie los campos. Lo que más me costó fue acomodar las validaciones para que salgan todos los errores a la vez, pero al final el caso de prueba me dio el resultado que pedía el examen.
