namespace gestione_magazzino_negozio
{
    internal class Program
    {
        static void DatiProd(string[] nomi, int[] quant, double[] prezzi){

            for (int i = 0; i < nomi.Length; i++) {

                Console.WriteLine("Inserisci nome, quantita e prezzo");

                nomi[i] = Console.ReadLine();

                quant[i] = Convert.ToInt32(Console.ReadLine());

                prezzi[i] = Convert.ToDouble(Console.ReadLine());
                
            }

            for (int i = 0; i < nomi.Length; i++)
            {
                Console.Write("[" + nomi[i] + "]" + "" + "[" + quant[i] + "]" +  "" + "[" + prezzi[i] +"");
            }

        }

        static void Main(string[] args)
        {
            string[] nomiProd = new string[3];
            int[] quantita = new int[3];
            double[] prezzi = new double[3];

            DatiProd(nomiProd, quantita, prezzi);
            
        }
    }
}
