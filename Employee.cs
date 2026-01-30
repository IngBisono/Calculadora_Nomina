using System;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

abstract class Empleado
{
    //public int ID (for anidado con array bidimensional)
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    /*
    public string Puesto
    public int Fecha de entrada
    public int Documento (o Cedula)
    public int Cuenta de banco
    public string Tipo de empleado (fijo, medio tiempo...)
    */
    public void RegistrarDatos() //TODO desarrollar implementacion Registro de datos
    {
        
    }

    public void IncrementarID() //TODO desarrollar implementacion Incremento ID
    {
    
    }

    public virtual void CalcularNomina() //TODO desarrollar implementacion calculo de nomina
    {

    }
}

//TODO clases hijas (EmpleadoFijo, Empleado_aMedioTiempo)