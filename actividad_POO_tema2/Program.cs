using System;

//public class Racional
//{
//    //TALLER POO
//    // Punto 1 Clase racional


//    private int numerador;  // Parte de arriba de la fracción
//    private int denominador; // Parte de abajo de la fracción

//    // Constructor por defecto
//    public Racional()
//    {
//        numerador = 0;
//        denominador = 1;
//    }

//    // Constructor parametrizado
//    public Racional(int num, int den)
//    {
//        if (den == 0) throw new ArgumentException("El denominador no puede ser cero");
//        numerador = num;
//        denominador = den;
//    }

//    // Accesores (getters y setters)
//    public int Numerador
//    {
//        get { return numerador; }
//        set { numerador = value; }
//    }

//    public int Denominador
//    {
//        get { return denominador; }
//        set
//        {
//            if (value == 0) throw new ArgumentException("El denominador no puede ser cero");
//            denominador = value;
//        }
//    }

//    // Método para leer datos desde consola
//    public void Leer()
//    {
//        Console.Write("Ingrese numerador: ");
//        numerador = int.Parse(Console.ReadLine());

//        Console.Write("Ingrese denominador (no cero): ");
//        int den = int.Parse(Console.ReadLine());
//        if (den == 0) throw new ArgumentException("El denominador no puede ser cero");
//        denominador = den;
//    }

//    // Suma
//    public Racional Sumar(Racional otro)
//    {
//        int num = (numerador * otro.denominador) + (otro.numerador * denominador);
//        int den = denominador * otro.denominador;
//        return new Racional(num, den);
//    }

//    // Resta
//    public Racional Restar(Racional otro)
//    {
//        int num = (numerador * otro.denominador) - (otro.numerador * denominador);
//        int den = denominador * otro.denominador;
//        return new Racional(num, den);
//    }

//    // Multiplicación
//    public Racional Multiplicar(Racional otro)
//    {
//        int num = numerador * otro.numerador;
//        int den = denominador * otro.denominador;
//        return new Racional(num, den);
//    }

//    // División
//    public Racional Dividir(Racional otro)
//    {
//        if (otro.numerador == 0) throw new DivideByZeroException("No se puede dividir entre cero");
//        int num = numerador * otro.denominador;
//        int den = denominador * otro.numerador;
//        return new Racional(num, den);
//    }

//    // Para mostrar en formato "a/b"
//    public override string ToString()
//    {
//        return $"{numerador}/{denominador}";
//    }
//}

//// Programa principal
//class Program
//{
//    static void Main()
//    {
//        Racional r1 = new Racional();
//        Console.WriteLine("Ingrese el primer número racional:");
//        r1.Leer();

//        Racional r2 = new Racional();
//        Console.WriteLine("Ingrese el segundo número racional:");
//        r2.Leer();

//        Console.WriteLine($"Suma: {r1.Sumar(r2)}");
//        Console.WriteLine($"Resta: {r1.Restar(r2)}");
//        Console.WriteLine($"Multiplicación: {r1.Multiplicar(r2)}");
//        Console.WriteLine($"División: {r1.Dividir(r2)}");
//    }
//}











// --------------------------------------------------------------


//Punto 2
//El interes se aplica de manera diaria
//public class Cuenta
//{
//    private long numeroCuenta;
//    private long dniCliente;
//    private double saldo;
//    private double interesAnual;

//    public Cuenta()
//    {
//        numeroCuenta = GenerarNumeroCuenta();
//        dniCliente = 0;
//        saldo = 0;
//        interesAnual = 0;
//    }

//    public Cuenta(long dni, double saldoInicial, double interes)
//    {
//        numeroCuenta = GenerarNumeroCuenta();
//        dniCliente = dni;
//        saldo = saldoInicial;
//        interesAnual = interes;
//    }

//    public long NumeroCuenta => numeroCuenta;

//    public long DniCliente
//    {
//        get => dniCliente;
//        set => dniCliente = value;
//    }

//    public double Saldo
//    {
//        get => saldo;
//        set => saldo = value;
//    }

//    public double InteresAnual
//    {
//        get => interesAnual;
//        set => interesAnual = value;
//    }

//    public void ActualizarSaldo()
//    {
//        double interesDiario = interesAnual / 365 / 100;
//        saldo += saldo * interesDiario;
//    }

//    public void Ingresar(double cantidad)
//    {
//        if (cantidad > 0) saldo += cantidad;
//    }

//    public void Retirar(double cantidad)
//    {
//        if (cantidad > 0 && cantidad <= saldo)
//            saldo -= cantidad;
//        else
//            Console.WriteLine("Fondos insuficientes.");
//    }

//    public void MostrarDatos()
//    {
//        Console.WriteLine($"Cuenta N°: {numeroCuenta}");
//        Console.WriteLine($"DNI Cliente: {dniCliente}");
//        Console.WriteLine($"Saldo: {saldo:F2}");
//        Console.WriteLine($"Interés Anual: {interesAnual}%");
//    }

