using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act8
{
    internal class Program
    {
        private static int SumarDigitos(int numero)
        {
            int result = 0;
            if (numero == 0)
                return 0;
            else
            {
                int auxnum= numero;
                for (int i = 0; i < auxnum.ToString().Length; i++)
                {
                    int digito = 0;
                    if (numero > 10)
                    {
                         digito = numero % 10;
                    }
                    else
                    {
                         digito = numero;

                    }
                    numero = numero / 10;
                    result += digito;
                }
            }
            return result;

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Escriba un numero para sumar sus digitos ");
            int num = int.Parse(Console.ReadLine());
            int suma = SumarDigitos(num);
            Console.WriteLine("El resultado es: " + suma);

        }
    }
}
