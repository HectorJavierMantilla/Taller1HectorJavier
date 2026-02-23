using Taller01;

// Bloque try-catch para manejar posibles errores
try
{
    // Creación de diferentes objetos Time usando distintos constructores
    var t1 = new Time();                  // Hora por defecto (00:00:00.000)
    var t2 = new Time(14);                // Solo hora
    var t3 = new Time(9, 34);             // Hora y minuto
    var t4 = new Time(19, 45, 56);        // Hora, minuto y segundo
    var t5 = new Time(23, 3, 45, 678);    // Hora completa con milisegundos

    // Lista que almacena todos los objetos Time creados
    var times = new List<Time> { t1, t2, t3, t4, t5 };

    // Recorre cada objeto Time de la lista
    foreach (Time time in times)
    {
        // Muestra la hora en formato 12 horas
        Console.WriteLine($"Time: {time}");

        // Muestra la hora convertida a milisegundos totales
        Console.WriteLine($"\tMilliseconds : {time.ToMilliseconds(),15}");

        // Muestra la hora convertida a segundos totales
        Console.WriteLine($"\tSeconds      : {time.ToSeconds(),15}");

        // Muestra la hora convertida a minutos totales
        Console.WriteLine($"\tMinutes      : {time.ToMinutes(),15}");

        // Suma la hora actual con t3 y muestra el resultado
        Console.WriteLine($"\tAdd          : {time.Add(t3),15}");

        // Indica si al sumar la hora actual con t4 se cruza la medianoche
        Console.WriteLine($"\tIs Other day: {time.IsOtherDay(t4)}");

        Console.WriteLine(); // Línea en blanco para separar resultados
    }

    // Intenta crear un objeto con valores inválidos
    var t6 = new Time(45, -7, 90, -87);
}
catch (Exception exception)
{
    // Captura y muestra el mensaje del error generado
    Console.WriteLine(exception.Message);
}