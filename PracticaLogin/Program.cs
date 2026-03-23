//using System;

//class practica
//{
//    public static void Main(string[] args)
//    {
//        while (true) 
//        {
//            Console.WriteLine("--- SISTEMA DE GESTION ACADEMICA ---");
//            Console.WriteLine("Elija una opcion:");
//            Console.WriteLine("1 -Admin");
//            Console.WriteLine("2 -Maestro");
//            Console.WriteLine("3 -Alumno");
//            Console.WriteLine("0 -Salir");

//            int rol = int.Parse(Console.ReadLine());

//            if (rol == 0) break;

//            if (rol == 1)
//            {
//                string adminUser = "admin";
//                int adminPass = 1234;
//                int intentos = 0;


//                while (intentos < 3)
//                {
//                    Console.WriteLine("Usuario:");
//                    string userIngresado = Console.ReadLine();
//                    Console.WriteLine("Password:");
//                    int passIngresado = int.Parse(Console.ReadLine());

//                    if (userIngresado == adminUser && passIngresado == adminPass)
//                    {
//                        Console.WriteLine("*** Acceso Concedido: Menu admin ***");
//                        Console.WriteLine("1. Crear usuario");
//                        Console.WriteLine("2. Eliminar usuario");
//                        int op = int.Parse(Console.ReadLine());

//                        switch (op)
//                        {
//                            case 1: Console.WriteLine("Usuario creado"); break;
//                            case 2: Console.WriteLine("Usuario eliminado"); break;
//                            default: Console.WriteLine("Opción invalida"); break;
//                        }

//                        intentos = 100; 
//                    }
//                    else
//                    {
//                        intentos++;
//                        Console.WriteLine("Datos incorrectos. Intentos: " + intentos + "/3");

//                        if (intentos == 3)
//                        {
//                            Console.WriteLine("Acceso bloqueado por seguridad.");
//                        }
//                    }
//                }
//            }
//            else if (rol == 2)
//            {
//                Console.WriteLine("\n*** Menu Maestro ***");
//                Console.WriteLine("1. Ver notas\n2. Editar notas");
//                int op = int.Parse(Console.ReadLine());
//                if (op == 1) Console.WriteLine("vista");
//                else if (op == 2) Console.WriteLine("editar");
//            }
//            else if (rol == 3)
//            {
//                Console.WriteLine("\n*** Menu Alumno ***");
//                Console.WriteLine("1. Ver notas");
//                int op = int.Parse(Console.ReadLine());
//                if (op == 1) Console.WriteLine("vista");
//            }
//            else
//            {
//                Console.WriteLine("Rol no válido.");
//            }
//        }
//    }
//}





//using System;

//class practica
//{
//    public static void Main(string[] args)
//    {
//        // Definimos el tamaño máximo de nuestra "base de datos" temporal (10 usuarios)
//        string[] listaUsuarios = new string[10];
//        int[] listaPasswords = new int[10];
//        int usuariosRegistrados = 0;

//        // Agregamos un admin por defecto para poder entrar al menú
//        listaUsuarios[0] = "admin";
//        listaPasswords[0] = 1234;
//        usuariosRegistrados = 1;

//        while (1 == 1)
//        {
//            Console.WriteLine("\n--- SISTEMA DE GESTIÓN TEMPORAL ---");
//            Console.WriteLine("1. Login Admin (Crear Usuarios)");
//            Console.WriteLine("2. Login Usuario Registrado (Ver Credenciales)");
//            Console.WriteLine("0. Salir");

//            int rol = int.Parse(Console.ReadLine());
//            if (rol == 0) break;

//            if (rol == 1) // Sección para CREAR
//            {
//                Console.WriteLine("Usuario Admin:");
//                string adm = Console.ReadLine();
//                Console.WriteLine("Password Admin:");
//                int pss = int.Parse(Console.ReadLine());

//                if (adm == listaUsuarios[0] && pss == listaPasswords[0])
//                {
//                    Console.WriteLine("1. Registrar nuevo usuario");
//                    int op = int.Parse(Console.ReadLine());

//                    if (op == 1 && usuariosRegistrados < 10)
//                    {
//                        Console.WriteLine("Nombre del nuevo usuario:");
//                        listaUsuarios[usuariosRegistrados] = Console.ReadLine();

//                        Console.WriteLine("Password del nuevo usuario (números):");
//                        listaPasswords[usuariosRegistrados] = int.Parse(Console.ReadLine());

