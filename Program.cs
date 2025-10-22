using System;

class Program{
    static void Main(){
        //Inicializar variables ( de ser necesario)
        bool a = true,continuar = true;
        int resultado = 0;
        string opc_continue;
        //Que operacion va a hacer el usuario
        
        while (a){
        Console.Write("Que operacion quiere realizar? :\n");
        
        Console.WriteLine("1. Suma");
        Console.WriteLine("2. Resta");
        Console.WriteLine("3. Multiplicacion");
        Console.WriteLine("4. Division");
        Console.WriteLine("5. Salir");
        
        String entrada_opcion = Console.ReadLine();
        int opcion = int.Parse(entrada_opcion);
        
        int primero = 0, segundo = 0;
        
        if (opcion >= 1 && opcion <= 4)
        {
        //Pedir el primer numero a el usuario
        Console.Write("Ingrese el 1er numero : ");
        String entradaA = Console.ReadLine();//Lee el dato como texto
        primero = int.Parse(entradaA);//Se transforma de texto a numero entero
        
        //Pedir un segundo numero al usuario
        Console.Write("Ingrese el 2do numero : ");
        String entradaB = Console.ReadLine();
        segundo = int.Parse(entradaB);
        }
        
        
            switch(opcion)
            {
                case 1:
                resultado = primero + segundo;
                Console.Clear();
                Console.WriteLine("El resultado es : " + resultado);
                Console.WriteLine("¿Quiere realizar una nueva operación? (s/n)");
                opc_continue = Console.ReadLine().ToLower();
                continuar = (opc_continue == "s");
               
                if (continuar){
                    Console.Clear();
                    a = true;//Repetir el ciclo
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Saliendo del programa..........");
                    a = false;//Terminar el ciclo
                }
                
                break;
                
                case 2:
                resultado = primero - segundo;
                Console.Clear();
                Console.WriteLine("El resultado es : " + resultado);
                Console.WriteLine("¿Quiere realizar una nueva operación? (s/n)");
                opc_continue = Console.ReadLine().ToLower();
                continuar = (opc_continue == "s");
               
                if (continuar){
                    Console.Clear();
                    a = true;//Repetir el ciclo
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Saliendo del programa..........");
                    a = false;//Terminar el ciclo
                }
                break;
                
                case 3:
                resultado = primero * segundo;
                Console.Clear();
                Console.WriteLine("El resultado es : " + resultado);
                Console.WriteLine("¿Quiere realizar una nueva operación? (s/n)");
                opc_continue = Console.ReadLine().ToLower();
                continuar = (opc_continue == "s");
               
                if (continuar){
                    Console.Clear();
                    a = true;//Repetir el ciclo
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Saliendo del programa..........");
                    a = false;//Terminar el ciclo
                }
                break;
                
                case 4:
                double resultadou = (double)primero / segundo;
                Console.Clear();
                Console.WriteLine("El resultado es : " + resultadou);
                Console.WriteLine("¿Quiere realizar una nueva operación? (s/n)");
                opc_continue = Console.ReadLine().ToLower();
                continuar = (opc_continue == "s");
               
                if (continuar){
                    Console.Clear();
                    a = true;//Repetir el ciclo
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Saliendo del programa..........");
                    a = false;//Terminar el ciclo
                }
                break;
                
                case 5:
                Console.WriteLine("Saliendo del programa..........");
                a = false;
                break;
                
                default:
                Console.Clear();
                Console.WriteLine("OPCION NO VALIDA...\n\nPulse cualquier tecla para continuar");
                Console.ReadKey();
                Console.Clear();
                break;
            }
        }
    }
}