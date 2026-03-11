namespace EserciziMatrici1;
    internal class Program
    {
        //funzone 1
        static int Somma(int[,] m, int somma = 0)
        {
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    somma = somma + m[i, j];
                }
            }
            return somma;
        }

        //funzione 2

        static float Media(int[,] m, int somma = 0, float media = 0)
        {

            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    somma = somma + m[i, j];

                }
            }
            media = (float)somma / (m.GetLength(0) * m.GetLength(1));
            return media;
        }

        //funzione 3
        static int Minimo(int[,] m, int min = 1000)
        {

            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    if (m[i, j] < min)
                    {
                        min = m[i, j];
                    }

                }
            }

            return min;
        }

        //funzione 4
        static int Massimo(int[,] m, int max = 0)
        {

            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    if (m[i, j] > max)
                    {
                        max = m[i, j];
                    }

                }
            }

            return max;
        }

        //funzione 5
        static bool Controllo(int[,] m, int numero)
        {
            bool controllo = false;
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    if (m[i, j] == numero)
                    {
                        controllo = true;
                    }
                }
            }
            return controllo;
        }

        //funzione 6
        static int[,] Copia(int[,] m)
        {
            int[,] copia = new int[m.GetLength(0), m.GetLength(1)];
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    copia[i, j] = m[i, j];
                }
            }
            return copia;
        }

        static void Main(string[] args)
        {
            //esercizio 1
            int[,] m = { { 5, 3 }, { 2, 4 }, { 7, 4 } };
            Console.WriteLine("------ES1--------");
            int somma = 0;
            Console.WriteLine(Somma(m, somma));

            //esercizio 2
            Console.WriteLine("------ES2--------");
            float media = 0;
            Console.WriteLine(Media(m, somma, media));

            //esercizio 3
            Console.WriteLine("------ES3--------");
            int min = 1000;
            Console.WriteLine(Minimo(m, min));

            //esercizio 4
            Console.WriteLine("------ES4--------");
            int max = 0;
            Console.WriteLine(Minimo(m, max));


            //esercizio 5
            Console.WriteLine("------ES5--------");
            int numero = 4;
            Console.WriteLine(Controllo(m, numero));

            //esercizio 6
            Console.WriteLine("------ES6--------");
            Console.WriteLine(Copia(m));

        }
    }
}
