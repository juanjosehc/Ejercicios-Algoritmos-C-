using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Actividad_POO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Coche miCoche = new Coche();

            miCoche.ArrancarMotor();

            miCoche.InflarRuedas();

            miCoche.AbrirPuerta(0);

            miCoche.AbrirVentana(0);

            miCoche.CerrarVentana(0);
            
            miCoche.CerrarPuerta(0);

            miCoche.ApagarMotor();

            Console.ReadKey();
        }

        public class Motor
    {
        public void Arrancar() => Console.WriteLine("Motor arrancado.");
        public void Apagar() => Console.WriteLine("Motor apagado.");
    }

    public class Rueda
    {
        public void Inflar() => Console.WriteLine("Rueda inflada.");
        public void Desinflar() => Console.WriteLine("Rueda desinflada.");
    }

    public class Ventana
    {
        public void Abrir() => Console.WriteLine("Ventana abierta.");
        public void Cerrar() => Console.WriteLine("Ventana cerrada.");
    }

    public class Puerta
    {
        private Ventana ventana = new Ventana();

        public void AbrirPuerta() => Console.WriteLine("Puerta abierta.");
        public void CerrarPuerta() => Console.WriteLine("Puerta cerrada.");
        public void AbrirVentana() => ventana.Abrir();
        public void CerrarVentana() => ventana.Cerrar();
    }

    public class Coche
    {
        private Motor motor = new Motor();
        private Rueda[] ruedas = new Rueda[4];
        private Puerta[] puertas = new Puerta[2];

        public Coche()
        {
            for (int i = 0; i < 4; i++) ruedas[i] = new Rueda();
            for (int i = 0; i < 2; i++) puertas[i] = new Puerta();
        }

        public void ArrancarMotor() => motor.Arrancar();
        public void ApagarMotor() => motor.Apagar();
        public void InflarRuedas()
        {
            foreach (var r in ruedas) r.Inflar();
        }
        public void AbrirPuerta(int indice) => puertas[indice].AbrirPuerta();
        public void CerrarPuerta(int indice) => puertas[indice].CerrarPuerta();
        public void AbrirVentana(int indice) => puertas[indice].AbrirVentana();
        public void CerrarVentana(int indice) => puertas[indice].CerrarVentana();
    }

}
}
