using System.Security.Cryptography;

namespace VerificaMatriciA25032026
{
    internal class Program
    {
        static int FunzioneC(string[,] matrice, int r)
        {
            string l = "";
            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                int contatore = 0;
                
                for (int j = 0; j < matrice.GetLength(1); j++)
                {
                    if (i == r)
                    {
                        l = matrice[i, j];
                        if (l ==  matrice[i,j])
                        {
                            contatore++;
                        }
                        if(contatore == 2)
                        {

                        }
                        l = matrice[i, j];

                    }

                }
                

            }


        }
        static string FunzioneB(int[,] matrice, int coordinata1, int coordinata2)
        {
            
            
            int coordinateGiuste2 = 2;
            for (int i = 0; i < coordinata1; i++)
            {
                for (int j = 0; j < coordinata2; j++)
                {
                    if (matrice[i,j] == 1)
                    {
                        return "trovato";
                    }
                    

                }
            }
            
            if (coordinateGiuste2 < coordinata2)
            {
                return "In basso";
            }
            else if (coordinateGiuste2 > coordinata2)
            {
                return "In alto";
            }
            else
            {
                return "Riga Giusta";
            }

        }
        static bool FunzioneA(int[,] matrice)
        {
            
            int[] arrayVerifica = new int[matrice.GetLength(0)];
            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for (int j = 0; j < matrice.GetLength(1); j++)
                {
                    arrayVerifica[i] = matrice[i, j];
                    for (int k = 1; k < matrice.GetLength(0); k++)
                    {
                        int contatore = 0;
                        for (int f = 0; f < matrice.GetLength(1); f++)
                        {
                            if (arrayVerifica[k] == matrice[k, f])
                            {
                                contatore++;
                            }
                            if (contatore == 4)
                            {
                                return true;
                            }
                        }
                    }
                }
                
            }
            


            return false;
        }    
         static void Main(string[] args)
         {
                Console.WriteLine("Esercizio 1 verifica A 25/03/2026");

                int[,] m = { { 0,1,1,1},
                             { 0,1,1,1},
                             { 0,1,0,1},
                             { 0,1,1,0}                                         
                                      };
                int[,] m2 = { { 0,0,0},
                          { 0,0,1},
                          { 0,0,0}
                                    };
            string[,] m3 = { { "M", "U", "T", "U", "S" },
                                 { "D", "E" ,"D", "I", "T" },
                                 { "N", "O", "M", "E", "N" },
                                 { "C", "O", "C", "I", "S" } };
            bool funzioneA = FunzioneA(m);
            if (funzioneA == true)
            {
                Console.WriteLine("ci sono due righe che corrispondono");
            }
            else
            {

                Console.WriteLine("non ci sono righe che corrispondono");
            }
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine("inserire coordinate");
            int i = Convert.ToInt32(Console.ReadLine());
            int j = Convert.ToInt32(Console.ReadLine());
            string funzioneB = FunzioneB(m2, i, j);
            Console.WriteLine(funzioneB);
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine("inserire la riga");
            int r = Convert.ToInt32(Console.ReadLine());


         }

    }
}