//                        usuariosRegistrados++; // Movemos el puntero al siguiente casillero
//                        Console.WriteLine("¡Usuario guardado con éxito!");
//                    }
//                    else { Console.WriteLine("Memoria llena o opción inválida."); }
//                }
//            }
//            else if (rol == 2) // Sección para ACCEDER
//            {
//                Console.WriteLine("Ingrese su nombre de usuario:");
//                string buscaUser = Console.ReadLine();
//                Console.WriteLine("Ingrese su password:");
//                int buscaPass = int.Parse(Console.ReadLine());

//                int encontrado = 0; // Usamos un entero en lugar de bool
//                int i = 0;

//                // Recorremos el arreglo buscando coincidencias
//                while (i < usuariosRegistrados)
//                {
//                    if (listaUsuarios[i] == buscaUser && listaPasswords[i] == buscaPass)
//                    {
//                        encontrado = 1;
//                        i = 100; // Salida rápida del ciclo
//                    }
//                    else { i++; }
//                }

//                if (encontrado == 1)
//                {
//                    Console.WriteLine("¡Acceso concedido! Bienvenido al sistema.");
//                }
//                else
//                {
//                    Console.WriteLine("Credenciales no encontradas.");
//                }
//            }
//        }
//    }
//}







//using System;

//class practica
//{
//    public static void Main(string[] args)
//    {
//        // "Base de datos" para 10 usuarios máximo
//        string[] nombres = new string[10];
//        int[] passwords = new int[10];
//        int[] roles = new int[10]; // 1: Admin, 2: Maestro, 3: Alumno
//        int registrados = 0;

//        // Usuario inicial para poder usar el programa
//        nombres[0] = "admin";
//        passwords[0] = 1234;
//        roles[0] = 1;
//        registrados = 1;

//        while (true)
//        {
//            Console.WriteLine("===============================");
//            Console.WriteLine("   SISTEMA ESCOLAR INTEGRADO   ");
//            Console.WriteLine("===============================");
//            Console.WriteLine("Ingrese su rol para Login:");
//            Console.WriteLine("1. Administrador");
//            Console.WriteLine("2. Maestro");
//            Console.WriteLine("3. Alumno");
//            Console.WriteLine("0. Salir del programa");

//            int seleccion = int.Parse(Console.ReadLine());
//            if (seleccion == 0) break;

//            // --- PROCESO DE LOGIN GENERAL ---
//            Console.WriteLine("Usuario:");
//            string userIngresado = Console.ReadLine();
//            Console.WriteLine("Password:");
//            int passIngresado = int.Parse(Console.ReadLine());

//            int indexEncontrado = -1; // -1 significa "no encontrado"
//            int i = 0;

//            // Buscamos al usuario en la lista
//            while (i < registrados)
//            {
//                if (nombres[i] == userIngresado && passwords[i] == passIngresado && roles[i] == seleccion)
//                {
//                    indexEncontrado = i;
//                    i = 100; // Salimos del buscador
//                }
//                else { i++; }
//            }

//            // --- LÓGICA SEGÚN EL ROL SI EL LOGIN FUE EXITOSO ---
//            if (indexEncontrado != -1)
//            {
//                Console.WriteLine("\n¡Acceso concedido como " + nombres[indexEncontrado] + "!");

//                if (seleccion == 1) // MENU ADMIN
//                {
//                    Console.WriteLine("1. Registrar nuevo Maestro\n2. Registrar nuevo Alumno");
//                    int op = int.Parse(Console.ReadLine());

//                    if (registrados < 10)
//                    {
//                        Console.WriteLine("Nombre del nuevo usuario:");
//                        nombres[registrados] = Console.ReadLine();
//                        Console.WriteLine("Password (números):");
//                        passwords[registrados] = int.Parse(Console.ReadLine());

//                        if (op == 1) roles[registrados] = 2; // Es maestro
//                        else roles[registrados] = 3;        // Es alumno

//                        registrados++;
//                        Console.WriteLine(">> Usuario creado con éxito.");
//                    }
//                }
//                else if (seleccion == 2) // MENU MAESTRO
//                {
//                    Console.WriteLine("1. Ver lista de alumnos\n2. Calificar");
//                    int op = int.Parse(Console.ReadLine());
//                    Console.WriteLine(op == 1 ? "Mostrando alumnos..." : "Abriendo registro de notas...");
//                }
//                else if (seleccion == 3) // MENU ALUMNO
//                {
//                    Console.WriteLine("1. Ver mis notas\n2. Ver mi horario");
//                    int op = int.Parse(Console.ReadLine());
//                    Console.WriteLine("Cargando información del alumno...");
//                }
//            }
//            else
//            {
//                Console.WriteLine(">> ERROR: Datos incorrectos o el usuario no pertenece a ese rol.");
//            }
//        }
//    }
//}







//using System;
//using System.Collections.Generic; // Necesario para usar List<>