//    private long GenerarNumeroCuenta()
//    {
//        Random rnd = new Random();
//        return (long)rnd.Next(10000000, 99999999);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("=== Crear cuenta bancaria ===");

//        Console.Write("Ingrese DNI del cliente: ");
//        long dni = long.Parse(Console.ReadLine());

//        Console.Write("Ingrese saldo inicial: ");
//        double saldoInicial = double.Parse(Console.ReadLine());

//        Console.Write("Ingrese interés anual (%): ");
//        double interes = double.Parse(Console.ReadLine());

//        // Crear cuenta con los datos ingresados
//        Cuenta cuenta = new Cuenta(dni, saldoInicial, interes);

//        Console.WriteLine("\n--- Datos de la cuenta creada ---");
//        cuenta.MostrarDatos();

//        // Operaciones de ejemplo
//        Console.Write("\nIngrese cantidad a depositar: ");
//        double deposito = double.Parse(Console.ReadLine());
//        cuenta.Ingresar(deposito);

//        Console.Write("Ingrese cantidad a retirar: ");
//        double retiro = double.Parse(Console.ReadLine());
//        cuenta.Retirar(retiro);

//        cuenta.ActualizarSaldo();

//        Console.WriteLine("\n--- Datos después de operaciones ---");
//        cuenta.MostrarDatos();
//    }
//}






//_--------------------------------------------------------------
// Punto 3
// ------------------- CLASE MOTOR -------------------
public class Motor
{
    public void Arrancar()
    {
        Console.WriteLine("El motor ha arrancado.");
    }

    public void Apagar()
    {
        Console.WriteLine("El motor se ha apagado.");
    }
}

// ------------------- CLASE RUEDA -------------------
public class Rueda
{
    public void Inflar()
    {
        Console.WriteLine("La rueda está inflada.");
    }

    public void Desinflar()
    {
        Console.WriteLine("La rueda está desinflada.");
    }
}

// ------------------- CLASE VENTANA -------------------
public class Ventana
{
    public void Abrir()
    {
        Console.WriteLine("La ventana está abierta.");
    }

    public void Cerrar()
    {
        Console.WriteLine("La ventana está cerrada.");
    }
}

// ------------------- CLASE PUERTA -------------------
public class Puerta
{
    private Ventana ventana = new Ventana();

    public void AbrirPuerta()
    {
        Console.WriteLine("La puerta está abierta.");
    }

    public void CerrarPuerta()
    {
        Console.WriteLine("La puerta está cerrada.");
    }

    public void AbrirVentana()
    {
        ventana.Abrir();
    }

    public void CerrarVentana()
    {
        ventana.Cerrar();
    }
}

// ------------------- CLASE COCHE -------------------
public class Coche
{
    private Motor motor = new Motor();
    private Rueda[] ruedas = new Rueda[4];
    private Puerta[] puertas = new Puerta[2];

    public Coche()
    {
        for (int i = 0; i < ruedas.Length; i++)
            ruedas[i] = new Rueda();

        for (int i = 0; i < puertas.Length; i++)
            puertas[i] = new Puerta();
    }

    public void ArrancarMotor()
    {
        motor.Arrancar();
    }

    public void ApagarMotor()
    {
        motor.Apagar();
    }

    public void InflarRuedas()
    {
        foreach (var rueda in ruedas)
            rueda.Inflar();
    }

    public void DesinflarRuedas()
    {
        foreach (var rueda in ruedas)
            rueda.Desinflar();
    }

    public void AbrirPuerta(int indice)
    {
        if (indice >= 0 && indice < puertas.Length)
            puertas[indice].AbrirPuerta();
    }

    public void CerrarPuerta(int indice)
    {
        if (indice >= 0 && indice < puertas.Length)
            puertas[indice].CerrarPuerta();
    }

    public void AbrirVentana(int indicePuerta)
    {
        if (indicePuerta >= 0 && indicePuerta < puertas.Length)
            puertas[indicePuerta].AbrirVentana();
    }

    public void CerrarVentana(int indicePuerta)
    {
        if (indicePuerta >= 0 && indicePuerta < puertas.Length)
            puertas[indicePuerta].CerrarVentana();
    }
}

public class Program
{
    public static void Main()
    {
        Coche miCoche = new Coche();

        Console.WriteLine("\n--- Probando el coche ---\n");

        miCoche.ArrancarMotor();
        miCoche.InflarRuedas();

        miCoche.AbrirPuerta(0);
        miCoche.AbrirVentana(0);

        miCoche.CerrarVentana(0);
        miCoche.CerrarPuerta(0);

        miCoche.ApagarMotor();
        miCoche.DesinflarRuedas();
    }
}