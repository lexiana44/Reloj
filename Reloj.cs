using System;

namespace reloj
{
    public class Reloj
    {
        private int _hora;
        private int _minutos;
        private int _segundos;

        public int Hora
        {
            get { return _hora; }
            set
            {
                if (value >= 0 && value <= 23)
                {
                    _hora = value;
                }
                else
                {
                    Console.WriteLine("Hora invalida");
                }
            }
        }

        public int Minutos
        {
            get { return _minutos; }
            set
            {
                if (value >= 0 && value <= 59)
                {
                    _minutos = value;
                }
                else
                {
                    Console.WriteLine("Invalido");
                }
            }
        }

        public int Segundos
        {
            get { return _segundos; }
            set
            {
                if (value >= 0 && value <= 59)
                {
                    _segundos = value;
                }
                else
                {
                    Console.WriteLine("Invalido");
                }
            }
        }

        public Reloj(int hora, int minutos, int segundos)
        {
            Hora = hora;
            Minutos = minutos;
            Segundos = segundos;
        }

        public void MostrarHora()
        {
            Console.WriteLine($"{Hora:D2}:{Minutos:D2}:{Segundos:D2}");
        }
    }
}