//class practica
//{
//    public static void Main(string[] args)
//    {
//        // Arreglos de tamaño fijo para datos de usuario
//        string[] nombres = new string[20];
//        int[] passwords = new int[20];
//        int[] roles = new int[20];

//        // Un arreglo que guarda una LISTA de notas por cada usuario
//        List<int>[] notasAlumnos = new List<int>[20];

//        // --- PRE-CARGA DE DATOS ---
//        // Admin
//        nombres[0] = "admin"; passwords[0] = 1234; roles[0] = 1;

//        // 3 Maestros (Roles = 2)
//        nombres[1] = "profe_juan"; passwords[1] = 111; roles[1] = 2;
//        nombres[2] = "profe_ana"; passwords[2] = 222; roles[2] = 2;
//        nombres[3] = "profe_luis"; passwords[3] = 333; roles[3] = 2;

//        // 3 Alumnos (Roles = 3) y les inicializamos su lista de notas
//        nombres[4] = "pepe"; passwords[4] = 444; roles[4] = 3; notasAlumnos[4] = new List<int> { 8, 9 };
//        nombres[5] = "maria"; passwords[5] = 555; roles[5] = 3; notasAlumnos[5] = new List<int> { 7, 8 };
//        nombres[6] = "carla"; passwords[6] = 666; roles[6] = 3; notasAlumnos[6] = new List<int> { 10, 9 };

//        int registrados = 7; // Llevamos 7 espacios ocupados (0 al 6)

//        while (true)
//        {
//            Console.WriteLine("--- SISTEMA ACADÉMICO ---");
//            Console.WriteLine("Elija su Rol: 1.Admin | 2.Maestro | 3.Alumno | 0.Salir");
//            int seleccion = int.Parse(Console.ReadLine());
//            if (seleccion == 0) break;

//            Console.WriteLine("Usuario:");
//            string userIngresado = Console.ReadLine();
//            Console.WriteLine("Password:");
//            int passIngresado = int.Parse(Console.ReadLine());

//            int indexSesion = -1;
//            int i = 0;
//            while (i < registrados)
//            {
//                if (nombres[i] == userIngresado && passwords[i] == passIngresado && roles[i] == seleccion)
//                {
//                    indexSesion = i;
//                    i = 100;
//                }
//                else { i++; }
//            }

//            if (indexSesion != -1)
//            {
//                Console.WriteLine("\n>> Bienvenido, " + nombres[indexSesion]);

//                if (seleccion == 1) // ADMIN
//                {
//                    Console.WriteLine("1. Crear nuevo usuario");
//                    if (int.Parse(Console.ReadLine()) == 1 && registrados < 20)
//                    {
//                        Console.WriteLine("Nombre:"); nombres[registrados] = Console.ReadLine();
//                        Console.WriteLine("Pass:"); passwords[registrados] = int.Parse(Console.ReadLine());
//                        Console.WriteLine("Rol (2-Maestro, 3-Alumno):"); roles[registrados] = int.Parse(Console.ReadLine());
//                        if (roles[registrados] == 3) { notasAlumnos[registrados] = new List<int>(); }
//                        registrados++;
//                    }
//                }
//                else if (seleccion == 2) // MAESTRO (Modificar Notas)
//                {
//                    Console.WriteLine("1. Ver Alumnos y Notas\n2. Agregar Nota a un Alumno");
//                    int opM = int.Parse(Console.ReadLine());

//                    if (opM == 1 || opM == 2)
//                    {
//                        // Listar solo a los que son alumnos (rol 3)
//                        for (int j = 0; j < registrados; j++)
//                        {
//                            if (roles[j] == 3)
//                            {
//                                string misNotas = string.Join(", ", notasAlumnos[j]);
//                                Console.WriteLine("[" + j + "] " + nombres[j] + " - Notas: " + misNotas);
//                            }
//                        }

//                        if (opM == 2)
//                        {
//                            Console.WriteLine("\nIngrese el número [#] del alumno:");
//                            int idAlum = int.Parse(Console.ReadLine());
//                            Console.WriteLine("Nueva nota (0-10):");
//                            int nuevaNota = int.Parse(Console.ReadLine());
//                            notasAlumnos[idAlum].Add(nuevaNota); // Agregamos a la LISTA
//                            Console.WriteLine("Nota guardada.");
//                        }
//                    }
//                }
//                else if (seleccion == 3) // ALUMNO (Ver Notas)
//                {
//                    Console.WriteLine("Tus calificaciones actuales son:");
//                    foreach (int nota in notasAlumnos[indexSesion])
//                    {
//                        Console.Write("[" + nota + "] ");
//                    }
//                    Console.WriteLine();
//                }
//            }
//            else { Console.WriteLine("Acceso denegado."); }
//        }
//    }
//}