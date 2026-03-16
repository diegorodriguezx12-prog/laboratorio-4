using System;

Console.WriteLine("=== Bienvenido ===");

string pinCorrecto = "1919";
int saldo = 3000;
int depositos = 0;
int retiros = 0;
int transferencias = 0;

for (int intento = 0; intento < 3; intento++)
{
    Console.Write("Ingrese su PIN: ");
    string pinIngresado = Console.ReadLine();

    if (pinIngresado == pinCorrecto)
    {
        Console.WriteLine("PIN correcto. Acceso concedido.");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Seleccione una opción:");
            Console.WriteLine("1. Consultar saldo");
            Console.WriteLine("2. Depositar dinero");
            Console.WriteLine("3. Retirar dinero");
            Console.WriteLine("4. Transferir dinero");
            Console.WriteLine("5. Ver resumen");
            Console.WriteLine("6. Salir");
            Console.Write("Opción: ");

            string opcion = Console.ReadLine();

            if (opcion == "1")
            {
                Console.WriteLine("Su saldo es: $" + saldo);
            }
            else if (opcion == "2")
            {
                Console.Write("Ingrese el monto a depositar: ");
                int montoDep = int.Parse(Console.ReadLine());

                if (montoDep > 0)
                {
                    saldo = saldo + montoDep;
                    depositos = depositos + 1;
                    Console.WriteLine("Depósito realizado. Nuevo saldo: $" + saldo);
                }
            }
            else if (opcion == "3")
            {
                Console.Write("Ingrese el monto a retirar: ");
                int montoRet = int.Parse(Console.ReadLine());

                if (montoRet > 0)
                {
                    if (montoRet <= saldo)
                    {
                        saldo = saldo - montoRet;
                        retiros = retiros + 1;
                        Console.WriteLine("Retiro realizado. Nuevo saldo: $" + saldo);
                    }
                    else
                    {
                        Console.WriteLine("Saldo insuficiente.");
                    }
                }
            }
            else if (opcion == "4")
            {
                Console.Write("Ingrese el monto a transferir: ");
                int montoTrans = int.Parse(Console.ReadLine());

                if (montoTrans > 0)
                {
                    if (montoTrans <= saldo)
                    {
                        saldo = saldo - montoTrans;
                        transferencias = transferencias + 1;
                        Console.WriteLine("Transferencia realizada. Nuevo saldo: $" + saldo);
                    }
                    else
                    {
                        Console.WriteLine("Saldo insuficiente.");
                    }
                }
            }
            else if (opcion == "5")
            {
                Console.WriteLine("Resumen de transacciones:");
                Console.WriteLine("Depósitos realizados: " + depositos);
                Console.WriteLine("Retiros realizados: " + retiros);
                Console.WriteLine("Transferencias realizadas: " + transferencias);
                Console.WriteLine("Saldo actual: $" + saldo);
            }
            else if (opcion == "6")
            {
                Console.WriteLine("Gracias por usar el cajero automático.");
                break;
            }
            else
            {
                Console.WriteLine("Opción no válida.");
            }
        }
        break;
    }
    else
    {
        Console.WriteLine("PIN incorrecto.");
        if (intento == 2)
        {
            Console.WriteLine("Cuenta bloqueada. Demasiados intentos incorrectos");
        }
    }
}