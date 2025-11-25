namespace gestione_magazzino_negozio
{
    internal class Program
    {
        static void DatiProd(string[] nomi, int[] quant, double[] prezzi){

            for (int i = 0; i < nomi.Length; i++) {

                Console.Write("Inserisci nome: ");
                nomi[i] = Console.ReadLine();

                Console.Write("Inserisci quantità: ");
                quant[i] = Convert.ToInt32(Console.ReadLine());

                Console.Write("Inserisci prezzo: ");
                prezzi[i] = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine();
                
            }

            Console.WriteLine();

            for (int i = 0; i < nomi.Length; i++)
            {
                Console.Write("[" + nomi[i] + "]" + "" + "[" + quant[i] + "]" +  "" + "[" + prezzi[i] + "" + "]");
                Console.WriteLine();
            }

        }

        static void ValoreTot(string[] nomi, int[] quant, double[] prezzi)
        {
            double valoreProd, valoreTot = 0;

            for(int i = 0; i<nomi.Length; i++)
            {
                valoreProd = quant[i] * prezzi[i];

                valoreTot = valoreProd + valoreTot;
            }

            Console.WriteLine("Valore totale: " + valoreTot);
        }

        static void StampaProd(string[] nomi, int[] quant)
        {
            int soglia;

            Console.WriteLine("Inserisci una soglia della quantità dei prodotti");
            soglia = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < nomi.Length; i++) {

                if (quant[i] < soglia) {

                    Console.WriteLine("[" + nomi[i] + "]");
                
                }
            
            }
        }

        static void Main(string[] args)
        {
            string[] nomiProd = new string[3];
            int[] quantita = new int[3];
            double[] prezzi = new double[3];

            DatiProd(nomiProd, quantita, prezzi);

            Console.WriteLine();

            ValoreTot(nomiProd, quantita, prezzi);

            Console.WriteLine();

            StampaProd(nomiProd, quantita);
            
        }
    }
}
