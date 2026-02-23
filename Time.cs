namespace Taller01;

public class Time
{
    // Campos privados que almacenan la hora internamente
    private int _hour;
    private int _minute;
    private int _second;
    private int _millisecond;

    // -----Métodos de validación:

    // Verifica que la hora esté en el rango 0–23
    private static bool ValidHour(int h) => h >= 0 && h <= 23;

    // Verifica que el minuto esté en el rango 0–59
    private static bool ValidMinute(int m) => m >= 0 && m <= 59;

    // Verifica que el segundo esté en el rango 0–59
    private static bool ValidSecond(int s) => s >= 0 && s <= 59;

    // Verifica que el milisegundo esté en el rango 0–999
    private static bool ValidMillisecond(int ms) => ms >= 0 && ms <= 999;

    // -----Propiedades de solo lectura:

    // Devuelve la hora almacenada
    public int Hour => _hour;

    // Devuelve el minuto almacenado
    public int Minute => _minute;

    // Devuelve el segundo almacenado
    public int Second => _second;

    // Devuelve el milisegundo almacenado
    public int Millisecond => _millisecond;

    // -----Constructores:

    // Constructor por defecto (00:00:00.000)
    public Time() : this(0, 0, 0, 0) { }

    // Constructor con solo hora
    public Time(int hour) : this(hour, 0, 0, 0) { }

    // Constructor con hora y minuto
    public Time(int hour, int minute) : this(hour, minute, 0, 0) { }

    // Constructor con hora, minuto y segundo
    public Time(int hour, int minute, int second) : this(hour, minute, second, 0) { }

    // Constructor completo con validación de todos los valores
    public Time(int hour, int minute, int second, int millisecond)
    {
        if (!ValidHour(hour))
            throw new ArgumentException($"The hour: {hour}, is not valid.");
        if (!ValidMinute(minute))
            throw new ArgumentException($"The minute: {minute}, is not valid.");
        if (!ValidSecond(second))
            throw new ArgumentException($"The second: {second}, is not valid.");
        if (!ValidMillisecond(millisecond))
            throw new ArgumentException($"The millisecond: {millisecond}, is not valid.");

        _hour = hour;
        _minute = minute;
        _second = second;
        _millisecond = millisecond;
    }

    // Devuelve la hora en formato de 12 horas con AM/PM
    public override string ToString()
    {
        int displayHour = _hour % 12;
        if (displayHour == 0) displayHour = 12;

        string tt = _hour < 12 ? "AM" : "PM";

        return $"{displayHour:D2}:{_minute:D2}:{_second:D2}.{_millisecond:D3} {tt}";
    }

    // Convierte la hora completa a milisegundos totales
    public long ToMilliseconds() =>
        ((long)_hour * 3_600_000) +
        ((long)_minute * 60_000) +
        ((long)_second * 1_000) +
        _millisecond;

    // Convierte la hora completa a segundos totales
    public long ToSeconds() =>
        ((long)_hour * 3_600) +
        ((long)_minute * 60) +
        _second;

    // Convierte la hora completa a minutos totales
    public long ToMinutes() =>
        ((long)_hour * 60) + _minute;

    // Suma dos objetos Time y devuelve un nuevo objeto ajustando desbordes
    public Time Add(Time other)
    {
        int ms = _millisecond + other._millisecond;
        int carryS = ms / 1000;  
        ms %= 1000;

        int s = _second + other._second + carryS;
        int carryM = s / 60;     
        s %= 60;

        int min = _minute + other._minute + carryM;
        int carryH = min / 60;   
        min %= 60;

        int h = (_hour + other._hour + carryH) % 24;

        return new Time(h, min, s, ms);
    }

    // Determina si al sumar dos horas se pasa a otro día
    public bool IsOtherDay(Time other)
    {
        int ms = _millisecond + other._millisecond;
        int carryS = ms / 1000;

        int s = _second + other._second + carryS;
        int carryM = s / 60;

        int min = _minute + other._minute + carryM;
        int carryH = min / 60;

        int h = _hour + other._hour + carryH;

        return h > 23;
    }
}