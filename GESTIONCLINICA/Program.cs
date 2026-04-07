using System;
using System.ComponentModel.Design;

namespace Clinica
    {
    class Program
    {
        static void registrar_cita(ref int cita, ref string[] nombre, ref string[] num_expediente, ref string[] especialidad, ref string[]fecha, ref string[] estadodelacita)
        {
            int max_citas=100, i=0, opc=0, tecla_devolver=0;
            bool SiExiste_Expediente;

            Console.Clear();
            cita = cita + 1;
            if (cita <= max_citas)
            {
                Console.WriteLine("Ingrese el nombre del paciente");
                nombre[cita] = Console.ReadLine();

                if (nombre[cita] == "")
                {
                    do
                    {
                        Console.WriteLine("El nombre del paciente no puede estar vacio.");
                        nombre[cita] = Console.ReadLine();
                    } while (nombre[cita] == "");
                }
                do
                {
                    Console.WriteLine("Ingrese el numero de expediente");
                    num_expediente[cita] = Console.ReadLine();

                    if (num_expediente[cita] == "")
                    {
                        do
                        {
                            Console.WriteLine("El numero de expediente no puede estar vacio.");
                            num_expediente[cita] = Console.ReadLine();
                        } while (num_expediente[cita] == "");
                    }
                    SiExiste_Expediente = false;

                    for (i = 0; i < cita; i++)
                    {
                        if (num_expediente[i] == num_expediente[cita])
                        {
                            SiExiste_Expediente = true;
                        }
                    }
                    if (SiExiste_Expediente)
                    {
                        Console.WriteLine("Este numero ya esta registrado, ingrese uno nuevo:");
                    }

                } while (SiExiste_Expediente = false);

                Console.WriteLine("Ingrese la especialidad:");
                especialidad[cita] = Console.ReadLine();

                if (especialidad[cita] == "")
                {
                    do
                    {
                        Console.WriteLine("La especialidad no puede estar vacia.");
                        Console.WriteLine("Ingrese la especialidad:");
                        especialidad[cita] = Console.ReadLine();
                    } while (especialidad[cita] == "");
                }
                Console.WriteLine("Ingrese la fecha");
                fecha[cita] = Console.ReadLine();

                if (fecha[cita] == "")
                {
                    do
                    {
                        Console.WriteLine("La fecha no puede estar vacia.");
                        Console.WriteLine("Ingrese la fecha:");
                        fecha[cita] = Console.ReadLine();
                    }while(fecha[cita] == "");
                }

                do
                {
                    Console.WriteLine("Elegir estado de la cita:");
                    Console.WriteLine("1) Atendida.");
                    Console.WriteLine("2) Pendiente.");
                    Console.WriteLine("3) Cancelada.");
                    opc = int.Parse(Console.ReadLine());
                    if (opc >= 1 && opc <= 3)
                    {
                        switch (opc)
                        {
                            case 1:
                                estadodelacita[cita] = "Atendida";
                                Console.WriteLine("Cita registrada con exito.");
                                break;
                            case 2:
                                estadodelacita[cita] = "Pendiente";
                                Console.WriteLine("Cita registrada con exito.");
                                break;
                            case 3:
                                estadodelacita[cita] = "Cancelada";
                                Console.WriteLine("Cita registrada con exito.");
                                break;
                            default:
                                Console.WriteLine("Error: Eliga una opcion valida (1-3)");
                                break;
                        }    
                    }
                    else
                    {
                        Console.WriteLine("Error: Eliga una opcion valida (1-3)");
                    }
                } while (opc >= 1 && opc <= 3);
            }
            else
            {
                Console.WriteLine("SISTEMA LLENO.");
            }
            do
            {
                Console.WriteLine("");
                Console.WriteLine("--Presione 0 y luego Enter para volver al Menu--");
                tecla_devolver = int.Parse(Console.ReadLine());
            } while (tecla_devolver != 0);
        }
        static void mostrar_cita(ref int cita, ref string[] nombre, ref string[] num_expediente, ref string[] especialidad, ref string[] fecha, ref string[] estadodelacita)
        {
            Console.Clear();
            int  tecla_devolver=0, i=0;

            for(i = 0; i < cita; i++)
            {
                Console.WriteLine(" Paciente: ", nombre[i], "| Expediente: ", num_expediente[i], "| Especialidad: ", especialidad[i], "| Fecha: ", fecha[i], "| Estado de la cita: |", estadodelacita[i]);
            }
            do
            {
                Console.WriteLine("--Presione 0 y luego Enter para volver al Menu--");
                tecla_devolver = int.Parse(Console.ReadLine());
            }while (tecla_devolver != 0);
        }

        static void buscar_cita(ref int cita, ref string[] nombre, ref string[] num_expediente, ref string[] especialidad, ref string[] fecha, ref string[] estadodelacita)
        {
            Console.Clear();
            string expediente;
            int tecla_devolver, i = 0;
            Console.WriteLine("¿Cual es su numero de expediente?");
            expediente = Console.ReadLine();

            for(i = 0; i < cita; i++)
            {
                if(expediente == num_expediente[i])
                {
                    Console.WriteLine(" Paciente: ", nombre[i], "| Expediente: ", num_expediente[i], "| Especialidad: ", especialidad[i], "| Fecha: ", fecha[i], "| Estado de la cita: |", estadodelacita[i]);
                }
            }
            do
            {
                Console.WriteLine("--Presione 0 y luego Enter para volver al Menu--");
                tecla_devolver = int.Parse(Console.ReadLine());
            }while(tecla_devolver != 0);

        }
        static void actualizar_estado(ref int cita, ref string[] nombre, ref string[] num_expediente, ref string[] especialidad, ref string[] fecha, ref string[] estadodelacita)
        {
            Console.Clear();
            string expediente;
            int i, opc=0, tecla_devolver;
            Console.WriteLine("¿Que cita desea actualizar? Ingrese numero de expendiente para buscar la cita:");
            expediente = Console.ReadLine();

            for(i = 0; i < cita; i++)
            {
                if (expediente == num_expediente[i]);
                {
                    Console.WriteLine(" Paciente: ", nombre[i], "| Expediente: ", num_expediente[i], "| Especialidad: ", especialidad[i], "| Fecha: ", fecha[i], "| Estado de la cita: |", estadodelacita[i]);
                    Console.WriteLine("Ingrese el nuevo estado de la cita:");
                    Console.WriteLine("");

                    do
                    {
                        Console.WriteLine("1) Atendida.");
                        Console.WriteLine("2) Pendiente.");
                        Console.WriteLine("3) Cancelada.");
                        opc = int.Parse(Console.ReadLine());

                        if (opc >= 1 && opc <= 3)
                        {
                            switch (opc)
                            {
                                case 1:
                                    estadodelacita[i] = "Atendida";
                                    Console.WriteLine("Cita actualizada con exito.");
                                    break;
                                case 2:
                                    estadodelacita[i] = "Pendiente";
                                    Console.WriteLine("Cita actualizada con exito.");
                                    break;
                                case 3:
                                    estadodelacita[i] = "Cancelada";
                                    Console.WriteLine("Cita actualizada con exito.");
                                    break;
                                default:
                                    Console.WriteLine("Opcion no valida.");
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Error: Eliga una opcion valida (1-3)");
                        }
                        Console.WriteLine(" Paciente: ", nombre[i], "| Expediente: ", num_expediente[i], "| Especialidad: ", especialidad[i], "| Fecha: ", fecha[i], "| Estado de la cita: |", estadodelacita[i]);

                    } while (opc >= 1 && opc <= 3);
                }
            }
            do
            {
                Console.WriteLine("");
                Console.WriteLine("--Presione 0 y luego Enter para volver al Menu--");
                tecla_devolver = int.Parse(Console.ReadLine());
            } while (tecla_devolver != 0);
        }
        static void contar_citas_por_estado(ref int cita, ref int citaA, ref int citaP, ref int citaC, ref string[] estadodelacita)
        {
            Console.Clear();
            int tecla_devolver=0;
            int i;
            citaP = 0;
            citaA = 0;
            citaC = 0;

            for ( i = 0; i < cita; i++)
            {
                if (estadodelacita[i] == "Atendida")
                {
                    citaA = citaA + 1;
                }
                else if (estadodelacita[i] == "Pendiente")
                {
                    citaP = citaP + 1;
                }
                else if (estadodelacita[i] == "Cancelada")
                {
                    citaC = citaC + 1;
                }
            }
            Console.WriteLine("Conteo de citas por estado:");
            Console.WriteLine("");
            Console.WriteLine($"Citas Atendidas: {citaA} ");
            Console.WriteLine($"Citas Pendientes: {citaP}");
            Console.WriteLine($"Citas Canceladas: {citaC}");
            Console.WriteLine($"Total de Citas: {citaA + citaC + citaP}");
            do
            {
                Console.WriteLine("");
                Console.WriteLine("--Presione 0 y luego Enter para volver al Menu--");
            }while (tecla_devolver == 0);
        }
              
        static void Main(string[] args)
        {
            int max_citas, opc, i, cita=0, citaA=0, citaP = 0 ,citaC=0;

            string[] nombre = new string[100];
            string[] num_expediente = new string[100];
            string[] especialidad = new string[100];
            string[] fecha = new string[100];
            string[] estadodelacita = new string[100];

            max_citas = 100;
            opc = 0;
            cita = 2;

            nombre[0] = "Juan Manuel Contreras"; num_expediente[0] = "1"; especialidad[0] = "Cardiologoia"; fecha[0] = "12/03/2025"; estadodelacita[0] = "Atendida";
            nombre[1] = "Maria Angel Rodriguez"; num_expediente[1] = "2"; especialidad[1] = "Neurologia"; fecha[1] = "05/08/2025"; estadodelacita[1] = "Atendida";
            nombre[2] = "Carlos Antonio Sosa"; num_expediente[2] = "3"; especialidad[2] = "Psiquiaotria"; fecha[2] = "01/04/2025"; estadodelacita[2] = "Cancelada";

            while(opc != 6)
            {
                Console.WriteLine("-------Sistema de Gestion de Citas.-------");
                Console.WriteLine("");
                Console.WriteLine("1) Registrar cita:");
                Console.WriteLine("2) Mostrar cita:");
                Console.WriteLine("3) Buscar cita:");
                Console.WriteLine("4) Actualizar estado:");
                Console.WriteLine("5) Total de citas registradas:");
                Console.WriteLine("6) Salir del programa:");
                opc = int.Parse(Console.ReadLine());

                switch (opc)
                {
                    case 1:
                        registrar_cita(ref cita, ref nombre, ref num_expediente, ref especialidad, ref fecha, ref estadodelacita);
                            break;
                    case 2:
                        mostrar_cita(ref cita, ref nombre, ref num_expediente, ref especialidad, ref fecha, ref estadodelacita);
                        break;
                    case 3:
                        buscar_cita(ref cita, ref nombre, ref num_expediente, ref especialidad, ref fecha, ref estadodelacita);
                        break;
                    case 4:
                        actualizar_estado(ref cita, ref nombre, ref num_expediente, ref especialidad, ref fecha, ref estadodelacita);
                        break;
                    case 5:
                        contar_citas_por_estado(ref cita, ref citaA, ref citaP, ref citaC, ref estadodelacita);
                        break;
                    default:
                        Console.WriteLine("Sistema cerrado");
                        break;
                }
            }

        }
   
    }
}