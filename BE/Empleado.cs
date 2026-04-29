using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Empleado
    {
        private int DNI;

        public int dni
        {
            get { return DNI; }
            set { DNI = value; }
        }
        private string Nombre;

        public string nombre
        {
            get { return Nombre; }
            set { Nombre = value; }
        }
        private string Apellido;

        public string apellido
        {
            get { return Apellido; }
            set { Apellido = value; }
        }

        private DateTime FechaNacimiento;

        public DateTime fechanacimiento
        {
            get { return FechaNacimiento; }
            set { FechaNacimiento = value; }
        }

        private int Telefono;

        public int telefono
        {
            get { return Telefono; }
            set { Telefono = value; }
        }


        public Cliente BuscarClientePorDni(int num)
        {

            Cliente clienteEncontrado = null;

            foreach (Cliente cliente in Cliente.Clientes)
            {

                if (num == cliente.c_dni)
                {

                    clienteEncontrado = cliente;

                }
            }

            return clienteEncontrado;

        }

        private string Username;

        public string username
        {
            get { return Username; }
            set { Username = value; }
        }

        private string Password;

        public string password
        {
            get { return Password; }
            set { Password = value; }
        }

        private int Intentos;

        public int intentos
        {
            get { return Intentos; }
            set { Intentos = value; }
        }

        private int Bloqueado;

        public int bloqueado
        {
            get { return Bloqueado; }
            set { Bloqueado = value; }
        }

        private int rol;

        public int Rol
        {
            get { return rol; }
            set { rol = value; }
        }


        private string Idioma;

        public string idioma
        {
            get { return Idioma; }
            set { Idioma = value; }
        }


    }
}
