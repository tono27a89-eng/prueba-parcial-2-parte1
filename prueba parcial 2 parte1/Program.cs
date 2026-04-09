

using System.Numerics;

Dictionary<string, Equipo> equipos = new Dictionary<string, Equipo>();
int opcion;
int lim;
do
{
    Console.WriteLine("menu");
    Console.WriteLine("1. Agregar equipo");
    Console.WriteLine("2. Modificar equipos");
    Console.WriteLine("3. eliminar equipos");
    Console.WriteLine("4. buscar equipo");
    Console.WriteLine("5. mostrar todos los equipos");
    Console.WriteLine("6. regristrar prestamo");
    Console.WriteLine("7. registrar devolucion");
    Console.WriteLine("8. mostrar resumen general");
    Console.WriteLine("9. mostrar equipos por estado");
    Console.WriteLine("10. mostrar equipor por tipo");
    Console.WriteLine("11. salir");
    int.TryParse(Console.ReadLine(), out opcion);
    switch (opcion)
    {
        case 1:
            Console.WriteLine("ingrese cantidad de equipos: ");
            int.TryParse(Console.ReadLine(), out lim);
            if(lim>0)
            {
             for(int i = 0; i < lim; i++)
                {
                    Console.WriteLine("ingrese codigo de equipo");string codigo = Console.ReadLine();
                    if(equipos.ContainsKey(codigo))
                    {
                        Console.WriteLine("codigo ya existe");
                        i--;
                    }
                    Equipo e = new Equipo();e.Registrar(codigo);
                    equipos[codigo]=e;
                }

            }
            else
            {
                Console.WriteLine("ingrese un numero valido");
            }
            break;
        case 2:
            if (equipos.Count > 0) 
            {
                Console.WriteLine("ingrese codigo de equipo a modificar : ");string cod = Console.ReadLine();
                if (equipos.ContainsKey(cod))
                {
                    equipos[cod].Registrar(cod);
                }
                else
                {
                    Console.WriteLine("codigo no encontrado");
                } 
            }
            else
            {
                Console.WriteLine("no hay equipos registrados");
            }
            break;
        default:
            Console.WriteLine("ingrese opcion valida");           
            break;
         case 3:
            if (equipos.Count > 0)
            {
                Console.WriteLine("ingrese codigo de equipo a eliminar : "); string cod = Console.ReadLine();
                if (equipos.ContainsKey(cod)&& equipos[cod].validarPrestamo())
                {
                    equipos.Remove(cod);
                    Console.WriteLine("equipo eliminado");
                }
                else
                {
                    Console.WriteLine("codigo no encontrado");
                }
            }
            else
            {
                Console.WriteLine("no hay equipos registrados");
            }
            break;
          case 4:
            if (equipos.Count > 0)
            {
                Console.WriteLine("ingrese codigo de equipo a buscar : "); string cod = Console.ReadLine();
                if (equipos.ContainsKey(cod))
                {
                    equipos[cod].Mostrar();
                }
                else
                {
                    Console.WriteLine("codigo no encontrado");
                }
            }
            else
            {
                Console.WriteLine("no hay equipos registrados");
            }
            break;
          case 5:
            if (equipos.Count > 0)
            {
                foreach (var equipo in equipos)
                {
                    equipo.Value.Mostrar();
                }
            }
            else
            {
                Console.WriteLine("no hay equipos registrados");
            }
            break;
            case 6: 
            if (equipos.Count > 0)
            {
                Console.WriteLine("ingrese codigo de equipo a prestar : "); string cod = Console.ReadLine();
                if (equipos.ContainsKey(cod) && equipos[cod].validarPrestamo())
                {
                    Console.WriteLine("ingrese la cantidad de horas de uso: "); double.TryParse(Console.ReadLine(), out double horas);
                    if (horas > 0)
                    {double subtotal = equipos[cod].subTotal(horas);
                        double recargo = equipos[cod].Recargo(equipos[cod].tipo);
                        double total = subtotal + recargo;
                        equipos[cod].uso += horas;
                        equipos[cod].estado = "prestado";
                        Console.WriteLine("equipo prestado");
                        Console.WriteLine("subtotal: " + subtotal);
                        Console.WriteLine("recargo: " + recargo);
                        Console.WriteLine("total: " + total);
                    }
                    else
                    {
                        Console.WriteLine("ingrese un numero valido");
                    }                   
                }
                else
                {
                    Console.WriteLine("codigo no encontrado o equipo no disponible");
                }
            }
            else
            {
                Console.WriteLine("no hay equipos registrados");
            }break;
            case 7:
            if (equipos.Count > 0) 
            {
                Console.WriteLine("ingrese codigo de equipo a devolver");string cod= Console.ReadLine();
                if (equipos.ContainsKey(cod) && equipos[cod].Devolucion()) 
                {
                    equipos[cod].estado = "disponible";
                }
                else
                {
                    Console.WriteLine("equipo disponible");
                }

            }
            else
            {
                Console.WriteLine("no hay equipos registrados");
            }
            break;
            case 8:
            int totalequip= equipos.Count;
            int equipdis= 0;
            int equipres= 0;
            int  equimant= 0;
            double totalpotencial= 0;
            Equipo mascosto = new Equipo();
            if (equipos.Count > 0)
            {mascosto = equipos.Values.OrderByDescending(e => e.costo).FirstOrDefault();
                foreach (KeyValuePair<string,Equipo> item in equipos)
                {
                    if (item.Value.estado == "disponible") { equipdis++; }
                    if(item.Value.estado == "prestado") { equipres++; }
                    if( item.Value.estado == "mantenimiento") { equimant ++; }
                    totalpotencial += item.Value.CostoTotal()+item.Value.Recargo(item.Value.tipo);
                }
                Console.WriteLine("total de equipos: "+totalequip);
                Console.WriteLine("total equipos disponibles: "+equipdis);
                Console.WriteLine("total equipos prestados"+equipres);
                Console.WriteLine("total equipos mantenimiento"+equimant);
                Console.WriteLine("ingresos potenciales: "+totalpotencial);
                mascosto.Mostrar();
            }
            else
            {
                Console.WriteLine("NO hay equipos registrados");
            }
            break;
        case 9:
            bool validar1 = false;
            do
            {
                Console.WriteLine("ingrese el estado que desea ver: ");
                Console.WriteLine("1. disponibles");
                Console.WriteLine("2. prestados");
                Console.WriteLine("3. mantenimiento"); int.TryParse(Console.ReadLine(), out int opcion2);
                switch (opcion2)
                {
                    case 1:
                       Equipo estadis = new Equipo();
                        foreach (KeyValuePair<string,Equipo> item in equipos)
                        {if (item.Value.estado == "disponible")
                            {
                                estadis = item.Value;estadis.Mostrar();
                                validar1 = true;
                            }
                            
                        }
                        break;
                    case 2:
                        Equipo estapres = new Equipo();
                        foreach (KeyValuePair<string, Equipo> item in equipos)
                        {
                            if (item.Value.estado == "prestado")
                            {
                                estapres = item.Value; estapres.Mostrar();
                                validar1 = true;
                            }
                           
                        }
                        break;
                    case 3:
                        Equipo estaman = new Equipo();
                        foreach (KeyValuePair<string, Equipo> item in equipos)
                        {
                            if (item.Value.estado == "mantenimiento")
                            {
                                estaman = item.Value; estaman.Mostrar();
                                validar1 = true;
                            }
                           
                        }
                        break;
                    default:
                        Console.WriteLine("ingrese opcion valida");
                        break;
                }

            } while (validar1!= true);

            break;
    }

}
while (opcion!=11); Console.WriteLine("hasta luego");
class Equipo
{
    public string codigo;
    public string nombre;
    public string tipo;
    public double costo;
    public double uso;
    public string estado;
    public void Registrar(string cod1)
    {codigo = cod1;
        Console.WriteLine("ingrese nombre: ");nombre = Console.ReadLine();
        bool validar = false;
        do
        {
            Console.WriteLine("selecione tipo");
            Console.WriteLine("1. laptop");
            Console.WriteLine("2. proyector");
            Console.WriteLine("3. bocina");
            Console.WriteLine("4. tablet");
            int.TryParse(Console.ReadLine(), out int op);
            switch (op)
            {
                case 1:
                    tipo = "laptop";
                    validar = true;
                    break;
                case 2:
                    tipo = "proyector";
                    validar = true;
                    break;
                case 3:
                    tipo = "bocina";
                    validar = true;
                    break;
                case 4:
                    tipo = "tablet";
                    validar = true;
                    break;
                default:
                    Console.WriteLine("ingrese opcion vaida");
                    break;
            }
        }
        while (validar!= true);
        bool valicosto = false;
        while (valicosto==false)
        {
            Console.WriteLine("ingrese costo");double.TryParse(Console.ReadLine(), out double num1);
            if(num1>=0)
            {
                costo = num1;
                valicosto = true;
            }
            else
            {
                Console.WriteLine("ingrese un numero valido");
            }
        }
        bool valirhora = false;
        while (valirhora == false)
        {
            Console.WriteLine("ingrese horas de uso"); double.TryParse(Console.ReadLine(), out double num2);
            if (num2 >= 0)
            {
                uso = num2;
                valirhora   = true;
            }
            else
            {
                Console.WriteLine("ingrese un numero valido");
            }
        }
        bool valiestado = false;
        do
        {
            Console.WriteLine("seleccione estado");
            Console.WriteLine("1. disponible");
            Console.WriteLine("2. prestado");
            Console.WriteLine("3. mantenimiento");
            int.TryParse(Console.ReadLine(), out int op);
            switch (op)
            {
                case 1:
                    estado = "disponible";
                    valiestado = true;
                    break;
                case 2:
                    estado = "prestado";
                    valiestado = true;
                    break;
                case 3:
                    estado = "mantenimiento";
                    valiestado = true;
                    break;
                default:
                    Console.WriteLine("ingrese opcion valida");
                    break;
            }
        }
        while (valiestado != true);

    }
    public double Recargo(string tipo1)
    {if (tipo1 == "laptop") { return 15; }
        else if (tipo1 == "proyector") {return 20; }
        else if (tipo1 == "bocina") { return 10; }
        else if (tipo1 == "tablet") { return 12; }
    else
        {
            return 0;
        }

    }
    public double subTotal(double hor1)
    {
        return costo * hor1;
    }
    public bool validarPrestamo()
    {
        if (estado == "disponible")
        {
            return true;
        }
        else
        {
            Console.WriteLine("equipo no disponible para prestamo");
            return false;
        }
    }
    public void Mostrar()
    {
        Console.WriteLine($"Código: {codigo}| Nombre: {nombre}| Tipo: {tipo}| Costo: {costo}| Uso: {uso}| Estado: {estado}  ");
    }
    public bool Devolucion()
    {
        if(estado == "prestado") { return true; }
        else {return false;}
    }
    public double CostoTotal()
    {
        return costo * uso;
    }

}
